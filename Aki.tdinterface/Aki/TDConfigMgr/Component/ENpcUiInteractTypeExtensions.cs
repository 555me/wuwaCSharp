using System;

namespace Aki.TDConfigMgr.Component;

public static class ENpcUiInteractTypeExtensions
{
	public static string ToEnumString(this ENpcUiInteractType value)
	{
		return value switch
		{
			ENpcUiInteractType.HandInItem => "HandInItem", 
			ENpcUiInteractType.Shop => "Shop", 
			ENpcUiInteractType.AntiqueShop => "AntiqueShop", 
			ENpcUiInteractType.ChengXiaoShanShop => "ChengXiaoShanShop", 
			ENpcUiInteractType.Gramophone => "Gramophone", 
			ENpcUiInteractType.SoundBox3 => "SoundBox3", 
			ENpcUiInteractType.SunSpirit => "SunSpirit", 
			ENpcUiInteractType.ShopNew => "ShopNew", 
			ENpcUiInteractType.VillageInfr => "VillageInfr", 
			ENpcUiInteractType.SoundBox35 => "SoundBox35", 
			ENpcUiInteractType.DollGrabDelivery => "DollGrabDelivery", 
			_ => value.ToString(), 
		};
	}

	public static ENpcUiInteractType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENpcUiInteractType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENpcUiInteractType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENpcUiInteractType.HandInItem;
			return false;
		}
		switch (name)
		{
		case "HandInItem":
			value = ENpcUiInteractType.HandInItem;
			return true;
		case "Shop":
			value = ENpcUiInteractType.Shop;
			return true;
		case "AntiqueShop":
			value = ENpcUiInteractType.AntiqueShop;
			return true;
		case "ChengXiaoShanShop":
			value = ENpcUiInteractType.ChengXiaoShanShop;
			return true;
		case "Gramophone":
			value = ENpcUiInteractType.Gramophone;
			return true;
		case "SoundBox3":
			value = ENpcUiInteractType.SoundBox3;
			return true;
		case "SunSpirit":
			value = ENpcUiInteractType.SunSpirit;
			return true;
		case "ShopNew":
			value = ENpcUiInteractType.ShopNew;
			return true;
		case "VillageInfr":
			value = ENpcUiInteractType.VillageInfr;
			return true;
		case "SoundBox35":
			value = ENpcUiInteractType.SoundBox35;
			return true;
		case "DollGrabDelivery":
			value = ENpcUiInteractType.DollGrabDelivery;
			return true;
		default:
			value = ENpcUiInteractType.HandInItem;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[11]
		{
			"HandInItem", "Shop", "AntiqueShop", "ChengXiaoShanShop", "Gramophone", "SoundBox3", "SunSpirit", "ShopNew", "VillageInfr", "SoundBox35",
			"DollGrabDelivery"
		};
	}

	public static ENpcUiInteractType[] GetValues()
	{
		return new ENpcUiInteractType[11]
		{
			ENpcUiInteractType.HandInItem,
			ENpcUiInteractType.Shop,
			ENpcUiInteractType.AntiqueShop,
			ENpcUiInteractType.ChengXiaoShanShop,
			ENpcUiInteractType.Gramophone,
			ENpcUiInteractType.SoundBox3,
			ENpcUiInteractType.SunSpirit,
			ENpcUiInteractType.ShopNew,
			ENpcUiInteractType.VillageInfr,
			ENpcUiInteractType.SoundBox35,
			ENpcUiInteractType.DollGrabDelivery
		};
	}

	public static string[] GetNames()
	{
		return new string[11]
		{
			"HandInItem", "Shop", "AntiqueShop", "ChengXiaoShanShop", "Gramophone", "SoundBox3", "SunSpirit", "ShopNew", "VillageInfr", "SoundBox35",
			"DollGrabDelivery"
		};
	}
}
