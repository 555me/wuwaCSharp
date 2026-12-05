using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;

public class RedDotInventoryPhantom : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<IReadOnlyList<PhantomItem>, bool>(EEventName.OnAddPhantomItemList, OnAddPhantomItemList);
		EventSystem.Instance.Add(EEventName.OnRemoveItemRedDot, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<IReadOnlyList<PhantomItem>, bool>(EEventName.OnAddPhantomItemList, OnAddPhantomItemList);
		EventSystem.Instance.Remove(EEventName.OnRemoveItemRedDot, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return InventoryModel.Instance.GetItemMainTypeMapping(InventoryDefine.EItemMainTypeId.Phantom)?.HasRedDot() ?? false;
	}

	private void OnAddPhantomItemList(IReadOnlyList<PhantomItem> weaponItem, bool isCatch)
	{
		EventCheck();
	}
}
