using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;

public class ActivityFunPlayRewardView : UiPanelBase
{
	private class EComponents
	{
		public const int Title = 0;

		public const int ItemScroller = 1;

		public const int UnFinishedText = 2;

		public const int SprDone = 3;

		public const int FinishButton = 4;

		public const int FinishedItem = 5;
	}

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem> RewardScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (4, new Action(OnClickFinishButton));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(scrollViewWithScrollbar, Function);
		AddEventListener();
		CommonItemSmallItemGrid Function()
		{
			return CreatePropItem();
		}
	}

	protected void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ActivityFunPlayInfoRefresh, (Action)OnGetFunPlayReward);
	}

	protected void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ActivityFunPlayInfoRefresh, (Action)OnGetFunPlayReward);
	}

	private void OnGetFunPlayReward()
	{
		Refresh();
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid
		{
			ShowReceivedCallBack = (TItem _) => ActivityFunPlayModel.Instance.GetCurrentChallengeData()?.CheckRewardStatus((FunPlayChallengeRewardStatus)2) ?? false
		};
	}

	private void OnClickFinishButton()
	{
		int? num = ActivityFunPlayModel.Instance.GetCurrentChallengeData()?.GetChallengeId();
		if (!num.HasValue)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)88, "当前趣味玩法关卡数据为空", default(ReadOnlySpan<(string, object)>));
		}
		else
		{
			ActivityFunPlayController.Instance.ChallengeAwardRequest(num.Value);
		}
	}

	public void Refresh()
	{
		RefreshReward();
		RefreshContentState();
	}

	private void RefreshReward()
	{
		List<TItem> list = ActivityFunPlayModel.Instance.GetCurrentChallengeData()?.GetPreviewReward();
		if (list != null)
		{
			RewardScrollView?.RefreshByData(list);
		}
	}

	private void RefreshContentState()
	{
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		ActivityFunPlayChallengeData currentChallengeData = ActivityFunPlayModel.Instance.GetCurrentChallengeData();
		if (currentChallengeData == null)
		{
			Log.Instance.Error((ELogModule)289, (ELogAuthor)88, "趣味玩法关卡数据空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(currentChallengeData.CheckRewardStatus((FunPlayChallengeRewardStatus)0));
		}
		UUIItem? item = GetItem(5);
		if (item != null)
		{
			item.SetUIActive(currentChallengeData.CheckRewardStatus((FunPlayChallengeRewardStatus)1));
		}
		UUIButtonComponent? button = GetButton(4);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(currentChallengeData.CheckRewardStatus((FunPlayChallengeRewardStatus)1));
		}
		UUISprite? sprite = GetSprite(3);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(currentChallengeData.CheckRewardStatus((FunPlayChallengeRewardStatus)2));
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}
}
