using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RogueBattleStarItem : GridProxyAbstract<bool>
{
	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		((UUIItem)GetSprite(0)).SetUIActive(true);
	}

	public override void Refresh(bool isOn, bool isSelected, int gridIndex)
	{
		((UUIItem)GetSprite(1)).SetUIActive(isOn);
		GetItem(2).SetUIActive(false);
	}

	public void SetPreviewAnimOn(bool bOn)
	{
		((UUIItem)GetSprite(1)).SetUIActive(bOn);
		GetItem(2).SetUIActive(bOn);
		if (bOn)
		{
			if (LevelSequencePlayer.GetCurrentSequence() == "Light")
			{
				LevelSequencePlayer.ReplaySequenceByKey("Light");
				return;
			}
			LevelSequencePlayer.StopPlayingSequence();
			LevelSequencePlayer.PlayLevelSequenceByName("Light");
		}
		else
		{
			LevelSequencePlayer?.StopSequenceByKey("Light");
		}
	}
}
