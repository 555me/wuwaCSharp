using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Chronicle.View;

internal sealed class ChronicleQuestPopConditions : UiPanelBase
{
	private enum EChildType
	{
		Title,
		Scroll,
		Viewport,
		Content,
		Item
	}

	private GenericScrollViewNew<ChronicleQuestPopConditionItem, ChronicleUnlockConditionData>? Scroll;

	private int QuestId;

	public Action<ChronicleUnlockConditionData>? OnClickCondition;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "QuestTree_UnlockCondition");
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		Func<ChronicleQuestPopConditionItem> gridProxyCreateFunction = () => new ChronicleQuestPopConditionItem
		{
			OnClick = (ChronicleUnlockConditionData condition) =>
			{
				OnClickCondition?.Invoke(condition);
			}
		};
		AActor owner = ((UActorComponent)GetItem(4)).GetOwner();
		Scroll = new GenericScrollViewNew<ChronicleQuestPopConditionItem, ChronicleUnlockConditionData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), isRefreshAsync: false, (UUILayoutBase?)(object)GetVerticalLayout(3));
	}

	public void Refresh(int questId)
	{
		if (QuestId == questId)
		{
			RefreshStates();
			return;
		}
		QuestId = questId;
		((UUIScrollViewComponent)GetScrollViewWithScrollbar(1)).SetScrollProgress(0f);
		Scroll.RefreshByData(ChronicleModel.Instance.GetBranchUnlockConditions(questId));
	}

	public void RefreshStates()
	{
		foreach (ChronicleQuestPopConditionItem scrollItem in Scroll.GetScrollItemList())
		{
			scrollItem.RefreshState();
		}
	}
}
