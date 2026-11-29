using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Coop;

public class CoopSpRewardView : UiViewBase
{
	private CoopActivityData? ActivityData;

	private GenericScrollViewNew<CoopSpRewardItem, CoopSpRewardData> RewardLayout;

	public CoopSpRewardView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIScrollViewWithScrollbarComponent)),
			(2, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnCloseBtnClick)) };
	}

	protected override void OnStart()
	{
		ActivityData = OpenParam as CoopActivityData;
		RewardLayout = new GenericScrollViewNew<CoopSpRewardItem, CoopSpRewardData>(GetScrollViewWithScrollbar(1), CreateRewardItem);
		RefreshRewardLayout(isPlayAnim: true);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnCoopLevelUpdate, (Action)OnDataUpdate);
		EventSystem.Instance.Add(EEventName.OnCoopSpUpdate, (Action)OnDataUpdate);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnCoopLevelUpdate, (Action)OnDataUpdate);
		EventSystem.Instance.Remove(EEventName.OnCoopSpUpdate, (Action)OnDataUpdate);
	}

	private void OnDataUpdate()
	{
		RefreshRewardLayout();
	}

	private void RefreshRewardLayout(bool isPlayAnim = false)
	{
		RewardLayout.RefreshByData(ActivityData.CoopSpRewardDataList, () =>
		{
			UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(1);
			if (scrollViewWithScrollbar != null)
			{
				((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(0f);
			}
		}, isPlayAnim);
	}

	private CoopSpRewardItem CreateRewardItem()
	{
		return new CoopSpRewardItem
		{
			OnRewardBtnClick = OnRewardBtnClick
		};
	}

	private void OnRewardBtnClick()
	{
		CoopActivityController.Instance.RequestCoopSpReward(ActivityData);
	}

	private void OnCloseBtnClick()
	{
		CloseMe();
	}
}
