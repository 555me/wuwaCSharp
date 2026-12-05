using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;

public class RedDotInventoryCommon : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnRemoveItemRedDot, (Action)EventCheck);
		EventSystem.Instance.Add(EEventName.OnResponseCommonItemFinished, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.RedDotRefreshItemData, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnRemoveItemRedDot, (Action)EventCheck);
		EventSystem.Instance.Remove(EEventName.OnResponseCommonItemFinished, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return InventoryModel.Instance.GetItemMainTypeMapping(InventoryDefine.EItemMainTypeId.Common)?.HasRedDot() ?? false;
	}
}
