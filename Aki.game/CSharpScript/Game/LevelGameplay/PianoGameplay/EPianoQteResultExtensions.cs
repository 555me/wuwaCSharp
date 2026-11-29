using System;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

public static class EPianoQteResultExtensions
{
	public static string ToEnumString(this EPianoQteResult value)
	{
		return value switch
		{
			EPianoQteResult.Success => "Success", 
			EPianoQteResult.Fail => "Fail", 
			EPianoQteResult.Timeout => "Timeout", 
			_ => value.ToString(), 
		};
	}

	public static EPianoQteResult FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPianoQteResult 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPianoQteResult value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPianoQteResult.Success;
			return false;
		}
		switch (name)
		{
		case "Success":
			value = EPianoQteResult.Success;
			return true;
		case "Fail":
			value = EPianoQteResult.Fail;
			return true;
		case "Timeout":
			value = EPianoQteResult.Timeout;
			return true;
		default:
			value = EPianoQteResult.Success;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Success", "Fail", "Timeout" };
	}

	public static EPianoQteResult[] GetValues()
	{
		return new EPianoQteResult[3]
		{
			EPianoQteResult.Success,
			EPianoQteResult.Fail,
			EPianoQteResult.Timeout
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Success", "Fail", "Timeout" };
	}
}
