using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RhythmGameComboPanel : UiPanelBase
{
	private enum EViewComponent
	{
		TextCombo,
		TextComboNum
	}

	private LevelSequencePlayer? SequencePlayer;

	private UUIText? TextComboNum;

	private int LastCombo;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeCreate()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetUIActive(false);
		}
		TextComboNum = GetText(1);
	}

	public void SetCombo(int combo)
	{
		UUIItem rootItem = RootItem;
		if (rootItem != null && !rootItem.bIsUIActive && combo > 0)
		{
			UUIItem? rootItem2 = RootItem;
			if (rootItem2 != null)
			{
				rootItem2.SetUIActive(true);
			}
		}
		if (combo > 0)
		{
			SequencePlayer?.PlayLevelSequenceByName((LastCombo > 0) ? "Up" : "Start");
			UUIText? textComboNum = TextComboNum;
			if (textComboNum != null)
			{
				textComboNum.SetText(combo.ToString(), true);
			}
		}
		else if (LastCombo > 0)
		{
			SequencePlayer?.PlayLevelSequenceByName("Close");
		}
		LastCombo = combo;
	}
}
