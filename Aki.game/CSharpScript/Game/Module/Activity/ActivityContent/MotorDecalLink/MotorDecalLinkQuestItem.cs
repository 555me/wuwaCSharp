using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink;

public class MotorDecalLinkQuestItem : GridProxyAbstract<MotorDecalLinkQuestViewModel>
{
	private GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>? RewardScrollView;

	private MotorDecalLinkQuestViewModel? CurrentQuestViewModel;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIButtonComponent)),
			(0, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIText)),
			(6, typeof(UUIScrollViewWithScrollbarComponent)),
			(7, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickReceive)),
			(0, new Action(OnClickSkip))
		};
	}

	protected override void OnStart()
	{
		RewardScrollView = new GenericScrollViewNew<ActivitySmallItemGrid, IItemGridData>(GetScrollViewWithScrollbar(6), InitRewardGridItem);
		GetItem(4).SetUIActive(false);
	}

	private ActivitySmallItemGrid InitRewardGridItem()
	{
		return new ActivitySmallItemGrid();
	}

	private void OnClickReceive()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		MotorDecalLinkUtil.Debug("OnClickReceive", default(ReadOnlySpan<(string, object)>));
		MotorDecalLinkQuestViewModel currentQuestViewModel = CurrentQuestViewModel;
		if (currentQuestViewModel != null)
		{
			UUIButtonComponent button = GetButton(1);
			((UUISelectableComponent)button).SetSelfInteractive(false);
			UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(MotorDecalLinkController.Instance.ReceiveRewardByIpRequest(currentQuestViewModel.ActivityId, currentQuestViewModel.IpId), (Action)(() =>
			{
				((UUISelectableComponent)button).SetSelfInteractive(true);
			})));
		}
	}

	private void OnClickSkip()
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		MotorDecalLinkQuestViewModel currentQuestViewModel = CurrentQuestViewModel;
		if (currentQuestViewModel == null || currentQuestViewModel.AccessId == 0)
		{
			return;
		}
		SkipTaskManager.RunByConfigId(currentQuestViewModel.AccessId);
		Nullable accessPathConfig = SkipInterfaceConfig.Instance.GetAccessPathConfig(currentQuestViewModel.AccessId);
		if (accessPathConfig.HasValue)
		{
			AccessPath value = accessPathConfig.Value;
			if (value.SkipName == 17)
			{
				UiManager.Instance.CloseHistoryRingView(EUiViewName.CommonActivityView);
			}
		}
	}

	public override void Refresh(MotorDecalLinkQuestViewModel questViewModel, bool isSelected, int gridIndex)
	{
		CurrentQuestViewModel = questViewModel;
		RefreshRewardPreview();
		RefreshQuestInfo(questViewModel);
		EMotorDecalQuestState motorDecalQuestState = GetMotorDecalQuestState(questViewModel);
		RefreshButtonState(motorDecalQuestState);
	}

	private void RefreshRewardPreview()
	{
		MotorDecalLinkQuestViewModel currentQuestViewModel = CurrentQuestViewModel;
		if (currentQuestViewModel != null)
		{
			bool hasClaimed = currentQuestViewModel.Status == EActivityTaskState.FinishedAndClaimed;
			List<IItemGridData> rewardGridDataList = GetRewardGridDataList(currentQuestViewModel.RewardInfo, hasClaimed);
			RewardScrollView?.RefreshByData(rewardGridDataList);
		}
	}

	private List<IItemGridData> GetRewardGridDataList(Dictionary<int, int> rewardInfo, bool hasClaimed)
	{
		List<IItemGridData> list = new List<IItemGridData>();
		foreach (KeyValuePair<int, int> item2 in rewardInfo)
		{
			TItem item = new TItem(new InventoryDefine.GetItemData(item2.Key, 0), item2.Value);
			list.Add(new ItemGridData
			{
				Item = item,
				HasClaimed = hasClaimed
			});
		}
		return list;
	}

	private void RefreshQuestInfo(MotorDecalLinkQuestViewModel questViewModel)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(3), questViewModel.TaskName);
		if (questViewModel.Status == EActivityTaskState.FinishedAndClaimed)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(7), "MotorLinkage_Quest_Completed");
			return;
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(7), "MotorLinkage_Quest_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { questViewModel.Current, questViewModel.Target }));
	}

	private void RefreshButtonState(EMotorDecalQuestState state)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(state == EMotorDecalQuestState.Done);
		}
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(state == EMotorDecalQuestState.CanReceive);
		}
		UUIButtonComponent? button2 = GetButton(0);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(state == EMotorDecalQuestState.ProgressCanSkip);
		}
	}

	private EMotorDecalQuestState GetMotorDecalQuestState(MotorDecalLinkQuestViewModel questViewModel)
	{
		if (questViewModel.Status == EActivityTaskState.FinishedAndUnclaimed)
		{
			return EMotorDecalQuestState.CanReceive;
		}
		if (questViewModel.Status == EActivityTaskState.FinishedAndClaimed)
		{
			return EMotorDecalQuestState.Done;
		}
		if (questViewModel.AccessId != 0)
		{
			return EMotorDecalQuestState.ProgressCanSkip;
		}
		return EMotorDecalQuestState.Progress;
	}
}
