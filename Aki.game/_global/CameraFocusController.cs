using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using CSharpScript.Game;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraFocusController(FightCameraLogicComponent camera) : CameraControllerBase(camera), ICanGetConfigMapValue
{
	internal const int ArmOffsetYSpeed = 100;

	internal const int DefaultFps = 60;

	internal const float FirstThreshold = 0.5f;

	internal const double FirstThresholdSquared = 0.25;

	internal const float LockDirectionLeft = -1f;

	internal const float LockDirectionRight = 1f;

	public float RelativeRotationLagYawSpeedMin;

	public float RelativeRotationLagYawSpeedMax;

	public float RelativeRotationLagYawAngleRange;

	public CurveBase? RelativeRotationLagYawCurve;

	public float RelativeRotationLagPitchSpeedMin;

	public float RelativeRotationLagPitchSpeedMax;

	public float RelativeRotationLagPitchAngleRange;

	public CurveBase? RelativeRotationLagPitchCurve;

	public float RelativeRotationLagRatioMin;

	public float RelativeRotationLagRatioMax;

	public float RelativeRotationLagDistanceRangeMin;

	public float RelativeRotationLagDistanceRangeMax;

	public CurveBase? RelativeRotationLagRatioCurve;

	public float YawSignAdaptionOn;

	public float YawSignAdaptionThreshold;

	public float YawSignAdaptionCooldown;

	public float YawSignAdaptionDistanceThreshold;

	public float YawSignAdaptionLockDirection;

	public float RelativeYawSoftMin;

	public float RelativeYawSoftMax;

	public float CameraOffsetSoft;

	public float CameraOffset;

	public float HardLockInputYawSensitivity;

	public float HardLockInputPitchSensitivity;

	public float HardLockInputYawSensitivityGamepad;

	public float HardLockInputPitchSensitivityGamepad;

	public float SoftLockInputYawSensitivity;

	public float SoftLockInputPitchSensitivity;

	public float SoftLockInputYawSensitivityGamepad;

	public float SoftLockInputPitchSensitivityGamepad;

	public float ChangeShowTargetDamping;

	public float ChangeShowTargetAngleCoefficient;

	public float ChangeShowTargetDistCoefficient;

	public float ChangeShowTargetSensitivity;

	public float ChangeShowTargetSensitivityGamepad;

	public float RelativeYawHardMax;

	public float RelativeYawHardMin;

	public float RelativePitchHardMax;

	public float RelativePitchHardMin;

	public float SoftUnlockYawSpeed;

	public float SoftUnlockPitchSpeed;

	public float SoftUnlockInputTime;

	public float SoftUnlockInputYawMinSpeed;

	public float SoftUnlockInputPitchMinSpeed;

	private double SoftUnlockInputRemainTime;

	private readonly Rotator TmpRotator = Rotator.Create();

	private readonly Vector TargetOffset = Vector.Create();

	private readonly Rotator TargetRotator = Rotator.Create();

	private float ExpectedYawSign;

	public float? AddCameraOffsetY;

	private readonly Vector2D SumYawPitchInput = Vector2D.Create();

	private bool FirstInput = true;

	private float PrevChangeYawSignTime;

	public override string Name()
	{
		return "FocusController";
	}

	protected override void OnInit()
	{
		SetConfigMap(EFightCameraFocus.臂旋转Yaw过渡最小速度, "RelativeRotationLagYawSpeedMin");
		SetConfigMap(EFightCameraFocus.臂旋转Yaw过渡最大速度, "RelativeRotationLagYawSpeedMax");
		SetConfigMap(EFightCameraFocus.臂旋转Yaw过渡与目标Yaw角度最大差值, "RelativeRotationLagYawAngleRange");
		SetCurveConfigMap(EFightCameraFocus.臂旋转Yaw过渡与目标Yaw角度最大差值, "RelativeRotationLagYawCurve");
		SetConfigMap(EFightCameraFocus.臂旋转Pitch过渡最小速度, "RelativeRotationLagPitchSpeedMin");
		SetConfigMap(EFightCameraFocus.臂旋转Pitch过渡最大速度, "RelativeRotationLagPitchSpeedMax");
		SetConfigMap(EFightCameraFocus.臂旋转Pitch过渡与目标Pitch角度最大差值, "RelativeRotationLagPitchAngleRange");
		SetCurveConfigMap(EFightCameraFocus.臂旋转Pitch过渡与目标Pitch角度最大差值, "RelativeRotationLagPitchCurve");
		SetConfigMap(EFightCameraFocus.臂旋转过渡速度最小系数_目标距离_, "RelativeRotationLagRatioMin");
		SetConfigMap(EFightCameraFocus.臂旋转过渡速度最大系数_目标距离_, "RelativeRotationLagRatioMax");
		SetConfigMap(EFightCameraFocus.臂旋转过渡速度最小距离_目标距离_, "RelativeRotationLagDistanceRangeMin");
		SetConfigMap(EFightCameraFocus.臂旋转过渡速度最大距离_目标距离_, "RelativeRotationLagDistanceRangeMax");
		SetCurveConfigMap(EFightCameraFocus.臂旋转过渡速度最大距离_目标距离_, "RelativeRotationLagRatioCurve");
		SetConfigMap(EFightCameraFocus.强锁定_启动左右对峙, "YawSignAdaptionOn");
		SetConfigMap(EFightCameraFocus.强锁定_左右对峙_交换角度, "YawSignAdaptionThreshold");
		SetConfigMap(EFightCameraFocus.强锁定_左右对峙_交换冷却, "YawSignAdaptionCooldown");
		SetConfigMap(EFightCameraFocus.强锁定_左右对峙_启动距离阈值, "YawSignAdaptionDistanceThreshold");
		SetConfigMap(EFightCameraFocus.强锁定_左右对峙_锁定方向, "YawSignAdaptionLockDirection");
		SetConfigMap(EFightCameraFocus.软锁定_镜头偏角最小值, "RelativeYawSoftMin");
		SetConfigMap(EFightCameraFocus.软锁定_镜头偏角最大值, "RelativeYawSoftMax");
		SetConfigMap(EFightCameraFocus.软锁定_镜头输入缓冲时间, "SoftUnlockInputTime");
		SetConfigMap(EFightCameraFocus.软锁定_镜头Yaw输入启动速度, "SoftUnlockInputYawMinSpeed");
		SetConfigMap(EFightCameraFocus.软锁定_镜头Pitch输入启动速度, "SoftUnlockInputPitchMinSpeed");
		SetConfigMap(EFightCameraFocus.软锁定_锁定时相机臂偏移Y, "CameraOffsetSoft");
		SetConfigMap(EFightCameraFocus.强锁定_锁定时相机臂偏移Y, "CameraOffset");
		SetConfigMap(EFightCameraFocus.强锁定_输入灵敏度Yaw, "HardLockInputYawSensitivity");
		SetConfigMap(EFightCameraFocus.强锁定_输入灵敏度Pitch, "HardLockInputPitchSensitivity");
		SetConfigMap(EFightCameraFocus.强锁定_输入灵敏度Yaw_手柄, "HardLockInputYawSensitivityGamepad");
		SetConfigMap(EFightCameraFocus.强锁定_输入灵敏度Pitch_手柄, "HardLockInputPitchSensitivityGamepad");
		SetConfigMap(EFightCameraFocus.软锁定_输入灵敏度Yaw, "SoftLockInputYawSensitivity");
		SetConfigMap(EFightCameraFocus.软锁定_输入灵敏度Pitch, "SoftLockInputPitchSensitivity");
		SetConfigMap(EFightCameraFocus.软锁定_输入灵敏度Yaw_手柄, "SoftLockInputYawSensitivityGamepad");
		SetConfigMap(EFightCameraFocus.软锁定_输入灵敏度Pitch_手柄, "SoftLockInputPitchSensitivityGamepad");
		SetConfigMap(EFightCameraFocus.强锁定_切换目标_输入衰减律, "ChangeShowTargetDamping");
		SetConfigMap(EFightCameraFocus.强锁定_切换目标_角度系数, "ChangeShowTargetAngleCoefficient");
		SetConfigMap(EFightCameraFocus.强锁定_切换目标_距离系数, "ChangeShowTargetDistCoefficient");
		SetConfigMap(EFightCameraFocus.强锁定_镜头偏角最小值, "RelativeYawHardMin");
		SetConfigMap(EFightCameraFocus.强锁定_镜头偏角最大值, "RelativeYawHardMax");
		SetConfigMap(EFightCameraFocus.强锁定_镜头俯仰角最小值, "RelativePitchHardMin");
		SetConfigMap(EFightCameraFocus.强锁定_镜头俯仰角最大值, "RelativePitchHardMax");
		SetConfigMap(EFightCameraFocus.软锁定_镜头Yaw输入解锁速度, "SoftUnlockYawSpeed");
		SetConfigMap(EFightCameraFocus.软锁定_镜头Pitch输入解锁速度, "SoftUnlockPitchSpeed");
		SetConfigMap(EFightCameraFocus.强锁定_切换目标_启动速度, "ChangeShowTargetSensitivity");
		SetConfigMap(EFightCameraFocus.强锁定_切换目标_启动速度_手柄, "ChangeShowTargetSensitivityGamepad");
		RegisterPairConfigKey(EFightCameraFocus.臂旋转Yaw过渡最小速度, EFightCameraFocus.臂旋转Yaw过渡最大速度);
		RegisterPairConfigKey(EFightCameraFocus.臂旋转Pitch过渡最小速度, EFightCameraFocus.臂旋转Pitch过渡最大速度);
		RegisterPairConfigKey(EFightCameraFocus.软锁定_镜头偏角最小值, EFightCameraFocus.软锁定_镜头偏角最大值);
		RegisterPairConfigKey(EFightCameraFocus.强锁定_镜头偏角最小值, EFightCameraFocus.强锁定_镜头偏角最大值);
		RegisterPairConfigKey(EFightCameraFocus.强锁定_镜头俯仰角最小值, EFightCameraFocus.强锁定_镜头俯仰角最大值);
		RegisterPairConfigKey(EFightCameraFocus.臂旋转过渡速度最小距离_目标距离_, EFightCameraFocus.臂旋转过渡速度最大距离_目标距离_);
		RegisterPairConfigKey(EFightCameraFocus.臂旋转过渡速度最小系数_目标距离_, EFightCameraFocus.臂旋转过渡速度最大系数_目标距离_);
	}

	protected override void OnEnable()
	{
		Camera.CameraAutoController.EnableForce(this);
		Camera.CameraSidestepController.Lock(this);
		AddCameraOffsetY = 0f;
		EventSystem.Instance.Add<int, int, bool>(EEventName.CharUseSkill, OnCharUseSkill);
	}

	protected override void OnDisable()
	{
		EventSystem.Instance.Remove<int, int, bool>(EEventName.CharUseSkill, OnCharUseSkill);
		Camera.CameraAutoController.DisableForce(this);
		Camera.CameraSidestepController.Unlock(this);
		ExpectedYawSign = 0f;
		PrevChangeYawSignTime = 0f;
		SumYawPitchInput.Reset();
	}

	protected override bool UpdateCustomEnableCondition()
	{
		if (HasTarget())
		{
			return Camera.CharacterEntityHandle.IsInit;
		}
		return false;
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

	protected override void UpdateInternal(float deltaSeconds)
	{
		UpdateSoftUnlockState(deltaSeconds);
		UpdateArmRotation(deltaSeconds);
		UpdateShowTarget(deltaSeconds);
	}

	private void UpdateSoftUnlockState(double deltaSeconds)
	{
		if (HasTarget() && Camera.IsTargetLocationValid)
		{
			(float, float) cameraInput = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterInputComponent>().GetCameraInput();
			float item = cameraInput.Item1;
			float item2 = cameraInput.Item2;
			item *= (Info.Instance.IsInGamepad() ? SoftLockInputYawSensitivityGamepad : SoftLockInputYawSensitivity);
			item2 *= (Info.Instance.IsInGamepad() ? SoftLockInputPitchSensitivityGamepad : SoftLockInputPitchSensitivity);
			if (Math.Abs(item) > SoftUnlockInputYawMinSpeed || Math.Abs(item2) > SoftUnlockInputPitchMinSpeed)
			{
				SoftUnlockInputRemainTime = SoftUnlockInputTime;
			}
			if (!(SoftUnlockInputRemainTime <= 0.0))
			{
				SoftUnlockInputRemainTime -= deltaSeconds;
			}
		}
	}

	private void UpdateArmRotation(float deltaSeconds)
	{
		if (HasTarget() && Camera.IsTargetLocationValid && (!Camera.IsModifiedArmRotationPitch || !Camera.IsModifiedArmRotationYaw))
		{
			(float, float) cameraInput = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterInputComponent>().GetCameraInput();
			float item = cameraInput.Item1;
			float item2 = cameraInput.Item2;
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
			bool isSoftLockEnable = !flag && CameraModel.IsSoftLockEnable() && !ShouldSoftUnlock() && !CanMoveCameraInSoftLock();
			Vector playerLocation = Camera.PlayerLocation;
			Camera.TargetLocation.Subtraction(playerLocation, TargetOffset);
			UpdateTargetYaw(deltaSeconds, flag || Camera.IsSpecificLockTarget, isSoftLockEnable, item);
			UpdateTargetPitch(deltaSeconds, flag || Camera.IsSpecificLockTarget, isSoftLockEnable, item2);
		}
	}

	private void UpdateTargetYaw(float deltaSeconds, bool isLockSight, bool isSoftLockEnable, float inputYaw)
	{
		if (Camera.IsModifiedArmRotationYaw)
		{
			return;
		}
		Camera.IsModifiedArmRotationYaw = true;
		float valueOrDefault = AddCameraOffsetY.GetValueOrDefault();
		if (!AddCameraOffsetY.HasValue)
		{
			valueOrDefault = 0f;
			AddCameraOffsetY = valueOrDefault;
		}
		float num = 0f;
		bool flag = false;
		float num2 = 0f;
		float num3 = 0f;
		TargetRotator.Yaw = (float)(Math.Atan2(TargetOffset.Y, TargetOffset.X) * 57.295780181884766);
		float num4 = MathUtils.Instance.WrapAngle(Camera.CameraRotation.Yaw - TargetRotator.Yaw);
		float num5 = ((num4 >= 0f) ? 1 : (-1));
		TargetOffset.Rotation((IRotator)(object)TmpRotator);
		float yaw = GravityUtils.Instance.GetRotatorInGravity(TmpRotator, Camera.GravityInverseQuat, TmpRotator).Yaw;
		float yaw2 = GravityUtils.Instance.GetRotatorInGravity(Camera.CameraRotation, Camera.GravityInverseQuat, TmpRotator).Yaw;
		float yaw3 = GravityUtils.Instance.GetRotatorInGravity(Camera.CurrentCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator).Yaw;
		if (!Camera.IsInNormalGravityMode())
		{
			TargetRotator.Yaw = yaw;
			num4 = MathUtils.Instance.WrapAngle(yaw2 - yaw);
			num5 = ((num4 >= 0f) ? 1 : (-1));
		}
		if (isLockSight)
		{
			if (YawSignAdaptionOn != 0f)
			{
				float num6 = 0f;
				float num7 = inputYaw;
				num7 *= (Info.Instance.IsInGamepad() ? HardLockInputYawSensitivityGamepad : HardLockInputYawSensitivity);
				float num8 = ((num7 >= 0f) ? 1 : (-1));
				if (ExpectedYawSign == 0f)
				{
					ExpectedYawSign = num5;
					PrevChangeYawSignTime = (float)Time.Instance.Now;
				}
				if (MathUtils.Instance.IsNearlyEqual((double)YawSignAdaptionLockDirection, -1.0, (double?)null))
				{
					ExpectedYawSign = -1f;
				}
				else if (MathUtils.Instance.IsNearlyEqual((double)YawSignAdaptionLockDirection, 1.0, (double?)null))
				{
					ExpectedYawSign = 1f;
				}
				else if (Time.Instance.Now > (double)(PrevChangeYawSignTime + YawSignAdaptionCooldown) && ExpectedYawSign != num5)
				{
					ExpectedYawSign = num5;
					PrevChangeYawSignTime = (float)Time.Instance.Now;
				}
				float num9 = 0f;
				float num10 = 180f;
				if (MathUtils.Instance.Square((double)YawSignAdaptionDistanceThreshold) < TargetOffset.SizeSquared())
				{
					num9 = RelativeYawHardMin;
					num10 = RelativeYawHardMax;
				}
				if (Math.Abs(num4) < num9)
				{
					num6 += ExpectedYawSign * num9;
					if (num8 == num5)
					{
						num6 += num7;
					}
				}
				else if (Math.Abs(num4) > num10)
				{
					num6 += ExpectedYawSign * num10;
					if (num8 != num5)
					{
						num6 += num7;
					}
				}
				else
				{
					float num11 = num4 + num7;
					if (num5 * num11 < 0f)
					{
						if (num5 == num8 && num10 != 180f)
						{
							float val = MathUtils.Instance.WrapAngle(TargetRotator.Yaw + ExpectedYawSign * num10);
							float val2 = MathUtils.Instance.WrapAngle(TargetRotator.Yaw + ExpectedYawSign * num9);
							num3 = Math.Max(val2, val);
							num2 = Math.Min(val2, val);
							flag = true;
						}
						if (num5 != num8 && num9 != 0f)
						{
							double val3 = MathUtils.Instance.WrapAngle(TargetRotator.Yaw + ExpectedYawSign * num10);
							double val4 = MathUtils.Instance.WrapAngle(TargetRotator.Yaw + ExpectedYawSign * num9);
							num3 = (float)Math.Max(val4, val3);
							num2 = (float)Math.Min(val4, val3);
							flag = true;
						}
					}
					num6 += num11;
				}
				num6 = MathUtils.Instance.Clamp(num6, num4 - 179f, num4 + 179f);
				TargetRotator.Yaw = MathUtils.Instance.WrapAngle(TargetRotator.Yaw + num6);
				num = num5 * CameraOffset;
			}
		}
		else
		{
			if (isSoftLockEnable)
			{
				CharacterLockOnComponent component = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterLockOnComponent>();
				if (component != null && component != null && component.ShowTarget?.Valid == true)
				{
					if (Math.Abs(num4) < RelativeYawSoftMin)
					{
						Rotator targetRotator = TargetRotator;
						targetRotator.Yaw += num5 * RelativeYawSoftMin;
					}
					else if (Math.Abs(num4) > RelativeYawSoftMax)
					{
						Rotator targetRotator2 = TargetRotator;
						targetRotator2.Yaw += num5 * RelativeYawSoftMax;
					}
					else
					{
						TargetRotator.Yaw = yaw2;
					}
				}
			}
			else
			{
				TargetRotator.Yaw = yaw3;
			}
			num = num5 * CameraOffsetSoft;
		}
		float num12 = Math.Abs(num - AddCameraOffsetY.Value);
		if (num12 > 100f * deltaSeconds)
		{
			AddCameraOffsetY = MathUtils.Instance.Lerp(AddCameraOffsetY.Value, num, 100f * deltaSeconds / num12);
		}
		else
		{
			AddCameraOffsetY = num;
		}
		float num13 = MathUtils.Instance.Lerp(RelativeRotationLagRatioMin, RelativeRotationLagRatioMax, RelativeRotationLagRatioCurve.GetCurrentValue((float)((TargetOffset.Size2D() - (double)RelativeRotationLagDistanceRangeMin) / (double)(RelativeRotationLagDistanceRangeMax - RelativeRotationLagDistanceRangeMin))));
		float num14 = MathUtils.Instance.Lerp(RelativeRotationLagYawSpeedMin, RelativeRotationLagYawSpeedMax, RelativeRotationLagYawCurve.GetCurrentValue(Math.Abs(num4) / RelativeRotationLagYawAngleRange));
		if (Camera.IsInNormalGravityMode())
		{
			Camera.DesiredCamera.ArmRotation.Yaw = MathUtils.Instance.RotatorAxisInterpTo(Camera.CurrentCamera.ArmRotation.Yaw, TargetRotator.Yaw, deltaSeconds, num13 * num14);
		}
		else
		{
			CameraUtility.SetYawInGravity(Camera.DesiredCamera.ArmRotation, MathUtils.Instance.RotatorAxisInterpTo(yaw3, TargetRotator.Yaw, deltaSeconds, num13 * num14), Camera.DesiredCamera.ArmRotation);
		}
		if (flag)
		{
			Camera.DesiredCamera.ArmRotation.Yaw = MathUtils.Instance.Clamp(Camera.DesiredCamera.ArmRotation.Yaw, num2, num3);
		}
	}

	private void UpdateTargetPitch(float deltaSeconds, bool isLockSight, bool isSoftLockEnable, float inputPitch)
	{
		if (Camera.IsModifiedArmRotationPitch)
		{
			return;
		}
		Camera.IsModifiedArmRotationPitch = true;
		TargetRotator.Pitch = Camera.AdjustPitch(TargetOffset);
		float num = MathUtils.Instance.WrapAngle(Camera.CameraRotation.Pitch - TargetRotator.Pitch);
		float num2 = ((num >= 0f) ? 1 : (-1));
		float pitch = GravityUtils.Instance.GetRotatorInGravity(Camera.CameraRotation, Camera.GravityInverseQuat, TmpRotator).Pitch;
		float pitch2 = GravityUtils.Instance.GetRotatorInGravity(Camera.CurrentCamera.ArmRotation, Camera.GravityInverseQuat, TmpRotator).Pitch;
		if (!Camera.IsInNormalGravityMode())
		{
			num = MathUtils.Instance.WrapAngle(pitch - TargetRotator.Pitch);
			num2 = ((num >= 0f) ? 1 : (-1));
		}
		if (isLockSight)
		{
			if (YawSignAdaptionOn != 0f)
			{
				double num3 = 0.0;
				double num4 = inputPitch;
				num4 *= (double)(Info.Instance.IsInGamepad() ? HardLockInputPitchSensitivityGamepad : HardLockInputPitchSensitivity);
				num4 = 0.0 - num4;
				double num5 = ((num4 >= 0.0) ? 1 : (-1));
				if (Math.Abs(num) < RelativePitchHardMin)
				{
					num3 += (double)(num2 * RelativePitchHardMin);
					if (num5 == (double)num2)
					{
						num3 += num4;
					}
				}
				else if (Math.Abs(num) > RelativePitchHardMax)
				{
					num3 += (double)(num2 * RelativePitchHardMax);
					if (num5 != (double)num2)
					{
						num3 += num4;
					}
				}
				else
				{
					double num6 = (double)num + num4;
					num3 += num6;
				}
				num3 = MathUtils.Instance.Clamp(num3, (double)(num - 179f), (double)(num + 179f));
				TargetRotator.Pitch = (float)MathUtils.Instance.WrapAngle((double)TargetRotator.Pitch + num3);
			}
		}
		else if (!isSoftLockEnable)
		{
			if (Camera.IsInNormalGravityMode())
			{
				TargetRotator.Pitch = Camera.CurrentCamera.ArmRotation.Pitch;
			}
			else
			{
				TargetRotator.Pitch = pitch2;
			}
		}
		float num7 = MathUtils.Instance.Lerp(RelativeRotationLagPitchSpeedMin, RelativeRotationLagPitchSpeedMax, RelativeRotationLagPitchCurve.GetCurrentValue(Math.Abs(num) / RelativeRotationLagPitchAngleRange));
		if (Camera.IsInNormalGravityMode())
		{
			Camera.DesiredCamera.ArmRotation.Pitch = MathUtils.Instance.RotatorAxisInterpTo(Camera.CurrentCamera.ArmRotation.Pitch, TargetRotator.Pitch, deltaSeconds, num7);
		}
		else
		{
			CameraUtility.SetPitchInGravity(Camera.DesiredCamera.ArmRotation, MathUtils.Instance.RotatorAxisInterpTo(pitch2, TargetRotator.Pitch, deltaSeconds, num7), Camera.DesiredCamera.ArmRotation);
		}
	}

	private void UpdateShowTarget(double deltaSeconds)
	{
		if (!Camera.ContainsTag(GameplayTagDefine.EGameplayTagId["行为状态.方向状态.注视方向"]))
		{
			SumYawPitchInput.Reset();
			FirstInput = true;
			return;
		}
		var (num, num2) = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterInputComponent>().GetCameraInput();
		if (num == 0f && num2 == 0f)
		{
			SumYawPitchInput.Reset();
			FirstInput = true;
			return;
		}
		double num3 = 0f - num2;
		double num4 = (double)(Info.Instance.IsInGamepad() ? ChangeShowTargetSensitivityGamepad : ChangeShowTargetSensitivity) * deltaSeconds;
		if ((double)num * SumYawPitchInput.X + num3 * SumYawPitchInput.Y <= 0.0)
		{
			FirstInput = true;
			SumYawPitchInput.Set((double)num * num4, num3 * num4);
		}
		else
		{
			Vector2D sumYawPitchInput = SumYawPitchInput;
			sumYawPitchInput.X += (double)num * num4;
			Vector2D sumYawPitchInput2 = SumYawPitchInput;
			sumYawPitchInput2.Y += num3 * num4;
		}
		double num5 = SumYawPitchInput.SizeSquared();
		if (num5 > (FirstInput ? 0.25 : 1.0))
		{
			double num6 = Math.Sqrt(num5);
			SumYawPitchInput.DivisionEqual((double)(float)num6);
			((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterLockOnComponent>().ChangeShowTarget(SumYawPitchInput, ChangeShowTargetAngleCoefficient, ChangeShowTargetDistCoefficient);
			SumYawPitchInput.MultiplyEqual((double)(float)(num6 - (double)(FirstInput ? 0.5f : 1f)));
			FirstInput = false;
		}
		SumYawPitchInput.MultiplyEqual((double)(float)Math.Pow(1f - ChangeShowTargetDamping, deltaSeconds * 60.0));
	}

	protected override void UpdateDeactivateInternal(float deltaSeconds)
	{
		ClearUnlockInputRemainTime();
		if (AddCameraOffsetY.HasValue)
		{
			int num = 0;
			float num2 = Math.Abs((float)num - AddCameraOffsetY.Value);
			if (num2 > 100f * deltaSeconds)
			{
				AddCameraOffsetY = MathUtils.Instance.Lerp(AddCameraOffsetY.Value, (float)num, 100f * deltaSeconds / num2);
			}
			else
			{
				AddCameraOffsetY = null;
			}
		}
	}

	private void OnCharUseSkill(int charId, int skillId, bool isAutonomousProxy)
	{
		Entity val = Global.BaseCharacter?.GetEntityNoBlueprint();
		if (charId != ((ObjectBase)(val?)).Id)
		{
			return;
		}
		CharacterSkillComponent component = val.GetComponent<CharacterSkillComponent>();
		if (component != null && ((EntityComponent)component).Valid)
		{
			Skill? currentSkill = component.CurrentSkill;
			if (currentSkill != null && currentSkill.SkillInfo.IsLockOn)
			{
				ClearUnlockInputRemainTime();
			}
		}
	}

	public bool ShouldSoftUnlock()
	{
		(float, float) cameraInput = ((Entity)Camera.CharacterEntityHandle.Entity).GetComponent<CharacterInputComponent>().GetCameraInput();
		float item = cameraInput.Item1;
		float item2 = cameraInput.Item2;
		item *= (Info.Instance.IsInGamepad() ? SoftLockInputYawSensitivityGamepad : SoftLockInputYawSensitivity);
		item2 *= (Info.Instance.IsInGamepad() ? SoftLockInputPitchSensitivityGamepad : SoftLockInputPitchSensitivity);
		if (!(Math.Abs(item) > SoftUnlockYawSpeed))
		{
			return Math.Abs(item2) > SoftUnlockPitchSpeed;
		}
		return true;
	}

	public bool CanMoveCameraInSoftLock()
	{
		if (!(SoftUnlockInputRemainTime > 0.0))
		{
			if (!Camera.IsSpecificLockTarget)
			{
				return Camera.ContainsTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.不可锁定.软锁定.忽略Special"]);
			}
			return false;
		}
		return true;
	}

	private void ClearUnlockInputRemainTime()
	{
		SoftUnlockInputRemainTime = 0.0;
	}

	public override string GetConfigMapValue(int key)
	{
		return base.GetConfigMapValue(key);
	}

	public override void PostProcessConfig(Dictionary<int, float> config, Dictionary<int, CurveBase> curveConfig)
	{
		base.PostProcessConfig(config, curveConfig);
		if (RelativeYawHardMin < 0f || RelativeYawHardMin > 180f)
		{
			Log.Instance.Error((ELogModule)148, (ELogAuthor)58, $"锁定镜头配置错误，强锁定-镜头偏角最小值{RelativeYawHardMin}不在0-180之间或者大于强锁定-镜头偏角最大值{RelativeYawHardMax}", default(ReadOnlySpan<(string, object)>));
		}
		if (RelativeYawHardMax < 0f || RelativeYawHardMax > 180f)
		{
			Log.Instance.Error((ELogModule)148, (ELogAuthor)58, $"锁定镜头配置错误，强锁定-镜头偏角最大值{RelativeYawHardMax}不在0-180之间或者小于强锁定-镜头偏角最小值{RelativeYawHardMin}", default(ReadOnlySpan<(string, object)>));
		}
		if (RelativePitchHardMin < 0f || RelativePitchHardMin > 180f)
		{
			Log.Instance.Error((ELogModule)148, (ELogAuthor)58, $"锁定镜头配置错误，强锁定-镜头俯仰角最小值{RelativePitchHardMin}不在0-180之间或者大于强锁定-镜头俯仰角最大值{RelativePitchHardMax}", default(ReadOnlySpan<(string, object)>));
		}
		if (RelativePitchHardMax < 0f || RelativePitchHardMax > 180f)
		{
			Log.Instance.Error((ELogModule)148, (ELogAuthor)58, $"锁定镜头配置错误，强锁定-镜头俯仰角最大值{RelativePitchHardMax}不在0-180之间或者小于强锁定-镜头俯仰角最小值{RelativePitchHardMin}", default(ReadOnlySpan<(string, object)>));
		}
	}

	public override bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "RelativeRotationLagYawSpeedMin":
			value = RelativeRotationLagYawSpeedMin;
			return true;
		case "RelativeRotationLagYawSpeedMax":
			value = RelativeRotationLagYawSpeedMax;
			return true;
		case "RelativeRotationLagYawAngleRange":
			value = RelativeRotationLagYawAngleRange;
			return true;
		case "RelativeRotationLagYawCurve":
			value = RelativeRotationLagYawCurve;
			return true;
		case "RelativeRotationLagPitchSpeedMin":
			value = RelativeRotationLagPitchSpeedMin;
			return true;
		case "RelativeRotationLagPitchSpeedMax":
			value = RelativeRotationLagPitchSpeedMax;
			return true;
		case "RelativeRotationLagPitchAngleRange":
			value = RelativeRotationLagPitchAngleRange;
			return true;
		case "RelativeRotationLagPitchCurve":
			value = RelativeRotationLagPitchCurve;
			return true;
		case "RelativeRotationLagRatioMin":
			value = RelativeRotationLagRatioMin;
			return true;
		case "RelativeRotationLagRatioMax":
			value = RelativeRotationLagRatioMax;
			return true;
		case "RelativeRotationLagDistanceRangeMin":
			value = RelativeRotationLagDistanceRangeMin;
			return true;
		case "RelativeRotationLagDistanceRangeMax":
			value = RelativeRotationLagDistanceRangeMax;
			return true;
		case "RelativeRotationLagRatioCurve":
			value = RelativeRotationLagRatioCurve;
			return true;
		case "YawSignAdaptionOn":
			value = YawSignAdaptionOn;
			return true;
		case "YawSignAdaptionThreshold":
			value = YawSignAdaptionThreshold;
			return true;
		case "YawSignAdaptionCooldown":
			value = YawSignAdaptionCooldown;
			return true;
		case "YawSignAdaptionDistanceThreshold":
			value = YawSignAdaptionDistanceThreshold;
			return true;
		case "YawSignAdaptionLockDirection":
			value = YawSignAdaptionLockDirection;
			return true;
		case "RelativeYawSoftMin":
			value = RelativeYawSoftMin;
			return true;
		case "RelativeYawSoftMax":
			value = RelativeYawSoftMax;
			return true;
		case "CameraOffsetSoft":
			value = CameraOffsetSoft;
			return true;
		case "CameraOffset":
			value = CameraOffset;
			return true;
		case "HardLockInputYawSensitivity":
			value = HardLockInputYawSensitivity;
			return true;
		case "HardLockInputPitchSensitivity":
			value = HardLockInputPitchSensitivity;
			return true;
		case "HardLockInputYawSensitivityGamepad":
			value = HardLockInputYawSensitivityGamepad;
			return true;
		case "HardLockInputPitchSensitivityGamepad":
			value = HardLockInputPitchSensitivityGamepad;
			return true;
		case "SoftLockInputYawSensitivity":
			value = SoftLockInputYawSensitivity;
			return true;
		case "SoftLockInputPitchSensitivity":
			value = SoftLockInputPitchSensitivity;
			return true;
		case "SoftLockInputYawSensitivityGamepad":
			value = SoftLockInputYawSensitivityGamepad;
			return true;
		case "SoftLockInputPitchSensitivityGamepad":
			value = SoftLockInputPitchSensitivityGamepad;
			return true;
		case "ChangeShowTargetDamping":
			value = ChangeShowTargetDamping;
			return true;
		case "ChangeShowTargetAngleCoefficient":
			value = ChangeShowTargetAngleCoefficient;
			return true;
		case "ChangeShowTargetDistCoefficient":
			value = ChangeShowTargetDistCoefficient;
			return true;
		case "ChangeShowTargetSensitivity":
			value = ChangeShowTargetSensitivity;
			return true;
		case "ChangeShowTargetSensitivityGamepad":
			value = ChangeShowTargetSensitivityGamepad;
			return true;
		case "RelativeYawHardMax":
			value = RelativeYawHardMax;
			return true;
		case "RelativeYawHardMin":
			value = RelativeYawHardMin;
			return true;
		case "RelativePitchHardMax":
			value = RelativePitchHardMax;
			return true;
		case "RelativePitchHardMin":
			value = RelativePitchHardMin;
			return true;
		case "SoftUnlockYawSpeed":
			value = SoftUnlockYawSpeed;
			return true;
		case "SoftUnlockPitchSpeed":
			value = SoftUnlockPitchSpeed;
			return true;
		case "SoftUnlockInputTime":
			value = SoftUnlockInputTime;
			return true;
		case "SoftUnlockInputYawMinSpeed":
			value = SoftUnlockInputYawMinSpeed;
			return true;
		case "SoftUnlockInputPitchMinSpeed":
			value = SoftUnlockInputPitchMinSpeed;
			return true;
		case "SoftUnlockInputRemainTime":
			value = SoftUnlockInputRemainTime;
			return true;
		case "TmpRotator":
			value = TmpRotator;
			return true;
		case "TargetOffset":
			value = TargetOffset;
			return true;
		case "TargetRotator":
			value = TargetRotator;
			return true;
		case "ExpectedYawSign":
			value = ExpectedYawSign;
			return true;
		case "AddCameraOffsetY":
			value = AddCameraOffsetY;
			return true;
		case "SumYawPitchInput":
			value = SumYawPitchInput;
			return true;
		case "FirstInput":
			value = FirstInput;
			return true;
		case "PrevChangeYawSignTime":
			value = PrevChangeYawSignTime;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a9: Expected Obj, but got Unknown
		//IL_090b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0915: Expected Obj, but got Unknown
		//IL_0aec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af6: Expected Obj, but got Unknown
		switch (key)
		{
		case "RelativeRotationLagYawSpeedMin":
		{
			float prevChangeYawSignTime;
			if (value is double num65)
			{
				prevChangeYawSignTime = (float)num65;
			}
			else if (value is float num66)
			{
				prevChangeYawSignTime = num66;
			}
			else if (value is int num67)
			{
				prevChangeYawSignTime = num67;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num68)) ? ((float)value) : ((float)num68));
			}
			RelativeRotationLagYawSpeedMin = prevChangeYawSignTime;
			break;
		}
		case "RelativeRotationLagYawSpeedMax":
		{
			float prevChangeYawSignTime;
			if (value is double num61)
			{
				prevChangeYawSignTime = (float)num61;
			}
			else if (value is float num62)
			{
				prevChangeYawSignTime = num62;
			}
			else if (value is int num63)
			{
				prevChangeYawSignTime = num63;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num64)) ? ((float)value) : ((float)num64));
			}
			RelativeRotationLagYawSpeedMax = prevChangeYawSignTime;
			break;
		}
		case "RelativeRotationLagYawAngleRange":
		{
			float prevChangeYawSignTime;
			if (value is double num21)
			{
				prevChangeYawSignTime = (float)num21;
			}
			else if (value is float num22)
			{
				prevChangeYawSignTime = num22;
			}
			else if (value is int num23)
			{
				prevChangeYawSignTime = num23;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num24)) ? ((float)value) : ((float)num24));
			}
			RelativeRotationLagYawAngleRange = prevChangeYawSignTime;
			break;
		}
		case "RelativeRotationLagYawCurve":
			RelativeRotationLagYawCurve = (CurveBase)value;
			break;
		case "RelativeRotationLagPitchSpeedMin":
		{
			float prevChangeYawSignTime;
			if (value is double num85)
			{
				prevChangeYawSignTime = (float)num85;
			}
			else if (value is float num86)
			{
				prevChangeYawSignTime = num86;
			}
			else if (value is int num87)
			{
				prevChangeYawSignTime = num87;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num88)) ? ((float)value) : ((float)num88));
			}
			RelativeRotationLagPitchSpeedMin = prevChangeYawSignTime;
			break;
		}
		case "RelativeRotationLagPitchSpeedMax":
		{
			float prevChangeYawSignTime;
			if (value is double num13)
			{
				prevChangeYawSignTime = (float)num13;
			}
			else if (value is float num14)
			{
				prevChangeYawSignTime = num14;
			}
			else if (value is int num15)
			{
				prevChangeYawSignTime = num15;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num16)) ? ((float)value) : ((float)num16));
			}
			RelativeRotationLagPitchSpeedMax = prevChangeYawSignTime;
			break;
		}
		case "RelativeRotationLagPitchAngleRange":
		{
			float prevChangeYawSignTime;
			if (value is double num165)
			{
				prevChangeYawSignTime = (float)num165;
			}
			else if (value is float num166)
			{
				prevChangeYawSignTime = num166;
			}
			else if (value is int num167)
			{
				prevChangeYawSignTime = num167;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num168)) ? ((float)value) : ((float)num168));
			}
			RelativeRotationLagPitchAngleRange = prevChangeYawSignTime;
			break;
		}
		case "RelativeRotationLagPitchCurve":
			RelativeRotationLagPitchCurve = (CurveBase)value;
			break;
		case "RelativeRotationLagRatioMin":
		{
			float prevChangeYawSignTime;
			if (value is double num89)
			{
				prevChangeYawSignTime = (float)num89;
			}
			else if (value is float num90)
			{
				prevChangeYawSignTime = num90;
			}
			else if (value is int num91)
			{
				prevChangeYawSignTime = num91;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num92)) ? ((float)value) : ((float)num92));
			}
			RelativeRotationLagRatioMin = prevChangeYawSignTime;
			break;
		}
		case "RelativeRotationLagRatioMax":
		{
			float prevChangeYawSignTime;
			if (value is double num125)
			{
				prevChangeYawSignTime = (float)num125;
			}
			else if (value is float num126)
			{
				prevChangeYawSignTime = num126;
			}
			else if (value is int num127)
			{
				prevChangeYawSignTime = num127;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num128)) ? ((float)value) : ((float)num128));
			}
			RelativeRotationLagRatioMax = prevChangeYawSignTime;
			break;
		}
		case "RelativeRotationLagDistanceRangeMin":
		{
			float prevChangeYawSignTime;
			if (value is double num33)
			{
				prevChangeYawSignTime = (float)num33;
			}
			else if (value is float num34)
			{
				prevChangeYawSignTime = num34;
			}
			else if (value is int num35)
			{
				prevChangeYawSignTime = num35;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num36)) ? ((float)value) : ((float)num36));
			}
			RelativeRotationLagDistanceRangeMin = prevChangeYawSignTime;
			break;
		}
		case "RelativeRotationLagDistanceRangeMax":
		{
			float prevChangeYawSignTime;
			if (value is double num57)
			{
				prevChangeYawSignTime = (float)num57;
			}
			else if (value is float num58)
			{
				prevChangeYawSignTime = num58;
			}
			else if (value is int num59)
			{
				prevChangeYawSignTime = num59;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num60)) ? ((float)value) : ((float)num60));
			}
			RelativeRotationLagDistanceRangeMax = prevChangeYawSignTime;
			break;
		}
		case "RelativeRotationLagRatioCurve":
			RelativeRotationLagRatioCurve = (CurveBase)value;
			break;
		case "YawSignAdaptionOn":
		{
			float prevChangeYawSignTime;
			if (value is double num129)
			{
				prevChangeYawSignTime = (float)num129;
			}
			else if (value is float num130)
			{
				prevChangeYawSignTime = num130;
			}
			else if (value is int num131)
			{
				prevChangeYawSignTime = num131;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num132)) ? ((float)value) : ((float)num132));
			}
			YawSignAdaptionOn = prevChangeYawSignTime;
			break;
		}
		case "YawSignAdaptionThreshold":
		{
			float prevChangeYawSignTime;
			if (value is double num157)
			{
				prevChangeYawSignTime = (float)num157;
			}
			else if (value is float num158)
			{
				prevChangeYawSignTime = num158;
			}
			else if (value is int num159)
			{
				prevChangeYawSignTime = num159;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num160)) ? ((float)value) : ((float)num160));
			}
			YawSignAdaptionThreshold = prevChangeYawSignTime;
			break;
		}
		case "YawSignAdaptionCooldown":
		{
			float prevChangeYawSignTime;
			if (value is double num45)
			{
				prevChangeYawSignTime = (float)num45;
			}
			else if (value is float num46)
			{
				prevChangeYawSignTime = num46;
			}
			else if (value is int num47)
			{
				prevChangeYawSignTime = num47;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num48)) ? ((float)value) : ((float)num48));
			}
			YawSignAdaptionCooldown = prevChangeYawSignTime;
			break;
		}
		case "YawSignAdaptionDistanceThreshold":
		{
			float prevChangeYawSignTime;
			if (value is double num121)
			{
				prevChangeYawSignTime = (float)num121;
			}
			else if (value is float num122)
			{
				prevChangeYawSignTime = num122;
			}
			else if (value is int num123)
			{
				prevChangeYawSignTime = num123;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num124)) ? ((float)value) : ((float)num124));
			}
			YawSignAdaptionDistanceThreshold = prevChangeYawSignTime;
			break;
		}
		case "YawSignAdaptionLockDirection":
		{
			float prevChangeYawSignTime;
			if (value is double num93)
			{
				prevChangeYawSignTime = (float)num93;
			}
			else if (value is float num94)
			{
				prevChangeYawSignTime = num94;
			}
			else if (value is int num95)
			{
				prevChangeYawSignTime = num95;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num96)) ? ((float)value) : ((float)num96));
			}
			YawSignAdaptionLockDirection = prevChangeYawSignTime;
			break;
		}
		case "RelativeYawSoftMin":
		{
			float prevChangeYawSignTime;
			if (value is double num73)
			{
				prevChangeYawSignTime = (float)num73;
			}
			else if (value is float num74)
			{
				prevChangeYawSignTime = num74;
			}
			else if (value is int num75)
			{
				prevChangeYawSignTime = num75;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num76)) ? ((float)value) : ((float)num76));
			}
			RelativeYawSoftMin = prevChangeYawSignTime;
			break;
		}
		case "RelativeYawSoftMax":
		{
			float prevChangeYawSignTime;
			if (value is double num161)
			{
				prevChangeYawSignTime = (float)num161;
			}
			else if (value is float num162)
			{
				prevChangeYawSignTime = num162;
			}
			else if (value is int num163)
			{
				prevChangeYawSignTime = num163;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num164)) ? ((float)value) : ((float)num164));
			}
			RelativeYawSoftMax = prevChangeYawSignTime;
			break;
		}
		case "CameraOffsetSoft":
		{
			float prevChangeYawSignTime;
			if (value is double num169)
			{
				prevChangeYawSignTime = (float)num169;
			}
			else if (value is float num170)
			{
				prevChangeYawSignTime = num170;
			}
			else if (value is int num171)
			{
				prevChangeYawSignTime = num171;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num172)) ? ((float)value) : ((float)num172));
			}
			CameraOffsetSoft = prevChangeYawSignTime;
			break;
		}
		case "CameraOffset":
		{
			float prevChangeYawSignTime;
			if (value is double num25)
			{
				prevChangeYawSignTime = (float)num25;
			}
			else if (value is float num26)
			{
				prevChangeYawSignTime = num26;
			}
			else if (value is int num27)
			{
				prevChangeYawSignTime = num27;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num28)) ? ((float)value) : ((float)num28));
			}
			CameraOffset = prevChangeYawSignTime;
			break;
		}
		case "HardLockInputYawSensitivity":
		{
			float prevChangeYawSignTime;
			if (value is double num117)
			{
				prevChangeYawSignTime = (float)num117;
			}
			else if (value is float num118)
			{
				prevChangeYawSignTime = num118;
			}
			else if (value is int num119)
			{
				prevChangeYawSignTime = num119;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num120)) ? ((float)value) : ((float)num120));
			}
			HardLockInputYawSensitivity = prevChangeYawSignTime;
			break;
		}
		case "HardLockInputPitchSensitivity":
		{
			float prevChangeYawSignTime;
			if (value is double num101)
			{
				prevChangeYawSignTime = (float)num101;
			}
			else if (value is float num102)
			{
				prevChangeYawSignTime = num102;
			}
			else if (value is int num103)
			{
				prevChangeYawSignTime = num103;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num104)) ? ((float)value) : ((float)num104));
			}
			HardLockInputPitchSensitivity = prevChangeYawSignTime;
			break;
		}
		case "HardLockInputYawSensitivityGamepad":
		{
			float prevChangeYawSignTime;
			if (value is double num77)
			{
				prevChangeYawSignTime = (float)num77;
			}
			else if (value is float num78)
			{
				prevChangeYawSignTime = num78;
			}
			else if (value is int num79)
			{
				prevChangeYawSignTime = num79;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num80)) ? ((float)value) : ((float)num80));
			}
			HardLockInputYawSensitivityGamepad = prevChangeYawSignTime;
			break;
		}
		case "HardLockInputPitchSensitivityGamepad":
		{
			float prevChangeYawSignTime;
			if (value is double num5)
			{
				prevChangeYawSignTime = (float)num5;
			}
			else if (value is float num6)
			{
				prevChangeYawSignTime = num6;
			}
			else if (value is int num7)
			{
				prevChangeYawSignTime = num7;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num8)) ? ((float)value) : ((float)num8));
			}
			HardLockInputPitchSensitivityGamepad = prevChangeYawSignTime;
			break;
		}
		case "SoftLockInputYawSensitivity":
		{
			float prevChangeYawSignTime;
			if (value is double num109)
			{
				prevChangeYawSignTime = (float)num109;
			}
			else if (value is float num110)
			{
				prevChangeYawSignTime = num110;
			}
			else if (value is int num111)
			{
				prevChangeYawSignTime = num111;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num112)) ? ((float)value) : ((float)num112));
			}
			SoftLockInputYawSensitivity = prevChangeYawSignTime;
			break;
		}
		case "SoftLockInputPitchSensitivity":
		{
			float prevChangeYawSignTime;
			if (value is double num145)
			{
				prevChangeYawSignTime = (float)num145;
			}
			else if (value is float num146)
			{
				prevChangeYawSignTime = num146;
			}
			else if (value is int num147)
			{
				prevChangeYawSignTime = num147;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num148)) ? ((float)value) : ((float)num148));
			}
			SoftLockInputPitchSensitivity = prevChangeYawSignTime;
			break;
		}
		case "SoftLockInputYawSensitivityGamepad":
		{
			float prevChangeYawSignTime;
			if (value is double num105)
			{
				prevChangeYawSignTime = (float)num105;
			}
			else if (value is float num106)
			{
				prevChangeYawSignTime = num106;
			}
			else if (value is int num107)
			{
				prevChangeYawSignTime = num107;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num108)) ? ((float)value) : ((float)num108));
			}
			SoftLockInputYawSensitivityGamepad = prevChangeYawSignTime;
			break;
		}
		case "SoftLockInputPitchSensitivityGamepad":
		{
			float prevChangeYawSignTime;
			if (value is double num29)
			{
				prevChangeYawSignTime = (float)num29;
			}
			else if (value is float num30)
			{
				prevChangeYawSignTime = num30;
			}
			else if (value is int num31)
			{
				prevChangeYawSignTime = num31;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num32)) ? ((float)value) : ((float)num32));
			}
			SoftLockInputPitchSensitivityGamepad = prevChangeYawSignTime;
			break;
		}
		case "ChangeShowTargetDamping":
		{
			float prevChangeYawSignTime;
			if (value is double num173)
			{
				prevChangeYawSignTime = (float)num173;
			}
			else if (value is float num174)
			{
				prevChangeYawSignTime = num174;
			}
			else if (value is int num175)
			{
				prevChangeYawSignTime = num175;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num176)) ? ((float)value) : ((float)num176));
			}
			ChangeShowTargetDamping = prevChangeYawSignTime;
			break;
		}
		case "ChangeShowTargetAngleCoefficient":
		{
			float prevChangeYawSignTime;
			if (value is double num149)
			{
				prevChangeYawSignTime = (float)num149;
			}
			else if (value is float num150)
			{
				prevChangeYawSignTime = num150;
			}
			else if (value is int num151)
			{
				prevChangeYawSignTime = num151;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num152)) ? ((float)value) : ((float)num152));
			}
			ChangeShowTargetAngleCoefficient = prevChangeYawSignTime;
			break;
		}
		case "ChangeShowTargetDistCoefficient":
		{
			float prevChangeYawSignTime;
			if (value is double num69)
			{
				prevChangeYawSignTime = (float)num69;
			}
			else if (value is float num70)
			{
				prevChangeYawSignTime = num70;
			}
			else if (value is int num71)
			{
				prevChangeYawSignTime = num71;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num72)) ? ((float)value) : ((float)num72));
			}
			ChangeShowTargetDistCoefficient = prevChangeYawSignTime;
			break;
		}
		case "ChangeShowTargetSensitivity":
		{
			float prevChangeYawSignTime;
			if (value is double num37)
			{
				prevChangeYawSignTime = (float)num37;
			}
			else if (value is float num38)
			{
				prevChangeYawSignTime = num38;
			}
			else if (value is int num39)
			{
				prevChangeYawSignTime = num39;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num40)) ? ((float)value) : ((float)num40));
			}
			ChangeShowTargetSensitivity = prevChangeYawSignTime;
			break;
		}
		case "ChangeShowTargetSensitivityGamepad":
		{
			float prevChangeYawSignTime;
			if (value is double num141)
			{
				prevChangeYawSignTime = (float)num141;
			}
			else if (value is float num142)
			{
				prevChangeYawSignTime = num142;
			}
			else if (value is int num143)
			{
				prevChangeYawSignTime = num143;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num144)) ? ((float)value) : ((float)num144));
			}
			ChangeShowTargetSensitivityGamepad = prevChangeYawSignTime;
			break;
		}
		case "RelativeYawHardMax":
		{
			float prevChangeYawSignTime;
			if (value is double num137)
			{
				prevChangeYawSignTime = (float)num137;
			}
			else if (value is float num138)
			{
				prevChangeYawSignTime = num138;
			}
			else if (value is int num139)
			{
				prevChangeYawSignTime = num139;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num140)) ? ((float)value) : ((float)num140));
			}
			RelativeYawHardMax = prevChangeYawSignTime;
			break;
		}
		case "RelativeYawHardMin":
		{
			float prevChangeYawSignTime;
			if (value is double num49)
			{
				prevChangeYawSignTime = (float)num49;
			}
			else if (value is float num50)
			{
				prevChangeYawSignTime = num50;
			}
			else if (value is int num51)
			{
				prevChangeYawSignTime = num51;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num52)) ? ((float)value) : ((float)num52));
			}
			RelativeYawHardMin = prevChangeYawSignTime;
			break;
		}
		case "RelativePitchHardMax":
		{
			float prevChangeYawSignTime;
			if (value is double num9)
			{
				prevChangeYawSignTime = (float)num9;
			}
			else if (value is float num10)
			{
				prevChangeYawSignTime = num10;
			}
			else if (value is int num11)
			{
				prevChangeYawSignTime = num11;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num12)) ? ((float)value) : ((float)num12));
			}
			RelativePitchHardMax = prevChangeYawSignTime;
			break;
		}
		case "RelativePitchHardMin":
		{
			float prevChangeYawSignTime;
			if (value is double num133)
			{
				prevChangeYawSignTime = (float)num133;
			}
			else if (value is float num134)
			{
				prevChangeYawSignTime = num134;
			}
			else if (value is int num135)
			{
				prevChangeYawSignTime = num135;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num136)) ? ((float)value) : ((float)num136));
			}
			RelativePitchHardMin = prevChangeYawSignTime;
			break;
		}
		case "SoftUnlockYawSpeed":
		{
			float prevChangeYawSignTime;
			if (value is double num97)
			{
				prevChangeYawSignTime = (float)num97;
			}
			else if (value is float num98)
			{
				prevChangeYawSignTime = num98;
			}
			else if (value is int num99)
			{
				prevChangeYawSignTime = num99;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num100)) ? ((float)value) : ((float)num100));
			}
			SoftUnlockYawSpeed = prevChangeYawSignTime;
			break;
		}
		case "SoftUnlockPitchSpeed":
		{
			float prevChangeYawSignTime;
			if (value is double num53)
			{
				prevChangeYawSignTime = (float)num53;
			}
			else if (value is float num54)
			{
				prevChangeYawSignTime = num54;
			}
			else if (value is int num55)
			{
				prevChangeYawSignTime = num55;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num56)) ? ((float)value) : ((float)num56));
			}
			SoftUnlockPitchSpeed = prevChangeYawSignTime;
			break;
		}
		case "SoftUnlockInputTime":
		{
			float prevChangeYawSignTime;
			if (value is double num17)
			{
				prevChangeYawSignTime = (float)num17;
			}
			else if (value is float num18)
			{
				prevChangeYawSignTime = num18;
			}
			else if (value is int num19)
			{
				prevChangeYawSignTime = num19;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num20)) ? ((float)value) : ((float)num20));
			}
			SoftUnlockInputTime = prevChangeYawSignTime;
			break;
		}
		case "SoftUnlockInputYawMinSpeed":
		{
			float prevChangeYawSignTime;
			if (value is double num153)
			{
				prevChangeYawSignTime = (float)num153;
			}
			else if (value is float num154)
			{
				prevChangeYawSignTime = num154;
			}
			else if (value is int num155)
			{
				prevChangeYawSignTime = num155;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num156)) ? ((float)value) : ((float)num156));
			}
			SoftUnlockInputYawMinSpeed = prevChangeYawSignTime;
			break;
		}
		case "SoftUnlockInputPitchMinSpeed":
		{
			float prevChangeYawSignTime;
			if (value is double num113)
			{
				prevChangeYawSignTime = (float)num113;
			}
			else if (value is float num114)
			{
				prevChangeYawSignTime = num114;
			}
			else if (value is int num115)
			{
				prevChangeYawSignTime = num115;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num116)) ? ((float)value) : ((float)num116));
			}
			SoftUnlockInputPitchMinSpeed = prevChangeYawSignTime;
			break;
		}
		case "SoftUnlockInputRemainTime":
		{
			double softUnlockInputRemainTime;
			if (value is double num81)
			{
				softUnlockInputRemainTime = num81;
			}
			else if (value is float num82)
			{
				softUnlockInputRemainTime = num82;
			}
			else if (value is int num83)
			{
				softUnlockInputRemainTime = num83;
			}
			else
			{
				softUnlockInputRemainTime = ((!(value is long num84)) ? ((double)value) : ((double)num84));
			}
			SoftUnlockInputRemainTime = softUnlockInputRemainTime;
			break;
		}
		case "ExpectedYawSign":
		{
			float prevChangeYawSignTime;
			if (value is double num41)
			{
				prevChangeYawSignTime = (float)num41;
			}
			else if (value is float num42)
			{
				prevChangeYawSignTime = num42;
			}
			else if (value is int num43)
			{
				prevChangeYawSignTime = num43;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num44)) ? ((float)value) : ((float)num44));
			}
			ExpectedYawSign = prevChangeYawSignTime;
			break;
		}
		case "AddCameraOffsetY":
			AddCameraOffsetY = (float?)value;
			break;
		case "FirstInput":
			FirstInput = (bool)value;
			break;
		case "PrevChangeYawSignTime":
		{
			float prevChangeYawSignTime;
			if (value is double num)
			{
				prevChangeYawSignTime = (float)num;
			}
			else if (value is float num2)
			{
				prevChangeYawSignTime = num2;
			}
			else if (value is int num3)
			{
				prevChangeYawSignTime = num3;
			}
			else
			{
				prevChangeYawSignTime = ((!(value is long num4)) ? ((float)value) : ((float)num4));
			}
			PrevChangeYawSignTime = prevChangeYawSignTime;
			break;
		}
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("RelativeRotationLagYawSpeedMin", RelativeRotationLagYawSpeedMin);
		yield return ("RelativeRotationLagYawSpeedMax", RelativeRotationLagYawSpeedMax);
		yield return ("RelativeRotationLagYawAngleRange", RelativeRotationLagYawAngleRange);
		yield return ("RelativeRotationLagYawCurve", RelativeRotationLagYawCurve);
		yield return ("RelativeRotationLagPitchSpeedMin", RelativeRotationLagPitchSpeedMin);
		yield return ("RelativeRotationLagPitchSpeedMax", RelativeRotationLagPitchSpeedMax);
		yield return ("RelativeRotationLagPitchAngleRange", RelativeRotationLagPitchAngleRange);
		yield return ("RelativeRotationLagPitchCurve", RelativeRotationLagPitchCurve);
		yield return ("RelativeRotationLagRatioMin", RelativeRotationLagRatioMin);
		yield return ("RelativeRotationLagRatioMax", RelativeRotationLagRatioMax);
		yield return ("RelativeRotationLagDistanceRangeMin", RelativeRotationLagDistanceRangeMin);
		yield return ("RelativeRotationLagDistanceRangeMax", RelativeRotationLagDistanceRangeMax);
		yield return ("RelativeRotationLagRatioCurve", RelativeRotationLagRatioCurve);
		yield return ("YawSignAdaptionOn", YawSignAdaptionOn);
		yield return ("YawSignAdaptionThreshold", YawSignAdaptionThreshold);
		yield return ("YawSignAdaptionCooldown", YawSignAdaptionCooldown);
		yield return ("YawSignAdaptionDistanceThreshold", YawSignAdaptionDistanceThreshold);
		yield return ("YawSignAdaptionLockDirection", YawSignAdaptionLockDirection);
		yield return ("RelativeYawSoftMin", RelativeYawSoftMin);
		yield return ("RelativeYawSoftMax", RelativeYawSoftMax);
		yield return ("CameraOffsetSoft", CameraOffsetSoft);
		yield return ("CameraOffset", CameraOffset);
		yield return ("HardLockInputYawSensitivity", HardLockInputYawSensitivity);
		yield return ("HardLockInputPitchSensitivity", HardLockInputPitchSensitivity);
		yield return ("HardLockInputYawSensitivityGamepad", HardLockInputYawSensitivityGamepad);
		yield return ("HardLockInputPitchSensitivityGamepad", HardLockInputPitchSensitivityGamepad);
		yield return ("SoftLockInputYawSensitivity", SoftLockInputYawSensitivity);
		yield return ("SoftLockInputPitchSensitivity", SoftLockInputPitchSensitivity);
		yield return ("SoftLockInputYawSensitivityGamepad", SoftLockInputYawSensitivityGamepad);
		yield return ("SoftLockInputPitchSensitivityGamepad", SoftLockInputPitchSensitivityGamepad);
		yield return ("ChangeShowTargetDamping", ChangeShowTargetDamping);
		yield return ("ChangeShowTargetAngleCoefficient", ChangeShowTargetAngleCoefficient);
		yield return ("ChangeShowTargetDistCoefficient", ChangeShowTargetDistCoefficient);
		yield return ("ChangeShowTargetSensitivity", ChangeShowTargetSensitivity);
		yield return ("ChangeShowTargetSensitivityGamepad", ChangeShowTargetSensitivityGamepad);
		yield return ("RelativeYawHardMax", RelativeYawHardMax);
		yield return ("RelativeYawHardMin", RelativeYawHardMin);
		yield return ("RelativePitchHardMax", RelativePitchHardMax);
		yield return ("RelativePitchHardMin", RelativePitchHardMin);
		yield return ("SoftUnlockYawSpeed", SoftUnlockYawSpeed);
		yield return ("SoftUnlockPitchSpeed", SoftUnlockPitchSpeed);
		yield return ("SoftUnlockInputTime", SoftUnlockInputTime);
		yield return ("SoftUnlockInputYawMinSpeed", SoftUnlockInputYawMinSpeed);
		yield return ("SoftUnlockInputPitchMinSpeed", SoftUnlockInputPitchMinSpeed);
		yield return ("SoftUnlockInputRemainTime", SoftUnlockInputRemainTime);
		yield return ("TmpRotator", TmpRotator);
		yield return ("TargetOffset", TargetOffset);
		yield return ("TargetRotator", TargetRotator);
		yield return ("ExpectedYawSign", ExpectedYawSign);
		yield return ("AddCameraOffsetY", AddCameraOffsetY);
		yield return ("SumYawPitchInput", SumYawPitchInput);
		yield return ("FirstInput", FirstInput);
		yield return ("PrevChangeYawSignTime", PrevChangeYawSignTime);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
