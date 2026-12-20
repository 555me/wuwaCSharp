using System;

namespace Aki.TDConfigMgr.Action;

public static class EInteractIconExtensions
{
	public static string ToEnumString(this EInteractIcon value)
	{
		return value switch
		{
			EInteractIcon.Dialog => "Dialog", 
			EInteractIcon.Shop => "Shop", 
			EInteractIcon.OS => "OS", 
			EInteractIcon.Other => "Other", 
			EInteractIcon.Weapon => "Weapon", 
			EInteractIcon.Cook => "Cook", 
			EInteractIcon.Souvenir => "Souvenir", 
			EInteractIcon.Hospital => "Hospital", 
			EInteractIcon.Institute => "Institute", 
			EInteractIcon.Grocery => "Grocery", 
			EInteractIcon.SearchingLegacy => "SearchingLegacy", 
			EInteractIcon.AntecedentConvention => "AntecedentConvention", 
			EInteractIcon.AnechoicRegion => "AnechoicRegion", 
			EInteractIcon.Leave => "Leave", 
			EInteractIcon.Collect => "Collect", 
			EInteractIcon.Dungeon => "Dungeon", 
			EInteractIcon.ChengXiaoShanShop => "ChengXiaoShanShop", 
			EInteractIcon.GroceryKuroRobot => "GroceryKuroRobot", 
			EInteractIcon.Phonograph => "Phonograph", 
			EInteractIcon.LifePointShop => "LifePointShop", 
			EInteractIcon.PlushVillage => "PlushVillage", 
			EInteractIcon.FishingDock => "FishingDock", 
			EInteractIcon.CartethyiaCall => "CartethyiaCall", 
			EInteractIcon.ChurchShop => "ChurchShop", 
			EInteractIcon.BvbEntrance => "BvbEntrance", 
			EInteractIcon.TuningStand => "TuningStand", 
			EInteractIcon.Switch => "Switch", 
			EInteractIcon.HandInHand => "HandInHand", 
			EInteractIcon.Silhouette => "Silhouette", 
			EInteractIcon.BlackBlade => "BlackBlade", 
			EInteractIcon.Exchange => "Exchange", 
			EInteractIcon.Sunstone => "Sunstone", 
			EInteractIcon.Arseni => "Arseni", 
			EInteractIcon.RollBlock => "RollBlock", 
			EInteractIcon.BvbInteract => "BvbInteract", 
			EInteractIcon.GuessCard => "GuessCard", 
			EInteractIcon.MixDrinks => "MixDrinks", 
			EInteractIcon.CyberpunkShareMoon => "CyberpunkShareMoon", 
			EInteractIcon.SoundBox35 => "SoundBox35", 
			EInteractIcon.FakeShop => "FakeShop", 
			EInteractIcon.SuisuiDance1 => "SuisuiDance1", 
			EInteractIcon.SuisuiDance2 => "SuisuiDance2", 
			EInteractIcon.SuisuiDance3 => "SuisuiDance3", 
			EInteractIcon.WriteLetter => "WriteLetter", 
			EInteractIcon.QingxiaoInstance => "QingxiaoInstance", 
			EInteractIcon.JianYI => "JianYI", 
			EInteractIcon.GiantDeliveryWood => "GiantDeliveryWood", 
			EInteractIcon.GiantDeliveryWater => "GiantDeliveryWater", 
			EInteractIcon.GiantDeliveryFire => "GiantDeliveryFire", 
			EInteractIcon.GiantBell => "GiantBell", 
			EInteractIcon.GiantGift => "GiantGift", 
			EInteractIcon.ElementalWell => "ElementalWell", 
			EInteractIcon.FoxPush => "FoxPush", 
			EInteractIcon.FoxPickUp => "FoxPickUp", 
			EInteractIcon.FoxTalk => "FoxTalk", 
			EInteractIcon.DiceNpcBattlePreparation => "DiceNpcBattlePreparation", 
			EInteractIcon.BottleCapCollector => "BottleCapCollector", 
			EInteractIcon.MechEscortFly => "MechEscortFly", 
			_ => value.ToString(), 
		};
	}

	public static EInteractIcon FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInteractIcon 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInteractIcon value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInteractIcon.Dialog;
			return false;
		}
		switch (name)
		{
		case "Dialog":
			value = EInteractIcon.Dialog;
			return true;
		case "Shop":
			value = EInteractIcon.Shop;
			return true;
		case "OS":
			value = EInteractIcon.OS;
			return true;
		case "Other":
			value = EInteractIcon.Other;
			return true;
		case "Weapon":
			value = EInteractIcon.Weapon;
			return true;
		case "Cook":
			value = EInteractIcon.Cook;
			return true;
		case "Souvenir":
			value = EInteractIcon.Souvenir;
			return true;
		case "Hospital":
			value = EInteractIcon.Hospital;
			return true;
		case "Institute":
			value = EInteractIcon.Institute;
			return true;
		case "Grocery":
			value = EInteractIcon.Grocery;
			return true;
		case "SearchingLegacy":
			value = EInteractIcon.SearchingLegacy;
			return true;
		case "AntecedentConvention":
			value = EInteractIcon.AntecedentConvention;
			return true;
		case "AnechoicRegion":
			value = EInteractIcon.AnechoicRegion;
			return true;
		case "Leave":
			value = EInteractIcon.Leave;
			return true;
		case "Collect":
			value = EInteractIcon.Collect;
			return true;
		case "Dungeon":
			value = EInteractIcon.Dungeon;
			return true;
		case "ChengXiaoShanShop":
			value = EInteractIcon.ChengXiaoShanShop;
			return true;
		case "GroceryKuroRobot":
			value = EInteractIcon.GroceryKuroRobot;
			return true;
		case "Phonograph":
			value = EInteractIcon.Phonograph;
			return true;
		case "LifePointShop":
			value = EInteractIcon.LifePointShop;
			return true;
		case "PlushVillage":
			value = EInteractIcon.PlushVillage;
			return true;
		case "FishingDock":
			value = EInteractIcon.FishingDock;
			return true;
		case "CartethyiaCall":
			value = EInteractIcon.CartethyiaCall;
			return true;
		case "ChurchShop":
			value = EInteractIcon.ChurchShop;
			return true;
		case "BvbEntrance":
			value = EInteractIcon.BvbEntrance;
			return true;
		case "TuningStand":
			value = EInteractIcon.TuningStand;
			return true;
		case "Switch":
			value = EInteractIcon.Switch;
			return true;
		case "HandInHand":
			value = EInteractIcon.HandInHand;
			return true;
		case "Silhouette":
			value = EInteractIcon.Silhouette;
			return true;
		case "BlackBlade":
			value = EInteractIcon.BlackBlade;
			return true;
		case "Exchange":
			value = EInteractIcon.Exchange;
			return true;
		case "Sunstone":
			value = EInteractIcon.Sunstone;
			return true;
		case "Arseni":
			value = EInteractIcon.Arseni;
			return true;
		case "RollBlock":
			value = EInteractIcon.RollBlock;
			return true;
		case "BvbInteract":
			value = EInteractIcon.BvbInteract;
			return true;
		case "GuessCard":
			value = EInteractIcon.GuessCard;
			return true;
		case "MixDrinks":
			value = EInteractIcon.MixDrinks;
			return true;
		case "CyberpunkShareMoon":
			value = EInteractIcon.CyberpunkShareMoon;
			return true;
		case "SoundBox35":
			value = EInteractIcon.SoundBox35;
			return true;
		case "FakeShop":
			value = EInteractIcon.FakeShop;
			return true;
		case "SuisuiDance1":
			value = EInteractIcon.SuisuiDance1;
			return true;
		case "SuisuiDance2":
			value = EInteractIcon.SuisuiDance2;
			return true;
		case "SuisuiDance3":
			value = EInteractIcon.SuisuiDance3;
			return true;
		case "WriteLetter":
			value = EInteractIcon.WriteLetter;
			return true;
		case "QingxiaoInstance":
			value = EInteractIcon.QingxiaoInstance;
			return true;
		case "JianYI":
			value = EInteractIcon.JianYI;
			return true;
		case "GiantDeliveryWood":
			value = EInteractIcon.GiantDeliveryWood;
			return true;
		case "GiantDeliveryWater":
			value = EInteractIcon.GiantDeliveryWater;
			return true;
		case "GiantDeliveryFire":
			value = EInteractIcon.GiantDeliveryFire;
			return true;
		case "GiantBell":
			value = EInteractIcon.GiantBell;
			return true;
		case "GiantGift":
			value = EInteractIcon.GiantGift;
			return true;
		case "ElementalWell":
			value = EInteractIcon.ElementalWell;
			return true;
		case "FoxPush":
			value = EInteractIcon.FoxPush;
			return true;
		case "FoxPickUp":
			value = EInteractIcon.FoxPickUp;
			return true;
		case "FoxTalk":
			value = EInteractIcon.FoxTalk;
			return true;
		case "DiceNpcBattlePreparation":
			value = EInteractIcon.DiceNpcBattlePreparation;
			return true;
		case "BottleCapCollector":
			value = EInteractIcon.BottleCapCollector;
			return true;
		case "MechEscortFly":
			value = EInteractIcon.MechEscortFly;
			return true;
		default:
			value = EInteractIcon.Dialog;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[58]
		{
			"Dialog", "Shop", "OS", "Other", "Weapon", "Cook", "Souvenir", "Hospital", "Institute", "Grocery",
			"SearchingLegacy", "AntecedentConvention", "AnechoicRegion", "Leave", "Collect", "Dungeon", "ChengXiaoShanShop", "GroceryKuroRobot", "Phonograph", "LifePointShop",
			"PlushVillage", "FishingDock", "CartethyiaCall", "ChurchShop", "BvbEntrance", "TuningStand", "Switch", "HandInHand", "Silhouette", "BlackBlade",
			"Exchange", "Sunstone", "Arseni", "RollBlock", "BvbInteract", "GuessCard", "MixDrinks", "CyberpunkShareMoon", "SoundBox35", "FakeShop",
			"SuisuiDance1", "SuisuiDance2", "SuisuiDance3", "WriteLetter", "QingxiaoInstance", "JianYI", "GiantDeliveryWood", "GiantDeliveryWater", "GiantDeliveryFire", "GiantBell",
			"GiantGift", "ElementalWell", "FoxPush", "FoxPickUp", "FoxTalk", "DiceNpcBattlePreparation", "BottleCapCollector", "MechEscortFly"
		};
	}

	public static EInteractIcon[] GetValues()
	{
		return new EInteractIcon[58]
		{
			EInteractIcon.Dialog,
			EInteractIcon.Shop,
			EInteractIcon.OS,
			EInteractIcon.Other,
			EInteractIcon.Weapon,
			EInteractIcon.Cook,
			EInteractIcon.Souvenir,
			EInteractIcon.Hospital,
			EInteractIcon.Institute,
			EInteractIcon.Grocery,
			EInteractIcon.SearchingLegacy,
			EInteractIcon.AntecedentConvention,
			EInteractIcon.AnechoicRegion,
			EInteractIcon.Leave,
			EInteractIcon.Collect,
			EInteractIcon.Dungeon,
			EInteractIcon.ChengXiaoShanShop,
			EInteractIcon.GroceryKuroRobot,
			EInteractIcon.Phonograph,
			EInteractIcon.LifePointShop,
			EInteractIcon.PlushVillage,
			EInteractIcon.FishingDock,
			EInteractIcon.CartethyiaCall,
			EInteractIcon.ChurchShop,
			EInteractIcon.BvbEntrance,
			EInteractIcon.TuningStand,
			EInteractIcon.Switch,
			EInteractIcon.HandInHand,
			EInteractIcon.Silhouette,
			EInteractIcon.BlackBlade,
			EInteractIcon.Exchange,
			EInteractIcon.Sunstone,
			EInteractIcon.Arseni,
			EInteractIcon.RollBlock,
			EInteractIcon.BvbInteract,
			EInteractIcon.GuessCard,
			EInteractIcon.MixDrinks,
			EInteractIcon.CyberpunkShareMoon,
			EInteractIcon.SoundBox35,
			EInteractIcon.FakeShop,
			EInteractIcon.SuisuiDance1,
			EInteractIcon.SuisuiDance2,
			EInteractIcon.SuisuiDance3,
			EInteractIcon.WriteLetter,
			EInteractIcon.QingxiaoInstance,
			EInteractIcon.JianYI,
			EInteractIcon.GiantDeliveryWood,
			EInteractIcon.GiantDeliveryWater,
			EInteractIcon.GiantDeliveryFire,
			EInteractIcon.GiantBell,
			EInteractIcon.GiantGift,
			EInteractIcon.ElementalWell,
			EInteractIcon.FoxPush,
			EInteractIcon.FoxPickUp,
			EInteractIcon.FoxTalk,
			EInteractIcon.DiceNpcBattlePreparation,
			EInteractIcon.BottleCapCollector,
			EInteractIcon.MechEscortFly
		};
	}

	public static string[] GetNames()
	{
		return new string[58]
		{
			"Dialog", "Shop", "OS", "Other", "Weapon", "Cook", "Souvenir", "Hospital", "Institute", "Grocery",
			"SearchingLegacy", "AntecedentConvention", "AnechoicRegion", "Leave", "Collect", "Dungeon", "ChengXiaoShanShop", "GroceryKuroRobot", "Phonograph", "LifePointShop",
			"PlushVillage", "FishingDock", "CartethyiaCall", "ChurchShop", "BvbEntrance", "TuningStand", "Switch", "HandInHand", "Silhouette", "BlackBlade",
			"Exchange", "Sunstone", "Arseni", "RollBlock", "BvbInteract", "GuessCard", "MixDrinks", "CyberpunkShareMoon", "SoundBox35", "FakeShop",
			"SuisuiDance1", "SuisuiDance2", "SuisuiDance3", "WriteLetter", "QingxiaoInstance", "JianYI", "GiantDeliveryWood", "GiantDeliveryWater", "GiantDeliveryFire", "GiantBell",
			"GiantGift", "ElementalWell", "FoxPush", "FoxPickUp", "FoxTalk", "DiceNpcBattlePreparation", "BottleCapCollector", "MechEscortFly"
		};
	}
}
