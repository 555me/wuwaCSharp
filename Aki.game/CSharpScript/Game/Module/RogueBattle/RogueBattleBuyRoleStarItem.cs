using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleBuyRoleStarItem : GridProxyAbstract<bool>
{
	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite)),
			(3, typeof(UUIItem)),
			(4, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	public override void Refresh(bool isOn, bool isSelected, int gridIndex)
	{
		((UUIItem)GetSprite(0)).SetUIActive(true);
		((UUIItem)GetSprite(1)).SetUIActive(isOn);
		SetPreviewAnimOn(bOn: false);
	}

	public void SetPreviewAnimOn(bool bOn)
	{
		((UUIItem)GetSprite(2)).SetUIActive(bOn);
		GetItem(3).SetUIActive(bOn);
		GetItem(4).SetUIActive(bOn);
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
