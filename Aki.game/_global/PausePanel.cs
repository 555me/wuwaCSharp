using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PausePanel : UiComponentAction
{
	private static class EChildComponent
	{
		public const int LeaveBtn = 0;

		public const int StartAgainBtn = 1;

		public const int ContinueBtn = 2;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIButtonComponent))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnCloseBtnClick)),
			(1, new Action(OnStartAgainBtnClick)),
			(2, new Action(OnContinueBtnClick))
		};
	}

	private void OnCloseBtnClick()
	{
		UiManager.Instance.CloseView(EUiViewName.SignalDecodeView);
	}

	private void OnStartAgainBtnClick()
	{
		EventSystem.Instance.Emit(EEventName.OnSignalCatchStartAgain);
	}

	private void OnContinueBtnClick()
	{
		EventSystem.Instance.Emit(EEventName.OnSignalCatchContinue);
	}
}
