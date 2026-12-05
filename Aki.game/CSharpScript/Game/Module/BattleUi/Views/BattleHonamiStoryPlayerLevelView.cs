using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleHonamiStoryPlayerLevelView : UiPanelBase
{
	private enum EComponentType
	{
		LevelText
	}

	private UiSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new UiSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public void RefreshLevel(int oldValue, int newValue, bool isInit = false)
	{
		GetText(0).SetText(newValue.ToString(), true);
		if (!isInit && oldValue != newValue && SequencePlayer != null)
		{
			SequencePlayer.StopPrevSequence(needEvent: false, toLastFrame: true);
			SequencePlayer.PlaySequencePurely((oldValue > newValue) ? "Down" : "Upd");
		}
	}
}
