using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.Util;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage;

public class MotorQuestItem : GridProxyAbstract<int>
{
	private int QuestId = -1;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? ItemScrollView;

	private ActivityMotorLinkageData ActivityData => ActivityMotorLinkageController.Instance.ActivityData;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIScrollViewWithScrollbarComponent)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(1, new Action(OnClickReceive)),
			(0, new Action(OnClickSkip))
		};
	}

	protected override void OnStart()
	{
		ItemScrollView = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(6), ItemProxyCreate);
	}

	private void OnClickReceive()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent button = GetButton(1);
		((UUISelectableComponent)button).SetSelfInteractive(false);
		MotorLinkageQuest questConfig = ActivityMotorLinkageConfig.Instance.GetQuestConfig(QuestId);
		int ip = questConfig.Ip;
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith(ActivityMotorLinkageController.Instance.ReceiveAllRewardRequest(ip), (Action)(() =>
		{
			((UUISelectableComponent)button).SetSelfInteractive(true);
		})));
	}

	private void OnClickSkip()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		MotorLinkageQuest questConfig = ActivityMotorLinkageConfig.Instance.GetQuestConfig(QuestId);
		SkipTaskManager.RunByConfigId(questConfig.AccessId);
	}

	public override void Refresh(int questId, bool isSelected, int gridIndex)
	{
		bool flag = QuestId == questId;
		QuestId = questId;
		if (!flag)
		{
			RefreshRewardPreview(questId);
		}
		EMotorQuestState motorQuestState = GetMotorQuestState(questId);
		RefreshQuestInfo(questId);
		RefreshButtonState(motorQuestState);
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(ActivityData.IsQuestCanReceive(questId));
		}
	}

	private void RefreshRewardPreview(int questId)
	{
		List<TItem> displayRewardCommonInfo = GetDisplayRewardCommonInfo(questId);
		ItemScrollView?.RefreshByData(displayRewardCommonInfo);
	}

	private List<TItem> GetDisplayRewardCommonInfo(int questId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		MotorLinkageQuest questConfig = ActivityMotorLinkageConfig.Instance.GetQuestConfig(questId);
		List<TItem> list = new List<TItem>();
		for (int i = 0; i < questConfig.RewardInfoLength; i++)
		{
			Nullable val = questConfig.RewardInfo(i);
			if (val.HasValue)
			{
				DicIntInt value = val.Value;
				InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(value.Key, 0);
				value = val.Value;
				list.Add(new TItem(itemData, value.Value));
			}
		}
		return list;
	}

	private void RefreshQuestInfo(int questId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		MotorLinkageQuest questConfig = ActivityMotorLinkageConfig.Instance.GetQuestConfig(questId);
		UUIText? text = GetText(4);
		if (text != null)
		{
			text.ShowTextNew(questConfig.TaskName);
		}
		if (ActivityData.IsQuestRewardReceived(questId))
		{
			UUIText? text2 = GetText(5);
			if (text2 != null)
			{
				text2.ShowTextNew("MotorLinkage_Quest_Completed");
			}
		}
		else
		{
			int questCurrentProgress = ActivityData.GetQuestCurrentProgress(questId);
			int questTargetProgress = ActivityData.GetQuestTargetProgress(questId);
			LguiUtil.Instance.SetLocalTextNew(GetText(5), "MotorLinkage_Quest_Progress", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { questCurrentProgress, questTargetProgress }));
		}
	}

	private void RefreshButtonState(EMotorQuestState state)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(state == EMotorQuestState.Progress);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(state == EMotorQuestState.Done);
		}
		UUIButtonComponent? button = GetButton(1);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(state == EMotorQuestState.CanReceive);
		}
		UUIButtonComponent? button2 = GetButton(0);
		if (button2 != null)
		{
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(state == EMotorQuestState.ProgressCanSkip);
		}
	}

	private EMotorQuestState GetMotorQuestState(int questId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (ActivityData.IsQuestCanReceive(questId))
		{
			return EMotorQuestState.CanReceive;
		}
		if (ActivityData.IsQuestRewardReceived(questId))
		{
			return EMotorQuestState.Done;
		}
		MotorLinkageQuest questConfig = ActivityMotorLinkageConfig.Instance.GetQuestConfig(questId);
		if (questConfig.AccessId != 0)
		{
			return EMotorQuestState.ProgressCanSkip;
		}
		return EMotorQuestState.Progress;
	}

	private CommonItemSmallItemGrid ItemProxyCreate()
	{
		return new CommonItemSmallItemGrid();
	}
}
