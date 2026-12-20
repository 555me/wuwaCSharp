using System;

namespace Aki.TDConfigMgr.Action;

public static class EPlayMovieProgramSpecialConfigTypeExtensions
{
	public static string ToEnumString(this EPlayMovieProgramSpecialConfigType value)
	{
		return value switch
		{
			EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial => "Mp4UiReplaceMaterial", 
			EPlayMovieProgramSpecialConfigType.NoPauseSeq => "NoPauseSeq", 
			_ => value.ToString(), 
		};
	}

	public static EPlayMovieProgramSpecialConfigType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlayMovieProgramSpecialConfigType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlayMovieProgramSpecialConfigType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial;
			return false;
		}
		if (!(name == "Mp4UiReplaceMaterial"))
		{
			if (name == "NoPauseSeq")
			{
				value = EPlayMovieProgramSpecialConfigType.NoPauseSeq;
				return true;
			}
			value = EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial;
			return false;
		}
		value = EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Mp4UiReplaceMaterial", "NoPauseSeq" };
	}

	public static EPlayMovieProgramSpecialConfigType[] GetValues()
	{
		return new EPlayMovieProgramSpecialConfigType[2]
		{
			EPlayMovieProgramSpecialConfigType.Mp4UiReplaceMaterial,
			EPlayMovieProgramSpecialConfigType.NoPauseSeq
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Mp4UiReplaceMaterial", "NoPauseSeq" };
	}
}
