using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RogueInfoViewTokenDetailGridBottom : MediumItemGridComponent
{
	private class ERogueInfoViewTokenDetailGridBottomDefine
	{
		public const int ElementItem = 0;

		public const int ElementNumText = 1;
	}

	private CommonElementItem? CommonElementItem;

	protected override string GetResourceId()
	{
		return "UiItem_ItemRogue";
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnActivate()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		CommonElementItem = new CommonElementItem();
		CommonElementItem.CreateThenShowByActorAsync(((UActorComponent)GetItem(0)).GetOwner());
	}

	protected override void OnRefresh(object? param = null)
	{
		if (param is RogueGainEntry rogueGainEntry)
		{
			List<ElementInfo> sortElementInfoArrayByCount = rogueGainEntry.GetSortElementInfoArrayByCount();
			if (sortElementInfoArrayByCount.Count > 0)
			{
				CommonElementItem.Update(sortElementInfoArrayByCount[0].ElementId);
				CommonElementItem.RefreshPanel();
				GetText(1).SetText(sortElementInfoArrayByCount[0].Count.ToString(), true);
			}
		}
	}
}
