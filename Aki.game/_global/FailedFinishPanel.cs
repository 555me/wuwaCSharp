using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FailedFinishPanel : UiPanelBase
{
	private static class EChildComponent
	{
		public const int CloseBtn = 0;

		public const int StartAgainBtn = 1;

		public const int CloseBtnText = 2;

		public const int TipsText = 3;

		public const int DecodeFailedText = 4;
	}

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIButtonComponent)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(0, new Action(OnCloseBtnClick)),
			(1, new Action(OnStartAgainBtnClick))
		};
	}

	private void OnCloseBtnClick()
	{
		UiManager.Instance.CloseView(EUiViewName.SignalDecodeView);
	}

	private void OnStartAgainBtnClick()
	{
		EventSystem.Instance.Emit(EEventName.OnSignalCatchStartAgain);
		Close();
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
		if (SignalDecodeModel.Instance.CurrentGameplayType == ESignalGameplayType.DrawSword)
		{
			LguiUtil.Instance.SetLocalText(GetText(3), "SignalMusicFailTips2");
			LguiUtil.Instance.SetLocalText(GetText(4), "SignalMusicFailTips");
		}
	}

	public void Open()
	{
		SetUiActive(visibility: true);
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
	}

	public void Close()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Close");
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "Close")
		{
			SetUiActive(visibility: false);
		}
	}
}
