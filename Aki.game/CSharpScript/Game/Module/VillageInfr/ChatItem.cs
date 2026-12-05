using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.VillageInfr;

internal class ChatItem : UiPanelBase
{
	private LevelSequencePlayer? SeqPlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIText))
		};
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(RootItem);
	}

	public void Refresh(IVillageInfrChat data)
	{
		SetTextureByPath(data.HeadTexture, GetTexture(0));
		GetText(1).ShowTextNew(data.Chat);
	}

	public void SetShow(bool visible, bool needAnimation = true)
	{
		RootItem.SetUIActive(visible);
		if (needAnimation)
		{
			SeqPlayer?.StopCurrentSequence();
			if (visible)
			{
				SeqPlayer?.PlayLevelSequenceByName("Start");
			}
			else
			{
				SeqPlayer?.PlayLevelSequenceByName("Close");
			}
		}
	}
}
