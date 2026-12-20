using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync.Views;

public class MechaSyncTaskInfo : UiPanelBase
{
	private enum EComponents
	{
		BtnSelf,
		ItemRedDot,
		TextUp,
		TextDown
	}

	protected ActivityMechaSyncData? ActivityData;

	private UUIText? TextDown => GetText(3);

	protected override void OnRegisterComponent()
	{
		int num = 4;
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
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickSelf));
		BtnBindInfo = list2;
	}

	protected override void OnAfterShow()
	{
		RefreshView();
	}

	public void SetData(ActivityMechaSyncData data)
	{
		ActivityData = data;
	}

	public void RefreshView()
	{
		RefreshTextDown();
		RefreshRedDot();
	}

	private void RefreshTextDown()
	{
		var (num, num2) = GetTaskProgress();
		LguiUtil.Instance.SetLocalTextNew(TextDown, "MechaSync_RewardCountNum", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num, num2 }));
	}

	private (int Completed, int Total) GetTaskProgress()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<ConditionTask> readOnlyList = ActivityData?.GetConditionTasks() ?? Array.Empty<ConditionTask>();
		int num = 0;
		foreach (ConditionTask item in readOnlyList)
		{
			if ((int)item.Status != 0)
			{
				num++;
			}
		}
		return (Completed: num, Total: readOnlyList.Count);
	}

	private void RefreshRedDot()
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(ActivityData?.HasClaimableTaskReward ?? false);
		}
	}

	private void OnClickSelf()
	{
		UiManager.Instance.OpenView(EUiViewName.ActivityMechaSyncRewardView, new UiPopViewData());
	}
}
