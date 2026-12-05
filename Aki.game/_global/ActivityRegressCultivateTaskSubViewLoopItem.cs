using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class ActivityRegressCultivateTaskSubViewLoopItem : GridProxyAbstract<IActivityRegressRoleCultivateSubViewLoopData>
{
	private class EActivityRegressCultivateTaskSubViewLoopItemComponents
	{
		public const int TxtName = 0;

		public const int TxtNum = 1;

		public const int SVRoot = 2;

		public const int SVItem = 3;

		public const int BtnSecConfirmE2 = 4;

		public const int DoneRoot = 5;

		public const int BtnSecConfirmB2 = 6;

		public const int DoingRoot = 7;
	}

	private IActivityRegressRoleCultivateSubViewLoopData? Data;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardScrollView;

	private ButtonItem? ButtonItemE;

	private ButtonItem? ButtonItemB;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIItem)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		RewardScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(2), CreatePropItem);
		UUIItem item = GetItem(4);
		ButtonItemE = new ButtonItem(item);
		ButtonItemE.SetFunction(OnConfirmBtnClick);
		ButtonItemE.SetShowText("RecallActivity_Go");
		UUIItem item2 = GetItem(6);
		ButtonItemB = new ButtonItem(item2);
		ButtonItemB.SetShowText("CollectActivity_state_CanRecive");
		ButtonItemB.SetFunction(OnConfirmBtnClick);
	}

	public override void Refresh(IActivityRegressRoleCultivateSubViewLoopData data, bool isSelected, int gridIndex)
	{
		Data = data;
		RefreshName();
		RefreshProgress();
		RefreshState();
		RefreshRewardLayout();
	}

	private void RefreshName()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		LguiUtil instance = LguiUtil.Instance;
		RegressQuest config = Data.Config;
		instance.SetLocalTextNew(text, config.TargetName);
	}

	private void RefreshProgress()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		RegressQuest config = Data.Config;
		int id = config.Id;
		var (value, value2) = ActivityRegressModel.Instance.ActivityData.GetTaskProgressTuple(id);
		GetText(1).SetText($"{value}/{value2}", true);
	}

	private void RefreshState()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		RegressQuest config = Data.Config;
		int id = config.Id;
		ERegressRewardState taskRewardState = ActivityRegressModel.Instance.ActivityData.GetTaskRewardState(id);
		GetItem(7).SetUIActive(false);
		GetItem(5).SetUIActive(taskRewardState == ERegressRewardState.Claim);
		ButtonItemE.SetUiActive(taskRewardState == ERegressRewardState.UnReach);
		ButtonItemB.SetUiActive(taskRewardState == ERegressRewardState.Reached);
	}

	private void RefreshRewardLayout()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ActivityRegressModel instance = ActivityRegressModel.Instance;
		RegressQuest config = Data.Config;
		List<TItem> dropPreviewRewardItemListForPreview = instance.GetDropPreviewRewardItemListForPreview(config.TargetReward);
		RewardScrollView.RefreshByData(dropPreviewRewardItemListForPreview);
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid();
	}

	private void OnConfirmBtnClick(int _)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		RegressQuest config = Data.Config;
		switch (ActivityRegressModel.Instance.ActivityData.GetTaskRewardState(config.Id))
		{
		case ERegressRewardState.UnReach:
			SkipTaskManager.RunByConfigId(config.AccessPathId);
			break;
		case ERegressRewardState.Reached:
			ActivityRegressController.Instance.RequestClaimTaskReward(config.Id);
			break;
		}
	}
}
