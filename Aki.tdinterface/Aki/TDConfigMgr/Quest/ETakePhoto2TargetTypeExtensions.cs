using System;

namespace Aki.TDConfigMgr.Quest;

public static class ETakePhoto2TargetTypeExtensions
{
	public static string ToEnumString(this ETakePhoto2TargetType value)
	{
		return value switch
		{
			ETakePhoto2TargetType.Entity => "Entity", 
			ETakePhoto2TargetType.PhotoTargetEntity => "PhotoTargetEntity", 
			ETakePhoto2TargetType.TaggedEntity => "TaggedEntity", 
			ETakePhoto2TargetType.TaggedActor => "TaggedActor", 
			_ => value.ToString(), 
		};
	}

	public static ETakePhoto2TargetType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETakePhoto2TargetType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETakePhoto2TargetType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETakePhoto2TargetType.Entity;
			return false;
		}
		switch (name)
		{
		case "Entity":
			value = ETakePhoto2TargetType.Entity;
			return true;
		case "PhotoTargetEntity":
			value = ETakePhoto2TargetType.PhotoTargetEntity;
			return true;
		case "TaggedEntity":
			value = ETakePhoto2TargetType.TaggedEntity;
			return true;
		case "TaggedActor":
			value = ETakePhoto2TargetType.TaggedActor;
			return true;
		default:
			value = ETakePhoto2TargetType.Entity;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Entity", "PhotoTargetEntity", "TaggedEntity", "TaggedActor" };
	}

	public static ETakePhoto2TargetType[] GetValues()
	{
		return new ETakePhoto2TargetType[4]
		{
			ETakePhoto2TargetType.Entity,
			ETakePhoto2TargetType.PhotoTargetEntity,
			ETakePhoto2TargetType.TaggedEntity,
			ETakePhoto2TargetType.TaggedActor
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Entity", "PhotoTargetEntity", "TaggedEntity", "TaggedActor" };
	}
}
