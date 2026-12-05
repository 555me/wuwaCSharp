using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;

public class RedDotInventoryCollection : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
		EventSystem.Instance.Add(EEventName.OnRemoveItemRedDot, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnResponseCommonItemFinished, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
		EventSystem.Instance.Remove(EEventName.OnRemoveItemRedDot, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnResponseCommonItemFinished, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return InventoryModel.Instance.GetItemMainTypeMapping(InventoryDefine.EItemMainTypeId.Collection)?.HasRedDot() ?? false;
	}

	private void OnAddCommonItemList(IReadOnlyList<IProto_NormalItem> normalItemList)
	{
		EventCheck();
	}
}
