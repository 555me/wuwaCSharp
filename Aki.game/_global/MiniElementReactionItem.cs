using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MiniElementReactionItem : UiPanelBase
{
	private enum EChildType
	{
		DeactivateSprite,
		ReactionTexture
	}

	public MiniElementReactionItem(AActor rootActor)
	{
		CreateThenShowByActor(rootActor);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUISprite)),
			(1, typeof(UUITexture))
		};
	}

	public void SetReactionActivated(bool bActivated)
	{
		UUISprite sprite = GetSprite(0);
		UUITexture? texture = GetTexture(1);
		((UUIItem)sprite).SetUIActive(!bActivated);
		((UUIItem)texture).SetUIActive(bActivated);
	}
}
