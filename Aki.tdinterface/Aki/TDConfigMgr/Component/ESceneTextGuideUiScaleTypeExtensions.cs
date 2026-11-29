using System;

namespace Aki.TDConfigMgr.Component;

public static class ESceneTextGuideUiScaleTypeExtensions
{
	public static string ToEnumString(this ESceneTextGuideUiScaleType value)
	{
		return value switch
		{
			ESceneTextGuideUiScaleType.FarBigNearSmall => "FarBigNearSmall", 
			ESceneTextGuideUiScaleType.FarSmallNearBig => "FarSmallNearBig", 
			_ => value.ToString(), 
		};
	}

	public static ESceneTextGuideUiScaleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESceneTextGuideUiScaleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESceneTextGuideUiScaleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESceneTextGuideUiScaleType.FarBigNearSmall;
			return false;
		}
		if (!(name == "FarBigNearSmall"))
		{
			if (name == "FarSmallNearBig")
			{
				value = ESceneTextGuideUiScaleType.FarSmallNearBig;
				return true;
			}
			value = ESceneTextGuideUiScaleType.FarBigNearSmall;
			return false;
		}
		value = ESceneTextGuideUiScaleType.FarBigNearSmall;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "FarBigNearSmall", "FarSmallNearBig" };
	}

	public static ESceneTextGuideUiScaleType[] GetValues()
	{
		return new ESceneTextGuideUiScaleType[2]
		{
			ESceneTextGuideUiScaleType.FarBigNearSmall,
			ESceneTextGuideUiScaleType.FarSmallNearBig
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "FarBigNearSmall", "FarSmallNearBig" };
	}
}
