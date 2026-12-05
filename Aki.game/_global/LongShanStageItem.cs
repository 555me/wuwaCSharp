using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class LongShanStageItem : UiPanelBase
{
	private class EComponents
	{
		public const int BtnInfo = 0;

		public const int ItemState = 1;

		public const int TxtName = 2;

		public const int TxtProgress = 3;

		public const int LabelFinish = 4;

		public const int LockItem = 5;

		public const int TxtLockTip = 6;

		public const int RedDot = 7;

		public const int MaskItem = 8;
	}

	private int StageId;

	private ActivityLongShanData? ActivityData;

	public Action<int>? OnClickStageDetail;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickStageDetailInternal));
		BtnBindInfo = list2;
	}

	public LongShanStageItem(ActivityLongShanData activityData, int id)
	{
		ActivityData = activityData;
		StageId = id;
	}

	protected override void OnStart()
	{
		RefreshState();
	}

	public void RefreshState()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		LongShanStage value = ConfigLongShanStageById.GetConfig(StageId, true).Value;
		LongShanStageInfo? stageInfoById = ActivityData.GetStageInfoById(StageId);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), value.Title);
		bool flag = stageInfoById == null;
		GetItem(5).SetUIActive(flag);
		GetItem(8).SetUIActive(!flag);
		int progress = ActivityData.GetProgress(StageId);
		GetItem(4).SetUIActive(progress == 100);
		if (stageInfoById == null)
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(value.OpenConditionId);
			LguiUtil.Instance.SetLocalTextNew(GetText(6), conditionGroupHintText);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "LongShanStage_ProgressPercentage02", new _003C_003Ez__ReadOnlySingleElementList<object>(progress));
		GetItem(7).SetUIActive(ActivityData.CheckStageRed(StageId));
	}

	private void OnClickStageDetailInternal()
	{
		OnClickStageDetail?.Invoke(StageId);
	}

	public void SetButtonInteractive(bool value)
	{
		UUIButtonComponent? button = GetButton(0);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(value);
		}
	}

	public UUIItem GetLongShanButton()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return TWeakObjectPtr<UUIItem>.op_Implicit(((ULGUIBehaviour)GetButton(0)).RootUIComp);
	}
}
