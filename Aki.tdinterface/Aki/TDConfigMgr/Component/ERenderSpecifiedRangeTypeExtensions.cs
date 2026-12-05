using System;

namespace Aki.TDConfigMgr.Component;

public static class ERenderSpecifiedRangeTypeExtensions
{
	public static string ToEnumString(this ERenderSpecifiedRangeType value)
	{
		return value switch
		{
			ERenderSpecifiedRangeType.FlowerBridge => "FlowerBridge", 
			ERenderSpecifiedRangeType.BookPage => "BookPage", 
			ERenderSpecifiedRangeType.FogBarrier => "FogBarrier", 
			ERenderSpecifiedRangeType.QuantumFollowShooter => "QuantumFollowShooter", 
			ERenderSpecifiedRangeType.BeforeYourEyesSceneReveal => "BeforeYourEyesSceneReveal", 
			_ => value.ToString(), 
		};
	}

	public static ERenderSpecifiedRangeType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERenderSpecifiedRangeType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERenderSpecifiedRangeType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERenderSpecifiedRangeType.FlowerBridge;
			return false;
		}
		switch (name)
		{
		case "FlowerBridge":
			value = ERenderSpecifiedRangeType.FlowerBridge;
			return true;
		case "BookPage":
			value = ERenderSpecifiedRangeType.BookPage;
			return true;
		case "FogBarrier":
			value = ERenderSpecifiedRangeType.FogBarrier;
			return true;
		case "QuantumFollowShooter":
			value = ERenderSpecifiedRangeType.QuantumFollowShooter;
			return true;
		case "BeforeYourEyesSceneReveal":
			value = ERenderSpecifiedRangeType.BeforeYourEyesSceneReveal;
			return true;
		default:
			value = ERenderSpecifiedRangeType.FlowerBridge;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "FlowerBridge", "BookPage", "FogBarrier", "QuantumFollowShooter", "BeforeYourEyesSceneReveal" };
	}

	public static ERenderSpecifiedRangeType[] GetValues()
	{
		return new ERenderSpecifiedRangeType[5]
		{
			ERenderSpecifiedRangeType.FlowerBridge,
			ERenderSpecifiedRangeType.BookPage,
			ERenderSpecifiedRangeType.FogBarrier,
			ERenderSpecifiedRangeType.QuantumFollowShooter,
			ERenderSpecifiedRangeType.BeforeYourEyesSceneReveal
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "FlowerBridge", "BookPage", "FogBarrier", "QuantumFollowShooter", "BeforeYourEyesSceneReveal" };
	}
}
