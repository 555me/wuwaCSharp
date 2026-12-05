using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using AkiClient.Game.Aki.UI.Manager;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraGuideController(FightCameraLogicComponent camera) : CameraControllerBase(camera), ICanGetConfigMapValue
{
	internal enum EBlendState
	{
		Default,
		BlendIn,
		Staying,
		BlendOut
	}

	[StaticVariableRuleIgnore]
	private static readonly int CameraGuideTag = GameplayTagDefine.EGameplayTagId["关卡.Common.镜头.注视镜头"];

	internal const int DefaultValue = -1;

	public float CheckAdjustYawAngleMin;

	public float CheckAdjustYawAngleMax;

	public float CameraArmLengthRateHorizontal;

	public float CameraArmLengthRateVertical;

	public float CameraArmLengthAdditionMax;

	public float CameraArmOffsetHorizontalLengthRate;

	public float CameraArmOffsetHorizontalLengthMax;

	public float CameraArmOffsetVerticalLengthRate;

	public float CameraArmOffsetVerticalLengthMax;

	public float DefaultPitchInRangeMin;

	public float DefaultPitchInRangeMax;

	public float DefaultPitchOutRangeMin;

	public float DefaultPitchOutRangeMax;

	public float CameraPitchMin;

	public float CameraPitchMax;

	public float CameraPitchOffset;

	public float NearerRange;

	private float FadeInTime;

	private float StayTime;

	private float FadeOutTime;

	private bool LockCameraInputTime;

	public float CurrentCameraArmLengthAddition;

	private float StartCameraArmLengthAddition;

	private float DesiredCameraArmLengthAddition;

	public float CurrentCameraSpecificArmLength;

	public bool IsCameraSpecificArmLengthEnabled;

	public float StartCameraSpecificArmLength;

	public float DesiredCameraSpecificArmLength;

	public Vector CurrentCameraArmOffset = Vector.Create();

	private readonly Vector StartCameraArmOffset = Vector.Create();

	private readonly Vector DesiredCameraArmOffset = Vector.Create();

	private readonly Vector StartPlayerLocation = Vector.Create();

	private EBlendState BlendState;

	private float AdjustBeginRotatorPitch;

	private float AdjustDesiredRotatorPitch;

	private float AdjustBeginRotatorYaw;

	private float AdjustDesiredRotatorYaw;

	private float ElapsedTime;

	private float FadeOutElapsedTime;

	private bool StaticCamera;

	private bool DisableArmOffset;

	private readonly Vector LookAtLocation = Vector.Create();

	private readonly Vector LookAtLocationInGravity = Vector.Create();

	private float Fov = -1f;

	private float CurrentFov;

	private bool Initialized;

	private readonly Vector TmpVector = Vector.Create();

	private readonly bool EnableDebugLog = true;

	private Action? CameraLookAtCallback;

	private bool CanExit = true;

	private bool IsDebug;

	public bool IsBlending => BlendState != EBlendState.Default;

	public bool ForceUsingCameraGuideParameters { get; private set; }

	public override string Name()
	{
		return "GuideController";
	}

	protected override void OnInit()
	{
		SetConfigMap(EFightCameraGuide.修正角度Min, "CheckAdjustYawAngleMin");
		SetConfigMap(EFightCameraGuide.修正角度Max, "CheckAdjustYawAngleMax");
		SetConfigMap(EFightCameraGuide.额外臂长系数_目标水平距离_, "CameraArmLengthRateHorizontal");
		SetConfigMap(EFightCameraGuide.额外臂长系数_目标高度差_, "CameraArmLengthRateVertical");
		SetConfigMap(EFightCameraGuide.额外臂长限制, "CameraArmLengthAdditionMax");
		SetConfigMap(EFightCameraGuide.额外臂水平偏移系数_目标水平距离_, "CameraArmOffsetHorizontalLengthRate");
		SetConfigMap(EFightCameraGuide.额外臂水平偏移上限, "CameraArmOffsetHorizontalLengthMax");
		SetConfigMap(EFightCameraGuide.额外臂垂直偏移系数_目标高度差_, "CameraArmOffsetVerticalLengthRate");
		SetConfigMap(EFightCameraGuide.额外臂垂直偏移上限, "CameraArmOffsetVerticalLengthMax");
		SetConfigMap(EFightCameraGuide.InRangeMin, "DefaultPitchInRangeMin");
		SetConfigMap(EFightCameraGuide.InRangeMax, "DefaultPitchInRangeMax");
		SetConfigMap(EFightCameraGuide.OutRangeMin, "DefaultPitchOutRangeMin");
		SetConfigMap(EFightCameraGuide.OutRangeMax, "DefaultPitchOutRangeMax");
		SetConfigMap(EFightCameraGuide.NearerRange, "NearerRange");
		SetConfigMap(EFightCameraGuide.CameraPitchMin, "CameraPitchMin");
		SetConfigMap(EFightCameraGuide.CameraPitchMax, "CameraPitchMax");
		SetConfigMap(EFightCameraGuide.CameraPitchOffset, "CameraPitchOffset");
		RegisterPairConfigKey(EFightCameraGuide.修正角度Min, EFightCameraGuide.修正角度Max);
		RegisterPairConfigKey(EFightCameraGuide.InRangeMin, EFightCameraGuide.InRangeMax);
		RegisterPairConfigKey(EFightCameraGuide.OutRangeMin, EFightCameraGuide.OutRangeMax);
		RegisterPairConfigKey(EFightCameraGuide.CameraPitchMin, EFightCameraGuide.CameraPitchMax);
	}

	public void ExitCameraGuide()
	{
		if (EnableDebugLog)
		{
			Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraLookAt] OnExitGuide ExitCameraGuide", default(ReadOnlySpan<(string, object)>));
		}
		OnExitGuide();
	}

	public void ExitCameraGuideAtOnce()
	{
		if (EnableDebugLog)
		{
			Log.Instance.Info((ELogModule)28, (ELogAuthor)46, "[CameraLookAt] OnExitGuide ExitCameraGuideAtOnce", default(ReadOnlySpan<(string, object)>));
		}
		OnExitGuideAtOnce();
	}

	public override void SetConfigsCore(Dictionary<int, float> config, Dictionary<int, CurveBase> curveConfig)
	{
		base.SetConfigsCore(config, curveConfig);
		Initialized = true;
	}

	public void ApplyCameraGuide(Vector lookAt, float fadeInTime, float stayTime, float fadeOutTime, bool lockCameraInput, Vector? endPosition, float? fov, bool ignoreAdjustYaw = false, bool staticCamera = false, float specificArmLength = 0f, bool disableArmOffset = false, Action? callback = null, bool forceUsingCameraGuideParameters = false)
	{
		if (EnableDebugLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray11<(string, object)> buffer = default;
			buffer[0] = ("lookAt", lookAt);
			buffer[1] = ("fadeInTime", fadeInTime);
			buffer[2] = ("stayTime", stayTime);
			buffer[3] = ("fadeOutTime", fadeOutTime);
			buffer[4] = ("lockCameraInput", lockCameraInput);
			buffer[5] = ("endPosition", endPosition);
			buffer[6] = ("fov", fov);
			buffer[7] = ("ignoreAdjustYaw", ignoreAdjustYaw);
			buffer[8] = ("staticCamera", staticCamera);
			buffer[9] = ("disableArmOffset", disableArmOffset);
			buffer[10] = ("forceUsingCameraGuideParameters", forceUsingCameraGuideParameters);
			instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraLookAt] ApplyCameraGuide", (ReadOnlySpan<(string, object)>)buffer);
		}
		if (!IsActivate || !Initialized)
		{
			if (EnableDebugLog)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("this.IsActivate", IsActivate);
				buffer2[1] = ("this.Initialized", Initialized);
				instance2.Info((ELogModule)28, (ELogAuthor)58, "[CameraLookAt] ApplyCameraGuide Fail", (ReadOnlySpan<(string, object)>)buffer2);
				ShowBlockSetInfo("CameraLookAt");
			}
			return;
		}
		LookAtLocation.FromUeVector(lookAt);
		CameraUtility.GetVectorInGravity(lookAt, LookAtLocationInGravity);
		FadeInTime = fadeInTime;
		StayTime = stayTime;
		FadeOutTime = fadeOutTime;
		LockCameraInputTime = lockCameraInput;
		StaticCamera = staticCamera;
		ForceUsingCameraGuideParameters = forceUsingCameraGuideParameters;
		OnEnterGuide(specificArmLength);
		Vector playerLocation = Camera.PlayerLocation;
		Rotator armRotation = Camera.CurrentCamera.ArmRotation;
		Vector val = Vector.Create();
		armRotation.Vector(val);
		Vector val2 = Vector.Create();
		val2.DeepCopy(LookAtLocation);
		val2.SubtractionEqual(endPosition ?? playerLocation);
		CameraUtility.GetVectorInGravity(val2, val2);
		CameraUtility.GetVectorInGravity(val, val);
		Rotator val3 = Rotator.Create();
		val2.Rotation((IRotator)(object)val3);
		AdjustDesiredRotatorYaw = val3.Yaw;
		AdjustBeginRotatorYaw = Camera.CameraRotationInGravity.Yaw;
		if (!StaticCamera && !ignoreAdjustYaw)
		{
			double num = val2.CosineAngle2D(val, 9.999999747378752E-05);
			if (val2.SineAngle2D(val, 9.999999747378752E-05) < 0.0)
			{
				if (num > Math.Cos(CheckAdjustYawAngleMin * ((float)Math.PI / 180f)))
				{
					AdjustDesiredRotatorYaw += CheckAdjustYawAngleMin;
				}
				else if (num < Math.Cos(CheckAdjustYawAngleMax * ((float)Math.PI / 180f)))
				{
					AdjustDesiredRotatorYaw += CheckAdjustYawAngleMax;
				}
				else
				{
					AdjustDesiredRotatorYaw = AdjustBeginRotatorYaw;
				}
			}
			else if (num > Math.Cos(CheckAdjustYawAngleMin * ((float)Math.PI / 180f)))
			{
				AdjustDesiredRotatorYaw -= CheckAdjustYawAngleMin;
			}
			else if (num < Math.Cos(CheckAdjustYawAngleMax * ((float)Math.PI / 180f)))
			{
				AdjustDesiredRotatorYaw -= CheckAdjustYawAngleMax;
			}
			else
			{
				AdjustDesiredRotatorYaw = AdjustBeginRotatorYaw;
			}
		}
		if (AdjustBeginRotatorYaw - AdjustDesiredRotatorYaw > 180f)
		{
			AdjustDesiredRotatorYaw += 360f;
		}
		else if (AdjustDesiredRotatorYaw - AdjustBeginRotatorYaw > 180f)
		{
			AdjustDesiredRotatorYaw -= 360f;
		}
		if (!StaticCamera)
		{
			Rotator val4 = Rotator.Create();
			val2.Rotation((IRotator)(object)val4);
			AdjustBeginRotatorPitch = Camera.CameraRotationInGravity.Pitch;
			if (val2.Size() > (double)NearerRange)
			{
				float num2 = val4.Pitch + CameraPitchOffset;
				AdjustDesiredRotatorPitch = MathUtils.Instance.Clamp(num2, CameraPitchMin, CameraPitchMax);
			}
			else
			{
				AdjustDesiredRotatorPitch = (float)MathUtils.Instance.RangeClamp(val2.Z, (double)DefaultPitchInRangeMin, (double)DefaultPitchInRangeMax, (double)DefaultPitchOutRangeMin, (double)DefaultPitchOutRangeMax);
			}
		}
		else
		{
			AdjustBeginRotatorPitch = Camera.CameraRotationInGravity.Pitch;
			AdjustDesiredRotatorPitch = val3.Pitch;
		}
		double num3 = val2.Size2D();
		if (specificArmLength > 0f)
		{
			DesiredCameraArmLengthAddition = 0f;
			DesiredCameraSpecificArmLength = specificArmLength;
			IsCameraSpecificArmLengthEnabled = true;
		}
		else
		{
			DesiredCameraArmLengthAddition = (float)(num3 * (double)CameraArmLengthRateHorizontal + Math.Abs(val2.Z) * (double)CameraArmLengthRateVertical);
			DesiredCameraArmLengthAddition = MathUtils.Instance.Clamp(DesiredCameraArmLengthAddition, 0f, CameraArmLengthAdditionMax);
			DesiredCameraSpecificArmLength = 0f;
			IsCameraSpecificArmLengthEnabled = false;
		}
		StartPlayerLocation.DeepCopy(playerLocation);
		DisableArmOffset = disableArmOffset;
		if (!DisableArmOffset)
		{
			if (endPosition == null)
			{
				Vector val5 = Vector.Create();
				val5.DeepCopy(LookAtLocation);
				val5.SubtractionEqual(playerLocation);
				CameraUtility.SetZnInGravity(val5, 0.0, val5);
				if (num3 * (double)CameraArmOffsetHorizontalLengthRate > (double)CameraArmOffsetHorizontalLengthMax)
				{
					val5.Normalize(9.999999747378752E-05);
					DesiredCameraArmOffset.DeepCopy(val5);
					DesiredCameraArmOffset.MultiplyEqual((double)CameraArmOffsetHorizontalLengthMax);
				}
				else
				{
					DesiredCameraArmOffset.DeepCopy(val5);
					DesiredCameraArmOffset.MultiplyEqual((double)CameraArmOffsetHorizontalLengthRate);
				}
				double num4 = (LookAtLocationInGravity.Z - Camera.PlayerLocationInGravity.Z) * (double)CameraArmOffsetVerticalLengthRate;
				num4 = MathUtils.Instance.Clamp(num4, (double)(0f - CameraArmOffsetVerticalLengthMax), (double)CameraArmOffsetVerticalLengthMax);
				CameraUtility.SetZnInGravity(DesiredCameraArmOffset, num4, DesiredCameraArmOffset);
			}
			else
			{
				DesiredCameraArmOffset.DeepCopy(endPosition);
				DesiredCameraArmOffset.SubtractionEqual(playerLocation);
			}
		}
		else
		{
			DesiredCameraArmOffset.Reset();
		}
		Camera.AddPlayerTag(CameraGuideTag);
		CurrentFov = Camera.CurrentCamera.Fov;
		Fov = ((fov.HasValue && fov.GetValueOrDefault() > 0f && fov != Fov) ? fov.Value : (-1f));
		if (callback != null)
		{
			CameraLookAtCallback?.Invoke();
			CameraLookAtCallback = callback;
			CanExit = false;
		}
		else
		{
			CanExit = true;
		}
		BP_EventManager_C bpEventManager = GlobalData.BpEventManager;
		if (((UnrealObject)bpEventManager).IsValid())
		{
			bpEventManager?.当触发相机注视时.Broadcast();
		}
	}

	private void UpdateRotation(float alpha)
	{
		double num = MathUtils.Instance.LerpSin((double)AdjustBeginRotatorYaw, (double)AdjustDesiredRotatorYaw, (double)alpha);
		double num2 = MathUtils.Instance.LerpSin((double)AdjustBeginRotatorPitch, (double)AdjustDesiredRotatorPitch, (double)alpha);
		CameraUtility.SetRotatorInGravity(Camera.DesiredCamera.ArmRotation, Rotator.Create((float)num2, (float)num, 0f));
		Camera.IsModifiedArmRotationPitch = true;
		Camera.IsModifiedArmRotationYaw = true;
		if (-1f != Fov)
		{
			double num3 = MathUtils.Instance.LerpSin((double)CurrentFov, (double)Fov, (double)alpha);
			Camera.DesiredCamera.Fov = (float)num3;
		}
	}

	private void UpdateArmLengthAndOffset(float alpha)
	{
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b0: Unknown result type (might be due to invalid IL or missing references)
		if (IsCameraSpecificArmLengthEnabled)
		{
			CurrentCameraSpecificArmLength = (float)MathUtils.Instance.LerpSin((double)StartCameraSpecificArmLength, (double)DesiredCameraSpecificArmLength, (double)alpha);
		}
		else
		{
			CurrentCameraArmLengthAddition = (float)MathUtils.Instance.LerpSin((double)StartCameraArmLengthAddition, (double)DesiredCameraArmLengthAddition, (double)alpha);
		}
		Vector.LerpSin(StartCameraArmOffset, DesiredCameraArmOffset, alpha, CurrentCameraArmOffset);
		if (StaticCamera && !DisableArmOffset)
		{
			TmpVector.DeepCopy(Camera.PlayerLocation);
			TmpVector.SubtractionEqual(StartPlayerLocation);
			CurrentCameraArmOffset.SubtractionEqual(TmpVector);
		}
		if (IsDebug)
		{
			Vector val = Vector.Create((IVector)(object)Camera.PlayerLocation);
			Vector val2 = Vector.Create();
			val2.AdditionEqual(val).AdditionEqual(CurrentCameraArmOffset);
			Vector val3 = Vector.Create();
			val3.AdditionEqual(val).AdditionEqual(DesiredCameraArmOffset);
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, Camera.PlayerLocation.ToUeVector(false), val2.ToUeVector(false), new FLinearColor(0f, 1f, 0f, 1f), 0f, 5f);
			UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, val2.ToUeVector(false), val3.ToUeVector(false), new FLinearColor(1f, 1f, 0f, 1f), 0f, 5f);
			if (BlendState != EBlendState.Default)
			{
				UKismetSystemLibrary.D_DrawDebugLine((UObject)(object)GlobalData.World, LookAtLocation.ToUeVector(false), val3.ToUeVector(false), new FLinearColor(1f, 0f, 0f, 1f), 0f, 5f);
			}
		}
	}

	private void UpdateFadeOut(float alpha)
	{
		if (alpha >= 1f)
		{
			CurrentCameraArmLengthAddition = StartCameraArmLengthAddition;
			CurrentCameraSpecificArmLength = StartCameraSpecificArmLength;
			StartCameraArmOffset.DeepCopy(CurrentCameraArmOffset);
		}
		if (IsCameraSpecificArmLengthEnabled)
		{
			CurrentCameraSpecificArmLength = (float)MathUtils.Instance.LerpSin((double)StartCameraSpecificArmLength, (double)Camera.GetRawArmLength(), (double)alpha);
		}
		else
		{
			CurrentCameraArmLengthAddition = (float)MathUtils.Instance.LerpSin((double)StartCameraArmLengthAddition, 0.0, (double)alpha);
		}
		TmpVector.DeepCopy(StartCameraArmOffset);
		if (StaticCamera && !DisableArmOffset)
		{
			TmpVector.AdditionEqual(StartPlayerLocation);
			TmpVector.SubtractionEqual(Camera.PlayerLocation);
		}
		Vector.LerpSin(TmpVector, Vector.ZeroVectorProxy, alpha, CurrentCameraArmOffset);
		if (-1f != Fov)
		{
			double num = MathUtils.Instance.LerpSin((double)CurrentFov, (double)Camera.Fov, (double)alpha);
			Camera.DesiredCamera.Fov = (float)num;
		}
	}

	protected override void UpdateInternal(float deltaTime)
	{
		ElapsedTime += deltaTime;
		if (!LockCameraInputTime && HasCameraInput())
		{
			OnExitGuide();
		}
		switch (BlendState)
		{
		case EBlendState.BlendIn:
		{
			float num2 = ((FadeInTime > 0f) ? (ElapsedTime / FadeInTime) : 1f);
			num2 = MathUtils.Instance.Clamp(num2, 0f, 1f);
			UpdateRotation(num2);
			UpdateArmLengthAndOffset(num2);
			if (ElapsedTime > FadeInTime)
			{
				OnEnterStaying();
			}
			break;
		}
		case EBlendState.Staying:
			if (StaticCamera && !DisableArmOffset)
			{
				TmpVector.DeepCopy(Camera.PlayerLocation);
				TmpVector.SubtractionEqual(StartPlayerLocation);
				CurrentCameraArmOffset.DeepCopy(DesiredCameraArmOffset);
				CurrentCameraArmOffset.SubtractionEqual(TmpVector);
			}
			if (!(StayTime >= 0f) || !(ElapsedTime > FadeInTime + StayTime))
			{
				break;
			}
			if (CameraLookAtCallback != null)
			{
				Log.Instance.Info((ELogModule)28, (ELogAuthor)46, "[CameraLookAt] EBlendState.Staying结束时先执行Callback", default(ReadOnlySpan<(string, object)>));
				CameraLookAtCallback();
				CameraLookAtCallback = null;
			}
			if (CanExit)
			{
				if (EnableDebugLog)
				{
					Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraLookAt] OnExitGuide EBlendState.Staying", default(ReadOnlySpan<(string, object)>));
				}
				OnExitGuide();
			}
			break;
		case EBlendState.BlendOut:
		{
			FadeOutElapsedTime += deltaTime;
			float num = ((FadeOutTime > 0f) ? (FadeOutElapsedTime / FadeOutTime) : 1f);
			num = MathUtils.Instance.Clamp(num, 0f, 1f);
			UpdateFadeOut(num);
			if (FadeOutElapsedTime > FadeOutTime)
			{
				BlendState = EBlendState.Default;
				IsCameraSpecificArmLengthEnabled = false;
				Camera.RemovePlayerTag(CameraGuideTag);
			}
			break;
		}
		}
	}

	protected override void OnDisable()
	{
		if (EnableDebugLog)
		{
			Log.Instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraLookAt] OnExitGuide OnDisable", default(ReadOnlySpan<(string, object)>));
		}
		OnExitGuide();
	}

	protected override void UpdateDeactivateInternal(float deltaTime)
	{
		if (BlendState == EBlendState.BlendOut)
		{
			FadeOutElapsedTime += deltaTime;
			float num = ((FadeOutTime > 0f) ? (FadeOutElapsedTime / FadeOutTime) : 1f);
			num = MathUtils.Instance.Clamp(num, 0f, 1f);
			UpdateFadeOut(num);
			if (FadeOutElapsedTime > FadeOutTime)
			{
				BlendState = EBlendState.Default;
				IsCameraSpecificArmLengthEnabled = false;
				Camera.RemovePlayerTag(CameraGuideTag);
			}
		}
	}

	private void OnEnterGuide(float specificArmLength)
	{
		if (EnableDebugLog)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("this.StartCameraArmLengthAddition", CurrentCameraArmLengthAddition);
			buffer[1] = ("this.StartCameraArmOffset", CurrentCameraArmOffset);
			instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraLookAt] ApplyCameraGuide OnEnterGuide", (ReadOnlySpan<(string, object)>)buffer);
		}
		BlendState = EBlendState.BlendIn;
		ElapsedTime = 0f;
		FadeOutElapsedTime = 0f;
		if (specificArmLength > 0f)
		{
			StartCameraSpecificArmLength = Camera.GetRawArmLength();
			StartCameraArmLengthAddition = 0f;
			CurrentCameraArmLengthAddition = 0f;
		}
		else
		{
			StartCameraArmLengthAddition = CurrentCameraArmLengthAddition;
			StartCameraSpecificArmLength = 0f;
		}
		StartCameraArmOffset.Set(CurrentCameraArmOffset.X, CurrentCameraArmOffset.Y, CurrentCameraArmOffset.Z);
		if (LockCameraInputTime)
		{
			Camera.CameraInputController.Lock(this);
		}
		Camera.CameraRotationZone.Lock(this);
	}

	private void OnEnterStaying()
	{
		BlendState = EBlendState.Staying;
	}

	private void OnExitGuide()
	{
		EBlendState blendState = BlendState;
		if ((uint)(blendState - 1) <= 1u)
		{
			if (EnableDebugLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("this.FadeInTime", FadeInTime);
				buffer[1] = ("this.ElapsedTime", ElapsedTime);
				buffer[2] = ("this.FadeOutElapsedTime", FadeOutElapsedTime);
				buffer[3] = ("this.BlendState", BlendState);
				instance.Info((ELogModule)28, (ELogAuthor)58, "[CameraLookAt] ApplyCameraGuide OnExitGuide", (ReadOnlySpan<(string, object)>)buffer);
			}
			BlendState = EBlendState.BlendOut;
			FadeOutElapsedTime = 0f;
			StartCameraArmLengthAddition = CurrentCameraArmLengthAddition;
			StartCameraSpecificArmLength = CurrentCameraSpecificArmLength;
			StartCameraArmOffset.DeepCopy(CurrentCameraArmOffset);
			StartPlayerLocation.DeepCopy(Camera.PlayerLocation);
			Camera.CameraInputController.Unlock(this);
			if (-1f != Fov)
			{
				CurrentFov = Camera.CurrentCamera.Fov;
			}
		}
		Camera.CameraRotationZone.Unlock(this);
		CanExit = true;
		ForceUsingCameraGuideParameters = false;
		CameraLookAtCallback = null;
		Camera.RemovePlayerTag(CameraGuideTag);
	}

	private void OnExitGuideAtOnce()
	{
		EBlendState blendState = BlendState;
		if ((uint)(blendState - 1) <= 1u)
		{
			if (EnableDebugLog)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("this.FadeInTime", FadeInTime);
				buffer[1] = ("this.ElapsedTime", ElapsedTime);
				buffer[2] = ("this.FadeOutElapsedTime", FadeOutElapsedTime);
				buffer[3] = ("this.BlendState", BlendState);
				instance.Info((ELogModule)28, (ELogAuthor)46, "[CameraLookAt] 立马退出Guide", (ReadOnlySpan<(string, object)>)buffer);
			}
			FadeOutElapsedTime = 0f;
			StartCameraArmLengthAddition = CurrentCameraArmLengthAddition;
			StartCameraSpecificArmLength = CurrentCameraSpecificArmLength;
			StartCameraArmOffset.DeepCopy(CurrentCameraArmOffset);
			StartPlayerLocation.DeepCopy(Camera.PlayerLocation);
			Camera.CameraInputController.Unlock(this);
			if (-1f != Fov)
			{
				CurrentFov = Camera.CurrentCamera.Fov;
			}
		}
		Camera.CameraRotationZone.Unlock(this);
		UpdateFadeOut(1f);
		BlendState = EBlendState.Default;
		IsCameraSpecificArmLengthEnabled = false;
		ForceUsingCameraGuideParameters = false;
		CanExit = true;
		CameraLookAtCallback = null;
		Camera.RemovePlayerTag(CameraGuideTag);
	}

	public bool IsLockCameraInput()
	{
		return LockCameraInputTime;
	}

	private bool HasCameraInput()
	{
		EntityHandle? characterEntityHandle = Camera.CharacterEntityHandle;
		if (characterEntityHandle == null || !characterEntityHandle.Valid)
		{
			return false;
		}
		CharacterInputComponent component = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterInputComponent>();
		if (component == null || !((EntityComponent)component).Valid)
		{
			return false;
		}
		return component.HasCameraInput();
	}

	public override string GetConfigMapValue(int key)
	{
		return base.GetConfigMapValue(key);
	}

	public void CameraGuideFinishStaying()
	{
		CanExit = true;
	}

	public bool IsCameraGuideAvailable()
	{
		if (IsActivate)
		{
			return Initialized;
		}
		return false;
	}

	public override bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "CheckAdjustYawAngleMin":
			value = CheckAdjustYawAngleMin;
			return true;
		case "CheckAdjustYawAngleMax":
			value = CheckAdjustYawAngleMax;
			return true;
		case "CameraArmLengthRateHorizontal":
			value = CameraArmLengthRateHorizontal;
			return true;
		case "CameraArmLengthRateVertical":
			value = CameraArmLengthRateVertical;
			return true;
		case "CameraArmLengthAdditionMax":
			value = CameraArmLengthAdditionMax;
			return true;
		case "CameraArmOffsetHorizontalLengthRate":
			value = CameraArmOffsetHorizontalLengthRate;
			return true;
		case "CameraArmOffsetHorizontalLengthMax":
			value = CameraArmOffsetHorizontalLengthMax;
			return true;
		case "CameraArmOffsetVerticalLengthRate":
			value = CameraArmOffsetVerticalLengthRate;
			return true;
		case "CameraArmOffsetVerticalLengthMax":
			value = CameraArmOffsetVerticalLengthMax;
			return true;
		case "DefaultPitchInRangeMin":
			value = DefaultPitchInRangeMin;
			return true;
		case "DefaultPitchInRangeMax":
			value = DefaultPitchInRangeMax;
			return true;
		case "DefaultPitchOutRangeMin":
			value = DefaultPitchOutRangeMin;
			return true;
		case "DefaultPitchOutRangeMax":
			value = DefaultPitchOutRangeMax;
			return true;
		case "CameraPitchMin":
			value = CameraPitchMin;
			return true;
		case "CameraPitchMax":
			value = CameraPitchMax;
			return true;
		case "CameraPitchOffset":
			value = CameraPitchOffset;
			return true;
		case "NearerRange":
			value = NearerRange;
			return true;
		case "FadeInTime":
			value = FadeInTime;
			return true;
		case "StayTime":
			value = StayTime;
			return true;
		case "FadeOutTime":
			value = FadeOutTime;
			return true;
		case "LockCameraInputTime":
			value = LockCameraInputTime;
			return true;
		case "CurrentCameraArmLengthAddition":
			value = CurrentCameraArmLengthAddition;
			return true;
		case "StartCameraArmLengthAddition":
			value = StartCameraArmLengthAddition;
			return true;
		case "DesiredCameraArmLengthAddition":
			value = DesiredCameraArmLengthAddition;
			return true;
		case "CurrentCameraSpecificArmLength":
			value = CurrentCameraSpecificArmLength;
			return true;
		case "IsCameraSpecificArmLengthEnabled":
			value = IsCameraSpecificArmLengthEnabled;
			return true;
		case "StartCameraSpecificArmLength":
			value = StartCameraSpecificArmLength;
			return true;
		case "DesiredCameraSpecificArmLength":
			value = DesiredCameraSpecificArmLength;
			return true;
		case "CurrentCameraArmOffset":
			value = CurrentCameraArmOffset;
			return true;
		case "StartCameraArmOffset":
			value = StartCameraArmOffset;
			return true;
		case "DesiredCameraArmOffset":
			value = DesiredCameraArmOffset;
			return true;
		case "StartPlayerLocation":
			value = StartPlayerLocation;
			return true;
		case "BlendState":
			value = BlendState;
			return true;
		case "IsBlending":
			value = IsBlending;
			return true;
		case "AdjustBeginRotatorPitch":
			value = AdjustBeginRotatorPitch;
			return true;
		case "AdjustDesiredRotatorPitch":
			value = AdjustDesiredRotatorPitch;
			return true;
		case "AdjustBeginRotatorYaw":
			value = AdjustBeginRotatorYaw;
			return true;
		case "AdjustDesiredRotatorYaw":
			value = AdjustDesiredRotatorYaw;
			return true;
		case "ElapsedTime":
			value = ElapsedTime;
			return true;
		case "FadeOutElapsedTime":
			value = FadeOutElapsedTime;
			return true;
		case "StaticCamera":
			value = StaticCamera;
			return true;
		case "DisableArmOffset":
			value = DisableArmOffset;
			return true;
		case "LookAtLocation":
			value = LookAtLocation;
			return true;
		case "LookAtLocationInGravity":
			value = LookAtLocationInGravity;
			return true;
		case "Fov":
			value = Fov;
			return true;
		case "CurrentFov":
			value = CurrentFov;
			return true;
		case "Initialized":
			value = Initialized;
			return true;
		case "TmpVector":
			value = TmpVector;
			return true;
		case "EnableDebugLog":
			value = EnableDebugLog;
			return true;
		case "CameraLookAtCallback":
			value = CameraLookAtCallback;
			return true;
		case "CanExit":
			value = CanExit;
			return true;
		case "ForceUsingCameraGuideParameters":
			value = ForceUsingCameraGuideParameters;
			return true;
		case "IsDebug":
			value = IsDebug;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		//IL_1181: Unknown result type (might be due to invalid IL or missing references)
		//IL_118b: Expected Obj, but got Unknown
		switch (key)
		{
		case "CheckAdjustYawAngleMin":
		{
			float currentFov;
			if (value is double num69)
			{
				currentFov = (float)num69;
			}
			else if (value is float num70)
			{
				currentFov = num70;
			}
			else if (value is int num71)
			{
				currentFov = num71;
			}
			else
			{
				currentFov = ((!(value is long num72)) ? ((float)value) : ((float)num72));
			}
			CheckAdjustYawAngleMin = currentFov;
			break;
		}
		case "CheckAdjustYawAngleMax":
		{
			float currentFov;
			if (value is double num113)
			{
				currentFov = (float)num113;
			}
			else if (value is float num114)
			{
				currentFov = num114;
			}
			else if (value is int num115)
			{
				currentFov = num115;
			}
			else
			{
				currentFov = ((!(value is long num116)) ? ((float)value) : ((float)num116));
			}
			CheckAdjustYawAngleMax = currentFov;
			break;
		}
		case "CameraArmLengthRateHorizontal":
		{
			float currentFov;
			if (value is double num101)
			{
				currentFov = (float)num101;
			}
			else if (value is float num102)
			{
				currentFov = num102;
			}
			else if (value is int num103)
			{
				currentFov = num103;
			}
			else
			{
				currentFov = ((!(value is long num104)) ? ((float)value) : ((float)num104));
			}
			CameraArmLengthRateHorizontal = currentFov;
			break;
		}
		case "CameraArmLengthRateVertical":
		{
			float currentFov;
			if (value is double num25)
			{
				currentFov = (float)num25;
			}
			else if (value is float num26)
			{
				currentFov = num26;
			}
			else if (value is int num27)
			{
				currentFov = num27;
			}
			else
			{
				currentFov = ((!(value is long num28)) ? ((float)value) : ((float)num28));
			}
			CameraArmLengthRateVertical = currentFov;
			break;
		}
		case "CameraArmLengthAdditionMax":
		{
			float currentFov;
			if (value is double num89)
			{
				currentFov = (float)num89;
			}
			else if (value is float num90)
			{
				currentFov = num90;
			}
			else if (value is int num91)
			{
				currentFov = num91;
			}
			else
			{
				currentFov = ((!(value is long num92)) ? ((float)value) : ((float)num92));
			}
			CameraArmLengthAdditionMax = currentFov;
			break;
		}
		case "CameraArmOffsetHorizontalLengthRate":
		{
			float currentFov;
			if (value is double num49)
			{
				currentFov = (float)num49;
			}
			else if (value is float num50)
			{
				currentFov = num50;
			}
			else if (value is int num51)
			{
				currentFov = num51;
			}
			else
			{
				currentFov = ((!(value is long num52)) ? ((float)value) : ((float)num52));
			}
			CameraArmOffsetHorizontalLengthRate = currentFov;
			break;
		}
		case "CameraArmOffsetHorizontalLengthMax":
		{
			float currentFov;
			if (value is double num133)
			{
				currentFov = (float)num133;
			}
			else if (value is float num134)
			{
				currentFov = num134;
			}
			else if (value is int num135)
			{
				currentFov = num135;
			}
			else
			{
				currentFov = ((!(value is long num136)) ? ((float)value) : ((float)num136));
			}
			CameraArmOffsetHorizontalLengthMax = currentFov;
			break;
		}
		case "CameraArmOffsetVerticalLengthRate":
		{
			float currentFov;
			if (value is double num81)
			{
				currentFov = (float)num81;
			}
			else if (value is float num82)
			{
				currentFov = num82;
			}
			else if (value is int num83)
			{
				currentFov = num83;
			}
			else
			{
				currentFov = ((!(value is long num84)) ? ((float)value) : ((float)num84));
			}
			CameraArmOffsetVerticalLengthRate = currentFov;
			break;
		}
		case "CameraArmOffsetVerticalLengthMax":
		{
			float currentFov;
			if (value is double num73)
			{
				currentFov = (float)num73;
			}
			else if (value is float num74)
			{
				currentFov = num74;
			}
			else if (value is int num75)
			{
				currentFov = num75;
			}
			else
			{
				currentFov = ((!(value is long num76)) ? ((float)value) : ((float)num76));
			}
			CameraArmOffsetVerticalLengthMax = currentFov;
			break;
		}
		case "DefaultPitchInRangeMin":
		{
			float currentFov;
			if (value is double num9)
			{
				currentFov = (float)num9;
			}
			else if (value is float num10)
			{
				currentFov = num10;
			}
			else if (value is int num11)
			{
				currentFov = num11;
			}
			else
			{
				currentFov = ((!(value is long num12)) ? ((float)value) : ((float)num12));
			}
			DefaultPitchInRangeMin = currentFov;
			break;
		}
		case "DefaultPitchInRangeMax":
		{
			float currentFov;
			if (value is double num97)
			{
				currentFov = (float)num97;
			}
			else if (value is float num98)
			{
				currentFov = num98;
			}
			else if (value is int num99)
			{
				currentFov = num99;
			}
			else
			{
				currentFov = ((!(value is long num100)) ? ((float)value) : ((float)num100));
			}
			DefaultPitchInRangeMax = currentFov;
			break;
		}
		case "DefaultPitchOutRangeMin":
		{
			float currentFov;
			if (value is double num109)
			{
				currentFov = (float)num109;
			}
			else if (value is float num110)
			{
				currentFov = num110;
			}
			else if (value is int num111)
			{
				currentFov = num111;
			}
			else
			{
				currentFov = ((!(value is long num112)) ? ((float)value) : ((float)num112));
			}
			DefaultPitchOutRangeMin = currentFov;
			break;
		}
		case "DefaultPitchOutRangeMax":
		{
			float currentFov;
			if (value is double num29)
			{
				currentFov = (float)num29;
			}
			else if (value is float num30)
			{
				currentFov = num30;
			}
			else if (value is int num31)
			{
				currentFov = num31;
			}
			else
			{
				currentFov = ((!(value is long num32)) ? ((float)value) : ((float)num32));
			}
			DefaultPitchOutRangeMax = currentFov;
			break;
		}
		case "CameraPitchMin":
		{
			float currentFov;
			if (value is double num121)
			{
				currentFov = (float)num121;
			}
			else if (value is float num122)
			{
				currentFov = num122;
			}
			else if (value is int num123)
			{
				currentFov = num123;
			}
			else
			{
				currentFov = ((!(value is long num124)) ? ((float)value) : ((float)num124));
			}
			CameraPitchMin = currentFov;
			break;
		}
		case "CameraPitchMax":
		{
			float currentFov;
			if (value is double num41)
			{
				currentFov = (float)num41;
			}
			else if (value is float num42)
			{
				currentFov = num42;
			}
			else if (value is int num43)
			{
				currentFov = num43;
			}
			else
			{
				currentFov = ((!(value is long num44)) ? ((float)value) : ((float)num44));
			}
			CameraPitchMax = currentFov;
			break;
		}
		case "CameraPitchOffset":
		{
			float currentFov;
			if (value is double num17)
			{
				currentFov = (float)num17;
			}
			else if (value is float num18)
			{
				currentFov = num18;
			}
			else if (value is int num19)
			{
				currentFov = num19;
			}
			else
			{
				currentFov = ((!(value is long num20)) ? ((float)value) : ((float)num20));
			}
			CameraPitchOffset = currentFov;
			break;
		}
		case "NearerRange":
		{
			float currentFov;
			if (value is double num53)
			{
				currentFov = (float)num53;
			}
			else if (value is float num54)
			{
				currentFov = num54;
			}
			else if (value is int num55)
			{
				currentFov = num55;
			}
			else
			{
				currentFov = ((!(value is long num56)) ? ((float)value) : ((float)num56));
			}
			NearerRange = currentFov;
			break;
		}
		case "FadeInTime":
		{
			float currentFov;
			if (value is double num13)
			{
				currentFov = (float)num13;
			}
			else if (value is float num14)
			{
				currentFov = num14;
			}
			else if (value is int num15)
			{
				currentFov = num15;
			}
			else
			{
				currentFov = ((!(value is long num16)) ? ((float)value) : ((float)num16));
			}
			FadeInTime = currentFov;
			break;
		}
		case "StayTime":
		{
			float currentFov;
			if (value is double num37)
			{
				currentFov = (float)num37;
			}
			else if (value is float num38)
			{
				currentFov = num38;
			}
			else if (value is int num39)
			{
				currentFov = num39;
			}
			else
			{
				currentFov = ((!(value is long num40)) ? ((float)value) : ((float)num40));
			}
			StayTime = currentFov;
			break;
		}
		case "FadeOutTime":
		{
			float currentFov;
			if (value is double num85)
			{
				currentFov = (float)num85;
			}
			else if (value is float num86)
			{
				currentFov = num86;
			}
			else if (value is int num87)
			{
				currentFov = num87;
			}
			else
			{
				currentFov = ((!(value is long num88)) ? ((float)value) : ((float)num88));
			}
			FadeOutTime = currentFov;
			break;
		}
		case "LockCameraInputTime":
			LockCameraInputTime = (bool)value;
			break;
		case "CurrentCameraArmLengthAddition":
		{
			float currentFov;
			if (value is double num21)
			{
				currentFov = (float)num21;
			}
			else if (value is float num22)
			{
				currentFov = num22;
			}
			else if (value is int num23)
			{
				currentFov = num23;
			}
			else
			{
				currentFov = ((!(value is long num24)) ? ((float)value) : ((float)num24));
			}
			CurrentCameraArmLengthAddition = currentFov;
			break;
		}
		case "StartCameraArmLengthAddition":
		{
			float currentFov;
			if (value is double num93)
			{
				currentFov = (float)num93;
			}
			else if (value is float num94)
			{
				currentFov = num94;
			}
			else if (value is int num95)
			{
				currentFov = num95;
			}
			else
			{
				currentFov = ((!(value is long num96)) ? ((float)value) : ((float)num96));
			}
			StartCameraArmLengthAddition = currentFov;
			break;
		}
		case "DesiredCameraArmLengthAddition":
		{
			float currentFov;
			if (value is double num57)
			{
				currentFov = (float)num57;
			}
			else if (value is float num58)
			{
				currentFov = num58;
			}
			else if (value is int num59)
			{
				currentFov = num59;
			}
			else
			{
				currentFov = ((!(value is long num60)) ? ((float)value) : ((float)num60));
			}
			DesiredCameraArmLengthAddition = currentFov;
			break;
		}
		case "CurrentCameraSpecificArmLength":
		{
			float currentFov;
			if (value is double num125)
			{
				currentFov = (float)num125;
			}
			else if (value is float num126)
			{
				currentFov = num126;
			}
			else if (value is int num127)
			{
				currentFov = num127;
			}
			else
			{
				currentFov = ((!(value is long num128)) ? ((float)value) : ((float)num128));
			}
			CurrentCameraSpecificArmLength = currentFov;
			break;
		}
		case "IsCameraSpecificArmLengthEnabled":
			IsCameraSpecificArmLengthEnabled = (bool)value;
			break;
		case "StartCameraSpecificArmLength":
		{
			float currentFov;
			if (value is double num117)
			{
				currentFov = (float)num117;
			}
			else if (value is float num118)
			{
				currentFov = num118;
			}
			else if (value is int num119)
			{
				currentFov = num119;
			}
			else
			{
				currentFov = ((!(value is long num120)) ? ((float)value) : ((float)num120));
			}
			StartCameraSpecificArmLength = currentFov;
			break;
		}
		case "DesiredCameraSpecificArmLength":
		{
			float currentFov;
			if (value is double num61)
			{
				currentFov = (float)num61;
			}
			else if (value is float num62)
			{
				currentFov = num62;
			}
			else if (value is int num63)
			{
				currentFov = num63;
			}
			else
			{
				currentFov = ((!(value is long num64)) ? ((float)value) : ((float)num64));
			}
			DesiredCameraSpecificArmLength = currentFov;
			break;
		}
		case "CurrentCameraArmOffset":
			CurrentCameraArmOffset = (Vector)value;
			break;
		case "BlendState":
			BlendState = (EBlendState)value;
			break;
		case "AdjustBeginRotatorPitch":
		{
			float currentFov;
			if (value is double num129)
			{
				currentFov = (float)num129;
			}
			else if (value is float num130)
			{
				currentFov = num130;
			}
			else if (value is int num131)
			{
				currentFov = num131;
			}
			else
			{
				currentFov = ((!(value is long num132)) ? ((float)value) : ((float)num132));
			}
			AdjustBeginRotatorPitch = currentFov;
			break;
		}
		case "AdjustDesiredRotatorPitch":
		{
			float currentFov;
			if (value is double num77)
			{
				currentFov = (float)num77;
			}
			else if (value is float num78)
			{
				currentFov = num78;
			}
			else if (value is int num79)
			{
				currentFov = num79;
			}
			else
			{
				currentFov = ((!(value is long num80)) ? ((float)value) : ((float)num80));
			}
			AdjustDesiredRotatorPitch = currentFov;
			break;
		}
		case "AdjustBeginRotatorYaw":
		{
			float currentFov;
			if (value is double num45)
			{
				currentFov = (float)num45;
			}
			else if (value is float num46)
			{
				currentFov = num46;
			}
			else if (value is int num47)
			{
				currentFov = num47;
			}
			else
			{
				currentFov = ((!(value is long num48)) ? ((float)value) : ((float)num48));
			}
			AdjustBeginRotatorYaw = currentFov;
			break;
		}
		case "AdjustDesiredRotatorYaw":
		{
			float currentFov;
			if (value is double num5)
			{
				currentFov = (float)num5;
			}
			else if (value is float num6)
			{
				currentFov = num6;
			}
			else if (value is int num7)
			{
				currentFov = num7;
			}
			else
			{
				currentFov = ((!(value is long num8)) ? ((float)value) : ((float)num8));
			}
			AdjustDesiredRotatorYaw = currentFov;
			break;
		}
		case "ElapsedTime":
		{
			float currentFov;
			if (value is double num105)
			{
				currentFov = (float)num105;
			}
			else if (value is float num106)
			{
				currentFov = num106;
			}
			else if (value is int num107)
			{
				currentFov = num107;
			}
			else
			{
				currentFov = ((!(value is long num108)) ? ((float)value) : ((float)num108));
			}
			ElapsedTime = currentFov;
			break;
		}
		case "FadeOutElapsedTime":
		{
			float currentFov;
			if (value is double num65)
			{
				currentFov = (float)num65;
			}
			else if (value is float num66)
			{
				currentFov = num66;
			}
			else if (value is int num67)
			{
				currentFov = num67;
			}
			else
			{
				currentFov = ((!(value is long num68)) ? ((float)value) : ((float)num68));
			}
			FadeOutElapsedTime = currentFov;
			break;
		}
		case "StaticCamera":
			StaticCamera = (bool)value;
			break;
		case "DisableArmOffset":
			DisableArmOffset = (bool)value;
			break;
		case "Fov":
		{
			float currentFov;
			if (value is double num33)
			{
				currentFov = (float)num33;
			}
			else if (value is float num34)
			{
				currentFov = num34;
			}
			else if (value is int num35)
			{
				currentFov = num35;
			}
			else
			{
				currentFov = ((!(value is long num36)) ? ((float)value) : ((float)num36));
			}
			Fov = currentFov;
			break;
		}
		case "CurrentFov":
		{
			float currentFov;
			if (value is double num)
			{
				currentFov = (float)num;
			}
			else if (value is float num2)
			{
				currentFov = num2;
			}
			else if (value is int num3)
			{
				currentFov = num3;
			}
			else
			{
				currentFov = ((!(value is long num4)) ? ((float)value) : ((float)num4));
			}
			CurrentFov = currentFov;
			break;
		}
		case "Initialized":
			Initialized = (bool)value;
			break;
		case "CameraLookAtCallback":
			CameraLookAtCallback = (Action)value;
			break;
		case "CanExit":
			CanExit = (bool)value;
			break;
		case "ForceUsingCameraGuideParameters":
			ForceUsingCameraGuideParameters = (bool)value;
			break;
		case "IsDebug":
			IsDebug = (bool)value;
			break;
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("CheckAdjustYawAngleMin", CheckAdjustYawAngleMin);
		yield return ("CheckAdjustYawAngleMax", CheckAdjustYawAngleMax);
		yield return ("CameraArmLengthRateHorizontal", CameraArmLengthRateHorizontal);
		yield return ("CameraArmLengthRateVertical", CameraArmLengthRateVertical);
		yield return ("CameraArmLengthAdditionMax", CameraArmLengthAdditionMax);
		yield return ("CameraArmOffsetHorizontalLengthRate", CameraArmOffsetHorizontalLengthRate);
		yield return ("CameraArmOffsetHorizontalLengthMax", CameraArmOffsetHorizontalLengthMax);
		yield return ("CameraArmOffsetVerticalLengthRate", CameraArmOffsetVerticalLengthRate);
		yield return ("CameraArmOffsetVerticalLengthMax", CameraArmOffsetVerticalLengthMax);
		yield return ("DefaultPitchInRangeMin", DefaultPitchInRangeMin);
		yield return ("DefaultPitchInRangeMax", DefaultPitchInRangeMax);
		yield return ("DefaultPitchOutRangeMin", DefaultPitchOutRangeMin);
		yield return ("DefaultPitchOutRangeMax", DefaultPitchOutRangeMax);
		yield return ("CameraPitchMin", CameraPitchMin);
		yield return ("CameraPitchMax", CameraPitchMax);
		yield return ("CameraPitchOffset", CameraPitchOffset);
		yield return ("NearerRange", NearerRange);
		yield return ("FadeInTime", FadeInTime);
		yield return ("StayTime", StayTime);
		yield return ("FadeOutTime", FadeOutTime);
		yield return ("LockCameraInputTime", LockCameraInputTime);
		yield return ("CurrentCameraArmLengthAddition", CurrentCameraArmLengthAddition);
		yield return ("StartCameraArmLengthAddition", StartCameraArmLengthAddition);
		yield return ("DesiredCameraArmLengthAddition", DesiredCameraArmLengthAddition);
		yield return ("CurrentCameraSpecificArmLength", CurrentCameraSpecificArmLength);
		yield return ("IsCameraSpecificArmLengthEnabled", IsCameraSpecificArmLengthEnabled);
		yield return ("StartCameraSpecificArmLength", StartCameraSpecificArmLength);
		yield return ("DesiredCameraSpecificArmLength", DesiredCameraSpecificArmLength);
		yield return ("CurrentCameraArmOffset", CurrentCameraArmOffset);
		yield return ("StartCameraArmOffset", StartCameraArmOffset);
		yield return ("DesiredCameraArmOffset", DesiredCameraArmOffset);
		yield return ("StartPlayerLocation", StartPlayerLocation);
		yield return ("BlendState", BlendState);
		yield return ("IsBlending", IsBlending);
		yield return ("AdjustBeginRotatorPitch", AdjustBeginRotatorPitch);
		yield return ("AdjustDesiredRotatorPitch", AdjustDesiredRotatorPitch);
		yield return ("AdjustBeginRotatorYaw", AdjustBeginRotatorYaw);
		yield return ("AdjustDesiredRotatorYaw", AdjustDesiredRotatorYaw);
		yield return ("ElapsedTime", ElapsedTime);
		yield return ("FadeOutElapsedTime", FadeOutElapsedTime);
		yield return ("StaticCamera", StaticCamera);
		yield return ("DisableArmOffset", DisableArmOffset);
		yield return ("LookAtLocation", LookAtLocation);
		yield return ("LookAtLocationInGravity", LookAtLocationInGravity);
		yield return ("Fov", Fov);
		yield return ("CurrentFov", CurrentFov);
		yield return ("Initialized", Initialized);
		yield return ("TmpVector", TmpVector);
		yield return ("EnableDebugLog", EnableDebugLog);
		yield return ("CameraLookAtCallback", CameraLookAtCallback);
		yield return ("CanExit", CanExit);
		yield return ("ForceUsingCameraGuideParameters", ForceUsingCameraGuideParameters);
		yield return ("IsDebug", IsDebug);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
