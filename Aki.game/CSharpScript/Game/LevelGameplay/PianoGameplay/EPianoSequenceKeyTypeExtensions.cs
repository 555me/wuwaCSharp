using System;

namespace CSharpScript.Game.LevelGamePlay.PianoGameplay;

public static class EPianoSequenceKeyTypeExtensions
{
	public static string ToEnumString(this EPianoSequenceKeyType value)
	{
		return value switch
		{
			EPianoSequenceKeyType.ShowKey => "ShowKey", 
			EPianoSequenceKeyType.SeqEnd => "SeqEnd", 
			_ => value.ToString(), 
		};
	}

	public static EPianoSequenceKeyType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPianoSequenceKeyType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPianoSequenceKeyType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPianoSequenceKeyType.ShowKey;
			return false;
		}
		if (!(name == "ShowKey"))
		{
			if (name == "SeqEnd")
			{
				value = EPianoSequenceKeyType.SeqEnd;
				return true;
			}
			value = EPianoSequenceKeyType.ShowKey;
			return false;
		}
		value = EPianoSequenceKeyType.ShowKey;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ShowKey", "SeqEnd" };
	}

	public static EPianoSequenceKeyType[] GetValues()
	{
		return new EPianoSequenceKeyType[2]
		{
			EPianoSequenceKeyType.ShowKey,
			EPianoSequenceKeyType.SeqEnd
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ShowKey", "SeqEnd" };
	}
}
