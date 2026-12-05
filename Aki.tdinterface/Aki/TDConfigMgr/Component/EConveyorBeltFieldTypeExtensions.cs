using System;

namespace Aki.TDConfigMgr.Component;

public static class EConveyorBeltFieldTypeExtensions
{
	public static string ToEnumString(this EConveyorBeltFieldType value)
	{
		return value switch
		{
			EConveyorBeltFieldType.DirectionalField => "DirectionalField", 
			EConveyorBeltFieldType.PointField => "PointField", 
			_ => value.ToString(), 
		};
	}

	public static EConveyorBeltFieldType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EConveyorBeltFieldType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EConveyorBeltFieldType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EConveyorBeltFieldType.DirectionalField;
			return false;
		}
		if (!(name == "DirectionalField"))
		{
			if (name == "PointField")
			{
				value = EConveyorBeltFieldType.PointField;
				return true;
			}
			value = EConveyorBeltFieldType.DirectionalField;
			return false;
		}
		value = EConveyorBeltFieldType.DirectionalField;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "DirectionalField", "PointField" };
	}

	public static EConveyorBeltFieldType[] GetValues()
	{
		return new EConveyorBeltFieldType[2]
		{
			EConveyorBeltFieldType.DirectionalField,
			EConveyorBeltFieldType.PointField
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "DirectionalField", "PointField" };
	}
}
