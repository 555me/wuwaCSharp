using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollGrabMachineMissionPanel : UiPanelBase
{
	private UUIText? MissionTitle;

	private UUIText? MissionInfo;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreate()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
		if (DollGrabMachineController.Instance.IsEndlessMode)
		{
			MissionTitle = GetText(1);
			LguiUtil.Instance.SetLocalTextNew(MissionTitle, "KClaw_Total_Score_Title");
			MissionInfo = GetText(2);
			EventSystem.Instance.Add<int, int>(EEventName.OnDollGrabMachineEndlessScoreChanged, OnDollGrabMachineEndlessScoreChanged);
			EventSystem.Instance.Add(EEventName.OnDollGrabMachineRestart, (Action)OnDollGrabMachineRestart);
		}
		else
		{
			MissionTitle = GetText(1);
			LguiUtil.Instance.SetLocalTextNew(MissionTitle, "KClaw_Gameplay_Name");
			MissionInfo = GetText(2);
			EventSystem.Instance.Add<int, List<IGrabItemData>>(EEventName.OnDollGrabMachineGrabDoll, OnDollGrabMachineGrabDoll);
		}
	}

	protected override void OnBeforeDestroy()
	{
		if (EventSystem.Instance.Has<int, List<IGrabItemData>>(EEventName.OnDollGrabMachineGrabDoll, OnDollGrabMachineGrabDoll))
		{
			EventSystem.Instance.Remove<int, List<IGrabItemData>>(EEventName.OnDollGrabMachineGrabDoll, OnDollGrabMachineGrabDoll);
		}
		if (EventSystem.Instance.Has<int, int>(EEventName.OnDollGrabMachineEndlessScoreChanged, OnDollGrabMachineEndlessScoreChanged))
		{
			EventSystem.Instance.Remove<int, int>(EEventName.OnDollGrabMachineEndlessScoreChanged, OnDollGrabMachineEndlessScoreChanged);
		}
		if (EventSystem.Instance.Has(EEventName.OnDollGrabMachineRestart, OnDollGrabMachineRestart))
		{
			EventSystem.Instance.Remove(EEventName.OnDollGrabMachineRestart, (Action)OnDollGrabMachineRestart);
		}
	}

	public void RefreshPanel()
	{
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
		if (!DollGrabMachineController.Instance.IsEndlessMode)
		{
			OnDollGrabMachineGrabDoll(DollGrabMachineController.Instance.LeaveDollCount, new List<IGrabItemData>());
			return;
		}
		IDollGrabInfiniteRewardData endlessRewardData = DollGrabMachineController.Instance.EndlessRewardData;
		OnDollGrabMachineEndlessScoreChanged(endlessRewardData?.CurrentAccumulatedScore ?? 0, endlessRewardData?.TargetAccumulatedScore ?? 0);
	}

	private void OnDollGrabMachineGrabDoll(int count, List<IGrabItemData> grabItemDataList)
	{
		LguiUtil.Instance.SetLocalTextNew(MissionInfo, "KClaw_Remaining_Prize_Count", new _003C_003Ez__ReadOnlySingleElementList<object>(count));
	}

	private void OnDollGrabMachineEndlessScoreChanged(int newScore, int addScore)
	{
		IDollGrabInfiniteRewardData endlessRewardData = DollGrabMachineController.Instance.EndlessRewardData;
		LguiUtil.Instance.SetLocalTextNew(MissionInfo, "KClaw_Total_Score_Value", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			endlessRewardData?.CurrentAccumulatedScore.ToString() ?? "0",
			endlessRewardData?.TargetAccumulatedScore.ToString() ?? "0"
		}));
	}

	private void OnDollGrabMachineRestart()
	{
		IDollGrabInfiniteRewardData endlessRewardData = DollGrabMachineController.Instance.EndlessRewardData;
		LguiUtil.Instance.SetLocalTextNew(MissionInfo, "KClaw_Total_Score_Value", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
		{
			endlessRewardData?.CurrentAccumulatedScore.ToString() ?? "0",
			endlessRewardData?.TargetAccumulatedScore.ToString() ?? "0"
		}));
	}
}
