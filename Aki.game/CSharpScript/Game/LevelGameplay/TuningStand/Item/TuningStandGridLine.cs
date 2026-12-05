using System;
using System.Collections.Generic;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.TuningStand.Item;

public class TuningStandGridLine : UiPanelBase
{
	protected LevelSequencePlayer? LevelSequencePlayer;

	protected bool CurVisible;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(0);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer = null;
	}

	public void Refresh(bool isVisible, EGridBelongType type = EGridBelongType.Empty)
	{
		if (isVisible)
		{
			UUIItem? item = GetItem(1);
			if (item != null)
			{
				item.SetUIActive(type == EGridBelongType.Type1);
			}
			UUIItem? item2 = GetItem(0);
			if (item2 != null)
			{
				item2.SetUIActive(type == EGridBelongType.Type2);
			}
		}
		if (isVisible && !CurVisible)
		{
			CurVisible = true;
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlayLevelSequenceByName("Start");
		}
		else if (!isVisible && CurVisible)
		{
			CurVisible = false;
			LevelSequencePlayer?.StopCurrentSequence();
			LevelSequencePlayer?.PlayLevelSequenceByName("Close");
		}
	}

	public void HideLine()
	{
		CurVisible = false;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(0);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
	}
}
