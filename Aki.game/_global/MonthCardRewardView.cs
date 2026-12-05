using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MonthCardRewardView : UiViewBase
{
	private enum EMonthCardRewardViewComponents
	{
		CloseButton,
		RemainDaysText
	}

	private int RewardId;

	private int RewardCount;

	public MonthCardRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickedClose));
		BtnBindInfo = list2;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.ReceiveMonthCardDataEvent, (Action)OnRefreshView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.ReceiveMonthCardDataEvent, (Action)OnRefreshView);
	}

	private void OnClickedClose()
	{
		UiInteractLogReport.ReportSpaceKeyInteract(EUiInteractSpaceKeyType.MouthCard);
		RewardItemData item = new RewardItemData(RewardId, RewardCount);
		List<RewardItemData> rewardItemDataList = new List<RewardItemData> { item };
		int monthCardRewardId = PayShopConfig.Instance.GetMonthCardRewardId();
		bool isBySplashScreen = (bool)OpenParam;
		ItemRewardController.Instance.OpenCommonRewardView(monthCardRewardId, rewardItemDataList, closeCallback);
		UiManager.Instance.CloseView(ViewInfo.Name);
		void closeCallback()
		{
			if (isBySplashScreen)
			{
				SplashScreenController.Instance.FinishCurTask(ESplashScreenSourceModuleType.MonthCard);
			}
		}
	}

	protected override void OnBeforeShow()
	{
		TItem? localDailyReward = MonthCardModel.Instance.LocalDailyReward;
		RewardId = localDailyReward.Value.ItemData.ItemId;
		RewardCount = localDailyReward.Value.Count;
		RefreshView();
		UiViewSequence.PlaySequence("Loop");
	}

	private void OnRefreshView()
	{
		RefreshView();
	}

	private void RefreshView()
	{
		MonthCardModel.Instance.CanShowDailyRewardView = false;
		GetText(1).SetText(MonthCardModel.Instance.GetRemainDays().ToString(), true);
	}
}
