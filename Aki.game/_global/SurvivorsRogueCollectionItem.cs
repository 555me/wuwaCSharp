using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class SurvivorsRogueCollectionItem : UiPanelBase
{
	private static class EComponentDefine
	{
		public const int CollectionNum = 0;

		public const int CollectionEfficiencyTips = 1;
	}

	protected UUIText? CollectionNumText;

	protected UUISprite? CollectionEfficiencyTipsSprite;

	protected LevelSequencePlayer SequencePlayer;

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
		CollectionNumText = GetText(0);
		CollectionEfficiencyTipsSprite = GetSprite(1);
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnBeforeShow()
	{
		SequencePlayer.StopPlayingSequence();
		SequencePlayer.PlayLevelSequenceByName("Start");
	}

	public void Refresh(int collectionNum, bool efficiencyEnhance, bool playSequence)
	{
		if (playSequence)
		{
			SequencePlayer.PlayOrReplaySequenceByName(efficiencyEnhance ? "BuffAdd" : "Add");
		}
		CollectionNumText.SetText(collectionNum.ToString(), true);
	}
}
