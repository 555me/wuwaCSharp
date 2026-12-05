using System;

namespace CSharpScript.Launcher.Platform.PlatformSdk;

public static class PlatformSdkServerMsgExtensions
{
	public static string ToEnumString(this PlatformSdkServerMsg value)
	{
		return value switch
		{
			PlatformSdkServerMsg.BadHttp => "HttpFail", 
			PlatformSdkServerMsg.PsnAuthFail => "PsnAuthFail", 
			_ => value.ToString(), 
		};
	}

	public static PlatformSdkServerMsg FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 PlatformSdkServerMsg 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out PlatformSdkServerMsg value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = PlatformSdkServerMsg.BadHttp;
			return false;
		}
		if (!(name == "HttpFail"))
		{
			if (name == "PsnAuthFail")
			{
				value = PlatformSdkServerMsg.PsnAuthFail;
				return true;
			}
			value = PlatformSdkServerMsg.BadHttp;
			return false;
		}
		value = PlatformSdkServerMsg.BadHttp;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "HttpFail", "PsnAuthFail" };
	}

	public static PlatformSdkServerMsg[] GetValues()
	{
		return new PlatformSdkServerMsg[2]
		{
			PlatformSdkServerMsg.BadHttp,
			PlatformSdkServerMsg.PsnAuthFail
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "BadHttp", "PsnAuthFail" };
	}
}
