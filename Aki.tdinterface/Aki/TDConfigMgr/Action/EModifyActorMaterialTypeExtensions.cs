using System;

namespace Aki.TDConfigMgr.Action;

public static class EModifyActorMaterialTypeExtensions
{
	public static string ToEnumString(this EModifyActorMaterialType value)
	{
		return value switch
		{
			EModifyActorMaterialType.ChangeMaterialData => "ChangeMaterialData", 
			EModifyActorMaterialType.ChangeMPC => "ChangeMPC", 
			_ => value.ToString(), 
		};
	}

	public static EModifyActorMaterialType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EModifyActorMaterialType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EModifyActorMaterialType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EModifyActorMaterialType.ChangeMaterialData;
			return false;
		}
		if (!(name == "ChangeMaterialData"))
		{
			if (name == "ChangeMPC")
			{
				value = EModifyActorMaterialType.ChangeMPC;
				return true;
			}
			value = EModifyActorMaterialType.ChangeMaterialData;
			return false;
		}
		value = EModifyActorMaterialType.ChangeMaterialData;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ChangeMaterialData", "ChangeMPC" };
	}

	public static EModifyActorMaterialType[] GetValues()
	{
		return new EModifyActorMaterialType[2]
		{
			EModifyActorMaterialType.ChangeMaterialData,
			EModifyActorMaterialType.ChangeMPC
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ChangeMaterialData", "ChangeMPC" };
	}
}
