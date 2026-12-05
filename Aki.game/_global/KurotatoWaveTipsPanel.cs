using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class KurotatoWaveTipsPanel : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int TextTips = 0;

		public const int TextureWin = 1;

		public const int TextureFailure = 2;
	}

	private UUIText TextTips;

	private LevelSequencePlayer SeqPlayer;

	private Action? FinishCb;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture))
		};
	}

	protected override void OnStart()
	{
		TextTips = GetText(0);
		SeqPlayer = new LevelSequencePlayer(GetRootItem());
		SeqPlayer.BindSequenceCloseEvent(OnSequenceClose);
	}

	public void SetFinishCb(Action cb)
	{
		FinishCb = cb;
	}

	public void PlaySuccess(string tipsTextKey)
	{
		SetUiActive(visibility: true);
		LguiUtil.Instance.SetLocalTextNew(TextTips, tipsTextKey);
		SeqPlayer.PlayOrReplaySequenceByName("StartSuccess");
	}

	public void PlayFail(string tipsTextKey)
	{
		SetUiActive(visibility: true);
		LguiUtil.Instance.SetLocalTextNew(TextTips, tipsTextKey);
		SeqPlayer.PlayOrReplaySequenceByName("StartFail");
	}

	private void OnSequenceClose(string sequenceName)
	{
		if (sequenceName == "StartSuccess" || sequenceName == "StartFail")
		{
			FinishCb?.Invoke();
		}
	}
}
