using System;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;

public class RedDotInventoryWeapon : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<WeaponItem, bool, bool>(EEventName.OnAddWeaponItem, OnAddWeaponItem);
		EventSystem.Instance.Add(EEventName.OnRemoveItemRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<WeaponItem, bool, bool>(EEventName.OnAddWeaponItem, OnAddWeaponItem);
		EventSystem.Instance.Remove(EEventName.OnRemoveItemRedDot, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return InventoryModel.Instance.GetItemMainTypeMapping(InventoryDefine.EItemMainTypeId.Weapon)?.HasRedDot() ?? false;
	}

	private void OnAddWeaponItem(WeaponItem weaponItem, bool bAddFromRole, bool bShowNewTips)
	{
		EventCheck();
	}
}
