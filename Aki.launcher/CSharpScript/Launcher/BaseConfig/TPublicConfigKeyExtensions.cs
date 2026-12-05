using System;

namespace CSharpScript.Launcher.BaseConfig;

public static class TPublicConfigKeyExtensions
{
	public static string ToEnumString(this TPublicConfigKey value)
	{
		return value switch
		{
			TPublicConfigKey.AppTag => "AppTag", 
			TPublicConfigKey.CheckEntryTime => "CheckEntryTime", 
			TPublicConfigKey.InternalPrefix => "InternalPrefix", 
			TPublicConfigKey.PushAppId => "PushAppId", 
			TPublicConfigKey.PushAppKey => "PushAppKey", 
			TPublicConfigKey.PushAppSecret => "PushAppSecret", 
			TPublicConfigKey.SdkArea => "SdkArea", 
			TPublicConfigKey.TaptapClientId => "TaptapClientId", 
			TPublicConfigKey.TaptapClientToken => "TaptapClientToken", 
			TPublicConfigKey.TDMAppId => "TDMAppId", 
			TPublicConfigKey.TDMAppKey => "TDMAppKey", 
			TPublicConfigKey.TDMUrl => "TDMUrl", 
			TPublicConfigKey.UrlPath => "UrlPath", 
			TPublicConfigKey.UseSDK => "UseSDK", 
			_ => value.ToString(), 
		};
	}

	public static TPublicConfigKey FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 TPublicConfigKey 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out TPublicConfigKey value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = TPublicConfigKey.AppTag;
			return false;
		}
		switch (name)
		{
		case "AppTag":
			value = TPublicConfigKey.AppTag;
			return true;
		case "CheckEntryTime":
			value = TPublicConfigKey.CheckEntryTime;
			return true;
		case "InternalPrefix":
			value = TPublicConfigKey.InternalPrefix;
			return true;
		case "PushAppId":
			value = TPublicConfigKey.PushAppId;
			return true;
		case "PushAppKey":
			value = TPublicConfigKey.PushAppKey;
			return true;
		case "PushAppSecret":
			value = TPublicConfigKey.PushAppSecret;
			return true;
		case "SdkArea":
			value = TPublicConfigKey.SdkArea;
			return true;
		case "TaptapClientId":
			value = TPublicConfigKey.TaptapClientId;
			return true;
		case "TaptapClientToken":
			value = TPublicConfigKey.TaptapClientToken;
			return true;
		case "TDMAppId":
			value = TPublicConfigKey.TDMAppId;
			return true;
		case "TDMAppKey":
			value = TPublicConfigKey.TDMAppKey;
			return true;
		case "TDMUrl":
			value = TPublicConfigKey.TDMUrl;
			return true;
		case "UrlPath":
			value = TPublicConfigKey.UrlPath;
			return true;
		case "UseSDK":
			value = TPublicConfigKey.UseSDK;
			return true;
		default:
			value = TPublicConfigKey.AppTag;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[14]
		{
			"AppTag", "CheckEntryTime", "InternalPrefix", "PushAppId", "PushAppKey", "PushAppSecret", "SdkArea", "TaptapClientId", "TaptapClientToken", "TDMAppId",
			"TDMAppKey", "TDMUrl", "UrlPath", "UseSDK"
		};
	}

	public static TPublicConfigKey[] GetValues()
	{
		return new TPublicConfigKey[14]
		{
			TPublicConfigKey.AppTag,
			TPublicConfigKey.CheckEntryTime,
			TPublicConfigKey.InternalPrefix,
			TPublicConfigKey.PushAppId,
			TPublicConfigKey.PushAppKey,
			TPublicConfigKey.PushAppSecret,
			TPublicConfigKey.SdkArea,
			TPublicConfigKey.TaptapClientId,
			TPublicConfigKey.TaptapClientToken,
			TPublicConfigKey.TDMAppId,
			TPublicConfigKey.TDMAppKey,
			TPublicConfigKey.TDMUrl,
			TPublicConfigKey.UrlPath,
			TPublicConfigKey.UseSDK
		};
	}

	public static string[] GetNames()
	{
		return new string[14]
		{
			"AppTag", "CheckEntryTime", "InternalPrefix", "PushAppId", "PushAppKey", "PushAppSecret", "SdkArea", "TaptapClientId", "TaptapClientToken", "TDMAppId",
			"TDMAppKey", "TDMUrl", "UrlPath", "UseSDK"
		};
	}
}
