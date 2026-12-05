using System;

namespace CSharpScript.Launcher.Ui.HotFix;

public static class EResourceQualityTierLabelExtensions
{
	public static string ToEnumString(this EResourceQualityTierLabel value)
	{
		return value switch
		{
			EResourceQualityTierLabel.Smooth => "SD", 
			EResourceQualityTierLabel.HD => "HD", 
			EResourceQualityTierLabel.Ultimate => "UHD", 
			_ => value.ToString(), 
		};
	}

	public static EResourceQualityTierLabel FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EResourceQualityTierLabel 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EResourceQualityTierLabel value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EResourceQualityTierLabel.Smooth;
			return false;
		}
		switch (name)
		{
		case "SD":
			value = EResourceQualityTierLabel.Smooth;
			return true;
		case "HD":
			value = EResourceQualityTierLabel.HD;
			return true;
		case "UHD":
			value = EResourceQualityTierLabel.Ultimate;
			return true;
		default:
			value = EResourceQualityTierLabel.Smooth;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "SD", "HD", "UHD" };
	}

	public static EResourceQualityTierLabel[] GetValues()
	{
		return new EResourceQualityTierLabel[3]
		{
			EResourceQualityTierLabel.Smooth,
			EResourceQualityTierLabel.HD,
			EResourceQualityTierLabel.Ultimate
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Smooth", "HD", "Ultimate" };
	}
}
