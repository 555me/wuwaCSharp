using System;

namespace Aki.TDConfigMgr.Action;

public static class EGuestOperateUiAnimationExtensions
{
	public static string ToEnumString(this EGuestOperateUiAnimation value)
	{
		return value switch
		{
			EGuestOperateUiAnimation.Play => "Play", 
			EGuestOperateUiAnimation.Stop => "Stop", 
			_ => value.ToString(), 
		};
	}

	public static EGuestOperateUiAnimation FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGuestOperateUiAnimation 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGuestOperateUiAnimation value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGuestOperateUiAnimation.Play;
			return false;
		}
		if (!(name == "Play"))
		{
			if (name == "Stop")
			{
				value = EGuestOperateUiAnimation.Stop;
				return true;
			}
			value = EGuestOperateUiAnimation.Play;
			return false;
		}
		value = EGuestOperateUiAnimation.Play;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Play", "Stop" };
	}

	public static EGuestOperateUiAnimation[] GetValues()
	{
		return new EGuestOperateUiAnimation[2]
		{
			EGuestOperateUiAnimation.Play,
			EGuestOperateUiAnimation.Stop
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Play", "Stop" };
	}
}
