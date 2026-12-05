using System;
using AkiClient.Game.Aki.Data.UiModel.Struct;
using CSharpScript.Core.Common;
using CSharpScript.Core.Utils.StaticVariableReset;
using UnrealEngine;

[StaticVariablePriority(100)]
public class UiModelControlRotateComponent : UiModelComponentBase
{
	private UiModelActorComponent? ActorComponent;

	private UiModelInputDataComponent? InputDataComponent;

	private AActor? OriginActor;

	private Rotator? Rotator;

	private Rotator? BaseRotator;

	private float GamepadInputRate;

	private float MobileRotateInputRate;

	private float SensitivityYaw;

	private float SensitivityPitch;

	private float YawLimitMin;

	private float YawLimitMax;

	private float PitchLimitMin;

	private float PitchLimitMax;

	private string OriginCase = string.Empty;

	private float RotateOffset;

	private bool IsRotatePlus;

	protected override void OnInit()
	{
		ActorComponent = Owner.CheckGetComponent<UiModelActorComponent>();
		InputDataComponent = Owner.CheckGetComponent<UiModelInputDataComponent>();
		Rotator = Rotator.Create();
		BaseRotator = Rotator.Create();
		CaptureBaseRotator();
		if (BaseRotator != null)
		{
			Rotator? rotator = Rotator;
			if (rotator != null)
			{
				rotator.DeepCopy(BaseRotator);
			}
		}
	}

	public void InitDataByConfig(SUiModelRotateSetting config)
	{
		InitData(config.旋转中轴, config.旋转偏移, config.倍化手柄输入倍率, config.移动端旋转输入倍率, config.模型Yaw灵敏度系数, config.模型Pitch灵敏度系数, config.Yaw限制Min, config.Yaw限制Max, config.Pitch限制Min, config.Pitch限制Max);
	}

	public void InitData(string originCase, float rotateOffset, float gamepadInputRate, float mobileRotateInputRate, float sensitivityYaw, float sensitivityPitch, float yawLimitMin, float yawLimitMax, float pitchLimitMin, float pitchLimitMax)
	{
		OriginCase = originCase;
		RotateOffset = rotateOffset;
		GamepadInputRate = gamepadInputRate;
		MobileRotateInputRate = mobileRotateInputRate;
		SensitivityYaw = sensitivityYaw;
		SensitivityPitch = sensitivityPitch;
		YawLimitMin = yawLimitMin;
		YawLimitMax = yawLimitMax;
		PitchLimitMin = pitchLimitMin;
		PitchLimitMax = pitchLimitMax;
	}

	public void Activate()
	{
		AutoSetOriginActorByCase();
		CaptureBaseRotator();
		if (BaseRotator != null)
		{
			Rotator? rotator = Rotator;
			if (rotator != null)
			{
				rotator.DeepCopy(BaseRotator);
			}
		}
		NeedTick = true;
		ApplyRotation();
	}

	public void Deactivate()
	{
		NeedTick = false;
	}

	protected override void OnTick(float deltaTime)
	{
		HandleAxisInput(deltaTime);
		UpdateYaw();
		UpdatePitch();
		ApplyRotation();
	}

	public void SetIsRotatePlus(bool isRotatePlus)
	{
		IsRotatePlus = isRotatePlus;
	}

	private AActor? GetOriginActor()
	{
		if (string.IsNullOrEmpty(OriginCase))
		{
			return ActorComponent?.Actor;
		}
		AActor? val = OriginActor;
		if (val == null)
		{
			UiModelActorComponent? actorComponent = ActorComponent;
			if (actorComponent == null)
			{
				return null;
			}
			val = actorComponent.Actor;
		}
		return val;
	}

	private void AutoSetOriginActorByCase()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(OriginCase))
		{
			OriginActor = null;
			return;
		}
		Nullable dynamicFName = FNameUtil.GetDynamicFName(OriginCase);
		OriginActor = ((!dynamicFName.HasValue) ? null : UKuroCollectActorComponent.GetActorWithTag(dynamicFName.Value, (ECollectActorType)1));
	}

	private void CaptureBaseRotator()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		AActor originActor = GetOriginActor();
		if (originActor != null && BaseRotator != null)
		{
			Rotator? baseRotator = BaseRotator;
			FRotator val = originActor.K2_GetActorRotation();
			baseRotator.FromUeRotator(ref val);
			Rotator? baseRotator2 = BaseRotator;
			baseRotator2.Yaw += RotateOffset;
		}
	}

	public void SyncRotatorFromActor()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ActorComponent?.Actor;
		if (val != null && Rotator != null)
		{
			Rotator? rotator = Rotator;
			FRotator val2 = val.K2_GetActorRotation();
			rotator.FromUeRotator(ref val2);
		}
	}

	public void ResumeFromCurrentActorRotation()
	{
		SyncRotatorFromActor();
		NeedTick = true;
	}

	public void HandleAxisInput(float deltaTime)
	{
		float num = InputDataComponent?.GetAxisInput(ERotateAxis.Yaw) ?? 0f;
		float num2 = InputDataComponent?.GetAxisInput(ERotateAxis.Pitch) ?? 0f;
		if (!MathUtils.Instance.IsNearlyZero((double)num, (double?)null) || !MathUtils.Instance.IsNearlyZero((double)num2, (double?)null))
		{
			int num3 = (IsRotatePlus ? 1 : (-1));
			num *= (float)num3;
			num2 *= (float)num3;
			if (Info.Instance.IsInGamepad())
			{
				num *= GamepadInputRate;
				num2 *= GamepadInputRate;
			}
			else if (Info.Instance.IsInTouch())
			{
				num *= MobileRotateInputRate;
				num2 *= MobileRotateInputRate;
			}
			num = num * SensitivityYaw * deltaTime;
			num2 = num2 * SensitivityPitch * deltaTime;
			if (!MathUtils.Instance.IsNearlyZero((double)num, (double?)null) && Rotator != null)
			{
				Rotator? rotator = Rotator;
				rotator.Yaw += num;
			}
			if (!MathUtils.Instance.IsNearlyZero((double)num2, (double?)null) && Rotator != null)
			{
				Rotator? rotator2 = Rotator;
				rotator2.Pitch += num2;
			}
		}
	}

	private void UpdateYaw()
	{
		if (Rotator != null && BaseRotator != null)
		{
			float num = Rotator.NormalizeAxis(Rotator.Yaw - BaseRotator.Yaw);
			if (Math.Abs(YawLimitMin) + Math.Abs(YawLimitMax) < 360f)
			{
				num = MathUtils.Instance.Clamp(num, YawLimitMin, YawLimitMax);
			}
			Rotator.Yaw = BaseRotator.Yaw + num;
		}
	}

	private void UpdatePitch()
	{
		if (Rotator != null && BaseRotator != null)
		{
			float num = Rotator.NormalizeAxis(Rotator.Pitch - BaseRotator.Pitch);
			num = MathUtils.Instance.Clamp(num, PitchLimitMin, PitchLimitMax);
			Rotator.Pitch = BaseRotator.Pitch + num;
		}
	}

	private void ApplyRotation()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ActorComponent?.Actor;
		if (val != null && Rotator != null)
		{
			val.K2_SetActorRotation(Rotator.ToUeRotator(), false);
		}
	}
}
