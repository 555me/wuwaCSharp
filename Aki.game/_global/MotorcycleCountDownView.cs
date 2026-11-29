using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MotorcycleCountDownView(UiViewInfo viewInfo) : UiViewBase(viewInfo)
{
	private class EChildType
	{
		public const int CountDownText = 0;
	}

	private bool IsInWarning;

	private readonly int WarningTime = 10;

	private UUIText? CountDownText;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnStart()
	{
		CountDownText = GetText(0);
	}

	protected override void OnBeforeShow()
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.Custom, MotorcycleCountDownDefine.hideBattleUiChildren, bVisible: false);
	}

	protected override void OnAfterHide()
	{
		BattleUiModel.Instance.ChildViewData.SetChildrenVisible(EBattleUiVisibleReason.Custom, MotorcycleCountDownDefine.hideBattleUiChildren, bVisible: true);
	}

	protected override void OnAddEventListener()
	{
		base.OnAddEventListener();
		EventSystem.Instance.Add<double, double>(EEventName.OnGamePlayCdChanged, OnCountDownChanged);
	}

	protected override void OnRemoveEventListener()
	{
		base.OnRemoveEventListener();
		EventSystem.Instance.Remove<double, double>(EEventName.OnGamePlayCdChanged, OnCountDownChanged);
	}

	private void OnCountDownChanged(double remainTime, double timerEndTime)
	{
		if (remainTime <= 0.0)
		{
			HandleCountDownEnd();
			return;
		}
		string remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat5(remainTime);
		UUIText? countDownText = CountDownText;
		if (countDownText != null)
		{
			countDownText.SetText(remainTimeDataFormat, true);
		}
		if (remainTime < (double)WarningTime)
		{
			PlayWarningAnim();
		}
	}

	private void HandleCountDownEnd()
	{
		GeneralLogicTreeModel.Instance.CountDownViewClosing = true;
		CloseMe((bool success) =>
		{
			if (success)
			{
				GeneralLogicTreeModel.Instance.CountDownViewClosing = false;
			}
		});
	}

	private void PlayWarningAnim()
	{
		if (!IsInWarning)
		{
			IsInWarning = true;
			UiViewSequence?.PlaySequence("Loop");
		}
	}
}
