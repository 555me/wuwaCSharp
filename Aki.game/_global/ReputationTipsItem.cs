using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class ReputationTipsItem : UiPanelBase
{
	private enum EReputationTipsItem
	{
		Value,
		Sprite
	}

	public ReputationTipsItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public void UpdateItem(int itemId, int max)
	{
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(itemId);
		float fillAmount = (float)itemCountByConfigId / (float)max;
		LguiUtil.Instance.SetLocalText(GetText(0), "ReputationValue", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { itemCountByConfigId, max }));
		GetSprite(1).SetFillAmount(fillAmount);
	}
}
