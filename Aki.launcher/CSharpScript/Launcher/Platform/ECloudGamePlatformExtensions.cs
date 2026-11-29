using System;

namespace CSharpScript.Launcher.Platform;

public static class ECloudGamePlatformExtensions
{
	public static string ToEnumString(this ECloudGamePlatform value)
	{
		return value switch
		{
			ECloudGamePlatform.Android => "Android", 
			ECloudGamePlatform.IOS => "IOS", 
			ECloudGamePlatform.Mac => "Mac", 
			ECloudGamePlatform.Windows => "Windows", 
			_ => value.ToString(), 
		};
	}

	public static ECloudGamePlatform FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECloudGamePlatform 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECloudGamePlatform value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECloudGamePlatform.Android;
			return false;
		}
		switch (name)
		{
		case "Android":
			value = ECloudGamePlatform.Android;
			return true;
		case "IOS":
			value = ECloudGamePlatform.IOS;
			return true;
		case "Mac":
			value = ECloudGamePlatform.Mac;
			return true;
		case "Windows":
			value = ECloudGamePlatform.Windows;
			return true;
		default:
			value = ECloudGamePlatform.Android;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Android", "IOS", "Mac", "Windows" };
	}

	public static ECloudGamePlatform[] GetValues()
	{
		return new ECloudGamePlatform[4]
		{
			ECloudGamePlatform.Android,
			ECloudGamePlatform.IOS,
			ECloudGamePlatform.Mac,
			ECloudGamePlatform.Windows
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Android", "IOS", "Mac", "Windows" };
	}
}
