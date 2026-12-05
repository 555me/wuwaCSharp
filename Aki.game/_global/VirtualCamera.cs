using System.Collections.Generic;
using CSharpScript.Core.Common;

[GeneratePropertyAccessMethod(true, true, null)]
public class VirtualCamera : IClear
{
	public Vector ArmOffset = Vector.Create();

	public float ArmLength;

	public float MinArmLength;

	public float MaxArmLength;

	public float YawLimitMin;

	public float YawLimitMax;

	public float PitchLimitMin;

	public float PitchLimitMax;

	public float LookDownOffsetZ;

	public float LookUpOffsetZ;

	public Vector CameraOffset = Vector.Create();

	public float Fov;

	public bool EnableDynamicFov;

	public float DynamicFov;

	public float DynamicFovMin;

	public float DynamicFovMax;

	public float DynamicFovParamMin;

	public float DynamicFovParamMax;

	public float DynamicFovLerpSpeed;

	public Vector ArmLocation = Vector.Create();

	public Rotator ArmRotation = Rotator.Create();

	public float ZoomModifier = 1f;

	public float WorldYawMin;

	public float WorldYawMax;

	public float WorldRollMin;

	public float WorldRollMax;

	public float CameraOffsetFloatUpMin;

	public float CameraOffsetFloatUpMax;

	public float CharAddArmLength;

	public float CharAddZ;

	public bool ClearObject()
	{
		return true;
	}

	public virtual bool TryGetMember(string key, out object value)
	{
		switch (key)
		{
		case "ArmOffset":
			value = ArmOffset;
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
		case "YawLimitMin":
			value = YawLimitMin;
			return true;
		case "YawLimitMax":
			value = YawLimitMax;
			return true;
		case "PitchLimitMin":
			value = PitchLimitMin;
			return true;
		case "PitchLimitMax":
			value = PitchLimitMax;
			return true;
		case "LookDownOffsetZ":
			value = LookDownOffsetZ;
			return true;
		case "LookUpOffsetZ":
			value = LookUpOffsetZ;
			return true;
		case "CameraOffset":
			value = CameraOffset;
			return true;
		case "Fov":
			value = Fov;
			return true;
		case "EnableDynamicFov":
			value = EnableDynamicFov;
			return true;
		case "DynamicFov":
			value = DynamicFov;
			return true;
		case "DynamicFovMin":
			value = DynamicFovMin;
			return true;
		case "DynamicFovMax":
			value = DynamicFovMax;
			return true;
		case "DynamicFovParamMin":
			value = DynamicFovParamMin;
			return true;
		case "DynamicFovParamMax":
			value = DynamicFovParamMax;
			return true;
		case "DynamicFovLerpSpeed":
			value = DynamicFovLerpSpeed;
			return true;
		case "ArmLocation":
			value = ArmLocation;
			return true;
		case "ArmRotation":
			value = ArmRotation;
			return true;
		case "ZoomModifier":
			value = ZoomModifier;
			return true;
		case "WorldYawMin":
			value = WorldYawMin;
			return true;
		case "WorldYawMax":
			value = WorldYawMax;
			return true;
		case "WorldRollMin":
			value = WorldRollMin;
			return true;
		case "WorldRollMax":
			value = WorldRollMax;
			return true;
		case "CameraOffsetFloatUpMin":
			value = CameraOffsetFloatUpMin;
			return true;
		case "CameraOffsetFloatUpMax":
			value = CameraOffsetFloatUpMax;
			return true;
		case "CharAddArmLength":
			value = CharAddArmLength;
			return true;
		case "CharAddZ":
			value = CharAddZ;
			return true;
		default:
			value = null;
			return false;
		}
	}

	public virtual void SetMember(string key, object value)
	{
		//IL_07f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0801: Expected Obj, but got Unknown
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Expected Obj, but got Unknown
		//IL_0b51: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b5b: Expected Obj, but got Unknown
		//IL_0b44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4e: Expected Obj, but got Unknown
		switch (key)
		{
		case "ArmOffset":
			ArmOffset = (Vector)value;
			break;
		case "ArmLength":
		{
			float charAddZ;
			if (value is double num25)
			{
				charAddZ = (float)num25;
			}
			else if (value is float num26)
			{
				charAddZ = num26;
			}
			else if (value is int num27)
			{
				charAddZ = num27;
			}
			else
			{
				charAddZ = ((!(value is long num28)) ? ((float)value) : ((float)num28));
			}
			ArmLength = charAddZ;
			break;
		}
		case "MinArmLength":
		{
			float charAddZ;
			if (value is double num85)
			{
				charAddZ = (float)num85;
			}
			else if (value is float num86)
			{
				charAddZ = num86;
			}
			else if (value is int num87)
			{
				charAddZ = num87;
			}
			else
			{
				charAddZ = ((!(value is long num88)) ? ((float)value) : ((float)num88));
			}
			MinArmLength = charAddZ;
			break;
		}
		case "MaxArmLength":
		{
			float charAddZ;
			if (value is double num97)
			{
				charAddZ = (float)num97;
			}
			else if (value is float num98)
			{
				charAddZ = num98;
			}
			else if (value is int num99)
			{
				charAddZ = num99;
			}
			else
			{
				charAddZ = ((!(value is long num100)) ? ((float)value) : ((float)num100));
			}
			MaxArmLength = charAddZ;
			break;
		}
		case "YawLimitMin":
		{
			float charAddZ;
			if (value is double num65)
			{
				charAddZ = (float)num65;
			}
			else if (value is float num66)
			{
				charAddZ = num66;
			}
			else if (value is int num67)
			{
				charAddZ = num67;
			}
			else
			{
				charAddZ = ((!(value is long num68)) ? ((float)value) : ((float)num68));
			}
			YawLimitMin = charAddZ;
			break;
		}
		case "YawLimitMax":
		{
			float charAddZ;
			if (value is double num93)
			{
				charAddZ = (float)num93;
			}
			else if (value is float num94)
			{
				charAddZ = num94;
			}
			else if (value is int num95)
			{
				charAddZ = num95;
			}
			else
			{
				charAddZ = ((!(value is long num96)) ? ((float)value) : ((float)num96));
			}
			YawLimitMax = charAddZ;
			break;
		}
		case "PitchLimitMin":
		{
			float charAddZ;
			if (value is double num53)
			{
				charAddZ = (float)num53;
			}
			else if (value is float num54)
			{
				charAddZ = num54;
			}
			else if (value is int num55)
			{
				charAddZ = num55;
			}
			else
			{
				charAddZ = ((!(value is long num56)) ? ((float)value) : ((float)num56));
			}
			PitchLimitMin = charAddZ;
			break;
		}
		case "PitchLimitMax":
		{
			float charAddZ;
			if (value is double num17)
			{
				charAddZ = (float)num17;
			}
			else if (value is float num18)
			{
				charAddZ = num18;
			}
			else if (value is int num19)
			{
				charAddZ = num19;
			}
			else
			{
				charAddZ = ((!(value is long num20)) ? ((float)value) : ((float)num20));
			}
			PitchLimitMax = charAddZ;
			break;
		}
		case "LookDownOffsetZ":
		{
			float charAddZ;
			if (value is double num57)
			{
				charAddZ = (float)num57;
			}
			else if (value is float num58)
			{
				charAddZ = num58;
			}
			else if (value is int num59)
			{
				charAddZ = num59;
			}
			else
			{
				charAddZ = ((!(value is long num60)) ? ((float)value) : ((float)num60));
			}
			LookDownOffsetZ = charAddZ;
			break;
		}
		case "LookUpOffsetZ":
		{
			float charAddZ;
			if (value is double num61)
			{
				charAddZ = (float)num61;
			}
			else if (value is float num62)
			{
				charAddZ = num62;
			}
			else if (value is int num63)
			{
				charAddZ = num63;
			}
			else
			{
				charAddZ = ((!(value is long num64)) ? ((float)value) : ((float)num64));
			}
			LookUpOffsetZ = charAddZ;
			break;
		}
		case "CameraOffset":
			CameraOffset = (Vector)value;
			break;
		case "Fov":
		{
			float charAddZ;
			if (value is double num9)
			{
				charAddZ = (float)num9;
			}
			else if (value is float num10)
			{
				charAddZ = num10;
			}
			else if (value is int num11)
			{
				charAddZ = num11;
			}
			else
			{
				charAddZ = ((!(value is long num12)) ? ((float)value) : ((float)num12));
			}
			Fov = charAddZ;
			break;
		}
		case "EnableDynamicFov":
			EnableDynamicFov = (bool)value;
			break;
		case "DynamicFov":
		{
			float charAddZ;
			if (value is double num21)
			{
				charAddZ = (float)num21;
			}
			else if (value is float num22)
			{
				charAddZ = num22;
			}
			else if (value is int num23)
			{
				charAddZ = num23;
			}
			else
			{
				charAddZ = ((!(value is long num24)) ? ((float)value) : ((float)num24));
			}
			DynamicFov = charAddZ;
			break;
		}
		case "DynamicFovMin":
		{
			float charAddZ;
			if (value is double num81)
			{
				charAddZ = (float)num81;
			}
			else if (value is float num82)
			{
				charAddZ = num82;
			}
			else if (value is int num83)
			{
				charAddZ = num83;
			}
			else
			{
				charAddZ = ((!(value is long num84)) ? ((float)value) : ((float)num84));
			}
			DynamicFovMin = charAddZ;
			break;
		}
		case "DynamicFovMax":
		{
			float charAddZ;
			if (value is double num5)
			{
				charAddZ = (float)num5;
			}
			else if (value is float num6)
			{
				charAddZ = num6;
			}
			else if (value is int num7)
			{
				charAddZ = num7;
			}
			else
			{
				charAddZ = ((!(value is long num8)) ? ((float)value) : ((float)num8));
			}
			DynamicFovMax = charAddZ;
			break;
		}
		case "DynamicFovParamMin":
		{
			float charAddZ;
			if (value is double num49)
			{
				charAddZ = (float)num49;
			}
			else if (value is float num50)
			{
				charAddZ = num50;
			}
			else if (value is int num51)
			{
				charAddZ = num51;
			}
			else
			{
				charAddZ = ((!(value is long num52)) ? ((float)value) : ((float)num52));
			}
			DynamicFovParamMin = charAddZ;
			break;
		}
		case "DynamicFovParamMax":
		{
			float charAddZ;
			if (value is double num77)
			{
				charAddZ = (float)num77;
			}
			else if (value is float num78)
			{
				charAddZ = num78;
			}
			else if (value is int num79)
			{
				charAddZ = num79;
			}
			else
			{
				charAddZ = ((!(value is long num80)) ? ((float)value) : ((float)num80));
			}
			DynamicFovParamMax = charAddZ;
			break;
		}
		case "DynamicFovLerpSpeed":
		{
			float charAddZ;
			if (value is double num45)
			{
				charAddZ = (float)num45;
			}
			else if (value is float num46)
			{
				charAddZ = num46;
			}
			else if (value is int num47)
			{
				charAddZ = num47;
			}
			else
			{
				charAddZ = ((!(value is long num48)) ? ((float)value) : ((float)num48));
			}
			DynamicFovLerpSpeed = charAddZ;
			break;
		}
		case "ArmLocation":
			ArmLocation = (Vector)value;
			break;
		case "ArmRotation":
			ArmRotation = (Rotator)value;
			break;
		case "ZoomModifier":
		{
			float charAddZ;
			if (value is double num89)
			{
				charAddZ = (float)num89;
			}
			else if (value is float num90)
			{
				charAddZ = num90;
			}
			else if (value is int num91)
			{
				charAddZ = num91;
			}
			else
			{
				charAddZ = ((!(value is long num92)) ? ((float)value) : ((float)num92));
			}
			ZoomModifier = charAddZ;
			break;
		}
		case "WorldYawMin":
		{
			float charAddZ;
			if (value is double num41)
			{
				charAddZ = (float)num41;
			}
			else if (value is float num42)
			{
				charAddZ = num42;
			}
			else if (value is int num43)
			{
				charAddZ = num43;
			}
			else
			{
				charAddZ = ((!(value is long num44)) ? ((float)value) : ((float)num44));
			}
			WorldYawMin = charAddZ;
			break;
		}
		case "WorldYawMax":
		{
			float charAddZ;
			if (value is double num13)
			{
				charAddZ = (float)num13;
			}
			else if (value is float num14)
			{
				charAddZ = num14;
			}
			else if (value is int num15)
			{
				charAddZ = num15;
			}
			else
			{
				charAddZ = ((!(value is long num16)) ? ((float)value) : ((float)num16));
			}
			WorldYawMax = charAddZ;
			break;
		}
		case "WorldRollMin":
		{
			float charAddZ;
			if (value is double num73)
			{
				charAddZ = (float)num73;
			}
			else if (value is float num74)
			{
				charAddZ = num74;
			}
			else if (value is int num75)
			{
				charAddZ = num75;
			}
			else
			{
				charAddZ = ((!(value is long num76)) ? ((float)value) : ((float)num76));
			}
			WorldRollMin = charAddZ;
			break;
		}
		case "WorldRollMax":
		{
			float charAddZ;
			if (value is double num37)
			{
				charAddZ = (float)num37;
			}
			else if (value is float num38)
			{
				charAddZ = num38;
			}
			else if (value is int num39)
			{
				charAddZ = num39;
			}
			else
			{
				charAddZ = ((!(value is long num40)) ? ((float)value) : ((float)num40));
			}
			WorldRollMax = charAddZ;
			break;
		}
		case "CameraOffsetFloatUpMin":
		{
			float charAddZ;
			if (value is double num29)
			{
				charAddZ = (float)num29;
			}
			else if (value is float num30)
			{
				charAddZ = num30;
			}
			else if (value is int num31)
			{
				charAddZ = num31;
			}
			else
			{
				charAddZ = ((!(value is long num32)) ? ((float)value) : ((float)num32));
			}
			CameraOffsetFloatUpMin = charAddZ;
			break;
		}
		case "CameraOffsetFloatUpMax":
		{
			float charAddZ;
			if (value is double num69)
			{
				charAddZ = (float)num69;
			}
			else if (value is float num70)
			{
				charAddZ = num70;
			}
			else if (value is int num71)
			{
				charAddZ = num71;
			}
			else
			{
				charAddZ = ((!(value is long num72)) ? ((float)value) : ((float)num72));
			}
			CameraOffsetFloatUpMax = charAddZ;
			break;
		}
		case "CharAddArmLength":
		{
			float charAddZ;
			if (value is double num33)
			{
				charAddZ = (float)num33;
			}
			else if (value is float num34)
			{
				charAddZ = num34;
			}
			else if (value is int num35)
			{
				charAddZ = num35;
			}
			else
			{
				charAddZ = ((!(value is long num36)) ? ((float)value) : ((float)num36));
			}
			CharAddArmLength = charAddZ;
			break;
		}
		case "CharAddZ":
		{
			float charAddZ;
			if (value is double num)
			{
				charAddZ = (float)num;
			}
			else if (value is float num2)
			{
				charAddZ = num2;
			}
			else if (value is int num3)
			{
				charAddZ = num3;
			}
			else
			{
				charAddZ = ((!(value is long num4)) ? ((float)value) : ((float)num4));
			}
			CharAddZ = charAddZ;
			break;
		}
		default:
			throw new KeyNotFoundException("设置VirtualCamera成员属性失败" + key + ")");
		}
	}

	public virtual IEnumerable<(string, object)> MemberIter()
	{
		yield return ("ArmOffset", ArmOffset);
		yield return ("ArmLength", ArmLength);
		yield return ("MinArmLength", MinArmLength);
		yield return ("MaxArmLength", MaxArmLength);
		yield return ("YawLimitMin", YawLimitMin);
		yield return ("YawLimitMax", YawLimitMax);
		yield return ("PitchLimitMin", PitchLimitMin);
		yield return ("PitchLimitMax", PitchLimitMax);
		yield return ("LookDownOffsetZ", LookDownOffsetZ);
		yield return ("LookUpOffsetZ", LookUpOffsetZ);
		yield return ("CameraOffset", CameraOffset);
		yield return ("Fov", Fov);
		yield return ("EnableDynamicFov", EnableDynamicFov);
		yield return ("DynamicFov", DynamicFov);
		yield return ("DynamicFovMin", DynamicFovMin);
		yield return ("DynamicFovMax", DynamicFovMax);
		yield return ("DynamicFovParamMin", DynamicFovParamMin);
		yield return ("DynamicFovParamMax", DynamicFovParamMax);
		yield return ("DynamicFovLerpSpeed", DynamicFovLerpSpeed);
		yield return ("ArmLocation", ArmLocation);
		yield return ("ArmRotation", ArmRotation);
		yield return ("ZoomModifier", ZoomModifier);
		yield return ("WorldYawMin", WorldYawMin);
		yield return ("WorldYawMax", WorldYawMax);
		yield return ("WorldRollMin", WorldRollMin);
		yield return ("WorldRollMax", WorldRollMax);
		yield return ("CameraOffsetFloatUpMin", CameraOffsetFloatUpMin);
		yield return ("CameraOffsetFloatUpMax", CameraOffsetFloatUpMax);
		yield return ("CharAddArmLength", CharAddArmLength);
		yield return ("CharAddZ", CharAddZ);
	}
}
