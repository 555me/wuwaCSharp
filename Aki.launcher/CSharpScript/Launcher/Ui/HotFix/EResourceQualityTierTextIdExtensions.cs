using System;

namespace CSharpScript.Launcher.Ui.HotFix;

public static class EResourceQualityTierTextIdExtensions
{
	public static string ToEnumString(this EResourceQualityTierTextId value)
	{
		return value switch
		{
			EResourceQualityTierTextId.Smooth => "ResourceQualityTier_Smooth", 
			EResourceQualityTierTextId.HD => "ResourceQualityTier_HD", 
			EResourceQualityTierTextId.Ultimate => "ResourceQualityTier_Ultimate", 
			_ => value.ToString(), 
		};
	}

	public static EResourceQualityTierTextId FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EResourceQualityTierTextId 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EResourceQualityTierTextId value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EResourceQualityTierTextId.Smooth;
			return false;
		}
		switch (name)
		{
		case "ResourceQualityTier_Smooth":
			value = EResourceQualityTierTextId.Smooth;
			return true;
		case "ResourceQualityTier_HD":
			value = EResourceQualityTierTextId.HD;
			return true;
		case "ResourceQualityTier_Ultimate":
			value = EResourceQualityTierTextId.Ultimate;
			return true;
		default:
			value = EResourceQualityTierTextId.Smooth;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "ResourceQualityTier_Smooth", "ResourceQualityTier_HD", "ResourceQualityTier_Ultimate" };
	}

	public static EResourceQualityTierTextId[] GetValues()
	{
		return new EResourceQualityTierTextId[3]
		{
			EResourceQualityTierTextId.Smooth,
			EResourceQualityTierTextId.HD,
			EResourceQualityTierTextId.Ultimate
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Smooth", "HD", "Ultimate" };
	}
}
