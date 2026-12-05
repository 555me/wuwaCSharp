using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class RegressBpTaskItem : GridProxyAbstract<RegressQuest>
{
	private class EMissionComponents
	{
		public const int TxtName = 0;

		public const int TxtProgress = 1;

		public const int RewardScroll = 2;

		public const int ItemReward = 3;

		public const int BtnJump = 4;

		public const int SpriteMask = 5;

		public const int BtnGetReward = 6;

		public const int TxtDoing = 7;

		public const int PanelTag = 8;

		public const int SpriteTagBlue = 9;

		public const int SpriteTagYellow = 10;

		public const int TxtTagDesc = 11;
	}

	private Nullable Data;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? RewardListView;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUISprite)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIText)),
			(8, typeof(UUIItem)),
			(9, typeof(UUISprite)),
			(10, typeof(UUISprite)),
			(11, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickBtn)),
			(6, new Action(OnClickBtn))
		};
	}

	protected override void OnStart()
	{
		RewardListView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(2), CreateRewardItem);
	}

	private CommonItemSmallItemGrid CreateRewardItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh(RegressQuest data, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		GridIndex = gridIndex;
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, data.TargetName);
		int id = data.Id;
		(int, int) taskProgressTuple = ActivityRegressModel.Instance.ActivityData.GetTaskProgressTuple(id);
		int item = taskProgressTuple.Item1;
		int item2 = taskProgressTuple.Item2;
		UUIText text2 = GetText(1);
		if (IsShowTag() && data.TaskType == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(text2, "Recall_BP_Task_Repeat", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { item, item2 }));
		}
		else
		{
			text2.SetText($"{item}/{item2}", true);
		}
		ERegressRewardState taskRewardState = ActivityRegressModel.Instance.ActivityData.GetTaskRewardState(id);
		RefreshRewardLayout();
		((ULGUIBehaviour)GetButton(4)).RootUIComp.Get().SetUIActive(taskRewardState == ERegressRewardState.UnReach);
		((ULGUIBehaviour)GetButton(6)).RootUIComp.Get().SetUIActive(taskRewardState == ERegressRewardState.Reached);
		((UUIItem)GetSprite(5)).SetUIActive(taskRewardState == ERegressRewardState.Claim);
		RefreshTag();
	}

	private void RefreshRewardLayout()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ActivityRegressModel instance = ActivityRegressModel.Instance;
		RegressQuest value = Data.Value;
		List<TItem> dropPreviewRewardItemListForPreview = instance.GetDropPreviewRewardItemListForPreview(value.TargetReward);
		RewardListView.RefreshByData(dropPreviewRewardItemListForPreview);
	}

	private bool IsShowTag()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		RegressQuest value = Data.Value;
		ERegressTaskType taskType = (ERegressTaskType)value.TaskType;
		ERegressConstantTaskSubType taskSubType = (ERegressConstantTaskSubType)value.TaskSubType;
		bool flag = taskType == ERegressTaskType.Cultivate || taskType == ERegressTaskType.Once;
		if (taskType == ERegressTaskType.Constant && taskSubType != ERegressConstantTaskSubType.Explore && taskSubType != ERegressConstantTaskSubType.MainQuestAndRole)
		{
			flag = true;
		}
		return !flag;
	}

	private void RefreshTag()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		RegressQuest value = Data.Value;
		UUIItem item = GetItem(8);
		ERegressTaskType taskType = (ERegressTaskType)value.TaskType;
		if (!IsShowTag())
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(true);
		UUISprite sprite = GetSprite(9);
		UUISprite sprite2 = GetSprite(10);
		UUIText text = GetText(11);
		switch (taskType)
		{
		case ERegressTaskType.Constant:
			((UUIItem)sprite).SetUIActive(true);
			((UUIItem)sprite2).SetUIActive(false);
			LguiUtil.Instance.SetLocalTextNew(text, "Recall_BP_Task_Type_2");
			break;
		case ERegressTaskType.Daily:
			((UUIItem)sprite).SetUIActive(false);
			((UUIItem)sprite2).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text, "Recall_BP_Task_Type_1");
			break;
		}
	}

	private void OnClickBtn()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		RegressQuest value = Data.Value;
		int id = value.Id;
		switch (ActivityRegressModel.Instance.ActivityData.GetTaskRewardState(id))
		{
		case ERegressRewardState.UnReach:
			ActivityRegressController.Instance.JumpByQuestConfig(value);
			break;
		case ERegressRewardState.Reached:
			if (ActivityRegressModel.Instance.ActivityData.IsRegressTaskScoreOverExp())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("RecallActivity_Task_Max");
			}
			ActivityRegressController.Instance.RequestClaimTaskReward(id);
			break;
		}
	}
}
