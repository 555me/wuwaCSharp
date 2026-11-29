using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ActivityRegressDoubleDropChallengeItem : UiPanelBase
{
	private class EActivityRegressDoubleDropChallengeItemComponents
	{
		public const int TxtName = 0;

		public const int TxtTips = 1;

		public const int BtnConfirmA = 2;

		public const int PnlLock = 3;

		public const int TxtLock = 4;

		public const int PnlTips = 5;

		public const int TxtNum = 6;

		public const int IsPreOpenItem = 7;
	}

	private ButtonItem? ConfirmButtonItem;

	public EActivityRegressDoubleDropEntryType EntryType { get; }

	public ActivityRegressDoubleDropChallengeItem(EActivityRegressDoubleDropEntryType entryType)
	{
		EntryType = entryType;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIText)),
			(5, typeof(UUIItem)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		base.OnStart();
		UUIItem item = GetItem(2);
		ConfirmButtonItem = new ButtonItem(item);
		ConfirmButtonItem.SetFunction(OnConfirmBtnClick);
	}

	protected override void OnBeforeShow()
	{
		base.OnBeforeShow();
		UpdateVisual();
	}

	private void UpdateVisual()
	{
		UpdateUnlockState();
		UpdateRestTimes();
	}

	private void UpdateUnlockState()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		Nullable doubleDropConfig = ActivityRegressConfig.Instance.GetDoubleDropConfig(ActivityRegressModel.Instance.Grade);
		if (!doubleDropConfig.HasValue)
		{
			return;
		}
		RegressDoubleDrop value = doubleDropConfig.Value;
		bool flag = ActivityRegressModel.Instance.ActivityData.IsDoubleDropUnlock(EntryType);
		string text = "";
		bool uIActive = false;
		ConditionGroup valueOrDefault;
		if (EntryType == EActivityRegressDoubleDropEntryType.WorldBoss)
		{
			int bossUnLock = value.BossUnLock;
			Nullable conditionGroup = ActivityRegressConfig.Instance.GetConditionGroup(bossUnLock);
			object obj;
			if (!conditionGroup.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = conditionGroup.GetValueOrDefault();
				obj = valueOrDefault.HintText;
			}
			if (obj == null)
			{
				obj = "";
			}
			text = (string)obj;
			uIActive = AdventureGuideModel.Instance.GetIsDetectionPreOpenByDungeonType(EDungeonType.Boss);
		}
		if (EntryType == EActivityRegressDoubleDropEntryType.WeeklyDungeon)
		{
			int weekUnLock = value.WeekUnLock;
			Nullable conditionGroup2 = ActivityRegressConfig.Instance.GetConditionGroup(weekUnLock);
			object obj2;
			if (!conditionGroup2.HasValue)
			{
				obj2 = null;
			}
			else
			{
				valueOrDefault = conditionGroup2.GetValueOrDefault();
				obj2 = valueOrDefault.HintText;
			}
			if (obj2 == null)
			{
				obj2 = "";
			}
			text = (string)obj2;
			uIActive = AdventureGuideModel.Instance.GetIsDetectionPreOpenByDungeonType(EDungeonType.Weekly);
		}
		if (!flag && !StringUtils.IsEmpty(text))
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(4), text);
		}
		ConfirmButtonItem.SetUiActive(flag);
		GetItem(3).SetUIActive(!flag);
		GetItem(7).SetUIActive(uIActive);
	}

	private void UpdateRestTimes()
	{
		bool flag = ActivityRegressModel.Instance.ActivityData.IsDoubleDropUnlock(EntryType);
		int doubleDropRestTimes = ActivityRegressModel.Instance.GetDoubleDropRestTimes(EntryType);
		int doubleDropMaxTimes = ActivityRegressModel.Instance.GetDoubleDropMaxTimes(EntryType);
		UUIText text = GetText(6);
		LguiUtil.Instance.SetLocalTextNew(text, "Recall_double_reward_tips", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			flag ? doubleDropRestTimes : doubleDropMaxTimes,
			doubleDropMaxTimes
		}));
	}

	private void OnConfirmBtnClick(int _)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		ERegressGrade grade = ActivityRegressModel.Instance.Grade;
		Nullable doubleDropConfig = ActivityRegressConfig.Instance.GetDoubleDropConfig(grade);
		if (doubleDropConfig.HasValue)
		{
			RegressDoubleDrop value = doubleDropConfig.Value;
			if (EntryType == EActivityRegressDoubleDropEntryType.WorldBoss)
			{
				ActivityRegressHelper.ReportRecallLog1024New(EReportLogEventNewType.DoubleDrop, 0, 1);
				SkipTaskManager.RunByConfigId(value.WorldBossAccessPathId);
			}
			else if (EntryType == EActivityRegressDoubleDropEntryType.WeeklyDungeon)
			{
				ActivityRegressHelper.ReportRecallLog1024New(EReportLogEventNewType.DoubleDrop, 0, 2);
				SkipTaskManager.RunByConfigId(value.WeekAccessPathId);
			}
		}
	}
}
