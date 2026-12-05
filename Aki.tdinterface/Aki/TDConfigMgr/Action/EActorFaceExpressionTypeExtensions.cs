using System;

namespace Aki.TDConfigMgr.Action;

public static class EActorFaceExpressionTypeExtensions
{
	public static string ToEnumString(this EActorFaceExpressionType value)
	{
		return value switch
		{
			EActorFaceExpressionType.Play => "Play", 
			EActorFaceExpressionType.Stop => "Stop", 
			_ => value.ToString(), 
		};
	}

	public static EActorFaceExpressionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EActorFaceExpressionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EActorFaceExpressionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EActorFaceExpressionType.Play;
			return false;
		}
		if (!(name == "Play"))
		{
			if (name == "Stop")
			{
				value = EActorFaceExpressionType.Stop;
				return true;
			}
			value = EActorFaceExpressionType.Play;
			return false;
		}
		value = EActorFaceExpressionType.Play;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Play", "Stop" };
	}

	public static EActorFaceExpressionType[] GetValues()
	{
		return new EActorFaceExpressionType[2]
		{
			EActorFaceExpressionType.Play,
			EActorFaceExpressionType.Stop
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Play", "Stop" };
	}
}
