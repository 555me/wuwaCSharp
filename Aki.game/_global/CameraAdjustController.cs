using System;
using System.Collections.Generic;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using CSharpScript.Core.Common;
using UnrealEngine;

[GeneratePropertyAccessMethod(true, true, null)]
public class CameraAdjustController(FightCameraLogicComponent camera) : CameraControllerBase(camera), ICanGetConfigMapValue
{
	public float CheckLowAdjustPitchMin;

	public float CheckLowAdjustPitchMax;

	public float CheckTallAdjustPitchMin;

	public float CheckTallAdjustPitchMax;

	public float CheckAdjustNearerRange;

	public float CheckAdjustNearerYawAngleMin;

	public float CheckAdjustNearerYawAngleMax;

	public float CheckAdjustFartherYawAngleMin;

	public float CheckAdjustFartherYawAngleMax;

	public float CheckInScreenMinX;

	public float CheckInScreenMaxX;

	public float CheckInScreenMinY;

	public float CheckInScreenMaxY;

	public float DefaultAdjustFadeTime;

	public CurveBase? DefaultAdjustFadeCurve;

	private bool IsAdjusting;

	private bool IsAdjustedPitch;

	private float AdjustBeginRotatorPitch;

	private float AdjustDesiredRotatorPitch;

	private bool IsAdjustedYaw;

	private float AdjustBeginRotatorYaw;

	private float AdjustDesiredRotatorYaw;

	private float AdjustElapsedTime;

	private readonly Vector TmpTargetOffset = Vector.Create();

	public override string Name()
	{
		return "AdjustController";
	}

	protected override void OnInit()
	{
		SetConfigMap(EFightCameraAdjust.摄像机最小Pitch_目标比角色矮_, "CheckLowAdjustPitchMin");
		SetConfigMap(EFightCameraAdjust.摄像机最大Pitch_目标比角色矮_, "CheckLowAdjustPitchMax");
		SetConfigMap(EFightCameraAdjust.摄像机最小Pitch_目标比角色高_, "CheckTallAdjustPitchMin");
		SetConfigMap(EFightCameraAdjust.摄像机最大Pitch_目标比角色高_, "CheckTallAdjustPitchMax");
		SetConfigMap(EFightCameraAdjust.近距离范围, "CheckAdjustNearerRange");
		SetConfigMap(EFightCameraAdjust.近距离修正最小角度, "CheckAdjustNearerYawAngleMin");
		SetConfigMap(EFightCameraAdjust.近距离修正最大角度, "CheckAdjustNearerYawAngleMax");
		SetConfigMap(EFightCameraAdjust.远距离修正最小角度, "CheckAdjustFartherYawAngleMin");
		SetConfigMap(EFightCameraAdjust.远距离修正最大角度, "CheckAdjustFartherYawAngleMax");
		SetConfigMap(EFightCameraAdjust.检测屏幕内MinX, "CheckInScreenMinX");
		SetConfigMap(EFightCameraAdjust.检测屏幕内MaxX, "CheckInScreenMaxX");
		SetConfigMap(EFightCameraAdjust.检测屏幕内MinY, "CheckInScreenMinY");
		SetConfigMap(EFightCameraAdjust.检测屏幕内MaxY, "CheckInScreenMaxY");
		SetConfigMap(EFightCameraAdjust.技能修正过渡时间, "DefaultAdjustFadeTime");
		SetCurveConfigMap(EFightCameraAdjust.技能修正过渡时间, "DefaultAdjustFadeCurve");
		RegisterPairConfigKey(EFightCameraAdjust.摄像机最小Pitch_目标比角色矮_, EFightCameraAdjust.摄像机最大Pitch_目标比角色矮_);
		RegisterPairConfigKey(EFightCameraAdjust.摄像机最小Pitch_目标比角色高_, EFightCameraAdjust.摄像机最大Pitch_目标比角色高_);
		RegisterPairConfigKey(EFightCameraAdjust.近距离修正最小角度, EFightCameraAdjust.近距离修正最大角度);
		RegisterPairConfigKey(EFightCameraAdjust.远距离修正最小角度, EFightCameraAdjust.远距离修正最大角度);
		RegisterPairConfigKey(EFightCameraAdjust.检测屏幕内MinX, EFightCameraAdjust.检测屏幕内MaxX);
		RegisterPairConfigKey(EFightCameraAdjust.检测屏幕内MinY, EFightCameraAdjust.检测屏幕内MaxY);
	}

	protected override void OnDisable()
	{
		if (IsAdjusting)
		{
			EndAdjust();
		}
	}

	public void ApplyCameraAdjust()
	{
		if (!IsActivate || Camera.TargetEntity == null || !Camera.IsTargetLocationValid)
		{
			return;
		}
		Vector playerLocation = Camera.PlayerLocation;
		Vector targetLocation = Camera.TargetLocation;
		Rotator armRotation = Camera.CurrentCamera.ArmRotation;
		Vector val = Vector.Create();
		armRotation.Vector(val);
		targetLocation.Subtraction(playerLocation, TmpTargetOffset);
		bool flag = !TmpTargetOffset.IsNearlyZero(9.999999747378752E-05) && !val.IsNearlyZero(9.999999747378752E-05);
		double num = TmpTargetOffset.CosineAngle2D(val, 9.999999747378752E-05);
		double num2 = TmpTargetOffset.Size();
		double num3 = ((TmpTargetOffset.Z < 0.0) ? CheckLowAdjustPitchMin : CheckTallAdjustPitchMin);
		double num4 = ((TmpTargetOffset.Z < 0.0) ? CheckLowAdjustPitchMax : CheckTallAdjustPitchMax);
		float num5 = ((num2 < (double)CheckAdjustNearerRange) ? CheckAdjustNearerYawAngleMin : CheckAdjustFartherYawAngleMin);
		float num6 = ((num2 < (double)CheckAdjustNearerRange) ? CheckAdjustNearerYawAngleMax : CheckAdjustFartherYawAngleMax);
		IsAdjustedPitch = (double)armRotation.Pitch < num3 || (double)armRotation.Pitch > num4;
		IsAdjustedYaw = !flag || num > Math.Cos(num5 * ((float)Math.PI / 180f)) || num < Math.Cos(num6 * ((float)Math.PI / 180f));
		bool flag2 = Camera.CheckPositionInScreen(targetLocation, CheckInScreenMinX, CheckInScreenMaxX, CheckInScreenMinY, CheckInScreenMaxY);
		if (flag2 && !IsAdjustedPitch && !IsAdjustedYaw)
		{
			return;
		}
		Camera.CameraAutoController.EnableForce(this);
		IsAdjustedYaw = true;
		IsAdjusting = true;
		AdjustElapsedTime = 0f;
		if (IsAdjustedYaw)
		{
			double num7 = TmpTargetOffset.SineAngle2D(val, 9.999999747378752E-05);
			AdjustBeginRotatorYaw = Camera.CurrentCamera.ArmRotation.Yaw;
			Rotator val2 = Rotator.Create();
			TmpTargetOffset.Rotation((IRotator)(object)val2);
			AdjustDesiredRotatorYaw = val2.Yaw;
			if (num7 > 0.0)
			{
				if (!flag2 || num > Math.Cos(num5 * ((float)Math.PI / 180f)))
				{
					AdjustDesiredRotatorYaw += num5;
				}
				else if (num < Math.Cos(num6 * ((float)Math.PI / 180f)))
				{
					AdjustDesiredRotatorYaw += num6;
				}
				else
				{
					AdjustDesiredRotatorYaw = AdjustBeginRotatorYaw;
				}
			}
			else if (!flag2 || num > Math.Cos(num5 * ((float)Math.PI / 180f)))
			{
				AdjustDesiredRotatorYaw -= num5;
			}
			else if (num < Math.Cos(num6 * ((float)Math.PI / 180f)))
			{
				AdjustDesiredRotatorYaw -= num6;
			}
			else
			{
				AdjustDesiredRotatorYaw = AdjustBeginRotatorYaw;
			}
			if (AdjustBeginRotatorYaw - AdjustDesiredRotatorYaw > 180f)
			{
				AdjustDesiredRotatorYaw += 360f;
			}
			else if (AdjustDesiredRotatorYaw - AdjustBeginRotatorYaw > 180f)
			{
				AdjustDesiredRotatorYaw -= 360f;
			}
		}
		if (IsAdjustedPitch)
		{
			AdjustBeginRotatorPitch = (float)MathUtils.Instance.StandardizingPitch((double)Camera.CurrentCamera.ArmRotation.Pitch);
			AdjustDesiredRotatorPitch = (float)MathUtils.Instance.StandardizingPitch((double)Camera.AdjustPitch(TmpTargetOffset));
		}
	}

	protected override void UpdateInternal(float deltaTime)
	{
	}

	private void EndAdjust()
	{
		Camera.CameraAutoController.DisableForce(this);
		IsAdjusting = false;
		IsAdjustedPitch = false;
		IsAdjustedYaw = false;
	}

	public override string GetConfigMapValue(int key)
	{
		return base.GetConfigMapValue(key);
	}

	public override bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "CheckLowAdjustPitchMin":
			value = CheckLowAdjustPitchMin;
			return true;
		case "CheckLowAdjustPitchMax":
			value = CheckLowAdjustPitchMax;
			return true;
		case "CheckTallAdjustPitchMin":
			value = CheckTallAdjustPitchMin;
			return true;
		case "CheckTallAdjustPitchMax":
			value = CheckTallAdjustPitchMax;
			return true;
		case "CheckAdjustNearerRange":
			value = CheckAdjustNearerRange;
			return true;
		case "CheckAdjustNearerYawAngleMin":
			value = CheckAdjustNearerYawAngleMin;
			return true;
		case "CheckAdjustNearerYawAngleMax":
			value = CheckAdjustNearerYawAngleMax;
			return true;
		case "CheckAdjustFartherYawAngleMin":
			value = CheckAdjustFartherYawAngleMin;
			return true;
		case "CheckAdjustFartherYawAngleMax":
			value = CheckAdjustFartherYawAngleMax;
			return true;
		case "CheckInScreenMinX":
			value = CheckInScreenMinX;
			return true;
		case "CheckInScreenMaxX":
			value = CheckInScreenMaxX;
			return true;
		case "CheckInScreenMinY":
			value = CheckInScreenMinY;
			return true;
		case "CheckInScreenMaxY":
			value = CheckInScreenMaxY;
			return true;
		case "DefaultAdjustFadeTime":
			value = DefaultAdjustFadeTime;
			return true;
		case "DefaultAdjustFadeCurve":
			value = DefaultAdjustFadeCurve;
			return true;
		case "IsAdjusting":
			value = IsAdjusting;
			return true;
		case "IsAdjustedPitch":
			value = IsAdjustedPitch;
			return true;
		case "AdjustBeginRotatorPitch":
			value = AdjustBeginRotatorPitch;
			return true;
		case "AdjustDesiredRotatorPitch":
			value = AdjustDesiredRotatorPitch;
			return true;
		case "IsAdjustedYaw":
			value = IsAdjustedYaw;
			return true;
		case "AdjustBeginRotatorYaw":
			value = AdjustBeginRotatorYaw;
			return true;
		case "AdjustDesiredRotatorYaw":
			value = AdjustDesiredRotatorYaw;
			return true;
		case "AdjustElapsedTime":
			value = AdjustElapsedTime;
			return true;
		case "TmpTargetOffset":
			value = TmpTargetOffset;
			return true;
		default:
			return base.TryGetMember(key, out value);
		}
	}

	public override void SetMember(string key, object value)
	{
		//IL_0993: Unknown result type (might be due to invalid IL or missing references)
		//IL_099d: Expected Obj, but got Unknown
		switch (key)
		{
		case "CheckLowAdjustPitchMin":
		{
			float adjustElapsedTime;
			if (value is double num33)
			{
				adjustElapsedTime = (float)num33;
			}
			else if (value is float num34)
			{
				adjustElapsedTime = num34;
			}
			else if (value is int num35)
			{
				adjustElapsedTime = num35;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num36)) ? ((float)value) : ((float)num36));
			}
			CheckLowAdjustPitchMin = adjustElapsedTime;
			break;
		}
		case "CheckLowAdjustPitchMax":
		{
			float adjustElapsedTime;
			if (value is double num13)
			{
				adjustElapsedTime = (float)num13;
			}
			else if (value is float num14)
			{
				adjustElapsedTime = num14;
			}
			else if (value is int num15)
			{
				adjustElapsedTime = num15;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num16)) ? ((float)value) : ((float)num16));
			}
			CheckLowAdjustPitchMax = adjustElapsedTime;
			break;
		}
		case "CheckTallAdjustPitchMin":
		{
			float adjustElapsedTime;
			if (value is double num17)
			{
				adjustElapsedTime = (float)num17;
			}
			else if (value is float num18)
			{
				adjustElapsedTime = num18;
			}
			else if (value is int num19)
			{
				adjustElapsedTime = num19;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num20)) ? ((float)value) : ((float)num20));
			}
			CheckTallAdjustPitchMin = adjustElapsedTime;
			break;
		}
		case "CheckTallAdjustPitchMax":
		{
			float adjustElapsedTime;
			if (value is double num73)
			{
				adjustElapsedTime = (float)num73;
			}
			else if (value is float num74)
			{
				adjustElapsedTime = num74;
			}
			else if (value is int num75)
			{
				adjustElapsedTime = num75;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num76)) ? ((float)value) : ((float)num76));
			}
			CheckTallAdjustPitchMax = adjustElapsedTime;
			break;
		}
		case "CheckAdjustNearerRange":
		{
			float adjustElapsedTime;
			if (value is double num49)
			{
				adjustElapsedTime = (float)num49;
			}
			else if (value is float num50)
			{
				adjustElapsedTime = num50;
			}
			else if (value is int num51)
			{
				adjustElapsedTime = num51;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num52)) ? ((float)value) : ((float)num52));
			}
			CheckAdjustNearerRange = adjustElapsedTime;
			break;
		}
		case "CheckAdjustNearerYawAngleMin":
		{
			float adjustElapsedTime;
			if (value is double num69)
			{
				adjustElapsedTime = (float)num69;
			}
			else if (value is float num70)
			{
				adjustElapsedTime = num70;
			}
			else if (value is int num71)
			{
				adjustElapsedTime = num71;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num72)) ? ((float)value) : ((float)num72));
			}
			CheckAdjustNearerYawAngleMin = adjustElapsedTime;
			break;
		}
		case "CheckAdjustNearerYawAngleMax":
		{
			float adjustElapsedTime;
			if (value is double num45)
			{
				adjustElapsedTime = (float)num45;
			}
			else if (value is float num46)
			{
				adjustElapsedTime = num46;
			}
			else if (value is int num47)
			{
				adjustElapsedTime = num47;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num48)) ? ((float)value) : ((float)num48));
			}
			CheckAdjustNearerYawAngleMax = adjustElapsedTime;
			break;
		}
		case "CheckAdjustFartherYawAngleMin":
		{
			float adjustElapsedTime;
			if (value is double num53)
			{
				adjustElapsedTime = (float)num53;
			}
			else if (value is float num54)
			{
				adjustElapsedTime = num54;
			}
			else if (value is int num55)
			{
				adjustElapsedTime = num55;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num56)) ? ((float)value) : ((float)num56));
			}
			CheckAdjustFartherYawAngleMin = adjustElapsedTime;
			break;
		}
		case "CheckAdjustFartherYawAngleMax":
		{
			float adjustElapsedTime;
			if (value is double num9)
			{
				adjustElapsedTime = (float)num9;
			}
			else if (value is float num10)
			{
				adjustElapsedTime = num10;
			}
			else if (value is int num11)
			{
				adjustElapsedTime = num11;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num12)) ? ((float)value) : ((float)num12));
			}
			CheckAdjustFartherYawAngleMax = adjustElapsedTime;
			break;
		}
		case "CheckInScreenMinX":
		{
			float adjustElapsedTime;
			if (value is double num25)
			{
				adjustElapsedTime = (float)num25;
			}
			else if (value is float num26)
			{
				adjustElapsedTime = num26;
			}
			else if (value is int num27)
			{
				adjustElapsedTime = num27;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num28)) ? ((float)value) : ((float)num28));
			}
			CheckInScreenMinX = adjustElapsedTime;
			break;
		}
		case "CheckInScreenMaxX":
		{
			float adjustElapsedTime;
			if (value is double num61)
			{
				adjustElapsedTime = (float)num61;
			}
			else if (value is float num62)
			{
				adjustElapsedTime = num62;
			}
			else if (value is int num63)
			{
				adjustElapsedTime = num63;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num64)) ? ((float)value) : ((float)num64));
			}
			CheckInScreenMaxX = adjustElapsedTime;
			break;
		}
		case "CheckInScreenMinY":
		{
			float adjustElapsedTime;
			if (value is double num57)
			{
				adjustElapsedTime = (float)num57;
			}
			else if (value is float num58)
			{
				adjustElapsedTime = num58;
			}
			else if (value is int num59)
			{
				adjustElapsedTime = num59;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num60)) ? ((float)value) : ((float)num60));
			}
			CheckInScreenMinY = adjustElapsedTime;
			break;
		}
		case "CheckInScreenMaxY":
		{
			float adjustElapsedTime;
			if (value is double num5)
			{
				adjustElapsedTime = (float)num5;
			}
			else if (value is float num6)
			{
				adjustElapsedTime = num6;
			}
			else if (value is int num7)
			{
				adjustElapsedTime = num7;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num8)) ? ((float)value) : ((float)num8));
			}
			CheckInScreenMaxY = adjustElapsedTime;
			break;
		}
		case "DefaultAdjustFadeTime":
		{
			float adjustElapsedTime;
			if (value is double num41)
			{
				adjustElapsedTime = (float)num41;
			}
			else if (value is float num42)
			{
				adjustElapsedTime = num42;
			}
			else if (value is int num43)
			{
				adjustElapsedTime = num43;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num44)) ? ((float)value) : ((float)num44));
			}
			DefaultAdjustFadeTime = adjustElapsedTime;
			break;
		}
		case "DefaultAdjustFadeCurve":
			DefaultAdjustFadeCurve = (CurveBase)value;
			break;
		case "IsAdjusting":
			IsAdjusting = (bool)value;
			break;
		case "IsAdjustedPitch":
			IsAdjustedPitch = (bool)value;
			break;
		case "AdjustBeginRotatorPitch":
		{
			float adjustElapsedTime;
			if (value is double num21)
			{
				adjustElapsedTime = (float)num21;
			}
			else if (value is float num22)
			{
				adjustElapsedTime = num22;
			}
			else if (value is int num23)
			{
				adjustElapsedTime = num23;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num24)) ? ((float)value) : ((float)num24));
			}
			AdjustBeginRotatorPitch = adjustElapsedTime;
			break;
		}
		case "AdjustDesiredRotatorPitch":
		{
			float adjustElapsedTime;
			if (value is double num29)
			{
				adjustElapsedTime = (float)num29;
			}
			else if (value is float num30)
			{
				adjustElapsedTime = num30;
			}
			else if (value is int num31)
			{
				adjustElapsedTime = num31;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num32)) ? ((float)value) : ((float)num32));
			}
			AdjustDesiredRotatorPitch = adjustElapsedTime;
			break;
		}
		case "IsAdjustedYaw":
			IsAdjustedYaw = (bool)value;
			break;
		case "AdjustBeginRotatorYaw":
		{
			float adjustElapsedTime;
			if (value is double num65)
			{
				adjustElapsedTime = (float)num65;
			}
			else if (value is float num66)
			{
				adjustElapsedTime = num66;
			}
			else if (value is int num67)
			{
				adjustElapsedTime = num67;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num68)) ? ((float)value) : ((float)num68));
			}
			AdjustBeginRotatorYaw = adjustElapsedTime;
			break;
		}
		case "AdjustDesiredRotatorYaw":
		{
			float adjustElapsedTime;
			if (value is double num37)
			{
				adjustElapsedTime = (float)num37;
			}
			else if (value is float num38)
			{
				adjustElapsedTime = num38;
			}
			else if (value is int num39)
			{
				adjustElapsedTime = num39;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num40)) ? ((float)value) : ((float)num40));
			}
			AdjustDesiredRotatorYaw = adjustElapsedTime;
			break;
		}
		case "AdjustElapsedTime":
		{
			float adjustElapsedTime;
			if (value is double num)
			{
				adjustElapsedTime = (float)num;
			}
			else if (value is float num2)
			{
				adjustElapsedTime = num2;
			}
			else if (value is int num3)
			{
				adjustElapsedTime = num3;
			}
			else
			{
				adjustElapsedTime = ((!(value is long num4)) ? ((float)value) : ((float)num4));
			}
			AdjustElapsedTime = adjustElapsedTime;
			break;
		}
		default:
			base.SetMember(key, value);
			break;
		}
	}

	public override IEnumerable<(string, object)> MemberIter()
	{
		yield return ("CheckLowAdjustPitchMin", CheckLowAdjustPitchMin);
		yield return ("CheckLowAdjustPitchMax", CheckLowAdjustPitchMax);
		yield return ("CheckTallAdjustPitchMin", CheckTallAdjustPitchMin);
		yield return ("CheckTallAdjustPitchMax", CheckTallAdjustPitchMax);
		yield return ("CheckAdjustNearerRange", CheckAdjustNearerRange);
		yield return ("CheckAdjustNearerYawAngleMin", CheckAdjustNearerYawAngleMin);
		yield return ("CheckAdjustNearerYawAngleMax", CheckAdjustNearerYawAngleMax);
		yield return ("CheckAdjustFartherYawAngleMin", CheckAdjustFartherYawAngleMin);
		yield return ("CheckAdjustFartherYawAngleMax", CheckAdjustFartherYawAngleMax);
		yield return ("CheckInScreenMinX", CheckInScreenMinX);
		yield return ("CheckInScreenMaxX", CheckInScreenMaxX);
		yield return ("CheckInScreenMinY", CheckInScreenMinY);
		yield return ("CheckInScreenMaxY", CheckInScreenMaxY);
		yield return ("DefaultAdjustFadeTime", DefaultAdjustFadeTime);
		yield return ("DefaultAdjustFadeCurve", DefaultAdjustFadeCurve);
		yield return ("IsAdjusting", IsAdjusting);
		yield return ("IsAdjustedPitch", IsAdjustedPitch);
		yield return ("AdjustBeginRotatorPitch", AdjustBeginRotatorPitch);
		yield return ("AdjustDesiredRotatorPitch", AdjustDesiredRotatorPitch);
		yield return ("IsAdjustedYaw", IsAdjustedYaw);
		yield return ("AdjustBeginRotatorYaw", AdjustBeginRotatorYaw);
		yield return ("AdjustDesiredRotatorYaw", AdjustDesiredRotatorYaw);
		yield return ("AdjustElapsedTime", AdjustElapsedTime);
		yield return ("TmpTargetOffset", TmpTargetOffset);
		foreach (var item in base.MemberIter())
		{
			yield return item;
		}
	}
}
