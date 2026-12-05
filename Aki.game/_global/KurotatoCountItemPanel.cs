using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class KurotatoCountItemPanel : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int TextNum = 0;

		public const int SpriteArrow = 1;
	}

	private UUIText TextNum;

	private UUISprite SpriteArrow;

	private LevelSequencePlayer SeqPlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		TextNum = GetText(0);
		SpriteArrow = GetSprite(1);
		((UUIItem)SpriteArrow).SetUIActive(false);
		SeqPlayer = new LevelSequencePlayer(GetRootItem());
	}

	public void Refresh(int num)
	{
		TextNum.SetText(num.ToString(), true);
	}

	public void PlayAcquireAnim()
	{
		SeqPlayer.PlayOrReplaySequenceByName("Acqu");
	}
}
