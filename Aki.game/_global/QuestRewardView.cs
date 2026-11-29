using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class QuestRewardView : UiViewBase
{
	private static class EChildType
	{
		public const int MaskButton = 0;

		public const int TitleText = 1;

		public const int TitlePanelItem = 2;

		public const int RewardItemListItem = 3;

		public const int ContinueText = 4;
	}

	private RewardData<ICommonRewardInfo>? RewardData;

	private QuestRewardItemList? RewardItemList;

	public QuestRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedMaskButton));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<RewardItemData>>(EEventName.OnRefreshRewardViewItemList, OnRefreshRewardItemList);
		EventSystem.Instance.Add<EUiTabViewName, int?>(EEventName.ChangeChildView, OnChangeChildView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnRefreshRewardViewItemList, (Delegate)new Action<IReadOnlyList<RewardItemData>>(OnRefreshRewardItemList));
		EventSystem.Instance.Remove(EEventName.ChangeChildView, (Delegate)new Action<EUiTabViewName, int?>(OnChangeChildView));
	}

	protected override void OnStart()
	{
		if (OpenParam is RewardData<ICommonRewardInfo> rewardData)
		{
			RewardData = rewardData;
			RewardItemList = new QuestRewardItemList(((UActorComponent)GetItem(3)).GetOwner());
			if (RefreshTitleVisible())
			{
				RefreshTitle();
			}
			if (RefreshContinueTextVisible())
			{
				RefreshContinueText();
			}
			if (RefreshItemListVisible())
			{
				RefreshItemList();
			}
			string audioId = rewardData.GetRewardInfo().AudioId;
			ItemRewardController.Instance.PlayAudio(audioId);
		}
	}

	protected override void OnAfterDestroy()
	{
		RewardData = null;
	}

	protected override void OnAfterShow()
	{
		EventSystem.Instance.Emit(EEventName.OnShowRewardView);
	}

	protected override void OnBeforeDestroyImplement()
	{
		RewardData.GetRewardInfo().OnCloseCallback?.Invoke();
		ItemRewardModel.Instance.ClearCurrentRewardData();
	}

	private void OnChangeChildView(EUiTabViewName eUiTabViewName, int? o)
	{
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	private void OnClickedMaskButton()
	{
		UiManager.Instance.CloseView(ViewInfo.Name);
	}

	private void OnRefreshRewardItemList(IReadOnlyList<RewardItemData> itemList)
	{
		if (RefreshItemListVisible())
		{
			RefreshItemList();
		}
	}

	private bool RefreshTitleVisible()
	{
		bool flag = !string.IsNullOrEmpty(RewardData.GetRewardInfo().Title);
		GetItem(2).SetUIActive(flag);
		return flag;
	}

	private void RefreshTitle()
	{
		string title = RewardData.GetRewardInfo().Title;
		if (!string.IsNullOrEmpty(title))
		{
			UUIText text = GetText(1);
			LguiUtil.Instance.SetLocalTextNew(text, title);
		}
	}

	private bool RefreshContinueTextVisible()
	{
		bool flag = !string.IsNullOrEmpty(RewardData.GetRewardInfo().ContinueText);
		((UUIItem)GetText(4)).SetUIActive(flag);
		return flag;
	}

	private void RefreshContinueText()
	{
		string continueText = RewardData.GetRewardInfo().ContinueText;
		if (!string.IsNullOrEmpty(continueText))
		{
			UUIText text = GetText(4);
			LguiUtil.Instance.SetLocalTextNew(text, continueText);
		}
	}

	private bool RefreshItemListVisible()
	{
		bool isItemVisible = RewardData.GetRewardInfo().IsItemVisible;
		List<RewardItemData> itemList = RewardData.GetItemList();
		bool flag = isItemVisible && itemList != null && itemList.Count > 0;
		if (RewardItemList.GetActive() != flag)
		{
			RewardItemList.SetActive(flag);
		}
		return flag;
	}

	private void RefreshItemList()
	{
		RewardItemList.Refresh(RewardData.GetItemList());
	}
}
