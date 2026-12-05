using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRegressTaskScrollItemPanel : UiPanelBase
{
	private class EComponents
	{
		public const int StripBtn = 0;

		public const int NameTxt = 1;

		public const int LinePanel = 2;

		public const int NumTxt = 3;

		public const int ItemBaseB = 4;

		public const int DoneSpr = 5;

		public const int DoingTxt = 6;

		public const int BtnSecConfirm = 7;

		public const int RecommendTxt = 8;

		public const int SprDone = 9;

		public const int BtnSecConfirmB = 10;
	}

	private SmallItemGrid? ItemGrid;

	private ActivityRegressTaskDynamicData? Data;

	private ButtonItem? ButtonItemE;

	private ButtonItem? ButtonItemB;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIItem)),
			(10, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		ItemGrid = new SmallItemGrid();
		ItemGrid.Initialize(((UActorComponent)GetItem(4)).GetOwner());
		ItemGrid.BindOnCanExecuteChange((object? _, bool _, EToggleState _) => false);
		ItemGrid.BindOnExtendToggleClicked(OnExtendToggleClicked);
		UUIItem item = GetItem(7);
		ButtonItemE = new ButtonItem(item);
		ButtonItemE.SetFunction(OnConfirmBtnClick);
		ButtonItemE.SetShowText("RecallActivity_Go");
		UUIItem item2 = GetItem(10);
		ButtonItemB = new ButtonItem(item2);
		ButtonItemB.SetFunction(OnConfirmBtnClick);
	}

	public void RefreshByData(ActivityRegressTaskDynamicData data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		Nullable config = data.Config;
		ERegressRewardState taskRewardStateForShow = GetTaskRewardStateForShow();
		UUIText text = GetText(1);
		LguiUtil instance = LguiUtil.Instance;
		RegressQuest value = config.Value;
		instance.SetLocalTextNew(text, value.TargetName);
		UUIText text2 = GetText(8);
		if (data.TaskType == ERegressTaskType.Constant)
		{
			SetupConstantTaskVisuals();
		}
		else
		{
			SetupDailyTaskVisuals();
		}
		if (taskRewardStateForShow == ERegressRewardState.Claim)
		{
			text2.SetText("", true);
		}
		IRegressRewardItemInfo regressTaskRewardItemInfo = ActivityRegressModel.Instance.GetRegressTaskRewardItemInfo(config.Value);
		ActivityRegressHelper.RefreshItemGridByData(ItemGrid, regressTaskRewardItemInfo);
		Nullable itemInfo = regressTaskRewardItemInfo.ItemInfo;
		int itemCount = regressTaskRewardItemInfo.ItemCount;
		bool item = regressTaskRewardItemInfo.RewardState == ERegressRewardState.UnReach;
		bool item2 = false;
		bool item3 = regressTaskRewardItemInfo.RewardState == ERegressRewardState.Claim;
		ActivityRegressHelper.RefreshItemGrid(ItemGrid, itemInfo.Value, itemCount, (lockVisible: item, receivableVisible: item2, receivedVisible: item3));
		ButtonItemE.SetUiActive(taskRewardStateForShow == ERegressRewardState.UnReach);
		ButtonItemB.SetUiActive(taskRewardStateForShow == ERegressRewardState.Reached);
		((UUIItem)GetText(6)).SetUIActive(false);
		GetItem(5).SetUIActive(taskRewardStateForShow == ERegressRewardState.Claim);
		GetItem(9).SetUIActive(taskRewardStateForShow == ERegressRewardState.Claim);
	}

	private void SetupConstantTaskVisuals()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_021c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		//IL_0246: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = Data.Config;
		RegressQuest value = config.Value;
		int id = value.Id;
		(int, int) taskProgressTuple = ActivityRegressModel.Instance.ActivityData.GetTaskProgressTuple(id);
		int item = taskProgressTuple.Item1;
		int item2 = taskProgressTuple.Item2;
		UUIText text = GetText(3);
		((UUIItem)text).SetUIActive(true);
		text.SetText($"{item}/{item2}", true);
		ERegressRewardState taskRewardState = ActivityRegressModel.Instance.ActivityData.GetTaskRewardState(id);
		LguiUtil.Instance.SetLocalTextNew(text, "RecallActivity_Task_Tips", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			item.ToString(),
			item2.ToString()
		}));
		GetItem(2).SetUIActive(true);
		value = config.Value;
		int taskSubType = value.TaskSubType;
		if (taskSubType == 1)
		{
			Quest firstShowQuestByType = QuestNewModel.Instance.GetFirstShowQuestByType(1);
			RoleQuest firstShowRoleQuest = ActivityRegressModel.Instance.GetFirstShowRoleQuest();
			if (firstShowQuestByType == null && firstShowRoleQuest == null && taskRewardState != ERegressRewardState.Reached)
			{
				GetItem(2).SetUIActive(false);
				((UUIItem)text).SetUIActive(false);
				LguiUtil.Instance.SetLocalTextNew(GetText(1), "Recall_task_new_Finish01");
				GetText(8).SetText("", true);
			}
			else if (firstShowQuestByType != null)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(8), "RecallActivity_Recommended_Role", new _003C_003Ez__ReadOnlySingleElementList<object>(firstShowQuestByType.Name));
			}
			else if (firstShowRoleQuest != null)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(8), "RecallActivity_Recommended_Role", new _003C_003Ez__ReadOnlySingleElementList<object>(firstShowRoleQuest.Name));
			}
			else
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(8), "RecallActivity_Recommended_Role_Lock");
			}
		}
		if (taskSubType != 2)
		{
			return;
		}
		bool flag = ExploreProgressModel.Instance.IsCollectAllStageReward();
		if (flag && taskRewardState != ERegressRewardState.Reached)
		{
			GetItem(2).SetUIActive(false);
			((UUIItem)text).SetUIActive(false);
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "Recall_task_new_Finish02");
		}
		else
		{
			Nullable minExploreAreaInfo = ActivityRegressHelper.GetMinExploreAreaInfo();
			if (minExploreAreaInfo.HasValue)
			{
				Area value2 = minExploreAreaInfo.Value;
				int deliveryMarkId = value2.DeliveryMarkId;
				Nullable configMark = MapConfig.Instance.GetConfigMark(deliveryMarkId);
				TextConfig instance = TextConfig.Instance;
				MapMark value3 = configMark.Value;
				string multiText = instance.GetMultiText(value3.MarkTitle);
				LguiUtil.Instance.SetLocalTextNew(GetText(8), "RecallActivity_Recommended_Area", new _003C_003Ez__ReadOnlySingleElementList<object>(multiText));
			}
		}
		if (flag)
		{
			GetText(8).SetText("", true);
		}
	}

	private void SetupDailyTaskVisuals()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = Data.Config;
		RegressQuest value = config.Value;
		int id = value.Id;
		(int, int) taskProgressTuple = ActivityRegressModel.Instance.ActivityData.GetTaskProgressTuple(id);
		int item = taskProgressTuple.Item1;
		int item2 = taskProgressTuple.Item2;
		UUIText? text = GetText(3);
		((UUIItem)text).SetUIActive(true);
		text.SetText($"({item}/{item2})", true);
		GetText(8).SetText("", true);
	}

	private ERegressRewardState GetTaskRewardStateForShow()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = Data.Config;
		RegressQuest value = config.Value;
		int id = value.Id;
		value = config.Value;
		int taskType = value.TaskType;
		ERegressRewardState eRegressRewardState = ActivityRegressModel.Instance.ActivityData.GetTaskRewardState(id);
		if (taskType != 0)
		{
			return eRegressRewardState;
		}
		value = Data.Config.Value;
		int taskSubType = value.TaskSubType;
		if (taskSubType == 1)
		{
			int? firstUnFinishMainQuestId = ActivityRegressModel.Instance.GetFirstUnFinishMainQuestId();
			RoleQuest firstShowRoleQuest = ActivityRegressModel.Instance.GetFirstShowRoleQuest();
			if (!firstUnFinishMainQuestId.HasValue && firstShowRoleQuest == null && eRegressRewardState != ERegressRewardState.Reached)
			{
				eRegressRewardState = ERegressRewardState.Claim;
			}
		}
		if (taskSubType == 2 && ExploreProgressModel.Instance.IsCollectAllStageReward() && eRegressRewardState != ERegressRewardState.Reached)
		{
			eRegressRewardState = ERegressRewardState.Claim;
		}
		return eRegressRewardState;
	}

	private void OnConfirmBtnClick(int _)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = Data.Config;
		ActivityRegressData activityData = ActivityRegressModel.Instance.ActivityData;
		RegressQuest value = config.Value;
		switch (activityData.GetTaskRewardState(value.Id))
		{
		case ERegressRewardState.UnReach:
			ActivityRegressController.Instance.JumpByQuestConfig(Data.Config.Value);
			break;
		case ERegressRewardState.Reached:
		{
			if (ActivityRegressModel.Instance.ActivityData.IsRegressTaskScoreOverExp())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("RecallActivity_Task_Max");
			}
			ActivityRegressController instance = ActivityRegressController.Instance;
			value = config.Value;
			instance.RequestClaimTaskReward(value.Id);
			break;
		}
		}
	}

	private void OnExtendToggleClicked(MediumItemGridExtendCallback _)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = Data.Config;
		ItemInfo value = ActivityRegressModel.Instance.GetRegressTaskRewardItemInfo(config.Value).ItemInfo.Value;
		int id = value.Id;
		ItemController.Instance.OpenItemTipsByItemId(id);
	}
}
