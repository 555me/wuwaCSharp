using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeSettleRecordItem : UiPanelBase
{
	private class ERoguelikeSettleRecordItemDefine
	{
		public const int TxtTitle = 0;

		public const int TxtNum = 1;
	}

	public ERoguelikeSettleItemType? ItemType;

	public int Count;

	public RoguelikeSettleRecordItem(ERoguelikeSettleItemType itemType, int num)
	{
		ItemType = itemType;
		Count = num;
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
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetText(1).SetText(Count.ToString(), true);
		ERoguelikeSettleItemType? itemType = ItemType;
		if (itemType.HasValue)
		{
			switch (itemType.GetValueOrDefault())
			{
			case ERoguelikeSettleItemType.KillCount:
				LguiUtil.Instance.SetLocalTextNew(GetText(0), "RoguelikeSettleKill");
				break;
			case ERoguelikeSettleItemType.TokenCount:
				LguiUtil.Instance.SetLocalTextNew(GetText(0), "RoguelikeSettleToken");
				break;
			case ERoguelikeSettleItemType.MoneyCount:
				LguiUtil.Instance.SetLocalTextNew(GetText(0), "RoguelikeSettleMoney");
				break;
			}
		}
	}
}
