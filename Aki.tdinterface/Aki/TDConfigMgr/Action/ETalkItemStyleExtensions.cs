using System;

namespace Aki.TDConfigMgr.Action;

public static class ETalkItemStyleExtensions
{
	public static string ToEnumString(this ETalkItemStyle value)
	{
		return value switch
		{
			ETalkItemStyle.InnerVoice => "InnerVoice", 
			ETalkItemStyle.PhoneSendError => "PhoneSendError", 
			ETalkItemStyle.SceneUiSubtitle => "SceneUiSubtitle", 
			_ => value.ToString(), 
		};
	}

	public static ETalkItemStyle FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETalkItemStyle 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETalkItemStyle value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETalkItemStyle.InnerVoice;
			return false;
		}
		switch (name)
		{
		case "InnerVoice":
			value = ETalkItemStyle.InnerVoice;
			return true;
		case "PhoneSendError":
			value = ETalkItemStyle.PhoneSendError;
			return true;
		case "SceneUiSubtitle":
			value = ETalkItemStyle.SceneUiSubtitle;
			return true;
		default:
			value = ETalkItemStyle.InnerVoice;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "InnerVoice", "PhoneSendError", "SceneUiSubtitle" };
	}

	public static ETalkItemStyle[] GetValues()
	{
		return new ETalkItemStyle[3]
		{
			ETalkItemStyle.InnerVoice,
			ETalkItemStyle.PhoneSendError,
			ETalkItemStyle.SceneUiSubtitle
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "InnerVoice", "PhoneSendError", "SceneUiSubtitle" };
	}
}
