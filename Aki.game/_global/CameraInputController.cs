using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using CSharpScript.Game.Camera;
using CSharpScript.Game.NewWorld.SceneItem;
using CSharpScript.Game.Utils;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraInputController(FightCameraLogicComponent camera) : CameraControllerBase(camera), ICanGetConfigMapValue
{
	private const int DEFAULT_FPS = 60;

	private const float RANGE_TO_RADIUS = 0.7f;

	private const int DEFAULT_SEGMENT = 12;

	private const float MAX_AIM_ASSIST_ANGLE = 0.6981317f;

	private const float STOP_ON_START_ANGLE_THRESHOLD = 1f;

	private const float SHORT_AIM_START_TIME = 0.4f;

	private const float AIM_RANGE_TOLERANT = 1.05f;

	private const int DEFAULT_DPI = 180;

	private const float TOUCH_YAW_DELTA_TIME = 0.016666f;

	private const float TOUCHPITCH_DELTA_TIME = 0.016666f;

	private const float MAX_YAW_DELTA_TIME = 0.033333f;

	private const float MAX_PITCH_DELTA_TIME = 0.033333f;

	private const float PITCH_LIMIT_VALUE = 89.9f;

	public float ZoomSpeed;

	public float GamePadZoomSpeed;

	public float InputSpeedMax;

	public float InputSpeedPercentage;

	public float SmoothFactorMin;

	public float SmoothFactorMax;

	public float SmoothFactorRange;

	public CurveBase? SmoothFactorCurve;

	public float GamePadSmoothFactorMin;

	public float GamePadSmoothFactorMax;

	public float GamePadSmoothFactorRange;

	public CurveBase? GamePadSmoothFactorCurve;

	public float SensitivityYawMin;

	public float SensitivityYawMax;

	public float SensitivityYawRange;

	public CurveBase? SensitivityYawCurve;

	public float SensitivityPitchMin;

	public float SensitivityPitchMax;

	public float SensitivityPitchRange;

	public CurveBase? SensitivityPitchCurve;

	public float InputSpeedMin;

	public float GamepadInputRate;

	public float AimAssistSpeedCenter;

	public float AimAssistSpeedEdge;

	public float AimAssistRange;

	public float AimAssistDamping;

	public CurveBase? AimAssistCurve;

	public float AimAssistStartTimeLength;

	public float AimAssistStartSpeedBegin;

	public float AimAssistStartSpeedEnd;

	public CurveBase? AimAssistStartCurve;

	public float EnableAutopilot;

	public float AutopilotEnableTime;

	public float AutopilotAngleTolerance;

	public float AutopilotInputFactor;

	public float AutopilotGamepadInputFactor;

	public float AutopilotInputAngleMin;

	public float AutopilotInputAngleMax;

	public float AutopilotInputMin;

	public float AutopilotInputMax;

	private readonly Switcher InputEnable = new Switcher(defaultActive: true);

	private readonly HashSet<object> ArmRotationYawBlockSet = new HashSet<object>();

	private readonly HashSet<object> ArmRotationPitchBlockSet = new HashSet<object>();

	private readonly HashSet<object> ArmLengthBlockSet = new HashSet<object>();

	private float ArmLength;

	private float MinArmLength;

	private float MaxArmLength;

	private float CurrentInputYaw;

	private float CurrentInputPitch;

	private bool IsModifiedYaw;

	private bool IsModifiedPitch;

	private float AimTime;

	private AimPart? SelectedAimPart;

	private bool ChangedSelectedAimPart;

	private UTraceLineElement? LineTrace;

	private readonly Vector AimPoint = Vector.Create();

	private readonly Vector LastAimPoint = Vector.Create();

	private readonly Vector TmpVector = Vector.Create();

	private readonly Vector TmpAimPoint = Vector.Create();

	private readonly Vector TargetDirection = Vector.Create();

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly Rotator TmpRotator2 = Rotator.Create();

	private readonly Quat TmpQuat = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TmpQuat2 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly Quat TmpQuat3 = Quat.Create(0.0, 0.0, 0.0, 1.0);

	private readonly List<EntityHandle> EntityHandleList = new List<EntityHandle>();

	private readonly List<(float, AimPart)> SortList = new List<(float, AimPart)>();

	private float MobileDensityYawScale;

	private float MobileDensityPitchScale;

	public float SpecificCameraBaseYawSensitivity = -1f;

	public float SpecificCameraBasePitchSensitivity = -1f;

	public float SpecificCameraAimingYawSensitivity = -1f;

	public float SpecificCameraAimingPitchSensitivity = -1f;

	protected bool IsAiming
	{
		get
		{
			if (DeadEyeModeModel.Instance.IsInDeadEyeMode)
			{
				return !Info.Instance.IsInTouch();
			}
			if (!Camera.ContainsTag(GameplayTagDefine.EGameplayTagId["行为状态.方向状态.瞄准方向"]))
			{
				return Camera.ContainsTag(GameplayTagDefine.EGameplayTagId["功能.功能制作.瞄准模式.显示准星"]);
			}
			return true;
		}
	}

	public override string Name()
	{
		return "InputController";
	}

	protected override void OnInit()
	{
		SetConfigMap(EFightCameraInput.滚轮轴影响臂长系数, "ZoomSpeed");
		SetConfigMap(EFightCameraInput.滚轮轴影响臂长系数_手柄, "GamePadZoomSpeed");
		SetConfigMap(EFightCameraInput.镜头输入速率Min, "InputSpeedMin");
		SetConfigMap(EFightCameraInput.镜头输入速率Max, "InputSpeedMax");
		SetConfigMap(EFightCameraInput.镜头输入缓冲系数最小值, "SmoothFactorMin");
		SetConfigMap(EFightCameraInput.镜头输入缓冲系数最大值, "SmoothFactorMax");
		SetConfigMap(EFightCameraInput.镜头输入缓冲系数输入极值, "SmoothFactorRange");
		SetCurveConfigMap(EFightCameraInput.镜头输入缓冲系数输入极值, "SmoothFactorCurve");
		SetConfigMap(EFightCameraInput.镜头输入缓冲系数最小值_手柄_, "GamePadSmoothFactorMin");
		SetConfigMap(EFightCameraInput.镜头输入缓冲系数最大值_手柄_, "GamePadSmoothFactorMax");
		SetConfigMap(EFightCameraInput.镜头输入缓冲系数输入极值_手柄_, "GamePadSmoothFactorRange");
		SetCurveConfigMap(EFightCameraInput.镜头输入缓冲系数输入极值_手柄_, "GamePadSmoothFactorCurve");
		SetConfigMap(EFightCameraInput.镜头Yaw灵敏度系数最小值, "SensitivityYawMin");
		SetConfigMap(EFightCameraInput.镜头Yaw灵敏度系数最大值, "SensitivityYawMax");
		SetConfigMap(EFightCameraInput.镜头Yaw灵敏度系数输入极值, "SensitivityYawRange");
		SetCurveConfigMap(EFightCameraInput.镜头Yaw灵敏度系数输入极值, "SensitivityYawCurve");
		SetConfigMap(EFightCameraInput.镜头Pitch灵敏度系数最小值, "SensitivityPitchMin");
		SetConfigMap(EFightCameraInput.镜头Pitch灵敏度系数最大值, "SensitivityPitchMax");
		SetConfigMap(EFightCameraInput.镜头Pitch灵敏度系数输入极值, "SensitivityPitchRange");
		SetCurveConfigMap(EFightCameraInput.镜头Pitch灵敏度系数输入极值, "SensitivityPitchCurve");
		SetConfigMap(EFightCameraInput.倍化手柄输入倍率, "GamepadInputRate");
		SetConfigMap(EFightCameraInput.特定镜头Yaw灵敏度, "SpecificCameraBaseYawSensitivity");
		SetConfigMap(EFightCameraInput.特定镜头Pitch灵敏度, "SpecificCameraBasePitchSensitivity");
		SetConfigMap(EFightCameraInput.特定瞄准镜头Yaw灵敏度, "SpecificCameraAimingYawSensitivity");
		SetConfigMap(EFightCameraInput.特定瞄准镜头Pitch灵敏度, "SpecificCameraAimingPitchSensitivity");
		SetConfigMap(EFightCameraInput.辅助瞄准中心速度, "AimAssistSpeedCenter");
		SetConfigMap(EFightCameraInput.辅助瞄准边缘速度, "AimAssistSpeedEdge");
		SetConfigMap(EFightCameraInput.辅助瞄准最远距离, "AimAssistRange");
		SetConfigMap(EFightCameraInput.辅助瞄准阻尼系数, "AimAssistDamping");
		SetCurveConfigMap(EFightCameraInput.辅助瞄准最远距离, "AimAssistCurve");
		SetConfigMap(EFightCameraInput.进入瞄准模式时长, "AimAssistStartTimeLength");
		SetConfigMap(EFightCameraInput.进入瞄准模式速度初始值, "AimAssistStartSpeedBegin");
		SetConfigMap(EFightCameraInput.进入瞄准模式速度结束值, "AimAssistStartSpeedEnd");
		SetCurveConfigMap(EFightCameraInput.进入瞄准模式时长, "AimAssistStartCurve");
		RegisterPairConfigKey(EFightCameraInput.镜头输入缓冲系数最小值, EFightCameraInput.镜头输入缓冲系数最大值, needCheckValue: false);
		RegisterPairConfigKey(EFightCameraInput.镜头输入速率Min, EFightCameraInput.镜头输入速率Max);
		RegisterPairConfigKey(EFightCameraInput.镜头Pitch灵敏度系数最小值, EFightCameraInput.镜头Pitch灵敏度系数最大值);
		RegisterPairConfigKey(EFightCameraInput.镜头Yaw灵敏度系数最小值, EFightCameraInput.镜头Yaw灵敏度系数最大值);
		RegisterPairConfigKey(EFightCameraInput.镜头输入缓冲系数最小值_手柄_, EFightCameraInput.镜头输入缓冲系数最大值_手柄_, needCheckValue: false);
	}

	public override void OnStart()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		base.OnStart();
		LineTrace = new UTraceLineElement();
		((UTraceBaseElement)LineTrace).bIsSingle = false;
		((UTraceBaseElement)LineTrace).bIgnoreSelf = true;
		((UTraceBaseElement)LineTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldStatic);
		((UTraceBaseElement)LineTrace).AddObjectTypeQuery(KuroObjectTypeQuery.WorldDynamic);
		((UTraceBaseElement)LineTrace).AddObjectTypeQuery(KuroObjectTypeQuery.Pawn);
		((UTraceBaseElement)LineTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnPlayer);
		((UTraceBaseElement)LineTrace).AddObjectTypeQuery(KuroObjectTypeQuery.PawnMonster);
		TraceElementCommon.Instance.SetTraceColor((UTraceBaseElement)(object)LineTrace, ColorUtils.LinearGreen);
		TraceElementCommon.Instance.SetTraceHitColor((UTraceBaseElement)(object)LineTrace, ColorUtils.LinearRed);
		UpdateCameraParam();
	}

	protected override void OnDisable()
	{
		AimTime = 0f;
		CurrentInputPitch = 0f;
		CurrentInputYaw = 0f;
	}

	private bool HasTarget()
	{
		if (Camera.TargetEntity == null)
		{
			FightCameraLogicComponent camera = Camera;
			if (camera != null && camera.IsSpecificLockTarget)
			{
				return camera.SpecificLockTargetType == ECameraSpecificLockType.Location;
			}
			return false;
		}
		return true;
	}

	private bool EnableSoftLock()
	{
		if (Camera.IsSpecificLockTarget)
		{
			return Camera.IsSpecificEnableSoftLock;
		}
		return true;
	}

	protected override void UpdateInternal(float deltaTime)
	{
		FightCameraLogicComponent camera = Camera;
		int num = 2;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = GameplayTagDefine.EGameplayTagId["行为状态.方向状态.注视方向"];
		num2++;
		span[num2] = GameplayTagDefine.EGameplayTagId["行为状态.方向状态.看向方向"];
		bool flag = camera.ContainsAnyTag(list);
		if (!HasTarget() || !Camera.IsTargetLocationValid || (!flag && EnableSoftLock() && Camera.CameraFocusController.CanMoveCameraInSoftLock()))
		{
			UpdateLookUpInput(deltaTime);
		}
		UpdateZoomInput(deltaTime);
		NormalizedCameraModifier();
	}

	public void LockArmRotationYaw(object control)
	{
		ArmRotationYawBlockSet.Add(control);
	}

	public void LockArmRotationPitch(object control)
	{
		ArmRotationPitchBlockSet.Add(control);
	}

	public void UnlockArmRotationYaw(object control)
	{
		ArmRotationYawBlockSet.Remove(control);
	}

	public void UnlockArmRotationPitch(object control)
	{
		ArmRotationPitchBlockSet.Remove(control);
	}

	public void LockArmLength(object control)
	{
		ArmLengthBlockSet.Add(control);
	}

	public void UnlockArmLength(object control)
	{
		ArmLengthBlockSet.Remove(control);
	}

	public void SetInputEnable(object handler, bool bVisible)
	{
		InputEnable.SetActive(handler, bVisible);
	}

	private void UpdateLookUpInput(float deltaTime)
	{
		EntityHandle characterEntityHandle = Camera.CharacterEntityHandle;
		if (characterEntityHandle == null || !characterEntityHandle.IsInit)
		{
			AimTime = 0f;
			return;
		}
		if (Camera.CharacterController == null)
		{
			AimTime = 0f;
			return;
		}
		if (!InputEnable.Active)
		{
			AimTime = 0f;
			return;
		}
		IsModifiedYaw = false;
		IsModifiedPitch = false;
		Rotator armRotation = Camera.CurrentCamera.ArmRotation;
		float num;
		float num2;
		(num, num2) = ((Entity)characterEntityHandle.Entity).GetComponent<CharacterInputComponent>().GetCameraInput();
		if (IsInGamepad())
		{
			num *= GamepadInputRate;
			num2 *= GamepadInputRate;
		}
		else if (Info.Instance.IsInKeyBoard())
		{
			num *= CharacterModel.Instance.SelfCenteredTimeDilation;
			num2 *= CharacterModel.Instance.SelfCenteredTimeDilation;
			num /= 60f;
			num2 /= 60f;
		}
		else if (IsInTouch())
		{
			num *= 180f * MobileDensityYawScale;
			num2 *= 180f * MobileDensityPitchScale;
		}
		CameraModelInstance cameraModel = CameraModel;
		if (IsAiming)
		{
			num *= cameraModel.CameraAimingYawSensitivityInputModifier;
			num2 *= cameraModel.CameraAimingPitchSensitivityInputModifier;
		}
		else
		{
			num *= cameraModel.CameraBaseYawSensitivityInputModifier;
			num2 *= cameraModel.CameraBasePitchSensitivityInputModifier;
		}
		float num3 = (float)Math.Sqrt(num * num + num2 * num2);
		num *= MathUtils.Instance.Lerp(SensitivityYawMin, SensitivityYawMax, SensitivityYawCurve.GetCurrentValue(num3 / SensitivityYawRange)) * (IsInTouch() ? 0.016666f : Math.Min(deltaTime, 0.033333f));
		num2 *= MathUtils.Instance.Lerp(SensitivityPitchMin, SensitivityPitchMax, SensitivityPitchCurve.GetCurrentValue(num3 / SensitivityPitchRange)) * (IsInTouch() ? 0.016666f : Math.Min(deltaTime, 0.033333f));
		ChangedSelectedAimPart = false;
		bool flag = ShouldAimAssist(deltaTime, num != 0f || num2 != 0f);
		if (flag)
		{
			num *= 1f - AimAssistDamping;
			num2 *= 1f - AimAssistDamping;
		}
		float normalizedSmoothFactor = GetNormalizedSmoothFactor(num3, deltaTime);
		CurrentInputYaw = CurrentInputYaw * normalizedSmoothFactor + num * (1f - normalizedSmoothFactor);
		CurrentInputPitch = CurrentInputPitch * normalizedSmoothFactor + num2 * (1f - normalizedSmoothFactor);
		CurrentInputYaw = MathUtils.Instance.Clamp(CurrentInputYaw, 0f - InputSpeedMax, InputSpeedMax);
		CurrentInputPitch = MathUtils.Instance.Clamp(CurrentInputPitch, 0f - InputSpeedMax, InputSpeedMax);
		if (Camera.CameraCollision.ShouldBlockYawInput)
		{
			if (Camera.CameraCollision.IsLeftCollision && CurrentInputYaw > 0f)
			{
				CurrentInputYaw = 0f;
			}
			else if (Camera.CameraCollision.IsRightCollision && CurrentInputYaw < 0f)
			{
				CurrentInputYaw = 0f;
			}
		}
		InputSpeedPercentage = Math.Abs(CurrentInputYaw / InputSpeedMax);
		TmpRotator.DeepCopy(armRotation);
		TmpRotator.Quaternion(TmpQuat);
		if (ArmRotationYawBlockSet.Count == 0 && !MathUtils.Instance.IsNearlyZero((double)CurrentInputYaw, (double?)InputSpeedMin))
		{
			IsModifiedYaw = true;
			Camera.IsModifiedArmRotationYaw = true;
			if (Camera.IsInNormalGravityMode())
			{
				TmpRotator.Yaw = MathUtils.Instance.WrapAngle(TmpRotator.Yaw + CurrentInputYaw * ((APlayerController)Camera.CharacterController).InputYawScale);
			}
			else
			{
				Quat.ConstructorByAxisAngle(Camera.GravityUp, CurrentInputYaw * ((APlayerController)Camera.CharacterController).InputYawScale * ((float)Math.PI / 180f), TmpQuat2);
				TmpQuat2.Multiply(TmpQuat, TmpQuat3);
				TmpQuat.DeepCopy(TmpQuat3);
			}
		}
		if (ArmRotationPitchBlockSet.Count == 0 && !MathUtils.Instance.IsNearlyZero((double)CurrentInputPitch, (double?)InputSpeedMin))
		{
			IsModifiedPitch = true;
			Camera.IsModifiedArmRotationPitch = true;
			float cameraPitchInGravity = Camera.GetCameraPitchInGravity();
			float num4 = MathUtils.Instance.Clamp(cameraPitchInGravity + CurrentInputPitch * ((APlayerController)Camera.CharacterController).InputPitchScale, -89.9f, 89.9f);
			if (Camera.IsInNormalGravityMode())
			{
				TmpRotator.Pitch = num4;
			}
			else
			{
				float num5 = num4 - cameraPitchInGravity;
				if ((double)Math.Abs(num5) > 1E-08)
				{
					TmpRotator2.Set(num5, 0f, 0f);
					TmpRotator2.Quaternion(TmpQuat2);
					TmpQuat.Multiply(TmpQuat2, TmpQuat3);
					TmpQuat.DeepCopy(TmpQuat3);
				}
			}
		}
		if (IsModifiedYaw || IsModifiedPitch)
		{
			if (Camera.IsInNormalGravityMode())
			{
				Camera.DesiredCamera.ArmRotation.DeepCopy(TmpRotator);
			}
			else
			{
				TmpQuat.Rotator(Camera.DesiredCamera.ArmRotation);
			}
		}
		if (flag)
		{
			AimAssistStep2(deltaTime);
		}
	}

	private void UpdateZoomInput(float deltaTime)
	{
		EntityHandle characterEntityHandle = Camera.CharacterEntityHandle;
		if (characterEntityHandle != null && characterEntityHandle.IsInit && InputEnable.Active && ArmLengthBlockSet.Count <= 0 && !Camera.IsModifiedArmLength && !Camera.IsModifiedZoomModifier)
		{
			float num = (0f - ((Entity)characterEntityHandle.Entity).GetComponent<CharacterInputComponent>().GetZoomInput()) * deltaTime;
			if (num != 0f)
			{
				float num2 = num * (Info.Instance.IsInGamepad() ? GamePadZoomSpeed : ZoomSpeed) / (Camera.DesiredCamera.MaxArmLength - Camera.DesiredCamera.MinArmLength);
				ClampZoomModifier(Camera.DesiredCamera.ZoomModifier + num2);
				Camera.IsModifiedArmLength = true;
			}
		}
	}

	private void NormalizedCameraModifier()
	{
		if (!Camera.IsModifiedArmLength && !Camera.IsModifiedZoomModifier)
		{
			if (ArmLength <= 0f || MinArmLength <= 0f || MaxArmLength <= 0f)
			{
				ArmLength = Camera.CurrentCamera.ArmLength;
				MinArmLength = Camera.CurrentCamera.MinArmLength;
				MaxArmLength = Camera.CurrentCamera.MaxArmLength;
			}
			else if (!MathUtils.Instance.IsNearlyEqual((double)MinArmLength, (double)Camera.CurrentCamera.MinArmLength, (double?)null) || !MathUtils.Instance.IsNearlyEqual((double)MaxArmLength, (double)Camera.CurrentCamera.MaxArmLength, (double?)null) || !MathUtils.Instance.IsNearlyEqual((double)ArmLength, (double)Camera.CurrentCamera.ArmLength, (double?)null))
			{
				ClampZoomModifier(Camera.DesiredCamera.ZoomModifier);
			}
		}
	}

	private void ClampZoomModifier(float zoomModifier)
	{
		float armLengthWithSetting = Camera.GetArmLengthWithSetting(Camera.CurrentCamera);
		Camera.DesiredCamera.ZoomModifier = MathUtils.Instance.Clamp(zoomModifier * armLengthWithSetting, Camera.CurrentCamera.MinArmLength, Camera.CurrentCamera.MaxArmLength) / armLengthWithSetting;
		ArmLength = Camera.CurrentCamera.ArmLength;
		MinArmLength = Camera.CurrentCamera.MinArmLength;
		MaxArmLength = Camera.CurrentCamera.MaxArmLength;
	}

	public void SetAimAssistTarget(EntityHandle handle, FName socketName)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		CharacterActorComponent component = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterActorComponent>();
		ECamp camp = component.Actor.Camp;
		CharacterActorComponent component2 = ((Entity)handle.Entity).GetComponent<CharacterActorComponent>();
		if (component2 == null || CampUtils.GetCampRelationship(camp, component2.Actor.Camp) != ERelation.Enemy || !CameraUtility.TargetCanBeSelect(component2))
		{
			return;
		}
		float num = AimAssistRange;
		if (!FNameUtil.IsEmpty((Nullable)socketName) && component2.LockOnParts.Count > 0)
		{
			component2.LockOnParts.TryGetValue(((object)socketName/*cast due to constrained. prefix*/).ToString(), out LockOnPart value);
			string key = ((!string.IsNullOrEmpty(value?.AimPartBoneName)) ? value.AimPartBoneName : ((object)socketName/*cast due to constrained. prefix*/).ToString());
			component2.AimParts.TryGetValue(key, out SelectedAimPart);
			if (SelectedAimPart != null)
			{
				SelectedAimPart.GetAimPointLocation(TmpAimPoint);
				TmpAimPoint.Subtraction(Camera.CameraLocation, TargetDirection);
				AimPoint.DeepCopy(TmpAimPoint);
				LastAimPoint.DeepCopy(TmpAimPoint);
				return;
			}
		}
		else
		{
			SelectedAimPart = null;
		}
		foreach (var (_, aimPart2) in component2.AimParts)
		{
			aimPart2.GetAimPointLocation(TmpAimPoint);
			TmpAimPoint.Subtraction(Camera.CameraLocation, TargetDirection);
			float num2 = (float)TargetDirection.DotProduct(Camera.CameraForward);
			if (!(num2 < 0f) && !(num2 > num) && !(TargetDirection.SizeSquared() - MathUtils.Instance.Square((double)num2) > MathUtils.Instance.Square((double)aimPart2.GetRadius(onStart: true))))
			{
				TmpAimPoint.Subtraction(component.ActorLocationProxy, TmpVector);
				TmpVector.Normalize(9.99999993922529E-09);
				if (!(Math.Acos(TmpVector.DotProduct(Camera.CameraForward)) > 0.6981316804885864))
				{
					num = num2;
					SelectedAimPart = aimPart2;
					AimPoint.DeepCopy(TmpAimPoint);
					LastAimPoint.DeepCopy(TmpAimPoint);
				}
			}
		}
	}

	private bool ShouldAimAssist(float deltaTime, bool hasInput)
	{
		//IL_00fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		if (!CameraModel.GetAimAssistEnable())
		{
			return false;
		}
		if (!IsAiming)
		{
			if (AimTime != 0f)
			{
				Log.Instance.Info((ELogModule)28, (ELogAuthor)6, "Exit Aim Assist", default(ReadOnlySpan<(string, object)>));
			}
			AimTime = 0f;
			SelectedAimPart = null;
			return false;
		}
		if (hasInput)
		{
			AimTime = AimAssistStartTimeLength + 1f;
		}
		else
		{
			AimTime += deltaTime;
		}
		bool flag = AimTime < AimAssistStartTimeLength;
		switch (CameraModel.AimAssistMode)
		{
		case EAimAssistMode.Closed:
			return false;
		case EAimAssistMode.OpenOnStart:
			if (!flag)
			{
				return false;
			}
			break;
		}
		bool aimAssistDebugDraw = CameraModel.AimAssistDebugDraw;
		CharacterActorComponent component = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterActorComponent>();
		if (component == null)
		{
			return false;
		}
		TsBaseCharacter actor = component.Actor;
		if (!hasInput && CanUseOldAimPart(deltaTime, (AActor)(object)actor))
		{
			if (aimAssistDebugDraw)
			{
				UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)SelectedAimPart.OwnerBase.Owner, AimPoint.ToUeVector(false), SelectedAimPart.GetRadius(flag), 12, (Nullable)ColorUtils.LinearGreen, 0f, 0f);
			}
			return true;
		}
		float num = AimAssistRange * 0.7f;
		TmpVector.DeepCopy(Camera.CameraForward);
		TmpVector.MultiplyEqual((double)num);
		TmpVector.AdditionEqual(Camera.PlayerLocation);
		CreatureModel.Instance.GetEntitiesInRangeWithLocation(TmpVector, num, (EEntityTypeQuery)511, EntityHandleList);
		SelectedAimPart = null;
		ECamp camp = actor.Camp;
		SortList.Clear();
		foreach (EntityHandle entityHandle in EntityHandleList)
		{
			WorldEntity? entity = entityHandle.Entity;
			if (entity == null || !((Entity)entity).Active)
			{
				continue;
			}
			CharacterActorComponent component2 = ((Entity)entityHandle.Entity).GetComponent<CharacterActorComponent>();
			if (component2 != null && CampUtils.GetCampRelationship(camp, component2.Actor.Camp) == ERelation.Enemy && CameraUtility.TargetCanBeSelect(component2))
			{
				foreach (var (_, aimPart2) in component2.AimParts)
				{
					TryPushItemToSortList(aimPart2, flag, component);
				}
			}
			SceneItemHitComponent component3 = ((Entity)entityHandle.Entity).GetComponent<SceneItemHitComponent>();
			if (component3 == null)
			{
				continue;
			}
			foreach (AimPart aimPart3 in component3.AimParts)
			{
				TryPushItemToSortList(aimPart3, flag, component);
			}
		}
		SortList.Sort(CompareSortListItems);
		foreach (var sort in SortList)
		{
			AimPart item = sort.Item2;
			item.GetAimPointLocation(TmpAimPoint);
			if (TraceCheck((AActor)(object)actor, TmpAimPoint, item))
			{
				AimPoint.DeepCopy(TmpAimPoint);
				SelectedAimPart = item;
				ChangedSelectedAimPart = true;
				return true;
			}
		}
		return false;
	}

	private void TryPushItemToSortList(AimPart aimPart, bool onStart, CharacterActorComponent selfActorComp)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		aimPart.GetAimPointLocation(TmpAimPoint);
		if (CameraModel.AimAssistDebugDraw)
		{
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)aimPart.OwnerBase.Owner, TmpAimPoint.ToUeVector(false), aimPart.GetRadius(onStart), 12, (Nullable)ColorUtils.LinearGreen, 0f, 0f);
		}
		TmpAimPoint.Subtraction(Camera.CameraLocation, TargetDirection);
		double num = TargetDirection.DotProduct(Camera.CameraForward);
		if (!(num < 0.0) && !(num > (double)AimAssistRange) && !(TargetDirection.SizeSquared() - MathUtils.Instance.Square(num) > MathUtils.Instance.Square((double)aimPart.GetRadius(onStart))))
		{
			TmpAimPoint.Subtraction(selfActorComp.ActorLocationProxy, TmpVector);
			TmpVector.Normalize(9.99999993922529E-09);
			float num2 = (float)Math.Acos(TmpVector.DotProduct(Camera.CameraForward));
			if (!(num2 > 0.6981317f))
			{
				SortList.Add((num2, aimPart));
			}
		}
	}

	private bool TraceCheck(AActor actor, Vector targetLocation, AimPart aimPart)
	{
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		((UTraceBaseElement)LineTrace).WorldContextObject = (UObject)(object)actor;
		TraceElementCommon.Instance.SetStartLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)Camera.CameraLocation);
		TraceElementCommon.Instance.SetEndLocation((UTraceBaseElement)(object)LineTrace, (IVector)(object)targetLocation);
		TraceElementCommon.Instance.LineTrace(LineTrace, "CameraInputController Aim");
		UKuroHitResult hitResult = ((UTraceBaseElement)LineTrace).HitResult;
		int? num = ((hitResult != null) ? new int?(hitResult.GetHitCount()) : ((int?)null));
		if (num.HasValue)
		{
			string ignoreCollisionBoneName = aimPart.IgnoreCollisionBoneName;
			for (int i = 0; i < num; i++)
			{
				TWeakObjectPtr<UPrimitiveComponent> val = ((UTraceBaseElement)LineTrace).HitResult.Components.Get(0);
				int num2 = ((UTraceBaseElement)LineTrace).HitResult.ItemArray.Get(0);
				if (UKuroCollisionLibrary.GetCollisionResponseToChannel(TWeakObjectPtr<UPrimitiveComponent>.op_Implicit(val), KuroCollisionChannel.Bullet, num2) == TEnumAsByte<ECollisionResponse>.op_Implicit((ECollisionResponse)0))
				{
					continue;
				}
				if (aimPart.OwnerCharacter != null)
				{
					if (((UActorComponent)val.Get()).GetOwner() == aimPart.OwnerBase.Owner && (ignoreCollisionBoneName == "" || val.GetName() == ignoreCollisionBoneName))
					{
						break;
					}
				}
				else if (aimPart.SceneItemHit != null)
				{
					AActor owner = aimPart.OwnerBase.Owner;
					AActor val2 = ((UActorComponent)val.Get()).GetOwner();
					while (val2 != null && val2 != owner)
					{
						val2 = val2.GetAttachParentActor();
					}
					if (val2 != null)
					{
						break;
					}
				}
				return false;
			}
		}
		return true;
	}

	private bool CanUseOldAimPart(float deltaTime, AActor actor)
	{
		if (SelectedAimPart == null || !CameraUtility.TargetCanBeSelect(SelectedAimPart.OwnerBase))
		{
			return false;
		}
		SelectedAimPart.GetAimPointLocation(AimPoint);
		AimPoint.Subtraction(Camera.CameraLocation, TargetDirection);
		double num = TargetDirection.DotProduct(Camera.CameraForward);
		if (num < 0.0 || num > (double)(AimAssistRange * 1.05f))
		{
			return false;
		}
		LastAimPoint.Subtraction(Camera.CameraLocation, TmpVector);
		double num2 = TmpVector.SizeSquared() * TargetDirection.SizeSquared();
		if (num2 > 1E-08 && Math.Acos(MathUtils.Instance.DotProduct((IVector)(object)TmpVector, (IVector)(object)TargetDirection) / Math.Sqrt(num2)) * 57.295780181884766 > (double)(AimAssistSpeedEdge * deltaTime))
		{
			return false;
		}
		if (!TraceCheck(actor, AimPoint, SelectedAimPart))
		{
			return false;
		}
		return true;
	}

	private void AimAssistStep2(float deltaTime)
	{
		if (SelectedAimPart == null)
		{
			return;
		}
		AimPoint.Subtraction(Camera.CameraLocation, TargetDirection);
		if (TargetDirection.IsNearlyZero(9.999999747378752E-05))
		{
			return;
		}
		Camera.IsModifiedArmRotationPitch = true;
		Camera.IsModifiedArmRotationYaw = true;
		Rotator armRotation = Camera.DesiredCamera.ArmRotation;
		if (!ChangedSelectedAimPart)
		{
			LastAimPoint.Subtraction(Camera.CameraLocation, TmpVector);
			Quat.FindBetween(TmpVector, TargetDirection, TmpQuat);
			armRotation.Quaternion(TmpQuat2);
			TmpQuat.Multiply(TmpQuat2, TmpQuat2);
			TmpQuat2.Rotator(armRotation);
		}
		LastAimPoint.DeepCopy(AimPoint);
		double num = TargetDirection.DotProduct(Camera.CameraForward);
		double num2 = Math.Sqrt(TargetDirection.SizeSquared() - MathUtils.Instance.Square(num));
		bool flag = AimTime < AimAssistStartTimeLength;
		float num3 = (flag ? 0f : SelectedAimPart.RadiusIn);
		if (!(num2 <= (double)num3))
		{
			double num4 = TargetDirection.Size();
			double num5 = Math.Asin(num2 / num4) * 57.295780181884766;
			double num6 = Math.Asin((double)num3 / num4) * 57.295780181884766;
			double num7 = num5 - num6;
			if (flag && num7 < 1.0 && AimTime > 0.4f)
			{
				AimTime = AimAssistStartTimeLength + 1f;
			}
			float num8;
			if (flag)
			{
				num8 = MathUtils.Instance.Lerp(AimAssistStartSpeedBegin, AimAssistStartSpeedEnd, AimAssistCurve.GetCurrentValue(AimTime / AimAssistStartTimeLength));
				CharacterActorComponent component = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterActorComponent>();
				AimPoint.Subtraction(component.ActorLocationProxy, TmpVector);
				TmpVector.Normalize(9.99999993922529E-09);
				double num9 = Math.Acos(TmpVector.DotProduct(Camera.CameraForward));
				num8 *= (float)(1.0 + 0.5 * num9 / 0.6981316804885864);
			}
			else
			{
				float radius = SelectedAimPart.GetRadius(flag);
				num8 = MathUtils.Instance.Lerp(AimAssistSpeedCenter, AimAssistSpeedEdge, AimAssistCurve.GetCurrentValue((float)((num2 - (double)num3) / (double)(radius - num3))));
			}
			float num10 = ((!((double)(num8 * deltaTime) > num7)) ? ((float)((double)(num8 * deltaTime) / num5)) : ((float)(num7 / num5)));
			Quat.FindBetween(Camera.CameraForward, TargetDirection, TmpQuat);
			Quat.Slerp(Quat.IdentityProxy, TmpQuat, num10, TmpQuat);
			armRotation.Quaternion(TmpQuat2);
			TmpQuat.Multiply(TmpQuat2, TmpQuat2);
			TmpQuat2.Rotator(armRotation);
		}
	}

	private float GetNormalizedSmoothFactor(float factor, float _)
	{
		return MathUtils.Instance.Lerp(IsInGamepad() ? GamePadSmoothFactorMin : SmoothFactorMin, IsInGamepad() ? GamePadSmoothFactorMax : SmoothFactorMax, IsInGamepad() ? GamePadSmoothFactorCurve.GetCurrentValue(factor / GamePadSmoothFactorRange) : SmoothFactorCurve.GetCurrentValue(factor / SmoothFactorRange));
	}

	private bool IsInTouch()
	{
		if (!Info.Instance.IsInTouch())
		{
			if (Info.Instance.IsInGamepad())
			{
				return ControlScreenModel.Instance.IsTouching;
			}
			return false;
		}
		return true;
	}

	private bool IsInGamepad()
	{
		if (Info.Instance.IsInGamepad())
		{
			return !ControlScreenModel.Instance.IsTouching;
		}
		return false;
	}

	public void ResetCameraInput()
	{
		CurrentInputPitch = 0f;
		CurrentInputYaw = 0f;
	}

	private int CompareSortListItems((float, AimPart) a, (float, AimPart) b)
	{
		return a.Item1.CompareTo(b.Item1);
	}

	public override string GetConfigMapValue(int key)
	{
		return base.GetConfigMapValue(key);
	}

	private void UpdateCameraParam()
	{
		MobileDensityYawScale = CSharpScript.Game.Camera.CameraModel.Instance.MobileDensityYawScale;
		MobileDensityPitchScale = CSharpScript.Game.Camera.CameraModel.Instance.MobileDensityPitchScale;
	}

	public override bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "ZoomSpeed":
			value = ZoomSpeed;
			return true;
		case "GamePadZoomSpeed":
			value = GamePadZoomSpeed;
			return true;
		case "InputSpeedMax":
			value = InputSpeedMax;
			return true;
		case "InputSpeedPercentage":
			value = InputSpeedPercentage;
			return true;
		case "SmoothFactorMin":
			value = SmoothFactorMin;
			return true;
		case "SmoothFactorMax":
			value = SmoothFactorMax;
			return true;
		case "SmoothFactorRange":
			value = SmoothFactorRange;
			return true;
		case "SmoothFactorCurve":
			value = SmoothFactorCurve;
			return true;
		case "GamePadSmoothFactorMin":
			value = GamePadSmoothFactorMin;
			return true;
		case "GamePadSmoothFactorMax":
			value = GamePadSmoothFactorMax;
			return true;
		case "GamePadSmoothFactorRange":
			value = GamePadSmoothFactorRange;
			return true;
		case "GamePadSmoothFactorCurve":
			value = GamePadSmoothFactorCurve;
			return true;
		case "SensitivityYawMin":
			value = SensitivityYawMin;
			return true;
		case "SensitivityYawMax":
			value = SensitivityYawMax;
			return true;
		case "SensitivityYawRange":
			value = SensitivityYawRange;
			return true;
		case "SensitivityYawCurve":
			value = SensitivityYawCurve;
			return true;
		case "SensitivityPitchMin":
			value = SensitivityPitchMin;
			return true;
		case "SensitivityPitchMax":
			value = SensitivityPitchMax;
			return true;
		case "SensitivityPitchRange":
			value = SensitivityPitchRange;
			return true;
		case "SensitivityPitchCurve":
			value = SensitivityPitchCurve;
			return true;
		case "InputSpeedMin":
			value = InputSpeedMin;
			return true;
		case "GamepadInputRate":
			value = GamepadInputRate;
			return true;
		case "AimAssistSpeedCenter":
			value = AimAssistSpeedCenter;
			return true;
		case "AimAssistSpeedEdge":
			value = AimAssistSpeedEdge;
			return true;
		case "AimAssistRange":
			value = AimAssistRange;
			return true;
		case "AimAssistDamping":
			value = AimAssistDamping;
			return true;
		case "AimAssistCurve":
			value = AimAssistCurve;
			return true;
		case "AimAssistStartTimeLength":
			value = AimAssistStartTimeLength;
			return true;
		case "AimAssistStartSpeedBegin":
			value = AimAssistStartSpeedBegin;
			return true;
		case "AimAssistStartSpeedEnd":
			value = AimAssistStartSpeedEnd;
			return true;
		case "AimAssistStartCurve":
			value = AimAssistStartCurve;
			return true;
		case "EnableAutopilot":
			value = EnableAutopilot;
			return true;
		case "AutopilotEnableTime":
			value = AutopilotEnableTime;
			return true;
		case "AutopilotAngleTolerance":
			value = AutopilotAngleTolerance;
			return true;
		case "AutopilotInputFactor":
			value = AutopilotInputFactor;
			return true;
		case "AutopilotGamepadInputFactor":
			value = AutopilotGamepadInputFactor;
			return true;
		case "AutopilotInputAngleMin":
			value = AutopilotInputAngleMin;
			return true;
		case "AutopilotInputAngleMax":
			value = AutopilotInputAngleMax;
			return true;
		case "AutopilotInputMin":
			value = AutopilotInputMin;
			return true;
		case "AutopilotInputMax":
			value = AutopilotInputMax;
			return true;
		case "InputEnable":
			value = InputEnable;
			return true;
		case "ArmRotationYawBlockSet":
			value = ArmRotationYawBlockSet;
			return true;
		case "ArmRotationPitchBlockSet":
			value = ArmRotationPitchBlockSet;
			return true;
		case "ArmLengthBlockSet":
			value = ArmLengthBlockSet;
			return true;
		case "ArmLength":
			value = ArmLength;
			return true;
		case "MinArmLength":
			value = MinArmLength;
			return true;
		case "MaxArmLength":
			value = MaxArmLength;
			return true;
		case "CurrentInputYaw":
			value = CurrentInputYaw;
			return true;
		case "CurrentInputPitch":
			value = CurrentInputPitch;
			return true;
		case "IsModifiedYaw":
			value = IsModifiedYaw;
			return true;
		case "IsModifiedPitch":
			value = IsModifiedPitch;
			return true;
		case "AimTime":
			value = AimTime;
			return true;
		case "SelectedAimPart":
			value = SelectedAimPart;
			return true;
		case "ChangedSelectedAimPart":
			value = ChangedSelectedAimPart;
			return true;
		case "LineTrace":
			value = LineTrace;
			return true;
		case "AimPoint":
			value = AimPoint;
			return true;
		case "LastAimPoint":
			value = LastAimPoint;
			return true;
		case "TmpVector":
			value = TmpVector;
			return true;
		case "TmpAimPoint":
			value = TmpAimPoint;
			return true;
		case "TargetDirection":
			value = TargetDirection;
			return true;
		case "TmpRotator":
			value = TmpRotator;
			return true;
		case "TmpRotator2":
			value = TmpRotator2;
			return true;
		case "TmpQuat":
			value = TmpQuat;
			return true;
		case "TmpQuat2":
			value = TmpQuat2;
			return true;
		case "TmpQuat3":
			value = TmpQuat3;
			return true;
		case "EntityHandleList":
			value = EntityHandleList;
			return true;
		case "SortList":
			value = SortList;
			return true;
		case "MobileDensityYawScale":
			value = MobileDensityYawScale;
			return true;
		case "MobileDensityPitchScale":
			value = MobileDensityPitchScale;
			return true;
		case "SpecificCameraBaseYawSensitivity":
			value = SpecificCameraBaseYawSensitivity;
			return true;
		case "SpecificCameraBasePitchSensitivity":
			value = SpecificCameraBasePitchSensitivity;
			return true;
		case "SpecificCameraAimingYawSensitivity":
			value = SpecificCameraAimingYawSensitivity;
			return true;
		case "SpecificCameraAimingPitchSensitivity":
			value = SpecificCameraAimingPitchSensitivity;
			return true;
		case "IsAiming":
			value = IsAiming;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		//IL_11c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ca: Expected Obj, but got Unknown
		//IL_0ef5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eff: Expected Obj, but got Unknown
		//IL_1a48: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a52: Expected Obj, but got Unknown
		//IL_0ab1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abb: Expected Obj, but got Unknown
		//IL_0c1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c27: Expected Obj, but got Unknown
		//IL_0d89: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d93: Expected Obj, but got Unknown
		//IL_132c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1336: Expected Obj, but got Unknown
		switch (key)
		{
		case "ZoomSpeed":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num61)
			{
				specificCameraAimingPitchSensitivity = (float)num61;
			}
			else if (value is float num62)
			{
				specificCameraAimingPitchSensitivity = num62;
			}
			else if (value is int num63)
			{
				specificCameraAimingPitchSensitivity = num63;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num64)) ? ((float)value) : ((float)num64));
			}
			ZoomSpeed = specificCameraAimingPitchSensitivity;
			break;
		}
		case "GamePadZoomSpeed":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num85)
			{
				specificCameraAimingPitchSensitivity = (float)num85;
			}
			else if (value is float num86)
			{
				specificCameraAimingPitchSensitivity = num86;
			}
			else if (value is int num87)
			{
				specificCameraAimingPitchSensitivity = num87;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num88)) ? ((float)value) : ((float)num88));
			}
			GamePadZoomSpeed = specificCameraAimingPitchSensitivity;
			break;
		}
		case "InputSpeedMax":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num157)
			{
				specificCameraAimingPitchSensitivity = (float)num157;
			}
			else if (value is float num158)
			{
				specificCameraAimingPitchSensitivity = num158;
			}
			else if (value is int num159)
			{
				specificCameraAimingPitchSensitivity = num159;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num160)) ? ((float)value) : ((float)num160));
			}
			InputSpeedMax = specificCameraAimingPitchSensitivity;
			break;
		}
		case "InputSpeedPercentage":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num173)
			{
				specificCameraAimingPitchSensitivity = (float)num173;
			}
			else if (value is float num174)
			{
				specificCameraAimingPitchSensitivity = num174;
			}
			else if (value is int num175)
			{
				specificCameraAimingPitchSensitivity = num175;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num176)) ? ((float)value) : ((float)num176));
			}
			InputSpeedPercentage = specificCameraAimingPitchSensitivity;
			break;
		}
		case "SmoothFactorMin":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num181)
			{
				specificCameraAimingPitchSensitivity = (float)num181;
			}
			else if (value is float num182)
			{
				specificCameraAimingPitchSensitivity = num182;
			}
			else if (value is int num183)
			{
				specificCameraAimingPitchSensitivity = num183;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num184)) ? ((float)value) : ((float)num184));
			}
			SmoothFactorMin = specificCameraAimingPitchSensitivity;
			break;
		}
		case "SmoothFactorMax":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num9)
			{
				specificCameraAimingPitchSensitivity = (float)num9;
			}
			else if (value is float num10)
			{
				specificCameraAimingPitchSensitivity = num10;
			}
			else if (value is int num11)
			{
				specificCameraAimingPitchSensitivity = num11;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num12)) ? ((float)value) : ((float)num12));
			}
			SmoothFactorMax = specificCameraAimingPitchSensitivity;
			break;
		}
		case "SmoothFactorRange":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num45)
			{
				specificCameraAimingPitchSensitivity = (float)num45;
			}
			else if (value is float num46)
			{
				specificCameraAimingPitchSensitivity = num46;
			}
			else if (value is int num47)
			{
				specificCameraAimingPitchSensitivity = num47;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num48)) ? ((float)value) : ((float)num48));
			}
			SmoothFactorRange = specificCameraAimingPitchSensitivity;
			break;
		}
		case "SmoothFactorCurve":
			SmoothFactorCurve = (CurveBase)value;
			break;
		case "GamePadSmoothFactorMin":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num113)
			{
				specificCameraAimingPitchSensitivity = (float)num113;
			}
			else if (value is float num114)
			{
				specificCameraAimingPitchSensitivity = num114;
			}
			else if (value is int num115)
			{
				specificCameraAimingPitchSensitivity = num115;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num116)) ? ((float)value) : ((float)num116));
			}
			GamePadSmoothFactorMin = specificCameraAimingPitchSensitivity;
			break;
		}
		case "GamePadSmoothFactorMax":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num141)
			{
				specificCameraAimingPitchSensitivity = (float)num141;
			}
			else if (value is float num142)
			{
				specificCameraAimingPitchSensitivity = num142;
			}
			else if (value is int num143)
			{
				specificCameraAimingPitchSensitivity = num143;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num144)) ? ((float)value) : ((float)num144));
			}
			GamePadSmoothFactorMax = specificCameraAimingPitchSensitivity;
			break;
		}
		case "GamePadSmoothFactorRange":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num81)
			{
				specificCameraAimingPitchSensitivity = (float)num81;
			}
			else if (value is float num82)
			{
				specificCameraAimingPitchSensitivity = num82;
			}
			else if (value is int num83)
			{
				specificCameraAimingPitchSensitivity = num83;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num84)) ? ((float)value) : ((float)num84));
			}
			GamePadSmoothFactorRange = specificCameraAimingPitchSensitivity;
			break;
		}
		case "GamePadSmoothFactorCurve":
			GamePadSmoothFactorCurve = (CurveBase)value;
			break;
		case "SensitivityYawMin":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num21)
			{
				specificCameraAimingPitchSensitivity = (float)num21;
			}
			else if (value is float num22)
			{
				specificCameraAimingPitchSensitivity = num22;
			}
			else if (value is int num23)
			{
				specificCameraAimingPitchSensitivity = num23;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num24)) ? ((float)value) : ((float)num24));
			}
			SensitivityYawMin = specificCameraAimingPitchSensitivity;
			break;
		}
		case "SensitivityYawMax":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num125)
			{
				specificCameraAimingPitchSensitivity = (float)num125;
			}
			else if (value is float num126)
			{
				specificCameraAimingPitchSensitivity = num126;
			}
			else if (value is int num127)
			{
				specificCameraAimingPitchSensitivity = num127;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num128)) ? ((float)value) : ((float)num128));
			}
			SensitivityYawMax = specificCameraAimingPitchSensitivity;
			break;
		}
		case "SensitivityYawRange":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num49)
			{
				specificCameraAimingPitchSensitivity = (float)num49;
			}
			else if (value is float num50)
			{
				specificCameraAimingPitchSensitivity = num50;
			}
			else if (value is int num51)
			{
				specificCameraAimingPitchSensitivity = num51;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num52)) ? ((float)value) : ((float)num52));
			}
			SensitivityYawRange = specificCameraAimingPitchSensitivity;
			break;
		}
		case "SensitivityYawCurve":
			SensitivityYawCurve = (CurveBase)value;
			break;
		case "SensitivityPitchMin":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num97)
			{
				specificCameraAimingPitchSensitivity = (float)num97;
			}
			else if (value is float num98)
			{
				specificCameraAimingPitchSensitivity = num98;
			}
			else if (value is int num99)
			{
				specificCameraAimingPitchSensitivity = num99;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num100)) ? ((float)value) : ((float)num100));
			}
			SensitivityPitchMin = specificCameraAimingPitchSensitivity;
			break;
		}
		case "SensitivityPitchMax":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num165)
			{
				specificCameraAimingPitchSensitivity = (float)num165;
			}
			else if (value is float num166)
			{
				specificCameraAimingPitchSensitivity = num166;
			}
			else if (value is int num167)
			{
				specificCameraAimingPitchSensitivity = num167;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num168)) ? ((float)value) : ((float)num168));
			}
			SensitivityPitchMax = specificCameraAimingPitchSensitivity;
			break;
		}
		case "SensitivityPitchRange":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num41)
			{
				specificCameraAimingPitchSensitivity = (float)num41;
			}
			else if (value is float num42)
			{
				specificCameraAimingPitchSensitivity = num42;
			}
			else if (value is int num43)
			{
				specificCameraAimingPitchSensitivity = num43;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num44)) ? ((float)value) : ((float)num44));
			}
			SensitivityPitchRange = specificCameraAimingPitchSensitivity;
			break;
		}
		case "SensitivityPitchCurve":
			SensitivityPitchCurve = (CurveBase)value;
			break;
		case "InputSpeedMin":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num33)
			{
				specificCameraAimingPitchSensitivity = (float)num33;
			}
			else if (value is float num34)
			{
				specificCameraAimingPitchSensitivity = num34;
			}
			else if (value is int num35)
			{
				specificCameraAimingPitchSensitivity = num35;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num36)) ? ((float)value) : ((float)num36));
			}
			InputSpeedMin = specificCameraAimingPitchSensitivity;
			break;
		}
		case "GamepadInputRate":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num153)
			{
				specificCameraAimingPitchSensitivity = (float)num153;
			}
			else if (value is float num154)
			{
				specificCameraAimingPitchSensitivity = num154;
			}
			else if (value is int num155)
			{
				specificCameraAimingPitchSensitivity = num155;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num156)) ? ((float)value) : ((float)num156));
			}
			GamepadInputRate = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AimAssistSpeedCenter":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num69)
			{
				specificCameraAimingPitchSensitivity = (float)num69;
			}
			else if (value is float num70)
			{
				specificCameraAimingPitchSensitivity = num70;
			}
			else if (value is int num71)
			{
				specificCameraAimingPitchSensitivity = num71;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num72)) ? ((float)value) : ((float)num72));
			}
			AimAssistSpeedCenter = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AimAssistSpeedEdge":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num105)
			{
				specificCameraAimingPitchSensitivity = (float)num105;
			}
			else if (value is float num106)
			{
				specificCameraAimingPitchSensitivity = num106;
			}
			else if (value is int num107)
			{
				specificCameraAimingPitchSensitivity = num107;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num108)) ? ((float)value) : ((float)num108));
			}
			AimAssistSpeedEdge = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AimAssistRange":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num65)
			{
				specificCameraAimingPitchSensitivity = (float)num65;
			}
			else if (value is float num66)
			{
				specificCameraAimingPitchSensitivity = num66;
			}
			else if (value is int num67)
			{
				specificCameraAimingPitchSensitivity = num67;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num68)) ? ((float)value) : ((float)num68));
			}
			AimAssistRange = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AimAssistDamping":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num149)
			{
				specificCameraAimingPitchSensitivity = (float)num149;
			}
			else if (value is float num150)
			{
				specificCameraAimingPitchSensitivity = num150;
			}
			else if (value is int num151)
			{
				specificCameraAimingPitchSensitivity = num151;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num152)) ? ((float)value) : ((float)num152));
			}
			AimAssistDamping = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AimAssistCurve":
			AimAssistCurve = (CurveBase)value;
			break;
		case "AimAssistStartTimeLength":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num77)
			{
				specificCameraAimingPitchSensitivity = (float)num77;
			}
			else if (value is float num78)
			{
				specificCameraAimingPitchSensitivity = num78;
			}
			else if (value is int num79)
			{
				specificCameraAimingPitchSensitivity = num79;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num80)) ? ((float)value) : ((float)num80));
			}
			AimAssistStartTimeLength = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AimAssistStartSpeedBegin":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num29)
			{
				specificCameraAimingPitchSensitivity = (float)num29;
			}
			else if (value is float num30)
			{
				specificCameraAimingPitchSensitivity = num30;
			}
			else if (value is int num31)
			{
				specificCameraAimingPitchSensitivity = num31;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num32)) ? ((float)value) : ((float)num32));
			}
			AimAssistStartSpeedBegin = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AimAssistStartSpeedEnd":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num145)
			{
				specificCameraAimingPitchSensitivity = (float)num145;
			}
			else if (value is float num146)
			{
				specificCameraAimingPitchSensitivity = num146;
			}
			else if (value is int num147)
			{
				specificCameraAimingPitchSensitivity = num147;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num148)) ? ((float)value) : ((float)num148));
			}
			AimAssistStartSpeedEnd = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AimAssistStartCurve":
			AimAssistStartCurve = (CurveBase)value;
			break;
		case "EnableAutopilot":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num137)
			{
				specificCameraAimingPitchSensitivity = (float)num137;
			}
			else if (value is float num138)
			{
				specificCameraAimingPitchSensitivity = num138;
			}
			else if (value is int num139)
			{
				specificCameraAimingPitchSensitivity = num139;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num140)) ? ((float)value) : ((float)num140));
			}
			EnableAutopilot = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AutopilotEnableTime":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num37)
			{
				specificCameraAimingPitchSensitivity = (float)num37;
			}
			else if (value is float num38)
			{
				specificCameraAimingPitchSensitivity = num38;
			}
			else if (value is int num39)
			{
				specificCameraAimingPitchSensitivity = num39;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num40)) ? ((float)value) : ((float)num40));
			}
			AutopilotEnableTime = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AutopilotAngleTolerance":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num5)
			{
				specificCameraAimingPitchSensitivity = (float)num5;
			}
			else if (value is float num6)
			{
				specificCameraAimingPitchSensitivity = num6;
			}
			else if (value is int num7)
			{
				specificCameraAimingPitchSensitivity = num7;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num8)) ? ((float)value) : ((float)num8));
			}
			AutopilotAngleTolerance = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AutopilotInputFactor":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num117)
			{
				specificCameraAimingPitchSensitivity = (float)num117;
			}
			else if (value is float num118)
			{
				specificCameraAimingPitchSensitivity = num118;
			}
			else if (value is int num119)
			{
				specificCameraAimingPitchSensitivity = num119;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num120)) ? ((float)value) : ((float)num120));
			}
			AutopilotInputFactor = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AutopilotGamepadInputFactor":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num121)
			{
				specificCameraAimingPitchSensitivity = (float)num121;
			}
			else if (value is float num122)
			{
				specificCameraAimingPitchSensitivity = num122;
			}
			else if (value is int num123)
			{
				specificCameraAimingPitchSensitivity = num123;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num124)) ? ((float)value) : ((float)num124));
			}
			AutopilotGamepadInputFactor = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AutopilotInputAngleMin":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num17)
			{
				specificCameraAimingPitchSensitivity = (float)num17;
			}
			else if (value is float num18)
			{
				specificCameraAimingPitchSensitivity = num18;
			}
			else if (value is int num19)
			{
				specificCameraAimingPitchSensitivity = num19;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num20)) ? ((float)value) : ((float)num20));
			}
			AutopilotInputAngleMin = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AutopilotInputAngleMax":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num169)
			{
				specificCameraAimingPitchSensitivity = (float)num169;
			}
			else if (value is float num170)
			{
				specificCameraAimingPitchSensitivity = num170;
			}
			else if (value is int num171)
			{
				specificCameraAimingPitchSensitivity = num171;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num172)) ? ((float)value) : ((float)num172));
			}
			AutopilotInputAngleMax = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AutopilotInputMin":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num109)
			{
				specificCameraAimingPitchSensitivity = (float)num109;
			}
			else if (value is float num110)
			{
				specificCameraAimingPitchSensitivity = num110;
			}
			else if (value is int num111)
			{
				specificCameraAimingPitchSensitivity = num111;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num112)) ? ((float)value) : ((float)num112));
			}
			AutopilotInputMin = specificCameraAimingPitchSensitivity;
			break;
		}
		case "AutopilotInputMax":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num73)
			{
				specificCameraAimingPitchSensitivity = (float)num73;
			}
			else if (value is float num74)
			{
				specificCameraAimingPitchSensitivity = num74;
			}
			else if (value is int num75)
			{
				specificCameraAimingPitchSensitivity = num75;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num76)) ? ((float)value) : ((float)num76));
			}
			AutopilotInputMax = specificCameraAimingPitchSensitivity;
			break;
		}
		case "ArmLength":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num53)
			{
				specificCameraAimingPitchSensitivity = (float)num53;
			}
			else if (value is float num54)
			{
				specificCameraAimingPitchSensitivity = num54;
			}
			else if (value is int num55)
			{
				specificCameraAimingPitchSensitivity = num55;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num56)) ? ((float)value) : ((float)num56));
			}
			ArmLength = specificCameraAimingPitchSensitivity;
			break;
		}
		case "MinArmLength":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num177)
			{
				specificCameraAimingPitchSensitivity = (float)num177;
			}
			else if (value is float num178)
			{
				specificCameraAimingPitchSensitivity = num178;
			}
			else if (value is int num179)
			{
				specificCameraAimingPitchSensitivity = num179;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num180)) ? ((float)value) : ((float)num180));
			}
			MinArmLength = specificCameraAimingPitchSensitivity;
			break;
		}
		case "MaxArmLength":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num133)
			{
				specificCameraAimingPitchSensitivity = (float)num133;
			}
			else if (value is float num134)
			{
				specificCameraAimingPitchSensitivity = num134;
			}
			else if (value is int num135)
			{
				specificCameraAimingPitchSensitivity = num135;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num136)) ? ((float)value) : ((float)num136));
			}
			MaxArmLength = specificCameraAimingPitchSensitivity;
			break;
		}
		case "CurrentInputYaw":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num101)
			{
				specificCameraAimingPitchSensitivity = (float)num101;
			}
			else if (value is float num102)
			{
				specificCameraAimingPitchSensitivity = num102;
			}
			else if (value is int num103)
			{
				specificCameraAimingPitchSensitivity = num103;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num104)) ? ((float)value) : ((float)num104));
			}
			CurrentInputYaw = specificCameraAimingPitchSensitivity;
			break;
		}
		case "CurrentInputPitch":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num89)
			{
				specificCameraAimingPitchSensitivity = (float)num89;
			}
			else if (value is float num90)
			{
				specificCameraAimingPitchSensitivity = num90;
			}
			else if (value is int num91)
			{
				specificCameraAimingPitchSensitivity = num91;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num92)) ? ((float)value) : ((float)num92));
			}
			CurrentInputPitch = specificCameraAimingPitchSensitivity;
			break;
		}
		case "IsModifiedYaw":
			IsModifiedYaw = (bool)value;
			break;
		case "IsModifiedPitch":
			IsModifiedPitch = (bool)value;
			break;
		case "AimTime":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num13)
			{
				specificCameraAimingPitchSensitivity = (float)num13;
			}
			else if (value is float num14)
			{
				specificCameraAimingPitchSensitivity = num14;
			}
			else if (value is int num15)
			{
				specificCameraAimingPitchSensitivity = num15;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num16)) ? ((float)value) : ((float)num16));
			}
			AimTime = specificCameraAimingPitchSensitivity;
			break;
		}
		case "SelectedAimPart":
			SelectedAimPart = (AimPart)value;
			break;
		case "ChangedSelectedAimPart":
			ChangedSelectedAimPart = (bool)value;
			break;
		case "LineTrace":
			LineTrace = (UTraceLineElement)value;
			break;
		case "MobileDensityYawScale":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num161)
			{
				specificCameraAimingPitchSensitivity = (float)num161;
			}
			else if (value is float num162)
			{
				specificCameraAimingPitchSensitivity = num162;
			}
			else if (value is int num163)
			{
				specificCameraAimingPitchSensitivity = num163;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num164)) ? ((float)value) : ((float)num164));
			}
			MobileDensityYawScale = specificCameraAimingPitchSensitivity;
			break;
		}
		case "MobileDensityPitchScale":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num129)
			{
				specificCameraAimingPitchSensitivity = (float)num129;
			}
			else if (value is float num130)
			{
				specificCameraAimingPitchSensitivity = num130;
			}
			else if (value is int num131)
			{
				specificCameraAimingPitchSensitivity = num131;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num132)) ? ((float)value) : ((float)num132));
			}
			MobileDensityPitchScale = specificCameraAimingPitchSensitivity;
			break;
		}
		case "SpecificCameraBaseYawSensitivity":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num93)
			{
				specificCameraAimingPitchSensitivity = (float)num93;
			}
			else if (value is float num94)
			{
				specificCameraAimingPitchSensitivity = num94;
			}
			else if (value is int num95)
			{
				specificCameraAimingPitchSensitivity = num95;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num96)) ? ((float)value) : ((float)num96));
			}
			SpecificCameraBaseYawSensitivity = specificCameraAimingPitchSensitivity;
			break;
		}
		case "SpecificCameraBasePitchSensitivity":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num57)
			{
				specificCameraAimingPitchSensitivity = (float)num57;
			}
			else if (value is float num58)
			{
				specificCameraAimingPitchSensitivity = num58;
			}
			else if (value is int num59)
			{
				specificCameraAimingPitchSensitivity = num59;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num60)) ? ((float)value) : ((float)num60));
			}
			SpecificCameraBasePitchSensitivity = specificCameraAimingPitchSensitivity;
			break;
		}
		case "SpecificCameraAimingYawSensitivity":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num25)
			{
				specificCameraAimingPitchSensitivity = (float)num25;
			}
			else if (value is float num26)
			{
				specificCameraAimingPitchSensitivity = num26;
			}
			else if (value is int num27)
			{
				specificCameraAimingPitchSensitivity = num27;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num28)) ? ((float)value) : ((float)num28));
			}
			SpecificCameraAimingYawSensitivity = specificCameraAimingPitchSensitivity;
			break;
		}
		case "SpecificCameraAimingPitchSensitivity":
		{
			float specificCameraAimingPitchSensitivity;
			if (value is double num)
			{
				specificCameraAimingPitchSensitivity = (float)num;
			}
			else if (value is float num2)
			{
				specificCameraAimingPitchSensitivity = num2;
			}
			else if (value is int num3)
			{
				specificCameraAimingPitchSensitivity = num3;
			}
			else
			{
				specificCameraAimingPitchSensitivity = ((!(value is long num4)) ? ((float)value) : ((float)num4));
			}
			SpecificCameraAimingPitchSensitivity = specificCameraAimingPitchSensitivity;
			break;
		}
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("ZoomSpeed", ZoomSpeed);
		yield return ("GamePadZoomSpeed", GamePadZoomSpeed);
		yield return ("InputSpeedMax", InputSpeedMax);
		yield return ("InputSpeedPercentage", InputSpeedPercentage);
		yield return ("SmoothFactorMin", SmoothFactorMin);
		yield return ("SmoothFactorMax", SmoothFactorMax);
		yield return ("SmoothFactorRange", SmoothFactorRange);
		yield return ("SmoothFactorCurve", SmoothFactorCurve);
		yield return ("GamePadSmoothFactorMin", GamePadSmoothFactorMin);
		yield return ("GamePadSmoothFactorMax", GamePadSmoothFactorMax);
		yield return ("GamePadSmoothFactorRange", GamePadSmoothFactorRange);
		yield return ("GamePadSmoothFactorCurve", GamePadSmoothFactorCurve);
		yield return ("SensitivityYawMin", SensitivityYawMin);
		yield return ("SensitivityYawMax", SensitivityYawMax);
		yield return ("SensitivityYawRange", SensitivityYawRange);
		yield return ("SensitivityYawCurve", SensitivityYawCurve);
		yield return ("SensitivityPitchMin", SensitivityPitchMin);
		yield return ("SensitivityPitchMax", SensitivityPitchMax);
		yield return ("SensitivityPitchRange", SensitivityPitchRange);
		yield return ("SensitivityPitchCurve", SensitivityPitchCurve);
		yield return ("InputSpeedMin", InputSpeedMin);
		yield return ("GamepadInputRate", GamepadInputRate);
		yield return ("AimAssistSpeedCenter", AimAssistSpeedCenter);
		yield return ("AimAssistSpeedEdge", AimAssistSpeedEdge);
		yield return ("AimAssistRange", AimAssistRange);
		yield return ("AimAssistDamping", AimAssistDamping);
		yield return ("AimAssistCurve", AimAssistCurve);
		yield return ("AimAssistStartTimeLength", AimAssistStartTimeLength);
		yield return ("AimAssistStartSpeedBegin", AimAssistStartSpeedBegin);
		yield return ("AimAssistStartSpeedEnd", AimAssistStartSpeedEnd);
		yield return ("AimAssistStartCurve", AimAssistStartCurve);
		yield return ("EnableAutopilot", EnableAutopilot);
		yield return ("AutopilotEnableTime", AutopilotEnableTime);
		yield return ("AutopilotAngleTolerance", AutopilotAngleTolerance);
		yield return ("AutopilotInputFactor", AutopilotInputFactor);
		yield return ("AutopilotGamepadInputFactor", AutopilotGamepadInputFactor);
		yield return ("AutopilotInputAngleMin", AutopilotInputAngleMin);
		yield return ("AutopilotInputAngleMax", AutopilotInputAngleMax);
		yield return ("AutopilotInputMin", AutopilotInputMin);
		yield return ("AutopilotInputMax", AutopilotInputMax);
		yield return ("InputEnable", InputEnable);
		yield return ("ArmRotationYawBlockSet", ArmRotationYawBlockSet);
		yield return ("ArmRotationPitchBlockSet", ArmRotationPitchBlockSet);
		yield return ("ArmLengthBlockSet", ArmLengthBlockSet);
		yield return ("ArmLength", ArmLength);
		yield return ("MinArmLength", MinArmLength);
		yield return ("MaxArmLength", MaxArmLength);
		yield return ("CurrentInputYaw", CurrentInputYaw);
		yield return ("CurrentInputPitch", CurrentInputPitch);
		yield return ("IsModifiedYaw", IsModifiedYaw);
		yield return ("IsModifiedPitch", IsModifiedPitch);
		yield return ("AimTime", AimTime);
		yield return ("SelectedAimPart", SelectedAimPart);
		yield return ("ChangedSelectedAimPart", ChangedSelectedAimPart);
		yield return ("LineTrace", LineTrace);
		yield return ("AimPoint", AimPoint);
		yield return ("LastAimPoint", LastAimPoint);
		yield return ("TmpVector", TmpVector);
		yield return ("TmpAimPoint", TmpAimPoint);
		yield return ("TargetDirection", TargetDirection);
		yield return ("TmpRotator", TmpRotator);
		yield return ("TmpRotator2", TmpRotator2);
		yield return ("TmpQuat", TmpQuat);
		yield return ("TmpQuat2", TmpQuat2);
		yield return ("TmpQuat3", TmpQuat3);
		yield return ("EntityHandleList", EntityHandleList);
		yield return ("SortList", SortList);
		yield return ("MobileDensityYawScale", MobileDensityYawScale);
		yield return ("MobileDensityPitchScale", MobileDensityPitchScale);
		yield return ("SpecificCameraBaseYawSensitivity", SpecificCameraBaseYawSensitivity);
		yield return ("SpecificCameraBasePitchSensitivity", SpecificCameraBasePitchSensitivity);
		yield return ("SpecificCameraAimingYawSensitivity", SpecificCameraAimingYawSensitivity);
		yield return ("SpecificCameraAimingPitchSensitivity", SpecificCameraAimingPitchSensitivity);
		yield return ("IsAiming", IsAiming);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
