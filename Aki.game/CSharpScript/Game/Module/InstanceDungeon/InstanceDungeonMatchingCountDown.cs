using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonMatchingCountDown : UiPanelBase
{
	private static class EInstanceDungeonMatchingCountDownComponent
	{
		public const int OtherButton = 2;

		public const int TextTime = 5;

		public const int TextName = 7;

		public const int BtnCancel = 8;

		public const int RoleItem = 10;

		public const int ProcessItem = 11;

		public const int MatchingItem = 12;

		public const int MatchingDownItem = 13;

		public const int MatchingWaitItem = 14;
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	private Action? OnClickBtnCancelMatching;

	private Action<string>? OnAfterCloseAnimation;

	private string? CurrentAnimation;

	protected override void OnRegisterComponent()
	{
		int num = 9;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (2, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickBtnCancel));
		BtnBindInfo = list2;
	}

	private void OnClickBtnCancel()
	{
		if ("Close" == CurrentAnimation)
		{
			return;
		}
		EInstanceMatchState matchingState = InstanceDungeonEntranceModel.Instance.GetMatchingState();
		if (matchingState != EInstanceMatchState.Waiting && matchingState != EInstanceMatchState.MatchConfirm)
		{
			PlayAnimation("Close");
			if (OnClickBtnCancelMatching != null)
			{
				OnClickBtnCancelMatching();
			}
		}
	}

	protected override void OnStart()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		UUIButtonComponent? button = GetButton(2);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
		}
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(11);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(12);
		if (item3 != null)
		{
			item3.SetUIActive(true);
		}
		UUIItem? item4 = GetItem(13);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		UUIItem? item5 = GetItem(14);
		if (item5 != null)
		{
			item5.SetUIActive(true);
		}
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
		RefreshButtonActivity();
	}

	protected void RefreshButtonActivity()
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeModel.Instance.IsMulti)
		{
			((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(true);
		}
		else
		{
			((ULGUIBehaviour)GetButton(8)).RootUIComp.Get().SetUIActive(OnlineModel.Instance.GetIsMyTeam());
		}
	}

	public void PlayAnimation(string animation)
	{
		if (!(CurrentAnimation == animation))
		{
			SetUiActive(visibility: true);
			LevelSequencePlayer.StopCurrentSequence();
			LevelSequencePlayer.PlayLevelSequenceByName(animation);
			CurrentAnimation = animation;
		}
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			SetUiActive(visibility: false);
		}
		else if (sequenceName == "Finish")
		{
			SetUiActive(visibility: false);
		}
		OnAfterCloseAnimation?.Invoke(sequenceName);
	}

	protected override void OnBeforeDestroy()
	{
		OnClickBtnCancelMatching = null;
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	public void StartTimer()
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeonEntranceModel instance = InstanceDungeonEntranceModel.Instance;
		UUIText? text = GetText(5);
		text.SetText(TimeUtil.Instance.GetTimeString(instance.MatchingTime), true);
		((UUIItem)text).SetUIActive(true);
		UUIText? text2 = GetText(7);
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instance.GetMatchingId()).Value;
		text2.ShowTextNew(value.MapName);
		InstanceDungeonEntranceController.Instance.StartMatchTimer(RefreshMatchingTime);
		if (LevelSequencePlayer.GetCurrentSequence() == "AutoLoop")
		{
			LevelSequencePlayer.ReplaySequenceByKey("AutoLoop");
		}
		else
		{
			LevelSequencePlayer.PlayLevelSequenceByName("AutoLoop");
		}
		RefreshButtonActivity();
	}

	public void BindOnStopTimer(Func<bool> onStopTimer)
	{
		InstanceDungeonEntranceModel.Instance.OnStopTimer = onStopTimer;
	}

	public void BindOnClickBtnCancelMatching(Action onClickBtnCancelMatching)
	{
		OnClickBtnCancelMatching = onClickBtnCancelMatching;
	}

	public void BindOnAfterCloseAnimation(Action<string> onAfterCloseAnimation)
	{
		OnAfterCloseAnimation = onAfterCloseAnimation;
	}

	public void BindOnStopHandle(Action onStopHandle)
	{
		InstanceDungeonEntranceModel.Instance.OnStopHandle = onStopHandle;
	}

	public void SetMatchingTime(int time)
	{
		InstanceDungeonEntranceModel.Instance.MatchingTime = time;
	}

	private void RefreshMatchingTime()
	{
		if (UiManager.Instance.IsViewShow(EUiViewName.InstanceDungeonEntranceView) || UiManager.Instance.IsViewShow(EUiViewName.OnlineWorldHallView) || UiManager.Instance.IsViewShow(EUiViewName.BattleTeam2DView) || UiManager.Instance.IsViewShow(EUiViewName.DangoAbyssInsSelectView) || UiManager.Instance.IsViewShow(EUiViewName.MultiMotorChoseLevelView) || UiManager.Instance.IsViewShow(EUiViewName.TowerDefenseLevelView) || UiManager.Instance.IsViewShow(EUiViewName.CommonGameMainView))
		{
			UUIText? text = GetText(5);
			if (text != null)
			{
				text.SetText(TimeUtil.Instance.GetTimeString(InstanceDungeonEntranceModel.Instance.MatchingTime), true);
			}
		}
	}
}
