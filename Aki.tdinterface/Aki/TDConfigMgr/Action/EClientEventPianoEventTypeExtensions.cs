using System;

namespace Aki.TDConfigMgr.Action;

public static class EClientEventPianoEventTypeExtensions
{
	public static string ToEnumString(this EClientEventPianoEventType value)
	{
		return value switch
		{
			EClientEventPianoEventType.UpdateSubtitle => "UpdateSubtitle", 
			EClientEventPianoEventType.SwitchPhase => "SwitchPhase", 
			_ => value.ToString(), 
		};
	}

	public static EClientEventPianoEventType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EClientEventPianoEventType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EClientEventPianoEventType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EClientEventPianoEventType.UpdateSubtitle;
			return false;
		}
		if (!(name == "UpdateSubtitle"))
		{
			if (name == "SwitchPhase")
			{
				value = EClientEventPianoEventType.SwitchPhase;
				return true;
			}
			value = EClientEventPianoEventType.UpdateSubtitle;
			return false;
		}
		value = EClientEventPianoEventType.UpdateSubtitle;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "UpdateSubtitle", "SwitchPhase" };
	}

	public static EClientEventPianoEventType[] GetValues()
	{
		return new EClientEventPianoEventType[2]
		{
			EClientEventPianoEventType.UpdateSubtitle,
			EClientEventPianoEventType.SwitchPhase
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "UpdateSubtitle", "SwitchPhase" };
	}
}
