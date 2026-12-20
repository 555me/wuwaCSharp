using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public class AreaTaskItem : SyncGridProxyAbstract<ArchipelagoAreaTaskItemData>
{
	private int CurrentAreaId;

	private ActivityTaskData TaskData;

	private GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>? RewardScrollView;

	protected ActivityArchipelagoData ActivityBaseData;

	private AreaTaskBtnProxy? GotoBtnProxy;

	private AreaTaskBtnProxy? RewardBtnProxy;

	public AreaTaskItem(ActivityArchipelagoData activityBaseData)
	{
		ActivityBaseData = activityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIButtonComponent)),
			(6, typeof(UUIButtonComponent)),
			(7, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		RewardScrollView = new GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>(GetScrollViewWithScrollbar(2), InitRewardItem);
		InitGotoBtnProxy();
		InitRewardBtnProxy();
		UUIText? text = GetText(1);
		text.SetFontSize(40f);
		text.outlineSize = 2;
		text.outlineColor = FColor.FromHex("0000001F");
	}

	public override void Refresh(ArchipelagoAreaTaskItemData data)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		CurrentAreaId = data.AreaData.AreaId;
		if (data.UnlockJumpId.HasValue)
		{
			RefreshAsLockGuide(data.UnlockJumpId.Value, data.UnlockHintText ?? "");
			return;
		}
		TaskData = data.TaskData;
		ArchipelagoTask value = ActivityArchipelagoConfig.Instance.GetArchipelagoTaskConfig(TaskData.Id).Value;
		bool flag = TaskData.Status == EActivityTaskState.FinishedAndClaimed;
		int num = ((value.JumpId > 0) ? value.JumpId : value.ConditionalJumpId);
		bool value2 = num > 0 && TaskData.Status == EActivityTaskState.Active;
		bool flag2 = TaskData.Status == EActivityTaskState.FinishedAndUnclaimed;
		((UUIItem)GetText(0)).SetUIActive(true);
		((UUIItem)GetText(1)).SetUIActive(true);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(2)).RootUIComp.Get().SetUIActive(true);
		GetItem(7).SetUIActive(flag);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), value.Name);
		GetText(1).SetText($"<color=#382920>{Math.Min(TaskData.Current, TaskData.Target)}</color>/<color=#817574>{TaskData.Target}</color>", true);
		RefreshRewardData(value.TaskReward);
		GotoBtnProxy?.SetClickFunction(OnGotoBtnClick);
		GotoBtnProxy?.SetTextById("NewFederationEnterName_Text");
		SetButtonUiActive(6, value2);
		SetButtonUiActive(5, flag2);
		GetItem(4).SetUIActive(num == 0 && !flag && !flag2);
	}

	private void RefreshAsLockGuide(int jumpId, string hintText)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(0)).SetUIActive(true);
		((UUIItem)GetText(1)).SetUIActive(false);
		((ULGUIBehaviour)GetScrollViewWithScrollbar(2)).RootUIComp.Get().SetUIActive(false);
		GetItem(4).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		SetButtonUiActive(5, value: false);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), hintText);
		GotoBtnProxy?.SetClickFunction(() =>
		{
			if (jumpId > 0)
			{
				SkipTaskManager.RunByConfigId(jumpId);
			}
		});
		GotoBtnProxy?.SetTextById("NewFederationEnterName_Text");
		SetButtonUiActive(6, jumpId > 0);
	}

	public UUIItem? GetFirstUiItem()
	{
		return RootItem;
	}

	private ActivitySmallItemGrid InitRewardItem()
	{
		return new ActivitySmallItemGrid();
	}

	private void InitGotoBtnProxy()
	{
		AActor owner = ((UActorComponent)GetButton(6)).GetOwner();
		if (GotoBtnProxy == null)
		{
			GotoBtnProxy = new AreaTaskBtnProxy();
			GotoBtnProxy.CreateThenShowByActor(owner);
		}
		GotoBtnProxy.SetClickFunction(OnGotoBtnClick);
		GotoBtnProxy.SetTextById("NewFederationEnterName_Text");
	}

	private void InitRewardBtnProxy()
	{
		AActor owner = ((UActorComponent)GetButton(5)).GetOwner();
		if (RewardBtnProxy == null)
		{
			RewardBtnProxy = new AreaTaskBtnProxy();
			RewardBtnProxy.CreateThenShowByActor(owner);
		}
		RewardBtnProxy.SetClickFunction(OnRewardBtnClick);
		RewardBtnProxy.SetTextById("NewFederationGetReward_Text");
	}

	private void RefreshRewardData(int rewardId)
	{
		List<IItemGridData> list = new List<IItemGridData>();
		foreach (TItem dropPackagePreviewItem in RewardConfig.Instance.GetDropPackagePreviewItemList(rewardId))
		{
			ItemGridData item = new ItemGridData
			{
				Item = dropPackagePreviewItem,
				HasClaimed = (TaskData.Status == EActivityTaskState.FinishedAndClaimed)
			};
			list.Add(item);
		}
		RewardScrollView.RefreshByData(list);
	}

	private void OnGotoBtnClick()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		ArchipelagoTask value = ActivityArchipelagoConfig.Instance.GetArchipelagoTaskConfig(TaskData.Id).Value;
		int num = ((value.JumpId > 0) ? value.JumpId : value.ConditionalJumpId);
		if (num != 0)
		{
			SkipTaskManager.RunByConfigId(num);
		}
	}

	private void OnRewardBtnClick()
	{
		if (CurrentAreaId <= 0)
		{
			return;
		}
		List<ActivityTaskData> areaTaskDataList = ActivityBaseData.GetAreaTaskDataList(CurrentAreaId);
		List<int> list = new List<int>();
		foreach (ActivityTaskData item in areaTaskDataList)
		{
			if (item.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				list.Add(item.Id);
			}
		}
		if (list.Count > 0)
		{
			ActivityArchipelagoController.Instance.RequestMultiArchipelagoTaskReward(list.ToArray());
		}
	}

	protected override void OnBeforeDestroy()
	{
		RewardScrollView = null;
	}
}
