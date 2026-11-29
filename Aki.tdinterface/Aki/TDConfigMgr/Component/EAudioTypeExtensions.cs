using System;

namespace Aki.TDConfigMgr.Component;

public static class EAudioTypeExtensions
{
	public static string ToEnumString(this EAudioType value)
	{
		return value switch
		{
			EAudioType.AudioAMB => "AudioAMB", 
			EAudioType.AudioBGM => "AudioBGM", 
			_ => value.ToString(), 
		};
	}

	public static EAudioType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAudioType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAudioType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAudioType.AudioAMB;
			return false;
		}
		if (!(name == "AudioAMB"))
		{
			if (name == "AudioBGM")
			{
				value = EAudioType.AudioBGM;
				return true;
			}
			value = EAudioType.AudioAMB;
			return false;
		}
		value = EAudioType.AudioAMB;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "AudioAMB", "AudioBGM" };
	}

	public static EAudioType[] GetValues()
	{
		return new EAudioType[2]
		{
			EAudioType.AudioAMB,
			EAudioType.AudioBGM
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "AudioAMB", "AudioBGM" };
	}
}
