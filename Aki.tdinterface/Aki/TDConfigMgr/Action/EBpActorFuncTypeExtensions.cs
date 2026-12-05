using System;

namespace Aki.TDConfigMgr.Action;

public static class EBpActorFuncTypeExtensions
{
	public static string ToEnumString(this EBpActorFuncType value)
	{
		return value switch
		{
			EBpActorFuncType.CarPaintChange => "CarPaintChange", 
			EBpActorFuncType.BrokenBridgeEffectInMobile => "BrokenBridgeEffectInMobile", 
			_ => value.ToString(), 
		};
	}

	public static EBpActorFuncType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBpActorFuncType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBpActorFuncType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBpActorFuncType.CarPaintChange;
			return false;
		}
		if (!(name == "CarPaintChange"))
		{
			if (name == "BrokenBridgeEffectInMobile")
			{
				value = EBpActorFuncType.BrokenBridgeEffectInMobile;
				return true;
			}
			value = EBpActorFuncType.CarPaintChange;
			return false;
		}
		value = EBpActorFuncType.CarPaintChange;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "CarPaintChange", "BrokenBridgeEffectInMobile" };
	}

	public static EBpActorFuncType[] GetValues()
	{
		return new EBpActorFuncType[2]
		{
			EBpActorFuncType.CarPaintChange,
			EBpActorFuncType.BrokenBridgeEffectInMobile
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "CarPaintChange", "BrokenBridgeEffectInMobile" };
	}
}
