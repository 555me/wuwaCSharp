using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;

internal class DropCatchGameplayScoreItem : GridProxyAbstract<IScoreLevelItemData>
{
	private bool HasFinished;

	private UiSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIArtText)),
			(1, typeof(UUIArtText)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
	}

	public override void Refresh(IScoreLevelItemData data, bool isSelected, int gridIndex)
	{
		UUIArtText? artText = GetArtText(0);
		if (artText != null)
		{
			artText.SetText(data.Score.ToString());
		}
		UUIArtText? artText2 = GetArtText(1);
		if (artText2 != null)
		{
			artText2.SetText(data.Score.ToString());
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(!data.IsFinish);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(data.IsFinish);
		}
		if (data.IsFinish && !HasFinished)
		{
			HasFinished = true;
			SequencePlayer?.PlaySequence("Bright");
		}
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
	}
}
