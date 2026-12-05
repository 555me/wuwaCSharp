using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleGrowingStageItem : UiPanelBase
{
	private class EComponents
	{
		public const int Toggle = 0;

		public const int FinishItem = 1;

		public const int TxtProgress = 2;

		public const int TxtName = 3;

		public const int RedDot = 4;

		public const int PanelLock = 5;

		public const int PanelUnlock = 6;
	}

	public Action<int>? OnClickStageDetail;

	protected readonly int StageId;

	public RoleGrowingStageItem(int StageId)
	{
		this.StageId = StageId;
	}

	protected override void OnRegisterComponent()
	{
		int num = 7;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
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
		span[num2] = (6, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		((UUISelectableComponent)extendToggle).SetCanClickWhenDisable(true);
		extendToggle.CanExecuteChange.Bind((Func<bool>)(() => false));
		extendToggle.OnPointUpCallBack.Bind((Action<EToggleState>)OnClickStageDetailInternal);
	}

	public void Refresh(ActivityLongShanData actData)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		LongShanStageInfo? stageInfoById = actData.GetStageInfoById(StageId);
		LongShanStage value = ConfigLongShanStageById.GetConfig(StageId, true).Value;
		bool flag = stageInfoById == null;
		int progress = actData.GetProgress(StageId);
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "LongShanStage_ProgressPercentage02", new _003C_003Ez__ReadOnlySingleElementList<object>(progress.ToString()));
		GetItem(1).SetUIActive(progress == 100);
		EToggleState val = (EToggleState)(flag ? 0 : 0);
		GetExtendToggle(0).SetToggleState(val, false, false, false);
		GetItem(5).SetUIActive(flag);
		GetItem(6).SetUIActive(!flag);
		if (flag)
		{
			string conditionGroupHintText = LevelGeneralCommons.GetConditionGroupHintText(value.OpenConditionId);
			LguiUtil.Instance.SetLocalTextNew(GetText(3), conditionGroupHintText);
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(3), value.Title);
		}
		GetItem(4).SetUIActive(actData.CheckStageRed(StageId));
	}

	private void OnClickStageDetailInternal(EToggleState toggleState)
	{
		OnClickStageDetail?.Invoke(StageId);
	}
}
