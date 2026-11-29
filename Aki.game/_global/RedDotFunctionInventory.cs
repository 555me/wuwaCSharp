using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class RedDotFunctionInventory : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
		EventSystem.Instance.Add<IReadOnlyList<WeaponItem>, bool, bool>(EEventName.OnAddWeaponItemList, OnAddWeaponItemList);
		EventSystem.Instance.Add<IReadOnlyList<PhantomItem>, bool>(EEventName.OnAddPhantomItemList, OnAddPhantomItemList);
		EventSystem.Instance.Add(EEventName.OnRemoveItemRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnAddCommonItemList, (Delegate)new Action<IReadOnlyList<IProto_NormalItem>>(OnAddCommonItemList));
		EventSystem.Instance.Remove(EEventName.OnAddWeaponItemList, (Delegate)new Action<IReadOnlyList<WeaponItem>, bool, bool>(OnAddWeaponItemList));
		EventSystem.Instance.Remove(EEventName.OnAddPhantomItemList, (Delegate)new Action<IReadOnlyList<PhantomItem>, bool>(OnAddPhantomItemList));
		EventSystem.Instance.Remove(EEventName.OnRemoveItemRedDot, (Action)EventCheck);
	}

	private void OnAddCommonItemList(IReadOnlyList<IProto_NormalItem> normalItemList)
	{
		EventCheck();
	}

	private void OnAddWeaponItemList(IReadOnlyList<WeaponItem> weaponItem, bool bAddFromRole, bool bShowNewTips)
	{
		EventCheck();
	}

	private void OnAddPhantomItemList(IReadOnlyList<PhantomItem> phantomItemList, bool isCatch)
	{
		EventCheck();
	}

	protected override bool OnCheck(int id)
	{
		return InventoryModel.Instance.HasRedDot();
	}
}
