using System;

namespace Aki.TDConfigMgr.Action;

public static class EPhoneMessageVoicePushConditionExtensions
{
	public static string ToEnumString(this EPhoneMessageVoicePushCondition value)
	{
		return value switch
		{
			EPhoneMessageVoicePushCondition.PlayVoice => "PlayVoice", 
			EPhoneMessageVoicePushCondition.FinishVoice => "FinishVoice", 
			_ => value.ToString(), 
		};
	}

	public static EPhoneMessageVoicePushCondition FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPhoneMessageVoicePushCondition 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPhoneMessageVoicePushCondition value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPhoneMessageVoicePushCondition.PlayVoice;
			return false;
		}
		if (!(name == "PlayVoice"))
		{
			if (name == "FinishVoice")
			{
				value = EPhoneMessageVoicePushCondition.FinishVoice;
				return true;
			}
			value = EPhoneMessageVoicePushCondition.PlayVoice;
			return false;
		}
		value = EPhoneMessageVoicePushCondition.PlayVoice;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "PlayVoice", "FinishVoice" };
	}

	public static EPhoneMessageVoicePushCondition[] GetValues()
	{
		return new EPhoneMessageVoicePushCondition[2]
		{
			EPhoneMessageVoicePushCondition.PlayVoice,
			EPhoneMessageVoicePushCondition.FinishVoice
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "PlayVoice", "FinishVoice" };
	}
}
