using System;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera;
using AkiClient.Game.Aki.Data.Camera.PhotoCamera.Struct;
using UnrealEngine;

namespace CSharpScript.Game.Camera.FightCameraController.SpecialGameplay;

[RegisterPhotoCameraComponent(EPhotoCameraComponent.Logic)]
public class PhotoCameraLogicComponent : PhotoCameraComponentBase
{
	private readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector TmpVector2 = Vector.Create();

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly Quat GravityQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat GravityInverseQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Rotator TmpRotatorInGravity = Rotator.Create();

	private readonly Quat CameraQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat CompensateQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat CompensateTempQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat VerifyQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Vector AnchorWorldLocation = Vector.Create();

	private readonly Vector AnchorLocalOffset = Vector.Create();

	private readonly Vector PivotToAnchorOffset = Vector.Create();

	private readonly Vector CameraToAnchor = Vector.Create();

	private readonly Vector AnchorInCameraSpace = Vector.Create();

	private readonly Vector CameraUp = Vector.Create();

	private readonly Vector InheritDir = Vector.Create();

	private readonly Rotator InheritDirRotator = Rotator.Create();

	private readonly Rotator InheritDirInGravity = Rotator.Create();

	private readonly Rotator InheritBaseInGravity = Rotator.Create();

	private const double ASPECT_RATIO_TOLERANCE = 0.0001;

	private float PitchValue;

	private float YawValue;

	private float RollValue;

	protected override void OnActivate()
	{
		RefreshGravityQuat();
	}

	protected override void OnCharacterChanged(TsBaseCharacter? character)
	{
		RefreshGravityQuat();
	}

	protected override void OnModeChangeStart(PhotoCameraType? prev, PhotoCameraType next)
	{
		RefreshGravityQuat();
		BP_PhotoCameraConfig_C currentConfig = Host.CurrentConfig;
		if (currentConfig != null)
		{
			InitFromConfig(currentConfig, useInheritedPose: true);
			ApplyToWorld();
		}
	}

	protected override void OnModeChangeFinish(PhotoCameraType? prev, PhotoCameraType next)
	{
		ApplyAspectCompensate();
	}

	private void RefreshGravityQuat()
	{
		GravityUtils.Instance.GetBaseQuatInGravityForActor(Host?.Character?.CharacterActorComponent, GravityQuat);
		GravityQuat.Inverse(GravityInverseQuat);
	}

	protected override void OnTick(float deltaTime)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		BP_PhotoCameraConfig_C currentConfig = Host.CurrentConfig;
		if (currentConfig == null)
		{
			return;
		}
		IPhotoInputSnapshot photoInputSnapshot = Host.GetComponent<PhotoCameraInputComponent>(EPhotoCameraComponent.Input)?.GetSnapshot();
		if (photoInputSnapshot != null)
		{
			SPhotoCameraCommonConfig commonConfig = currentConfig.CommonConfig;
			if (currentConfig.IsOpenDebugChangeConfigPreview)
			{
				Vector pivotToCameraOffset = Host.VirtualCamera.PivotToCameraOffset;
				FVector initPosition = commonConfig.InitPosition;
				pivotToCameraOffset.FromUeVector(ref initPosition);
			}
			AccumulateOffset(currentConfig, photoInputSnapshot, deltaTime);
			AccumulateRotation(currentConfig, photoInputSnapshot, deltaTime);
			AccumulateFov(commonConfig, photoInputSnapshot, deltaTime);
			UpdatePivot(commonConfig);
			ApplyToWorld();
			ApplyAspectCompensate();
		}
	}

	private void InitFromConfig(BP_PhotoCameraConfig_C config, bool useInheritedPose)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		SPhotoCameraCommonConfig commonConfig = config.CommonConfig;
		VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
		virtualCamera.MoveOffset.Set(0.0, 0.0, 0.0);
		virtualCamera.Fov = commonConfig.InitFov;
		SetRollValueInternal(commonConfig.InitRotation.Z);
		int num;
		if (useInheritedPose)
		{
			num = (commonConfig.IsInheritPrevModeCamera ? 1 : 0);
			if (num != 0)
			{
				CalcInheritedEntryPose(commonConfig);
			}
		}
		else
		{
			num = 0;
		}
		PhotoCameraEntryPose photoCameraEntryPose = ((num != 0) ? Host.InheritedEntryPose : null);
		if (photoCameraEntryPose != null)
		{
			virtualCamera.PivotToCameraOffset.Set((double)(0f - photoCameraEntryPose.ArmLength), 0.0, 0.0);
			PitchValue = photoCameraEntryPose.Pitch;
			YawValue = photoCameraEntryPose.Yaw;
		}
		else
		{
			Vector pivotToCameraOffset = virtualCamera.PivotToCameraOffset;
			FVector initPosition = commonConfig.InitPosition;
			pivotToCameraOffset.FromUeVector(ref initPosition);
			PitchValue = commonConfig.InitRotation.X;
			YawValue = commonConfig.InitRotation.Y;
		}
		ApplyPendingLens(config);
		UpdatePivot(commonConfig);
	}

	private void CalcInheritedEntryPose(SPhotoCameraCommonConfig common)
	{
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Unknown result type (might be due to invalid IL or missing references)
		if (Host.InheritedEntryPose != null)
		{
			return;
		}
		Vector pendingInheritWorldLocation = Host.PendingInheritWorldLocation;
		if (pendingInheritWorldLocation != null)
		{
			VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
			PitchValue = 0f;
			YawValue = 0f;
			UpdatePivot(common);
			virtualCamera.Pivot.Subtraction(pendingInheritWorldLocation, InheritDir);
			float num = (float)InheritDir.Size();
			if (MathUtils.Instance.IsNearlyZero((double)num, (double?)null))
			{
				Log.Instance.Error((ELogModule)228, (ELogAuthor)72, "拍照继承位姿:偏移后与轴心重合,退回DA初值", default(ReadOnlySpan<(string, object)>));
				return;
			}
			InheritDir.Rotation((IRotator)(object)InheritDirRotator);
			GravityUtils.Instance.GetRotatorInGravity(InheritDirRotator, GravityInverseQuat, InheritDirInGravity);
			GravityUtils.Instance.GetRotatorInGravity(virtualCamera.PivotRotation, GravityInverseQuat, InheritBaseInGravity);
			float num2 = Rotator.NormalizeAxis(InheritDirInGravity.Pitch - InheritBaseInGravity.Pitch);
			float num3 = Rotator.NormalizeAxis(InheritDirInGravity.Yaw - InheritBaseInGravity.Yaw);
			float pitch = MathUtils.Instance.Clamp(num2, common.PitchRange.X, common.PitchRange.Y);
			float yaw = (MathUtils.Instance.IsNearlyEqual((double)(common.YawRange.Y - common.YawRange.X), 360.0, (double?)null) ? num3 : MathUtils.Instance.Clamp(num3, common.YawRange.X, common.YawRange.Y));
			Host.SetInheritedEntryPose(new PhotoCameraEntryPose
			{
				ArmLength = num,
				Pitch = pitch,
				Yaw = yaw
			});
		}
	}

	private void ApplyPendingLens(BP_PhotoCameraConfig_C config)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		PhotoCameraLensState pendingLens = Host.PendingLens;
		if (pendingLens != null)
		{
			SPhotoCameraCommonConfig commonConfig = config.CommonConfig;
			VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
			virtualCamera.Fov = MathUtils.Instance.Clamp(pendingLens.Fov, commonConfig.FovRange.X, commonConfig.FovRange.Y);
			PitchValue = MathUtils.Instance.Clamp(pendingLens.Pitch, commonConfig.PitchRange.X, commonConfig.PitchRange.Y);
			YawValue = (MathUtils.Instance.IsNearlyEqual((double)(commonConfig.YawRange.Y - commonConfig.YawRange.X), 360.0, (double?)null) ? pendingLens.Yaw : MathUtils.Instance.Clamp(pendingLens.Yaw, commonConfig.YawRange.X, commonConfig.YawRange.Y));
			SetRollValueInternal(MathUtils.Instance.Clamp(pendingLens.Roll, commonConfig.RollRange.X, commonConfig.RollRange.Y));
			if (!(config.Type != TEnumAsByte<PhotoCameraType>.op_Implicit(PhotoCameraType.Normal)) || !(config.Type != TEnumAsByte<PhotoCameraType>.op_Implicit(PhotoCameraType.Drone)))
			{
				SPhotoCameraMoveConfig moveConfig = config.MoveConfig;
				virtualCamera.MoveOffset.Set((double)MathUtils.Instance.Clamp(pendingLens.MoveOffsetX, moveConfig.ForwardAndBackDistanceRange.X, moveConfig.ForwardAndBackDistanceRange.Y), (double)MathUtils.Instance.Clamp(pendingLens.MoveOffsetY, moveConfig.LeftAndRightDistanceRange.X, moveConfig.LeftAndRightDistanceRange.Y), (double)MathUtils.Instance.Clamp(pendingLens.MoveOffsetZ, moveConfig.UpAndDownDistanceRange.X, moveConfig.UpAndDownDistanceRange.Y));
			}
		}
	}

	public PhotoCameraLensState GetLensState()
	{
		VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
		return new PhotoCameraLensState
		{
			Fov = virtualCamera.Fov,
			MoveOffsetX = (float)virtualCamera.MoveOffset.X,
			MoveOffsetY = (float)virtualCamera.MoveOffset.Y,
			MoveOffsetZ = (float)virtualCamera.MoveOffset.Z,
			Pitch = PitchValue,
			Yaw = YawValue,
			Roll = RollValue
		};
	}

	public void RefreshFromCurrentConfig()
	{
		BP_PhotoCameraConfig_C currentConfig = Host.CurrentConfig;
		if (currentConfig != null)
		{
			InitFromConfig(currentConfig, useInheritedPose: true);
			ApplyToWorld();
		}
	}

	public void RefreshFromTemplate()
	{
		BP_PhotoCameraConfig_C currentConfig = Host.CurrentConfig;
		if (currentConfig != null)
		{
			InitFromConfig(currentConfig, useInheritedPose: false);
			ApplyToWorld();
		}
	}

	private void SetRollValueInternal(float value)
	{
		if (!MathUtils.Instance.IsNearlyEqual((double)RollValue, (double)value, (double?)null))
		{
			RollValue = value;
			Host.NotifyTiltRollChanged(value);
		}
	}

	public void SetTiltRoll(float roll)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		BP_PhotoCameraConfig_C currentConfig = Host.CurrentConfig;
		if (currentConfig != null)
		{
			SPhotoCameraCommonConfig commonConfig = currentConfig.CommonConfig;
			SetRollValueInternal(MathUtils.Instance.Clamp(roll, commonConfig.RollRange.X, commonConfig.RollRange.Y));
		}
	}

	public void ResetTiltRoll()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		BP_PhotoCameraConfig_C currentConfig = Host.CurrentConfig;
		if (currentConfig != null)
		{
			SetRollValueInternal(currentConfig.CommonConfig.InitRotation.Z);
		}
	}

	private void AccumulateOffset(BP_PhotoCameraConfig_C config, IPhotoInputSnapshot snapshot, float deltaTime)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!(config.Type != TEnumAsByte<PhotoCameraType>.op_Implicit(PhotoCameraType.Normal)) || !(config.Type != TEnumAsByte<PhotoCameraType>.op_Implicit(PhotoCameraType.Drone)))
		{
			SPhotoCameraMoveConfig moveConfig = config.MoveConfig;
			Vector moveOffset = Host.VirtualCamera.MoveOffset;
			moveOffset.X = MathUtils.Instance.Clamp(moveOffset.X + (double)(snapshot.MoveForward * moveConfig.ForwardAndBackSpeed * deltaTime), (double)moveConfig.ForwardAndBackDistanceRange.X, (double)moveConfig.ForwardAndBackDistanceRange.Y);
			moveOffset.Y = MathUtils.Instance.Clamp(moveOffset.Y + (double)(snapshot.MoveRight * moveConfig.LeftAndRightSpeed * deltaTime), (double)moveConfig.LeftAndRightDistanceRange.X, (double)moveConfig.LeftAndRightDistanceRange.Y);
			moveOffset.Z = MathUtils.Instance.Clamp(moveOffset.Z + (double)(snapshot.MoveUp * moveConfig.UpAndDownSpeed * deltaTime), (double)moveConfig.UpAndDownDistanceRange.X, (double)moveConfig.UpAndDownDistanceRange.Y);
		}
	}

	private void AccumulateRotation(BP_PhotoCameraConfig_C config, IPhotoInputSnapshot snapshot, float deltaTime)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		SPhotoCameraCommonConfig commonConfig = config.CommonConfig;
		PitchValue = MathUtils.Instance.Clamp(PitchValue + snapshot.Pitch * commonConfig.PitchRotateSpeed * deltaTime, commonConfig.PitchRange.X, commonConfig.PitchRange.Y);
		float num = YawValue + snapshot.Yaw * commonConfig.YawRotateSpeed * deltaTime;
		float num2 = num;
		if (!MathUtils.Instance.IsNearlyEqual((double)(commonConfig.YawRange.Y - commonConfig.YawRange.X), 360.0, (double?)null))
		{
			num2 = MathUtils.Instance.Clamp(num, commonConfig.YawRange.X, commonConfig.YawRange.Y);
		}
		YawValue = num2;
		if (config.Type == TEnumAsByte<PhotoCameraType>.op_Implicit(PhotoCameraType.FirstPerson) || config.Type == TEnumAsByte<PhotoCameraType>.op_Implicit(PhotoCameraType.Selfie))
		{
			RotateCharacterByYawOverflow(num - num2);
		}
		SetRollValueInternal(MathUtils.Instance.Clamp(RollValue + snapshot.Roll * commonConfig.RollRotateSpeed * deltaTime, commonConfig.RollRange.X, commonConfig.RollRange.Y));
	}

	private void RotateCharacterByYawOverflow(float overflowDegree)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		if (!MathUtils.Instance.IsNearlyZero((double)overflowDegree, (double?)null))
		{
			CharacterActorComponent characterActorComponent = Host.Character?.CharacterActorComponent;
			if (characterActorComponent != null)
			{
				TmpVector.DeepCopy(characterActorComponent.ActorUpProxy);
				Quat.ConstructorByAxisAngle(TmpVector, overflowDegree * ((float)Math.PI / 180f), TmpQuat);
				TmpQuat.Multiply(characterActorComponent.ActorQuatProxy, TmpQuat2);
				TmpQuat2.Rotator(TmpRotator);
				characterActorComponent.SetActorRotation(TmpRotator.ToUeRotator(), "PhotoCamera.SelfieYawOverflow", sweep: false);
				TmpQuat2.RotateVector(Vector.ForwardVectorProxy, TmpVector2);
				characterActorComponent.SetInputFacing(OneOf<IVector, FVector>.op_Implicit((IVector)(object)TmpVector2), clearGravityDirect: true);
			}
		}
	}

	private void AccumulateFov(SPhotoCameraCommonConfig common, IPhotoInputSnapshot snapshot, float deltaTime)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
		virtualCamera.Fov = MathUtils.Instance.Clamp(virtualCamera.Fov + snapshot.Fov * common.ZoomSpeed * deltaTime, common.FovRange.X, common.FovRange.Y);
	}

	private void UpdatePivot(SPhotoCameraCommonConfig common)
	{
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		TsBaseCharacter character = Host.Character;
		VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
		if (character != null && ((UnrealObject)character).IsValid())
		{
			FName val = FNameUtil.GetDynamicFName(common.CenterLocationSocketName) ?? CharacterNameDefines.Instance.ROOT;
			USkeletalMeshComponent mesh = ((ACharacter)character).Mesh;
			if (mesh != null && ((UnrealObject)mesh).IsValid())
			{
				Vector pivot = virtualCamera.Pivot;
				FVectorDouble val2 = ((USceneComponent)((ACharacter)character).Mesh).D_GetSocketLocation(val);
				pivot.FromUeVector(ref val2);
			}
			else
			{
				Vector pivot2 = virtualCamera.Pivot;
				FVectorDouble val2 = ((AActor)character).D_K2_GetActorLocation();
				pivot2.FromUeVector(ref val2);
			}
			Rotator pivotRotation = virtualCamera.PivotRotation;
			FRotator val3 = ((AActor)character).K2_GetActorRotation();
			pivotRotation.FromUeRotator(ref val3);
		}
		Vector tmpVector = TmpVector;
		FVector initCenterOffset = common.InitCenterOffset;
		tmpVector.FromUeVector(ref initCenterOffset);
		virtualCamera.PivotRotation.Quaternion(TmpQuat);
		TmpQuat.RotateVector(TmpVector, TmpVector2);
		virtualCamera.Pivot.AdditionEqual(TmpVector2);
		ApplyRotationOffsetInGravity(virtualCamera.PivotRotation);
		virtualCamera.PivotRotation.Quaternion(TmpQuat);
		TmpQuat.RotateVector(virtualCamera.MoveOffset, TmpVector2);
		virtualCamera.CameraCenter.DeepCopy(virtualCamera.Pivot);
		virtualCamera.CameraCenter.AdditionEqual(TmpVector2);
	}

	private void ApplyRotationOffsetInGravity(Rotator inOutRotation)
	{
		GravityUtils.Instance.GetRotatorInGravity(inOutRotation, GravityInverseQuat, TmpRotatorInGravity);
		Rotator tmpRotatorInGravity = TmpRotatorInGravity;
		tmpRotatorInGravity.Pitch += PitchValue;
		Rotator tmpRotatorInGravity2 = TmpRotatorInGravity;
		tmpRotatorInGravity2.Yaw += YawValue;
		Rotator tmpRotatorInGravity3 = TmpRotatorInGravity;
		tmpRotatorInGravity3.Roll += RollValue;
		GravityUtils.Instance.GetRotatorInNormal(TmpRotatorInGravity, GravityQuat, inOutRotation);
	}

	private void ApplyToWorld()
	{
		VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
		virtualCamera.PivotRotation.Quaternion(TmpQuat);
		TmpQuat.RotateVector(virtualCamera.PivotToCameraOffset, virtualCamera.DesiredWorldLocation);
		virtualCamera.DesiredWorldLocation.AdditionEqual(virtualCamera.CameraCenter);
		virtualCamera.DesiredWorldRotation.DeepCopy(virtualCamera.PivotRotation);
	}

	private void ApplyAspectCompensate()
	{
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		BP_PhotoCameraConfig_C currentConfig = Host.CurrentConfig;
		if (currentConfig == null)
		{
			return;
		}
		SPhotoCameraCompositionConfig compositionConfig = currentConfig.CompositionConfig;
		if ((UnrealScriptStructProxy)(object)compositionConfig == (UnrealScriptStructProxy)null || !compositionConfig.Enable || compositionConfig.BaseAspectRatio <= 0f)
		{
			return;
		}
		float viewportAspectRatio = GetViewportAspectRatio();
		if (viewportAspectRatio <= 0f)
		{
			return;
		}
		if (MathUtils.Instance.IsNearlyEqual((double)viewportAspectRatio, (double)compositionConfig.BaseAspectRatio, (double?)0.0001))
		{
			if (Host.IsDebugEnable)
			{
				Log.Instance.Info((ELogModule)228, (ELogAuthor)72, "拍照构图补偿:未生效(等于基准宽高比)", new ReadOnlySpan<(string, object)>(("aspect", (object)viewportAspectRatio.ToString("F4"))));
			}
			return;
		}
		VirtualPhotoCamera virtualCamera = Host.VirtualCamera;
		if (virtualCamera.Fov <= 0f)
		{
			return;
		}
		Vector anchorLocalOffset = AnchorLocalOffset;
		FVectorDouble anchorOffset = compositionConfig.AnchorOffset;
		anchorLocalOffset.FromUeVector(ref anchorOffset);
		virtualCamera.DesiredWorldRotation.Quaternion(CameraQuat);
		CameraQuat.RotateVector(AnchorLocalOffset, PivotToAnchorOffset);
		virtualCamera.Pivot.Addition(PivotToAnchorOffset, AnchorWorldLocation);
		AnchorWorldLocation.Subtraction(virtualCamera.DesiredWorldLocation, CameraToAnchor);
		CameraQuat.UnRotateVector(CameraToAnchor, AnchorInCameraSpace);
		if (AnchorInCameraSpace.X < (double)compositionConfig.MinAnchorDistance)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("anchorDistance", AnchorInCameraSpace.X.ToString("F2"));
			buffer[1] = ("minAnchorDistance", compositionConfig.MinAnchorDistance.ToString("F2"));
			instance.Info((ELogModule)228, (ELogAuthor)72, "拍照构图补偿:锚点距离过近或在相机身后，已跳过", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		double num = AnchorInCameraSpace.Y / AnchorInCameraSpace.X;
		double num2 = Math.Tan(MathUtils.Instance.VerticalFovToHorizontally((double)virtualCamera.Fov, (double)compositionConfig.BaseAspectRatio) / 2.0 * 0.01745329238474369);
		double num3 = Math.Tan(MathUtils.Instance.VerticalFovToHorizontally((double)virtualCamera.Fov, (double)viewportAspectRatio) / 2.0 * 0.01745329238474369);
		if (!MathUtils.Instance.IsNearlyZero(num2, (double?)null) && !MathUtils.Instance.IsNearlyZero(num3, (double?)null))
		{
			double num4 = num / num2;
			double num5 = Math.Atan(num4 * num3);
			float num6 = (float)((Math.Atan(num) - num5) * 57.295780181884766);
			num6 = MathUtils.Instance.Clamp(num6, 0f - compositionConfig.MaxCompensateDegree, compositionConfig.MaxCompensateDegree);
			CameraQuat.RotateVector(Vector.UpVectorProxy, CameraUp);
			RotateAround(CameraUp, num6, virtualCamera.DesiredWorldRotation);
			if (Host.IsDebugEnable)
			{
				LogCompensateResult(virtualCamera, viewportAspectRatio, num, num3, num6, num4);
			}
		}
	}

	private void LogCompensateResult(VirtualPhotoCamera virtualCamera, float aspectRatio, double tanAnchorYaw, double tanHalfHFovCurrent, float compensateYawDeg, double screenXRatio)
	{
		virtualCamera.DesiredWorldRotation.Quaternion(VerifyQuat);
		AnchorWorldLocation.Subtraction(virtualCamera.DesiredWorldLocation, CameraToAnchor);
		VerifyQuat.UnRotateVector(CameraToAnchor, AnchorInCameraSpace);
		double num = ((AnchorInCameraSpace.X > 0.0) ? (AnchorInCameraSpace.Y / AnchorInCameraSpace.X / tanHalfHFovCurrent) : 0.0);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("aspect", aspectRatio.ToString("F4"));
		buffer[1] = ("anchorYaw", (Math.Atan(tanAnchorYaw) * 57.295780181884766).ToString("F2"));
		buffer[2] = ("compensateYaw", compensateYawDeg.ToString("F2"));
		buffer[3] = ("screenXRatio", screenXRatio.ToString("F4"));
		buffer[4] = ("screenXRatioAfter", num.ToString("F4"));
		instance.Info((ELogModule)228, (ELogAuthor)72, "拍照构图补偿", (ReadOnlySpan<(string, object)>)buffer);
	}

	private void RotateAround(Vector axis, float degree, Rotator outRotation)
	{
		Quat.ConstructorByAxisAngle(axis, degree * ((float)Math.PI / 180f), CompensateQuat);
		CompensateQuat.Multiply(CameraQuat, CompensateTempQuat);
		CompensateTempQuat.Rotator(outRotation);
	}

	private float GetViewportAspectRatio()
	{
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			return 0f;
		}
		int num = 0;
		int num2 = 0;
		((APlayerController)characterController).GetViewportSize(ref num, ref num2);
		if (num <= 0 || num2 <= 0)
		{
			return 0f;
		}
		return (float)num / (float)num2;
	}
}
