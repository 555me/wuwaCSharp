using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.View;

public class TetrisTipsEndLessEndView : TetrisTipsBaseView
{
	private static class EComponents
	{
		public const int TxtContent = 0;

		public const int TxtNotSpace = 1;

		public const int TxtTips = 2;

		public const int BtnMask = 3;

		public const int TxtClose = 4;
	}

	private const float AutoCloseDelay = 1083.3334f;

	private int? Score;

	private bool IsNewRecord;

	private bool IsQuit;

	private bool IsAutoClose;

	private List<RewardItemData>? Rewards;

	public TetrisTipsEndLessEndView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnClose));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (OpenParam is EndLessEndOpenParam endLessEndOpenParam)
		{
			Score = endLessEndOpenParam.Score;
			IsNewRecord = endLessEndOpenParam.IsNewRecord;
			IsQuit = endLessEndOpenParam.IsQuit;
			IsAutoClose = endLessEndOpenParam.IsAutoClose;
			Rewards = endLessEndOpenParam.Rewards;
		}
	}

	protected override void OnBeforeShow()
	{
		Refresh();
	}

	protected override void OnFinishShow()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Expected Obj, but got Unknown
		if (IsAutoClose)
		{
			TimerSystem.Instance.Delay((TTimerAction)OnAutoCloseDelayFinished, 1083.3334f, (Stat)null, (string)null, true, 1f);
			return;
		}
		UUIButtonComponent button = GetButton(3);
		if (button != null)
		{
			((UUISelectableComponent)button).SetSelfInteractive(true);
		}
		UUIText text = GetText(4);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(true);
		}
	}

	protected override void OnClose()
	{
		if (IsQuit)
		{
			CloseAll();
			return;
		}
		base.OnClose();
		(UiManager.Instance.GetViewByName(EUiViewName.TetrisPlayView) as TetrisPlayView)?.OpenLoseConfirm();
	}

	private void Refresh()
	{
		if (IsQuit)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "Text_ChallengeFinish_Text");
		}
		UUIText text = GetText(0);
		if (Score.HasValue)
		{
			if (text != null)
			{
				((UUIItem)text).SetUIActive(true);
			}
			LguiUtil.Instance.SetLocalTextNew(text, "Tetristext_13", new _003C_003Ez__ReadOnlySingleElementList<object>(Score.Value.ToString()));
		}
		else if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		GetItem(2).SetUIActive(IsNewRecord);
	}

	private void CloseAll()
	{
		CloseMe(OpenCommonRewardView);
	}

	private void OpenCommonRewardView(bool result)
	{
		if (result)
		{
			List<RewardItemData> rewards = Rewards;
			if (rewards != null && rewards.Count != 0)
			{
				ItemRewardController.Instance.OpenCommonRewardView(1009, Rewards, CloseTetrisPlayView);
			}
			else
			{
				CloseTetrisPlayView();
			}
		}
	}

	private void CloseTetrisPlayView()
	{
		UiManager.Instance.CloseView(EUiViewName.TetrisPlayView);
	}

	private void OnAutoCloseDelayFinished(float delta)
	{
		OnClose();
	}
}
