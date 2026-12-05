using System;

namespace Aki.TDConfigMgr.Action;

public static class ESkillBtnEffectTypeExtensions
{
	public static string ToEnumString(this ESkillBtnEffectType value)
	{
		if (value == ESkillBtnEffectType.MusicBattleBtnEffect)
		{
			return "MusicBattleBtnEffect";
		}
		return value.ToString();
	}

	public static ESkillBtnEffectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESkillBtnEffectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESkillBtnEffectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESkillBtnEffectType.MusicBattleBtnEffect;
			return false;
		}
		if (name == "MusicBattleBtnEffect")
		{
			value = ESkillBtnEffectType.MusicBattleBtnEffect;
			return true;
		}
		value = ESkillBtnEffectType.MusicBattleBtnEffect;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "MusicBattleBtnEffect" };
	}

	public static ESkillBtnEffectType[] GetValues()
	{
		return new ESkillBtnEffectType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "MusicBattleBtnEffect" };
	}
}
