using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SuccessFinishPanel : UiPanelBase
{
	private static class EChildComponent
	{
		public const int LeaveBtn = 0;

		public const int Text = 1;
	}

	protected LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnCloseBtnClick)) };
	}

	private void OnCloseBtnClick()
	{
		string currentGameplayId = SignalDecodeModel.Instance.CurrentGameplayId;
		GeneralLogicTreeController.Instance.RequestFinishUiGameplay((UiGamePlayType)3, currentGameplayId.ToString());
		UiManager.Instance.CloseView(EUiViewName.SignalDecodeView);
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
	}

	public void Open()
	{
		string textTableId = ((SignalDecodeModel.Instance.CurrentGameplayType == ESignalGameplayType.Send) ? "SignalSendSuccess" : "SignalReceiveSuccess");
		if (SignalDecodeModel.Instance.CurrentGameplayType == ESignalGameplayType.DrawSword)
		{
			textTableId = "SignalMusicSucceedTips";
		}
		LguiUtil.Instance.SetLocalText(GetText(1), textTableId);
		SetUiActive(visibility: true);
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
	}

	public void Close()
	{
		LevelSequencePlayer.PlayLevelSequenceByName("Close");
	}
}
