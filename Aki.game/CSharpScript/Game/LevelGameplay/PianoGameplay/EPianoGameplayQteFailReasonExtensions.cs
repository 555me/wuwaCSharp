using System;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

public static class EPianoGameplayQteFailReasonExtensions
{
	public static string ToEnumString(this EPianoGameplayQteFailReason value)
	{
		return value switch
		{
			EPianoGameplayQteFailReason.Timeout => "超时", 
			EPianoGameplayQteFailReason.WrongKey => "按下按键顺序错误", 
			_ => value.ToString(), 
		};
	}

	public static EPianoGameplayQteFailReason FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPianoGameplayQteFailReason 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPianoGameplayQteFailReason value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPianoGameplayQteFailReason.Timeout;
			return false;
		}
		if (!(name == "超时"))
		{
			if (name == "按下按键顺序错误")
			{
				value = EPianoGameplayQteFailReason.WrongKey;
				return true;
			}
			value = EPianoGameplayQteFailReason.Timeout;
			return false;
		}
		value = EPianoGameplayQteFailReason.Timeout;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "超时", "按下按键顺序错误" };
	}

	public static EPianoGameplayQteFailReason[] GetValues()
	{
		return new EPianoGameplayQteFailReason[2]
		{
			EPianoGameplayQteFailReason.Timeout,
			EPianoGameplayQteFailReason.WrongKey
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Timeout", "WrongKey" };
	}
}
