using System;

namespace Aki.TDConfigMgr.Action;

public static class EMpcEffectParamTypeExtensions
{
	public static string ToEnumString(this EMpcEffectParamType value)
	{
		if (value == EMpcEffectParamType.PostProcessVolumeCenterPosition)
		{
			return "PPV_CenterPosition";
		}
		return value.ToString();
	}

	public static EMpcEffectParamType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMpcEffectParamType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMpcEffectParamType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMpcEffectParamType.PostProcessVolumeCenterPosition;
			return false;
		}
		if (name == "PPV_CenterPosition")
		{
			value = EMpcEffectParamType.PostProcessVolumeCenterPosition;
			return true;
		}
		value = EMpcEffectParamType.PostProcessVolumeCenterPosition;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "PPV_CenterPosition" };
	}

	public static EMpcEffectParamType[] GetValues()
	{
		return new EMpcEffectParamType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "PostProcessVolumeCenterPosition" };
	}
}
