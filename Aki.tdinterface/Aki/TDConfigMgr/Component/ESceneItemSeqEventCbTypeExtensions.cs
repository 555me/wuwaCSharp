using System;

namespace Aki.TDConfigMgr.Component;

public static class ESceneItemSeqEventCbTypeExtensions
{
	public static string ToEnumString(this ESceneItemSeqEventCbType value)
	{
		return value switch
		{
			ESceneItemSeqEventCbType.ANS => "ANS", 
			ESceneItemSeqEventCbType.AN => "AN", 
			_ => value.ToString(), 
		};
	}

	public static ESceneItemSeqEventCbType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESceneItemSeqEventCbType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESceneItemSeqEventCbType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESceneItemSeqEventCbType.ANS;
			return false;
		}
		if (!(name == "ANS"))
		{
			if (name == "AN")
			{
				value = ESceneItemSeqEventCbType.AN;
				return true;
			}
			value = ESceneItemSeqEventCbType.ANS;
			return false;
		}
		value = ESceneItemSeqEventCbType.ANS;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ANS", "AN" };
	}

	public static ESceneItemSeqEventCbType[] GetValues()
	{
		return new ESceneItemSeqEventCbType[2]
		{
			ESceneItemSeqEventCbType.ANS,
			ESceneItemSeqEventCbType.AN
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ANS", "AN" };
	}
}
