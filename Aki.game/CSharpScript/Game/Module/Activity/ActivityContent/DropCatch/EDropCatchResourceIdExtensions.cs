using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public static class EDropCatchResourceIdExtensions
{
	public static string ToEnumString(this EDropCatchResourceId value)
	{
		return value switch
		{
			EDropCatchResourceId.DropItem => "UiItem_GoldCatchPnlDropItem", 
			EDropCatchResourceId.Role => "UiItem_GoldCatchPnlRole", 
			EDropCatchResourceId.RoleBuff => "UiItem_GoldCatchPnlRoleBuff", 
			EDropCatchResourceId.CountDown => "UiItem_GoldCatchCountdown", 
			EDropCatchResourceId.RoleFx => "UiItem_RoleFx", 
			EDropCatchResourceId.DropItemFx => "UiItem_DropItemFx", 
			_ => value.ToString(), 
		};
	}

	public static EDropCatchResourceId FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDropCatchResourceId 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDropCatchResourceId value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDropCatchResourceId.DropItem;
			return false;
		}
		switch (name)
		{
		case "UiItem_GoldCatchPnlDropItem":
			value = EDropCatchResourceId.DropItem;
			return true;
		case "UiItem_GoldCatchPnlRole":
			value = EDropCatchResourceId.Role;
			return true;
		case "UiItem_GoldCatchPnlRoleBuff":
			value = EDropCatchResourceId.RoleBuff;
			return true;
		case "UiItem_GoldCatchCountdown":
			value = EDropCatchResourceId.CountDown;
			return true;
		case "UiItem_RoleFx":
			value = EDropCatchResourceId.RoleFx;
			return true;
		case "UiItem_DropItemFx":
			value = EDropCatchResourceId.DropItemFx;
			return true;
		default:
			value = EDropCatchResourceId.DropItem;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "UiItem_GoldCatchPnlDropItem", "UiItem_GoldCatchPnlRole", "UiItem_GoldCatchPnlRoleBuff", "UiItem_GoldCatchCountdown", "UiItem_RoleFx", "UiItem_DropItemFx" };
	}

	public static EDropCatchResourceId[] GetValues()
	{
		return new EDropCatchResourceId[6]
		{
			EDropCatchResourceId.DropItem,
			EDropCatchResourceId.Role,
			EDropCatchResourceId.RoleBuff,
			EDropCatchResourceId.CountDown,
			EDropCatchResourceId.RoleFx,
			EDropCatchResourceId.DropItemFx
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "DropItem", "Role", "RoleBuff", "CountDown", "RoleFx", "DropItemFx" };
	}
}
