using System;

namespace Aki.TDConfigMgr.Action;

public static class ESetSpineAnimationExtensions
{
	public static string ToEnumString(this ESetSpineAnimation value)
	{
		if (value == ESetSpineAnimation.Play)
		{
			return "Play";
		}
		return value.ToString();
	}

	public static ESetSpineAnimation FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESetSpineAnimation 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESetSpineAnimation value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESetSpineAnimation.Play;
			return false;
		}
		if (name == "Play")
		{
			value = ESetSpineAnimation.Play;
			return true;
		}
		value = ESetSpineAnimation.Play;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Play" };
	}

	public static ESetSpineAnimation[] GetValues()
	{
		return new ESetSpineAnimation[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Play" };
	}
}
