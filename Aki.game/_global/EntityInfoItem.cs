using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class EntityInfoItem : UiPanelBase
{
	private enum EItemChildType
	{
		TitleBg,
		SpriteTick,
		Text
	}

	protected LevelSequencePlayer? UiSequencePlayer;

	private bool Finished;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText))
		};
	}

	public void InitSpr()
	{
		if (UiSequencePlayer == null)
		{
			UiSequencePlayer = new LevelSequencePlayer(GetRootItem());
		}
		UiSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
		UiSequencePlayer.PlayLevelSequenceByName("Fail");
		Finished = false;
	}

	public void Refresh(IInfoData info)
	{
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(info.Text);
		if (string.IsNullOrEmpty(configTextByKey))
		{
			RefreshFinishState(info.IsFinish);
		}
		else if (info.IsOptionFinished)
		{
			SetTextLine(info.Text);
		}
		else
		{
			GetText(2).SetText(configTextByKey, true);
		}
	}

	public void RefreshFinishState(bool bFinished)
	{
		if (bFinished && !Finished)
		{
			UiSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
			UiSequencePlayer.PlayLevelSequenceByName("Complete");
			Finished = true;
		}
		else if (!bFinished && Finished)
		{
			UiSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
			UiSequencePlayer.PlayLevelSequenceByName("Fail");
			Finished = false;
		}
	}

	public void SetTextLine(string description)
	{
		string configTextByKey = PublicUtil.Instance.GetConfigTextByKey(description);
		if (!string.IsNullOrEmpty(configTextByKey))
		{
			GetText(2).SetText("<s>" + configTextByKey + "</s>", true);
			UiSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
			UiSequencePlayer.PlayLevelSequenceByName("Complete");
			UiSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
			Finished = true;
		}
	}
}
