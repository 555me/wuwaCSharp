using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeBossChallengeDebuffListItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtTitle = 0;

		public const int DebuffItemScroll = 1;

		public const int UiItemBossDebuffItem = 2;

		public const int TogDescMode = 3;
	}

	private GenericScrollViewNew<RoguelikeBossChallengeDebuffItem, RoguelikeBossChallengeBuffData>? DebuffScrollView;

	private List<RoguelikeBossChallengeBuffData> CurrentDataList = new List<RoguelikeBossChallengeBuffData>();

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		span[num2] = (3, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action<EToggleState>(OnTogDescModeChanged));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		Func<RoguelikeBossChallengeDebuffItem> gridProxyCreateFunction = CreateBossDebuffItem;
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		DebuffScrollView = new GenericScrollViewNew<RoguelikeBossChallengeDebuffItem, RoguelikeBossChallengeBuffData>(scrollViewWithScrollbar, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
		RefreshToggleState();
	}

	public void RefreshDebuffList(List<RoguelikeBossChallengeBuffData> dataList, int currentBossId)
	{
		CurrentDataList = dataList;
		UpdateDataDescMode();
		DebuffScrollView?.RefreshByData(dataList, () =>
		{
			OnDebuffListRefreshed(currentBossId);
		});
	}

	public void RefreshToggleState()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(RoguelikeModel.Instance.GetDescModel() == EDescModel.SIMPLE);
		UUIExtendToggle? extendToggle = GetExtendToggle(3);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, true, false, false);
		}
	}

	public void OnDescModelChange()
	{
		RefreshToggleState();
		UpdateDataDescMode();
		DebuffScrollView?.RefreshByData(CurrentDataList);
	}

	protected override void OnBeforeDestroy()
	{
		DebuffScrollView = null;
		CurrentDataList = new List<RoguelikeBossChallengeBuffData>();
	}

	private void UpdateDataDescMode()
	{
		EDescModel descModel = RoguelikeModel.Instance.GetDescModel();
		foreach (RoguelikeBossChallengeBuffData currentData in CurrentDataList)
		{
			currentData.DescMode = descModel;
		}
	}

	private void OnDebuffListRefreshed(int currentBossId)
	{
		if (DebuffScrollView != null)
		{
			DebuffScrollView.ScrollToTop(0);
			PlayCurrentBossStartSequence(DebuffScrollView.GetScrollItemList(), currentBossId);
		}
	}

	private void PlayCurrentBossStartSequence(List<RoguelikeBossChallengeDebuffItem> itemList, int currentBossId)
	{
		if (currentBossId == 0)
		{
			return;
		}
		foreach (RoguelikeBossChallengeDebuffItem item in itemList)
		{
			if (item.IsCurrentBossBuff(currentBossId))
			{
				item.PlayStartSequence();
			}
		}
	}

	private void OnTogDescModeChanged(EToggleState state)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		RoguelikeModel.Instance.UpdateDescModel((int)state == 1);
	}

	private RoguelikeBossChallengeDebuffItem CreateBossDebuffItem()
	{
		return new RoguelikeBossChallengeDebuffItem();
	}

	public RoguelikeBossChallengeDebuffItem? GetUiItemByIndex(int index)
	{
		if (DebuffScrollView == null)
		{
			return null;
		}
		GenericLayout<RoguelikeBossChallengeDebuffItem, RoguelikeBossChallengeBuffData>? genericLayout = DebuffScrollView.GetGenericLayout();
		if (genericLayout != null && genericLayout.IsLock)
		{
			return null;
		}
		return DebuffScrollView.GetScrollItemByIndex(index);
	}
}
