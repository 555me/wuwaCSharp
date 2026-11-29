using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class EntityIconItem : UiPanelBase
{
	private enum EItemIconType
	{
		SprGreen,
		SprYellow
	}

	protected LevelSequencePlayer? UiSequencePlayer;

	protected UUIItem? Item;

	protected ESprColor ItsColor;

	public EntityIconItem(UUIItem? item)
	{
		Item = item;
		UiSequencePlayer = new LevelSequencePlayer(item);
	}

	public UUIItem? GetItsItem()
	{
		return Item;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	public void InitSpr()
	{
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(1);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	public void UpdateNowIcon(ESprColor toColor)
	{
		switch (toColor)
		{
		case ESprColor.Green:
			if (ItsColor == ESprColor.None)
			{
				UiSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
				UiSequencePlayer.PlayLevelSequenceByName("NtoG");
				ItsColor = ESprColor.Green;
			}
			else if (ItsColor == ESprColor.Yellow)
			{
				UiSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
				UiSequencePlayer.PlayLevelSequenceByName("YtoG");
				ItsColor = ESprColor.Green;
			}
			break;
		case ESprColor.Yellow:
			if (ItsColor == ESprColor.None)
			{
				UiSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
				UiSequencePlayer.PlayLevelSequenceByName("NtoY");
				ItsColor = ESprColor.Yellow;
			}
			else if (ItsColor == ESprColor.Green)
			{
				UiSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
				UiSequencePlayer.PlayLevelSequenceByName("GtoY");
				ItsColor = ESprColor.Yellow;
			}
			break;
		case ESprColor.None:
			if (ItsColor == ESprColor.Green)
			{
				UiSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
				UiSequencePlayer.PlayLevelSequenceByName("GtoN");
				ItsColor = ESprColor.None;
			}
			else if (ItsColor == ESprColor.Yellow)
			{
				UiSequencePlayer.StopCurrentSequence(needEvent: false, toLastFrame: true);
				UiSequencePlayer.PlayLevelSequenceByName("YtoN");
				ItsColor = ESprColor.None;
			}
			break;
		}
	}
}
