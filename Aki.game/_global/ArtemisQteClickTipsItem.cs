using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ArtemisQteClickTipsItem : UiPanelBase
{
	private class EComponents
	{
		public const int Tips = 0;
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	protected EArtemisTipsType InProgressType;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIText)) };
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
	}

	protected override void OnBeforeHide()
	{
		InProgressType = EArtemisTipsType.None;
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	private void OnSequenceClose(string sequenceName)
	{
		EArtemisTipsType eArtemisTipsType = EArtemisTipsType.None;
		switch (sequenceName)
		{
		case "Fail":
			eArtemisTipsType = EArtemisTipsType.Miss;
			break;
		case "QteSuccess":
			eArtemisTipsType = EArtemisTipsType.Perfect;
			break;
		case "Success":
			eArtemisTipsType = EArtemisTipsType.None;
			break;
		}
		if (eArtemisTipsType == InProgressType)
		{
			SetActive(visibility: false);
		}
	}

	private void PlayAnim(string sequenceName)
	{
		if (LevelSequencePlayer.GetCurrentSequence() == sequenceName)
		{
			LevelSequencePlayer.ReplaySequenceByKey(sequenceName);
		}
		else
		{
			LevelSequencePlayer.StopPlayingSequence();
			LevelSequencePlayer.PlayLevelSequenceByName(sequenceName);
		}
		SetActive(visibility: true);
	}

	public void ShowTip(EArtemisTipsType tipsType)
	{
		string sequenceName = "Success";
		switch (tipsType)
		{
		case EArtemisTipsType.None:
			return;
		case EArtemisTipsType.Miss:
			SetTipMiss();
			sequenceName = "Fail";
			break;
		case EArtemisTipsType.Perfect:
			SetTipSuccess();
			sequenceName = "QteSuccess";
			break;
		}
		InProgressType = tipsType;
		PlayAnim(sequenceName);
	}

	private void SetTipMiss()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "Activity_ArtemisChatFixTips_Miss");
	}

	private void SetTipSuccess()
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "Activity_ArtemisChatFixTips_Perfect");
	}
}
