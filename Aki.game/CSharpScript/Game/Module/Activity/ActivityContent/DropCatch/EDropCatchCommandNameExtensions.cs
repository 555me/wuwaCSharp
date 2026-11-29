using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public static class EDropCatchCommandNameExtensions
{
	public static string ToEnumString(this EDropCatchCommandName value)
	{
		return value switch
		{
			EDropCatchCommandName.SpawnDropItem => "SpawnDropItem", 
			EDropCatchCommandName.AddEnergy => "AddEnergy", 
			EDropCatchCommandName.FullEnergy => "FullEnergy", 
			EDropCatchCommandName.AddScore => "AddScore", 
			EDropCatchCommandName.AddTime => "AddTime", 
			EDropCatchCommandName.MoveRole => "MoveRole", 
			EDropCatchCommandName.CrazyMode => "CrazyMode", 
			EDropCatchCommandName.AddShield => "AddShield", 
			EDropCatchCommandName.ConvertDropItem => "ConvertDropItem", 
			EDropCatchCommandName.ModifyRoleSpeed => "ModifyRoleSpeed", 
			EDropCatchCommandName.ModifyDropPoolTimeInterval => "ModifyDropPoolTimeInterval", 
			EDropCatchCommandName.ModifyAddScoreRate => "ModifyAddScoreRate", 
			EDropCatchCommandName.ModifyEnergyGetRate => "ModifyEnergyGetRate", 
			EDropCatchCommandName.ShowLeftMsg => "ShowLeftMsg", 
			EDropCatchCommandName.ShowFloatEff => "ShowFloatEff", 
			EDropCatchCommandName.ChangeRoleColor => "ChangeRoleColor", 
			EDropCatchCommandName.PostAudioEvent => "PostAudioEvent", 
			EDropCatchCommandName.PlayFlow => "PlayFlow", 
			EDropCatchCommandName.SetInputEnabled => "SetInputEnabled", 
			_ => value.ToString(), 
		};
	}

	public static EDropCatchCommandName FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDropCatchCommandName 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDropCatchCommandName value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDropCatchCommandName.SpawnDropItem;
			return false;
		}
		switch (name)
		{
		case "SpawnDropItem":
			value = EDropCatchCommandName.SpawnDropItem;
			return true;
		case "AddEnergy":
			value = EDropCatchCommandName.AddEnergy;
			return true;
		case "FullEnergy":
			value = EDropCatchCommandName.FullEnergy;
			return true;
		case "AddScore":
			value = EDropCatchCommandName.AddScore;
			return true;
		case "AddTime":
			value = EDropCatchCommandName.AddTime;
			return true;
		case "MoveRole":
			value = EDropCatchCommandName.MoveRole;
			return true;
		case "CrazyMode":
			value = EDropCatchCommandName.CrazyMode;
			return true;
		case "AddShield":
			value = EDropCatchCommandName.AddShield;
			return true;
		case "ConvertDropItem":
			value = EDropCatchCommandName.ConvertDropItem;
			return true;
		case "ModifyRoleSpeed":
			value = EDropCatchCommandName.ModifyRoleSpeed;
			return true;
		case "ModifyDropPoolTimeInterval":
			value = EDropCatchCommandName.ModifyDropPoolTimeInterval;
			return true;
		case "ModifyAddScoreRate":
			value = EDropCatchCommandName.ModifyAddScoreRate;
			return true;
		case "ModifyEnergyGetRate":
			value = EDropCatchCommandName.ModifyEnergyGetRate;
			return true;
		case "ShowLeftMsg":
			value = EDropCatchCommandName.ShowLeftMsg;
			return true;
		case "ShowFloatEff":
			value = EDropCatchCommandName.ShowFloatEff;
			return true;
		case "ChangeRoleColor":
			value = EDropCatchCommandName.ChangeRoleColor;
			return true;
		case "PostAudioEvent":
			value = EDropCatchCommandName.PostAudioEvent;
			return true;
		case "PlayFlow":
			value = EDropCatchCommandName.PlayFlow;
			return true;
		case "SetInputEnabled":
			value = EDropCatchCommandName.SetInputEnabled;
			return true;
		default:
			value = EDropCatchCommandName.SpawnDropItem;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[19]
		{
			"SpawnDropItem", "AddEnergy", "FullEnergy", "AddScore", "AddTime", "MoveRole", "CrazyMode", "AddShield", "ConvertDropItem", "ModifyRoleSpeed",
			"ModifyDropPoolTimeInterval", "ModifyAddScoreRate", "ModifyEnergyGetRate", "ShowLeftMsg", "ShowFloatEff", "ChangeRoleColor", "PostAudioEvent", "PlayFlow", "SetInputEnabled"
		};
	}

	public static EDropCatchCommandName[] GetValues()
	{
		return new EDropCatchCommandName[19]
		{
			EDropCatchCommandName.SpawnDropItem,
			EDropCatchCommandName.AddEnergy,
			EDropCatchCommandName.FullEnergy,
			EDropCatchCommandName.AddScore,
			EDropCatchCommandName.AddTime,
			EDropCatchCommandName.MoveRole,
			EDropCatchCommandName.CrazyMode,
			EDropCatchCommandName.AddShield,
			EDropCatchCommandName.ConvertDropItem,
			EDropCatchCommandName.ModifyRoleSpeed,
			EDropCatchCommandName.ModifyDropPoolTimeInterval,
			EDropCatchCommandName.ModifyAddScoreRate,
			EDropCatchCommandName.ModifyEnergyGetRate,
			EDropCatchCommandName.ShowLeftMsg,
			EDropCatchCommandName.ShowFloatEff,
			EDropCatchCommandName.ChangeRoleColor,
			EDropCatchCommandName.PostAudioEvent,
			EDropCatchCommandName.PlayFlow,
			EDropCatchCommandName.SetInputEnabled
		};
	}

	public static string[] GetNames()
	{
		return new string[19]
		{
			"SpawnDropItem", "AddEnergy", "FullEnergy", "AddScore", "AddTime", "MoveRole", "CrazyMode", "AddShield", "ConvertDropItem", "ModifyRoleSpeed",
			"ModifyDropPoolTimeInterval", "ModifyAddScoreRate", "ModifyEnergyGetRate", "ShowLeftMsg", "ShowFloatEff", "ChangeRoleColor", "PostAudioEvent", "PlayFlow", "SetInputEnabled"
		};
	}
}
