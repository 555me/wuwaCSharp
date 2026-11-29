using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class WheelTowerResultRoundItem : UiPanelBase
{
	private LevelSequencePlayer? Player;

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
		Player = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		Player?.Clear();
	}

	public void Refresh(bool endless, int currentRound, int totalRound)
	{
		SetUiActive(visibility: true);
		string textStringId = (endless ? "WheelBattleResult_Endless" : "WheelBattleResult_Normal");
		LguiUtil.Instance.SetLocalTextNew(GetText(0), textStringId, new _003C_003Ez__ReadOnlyArray<object>(new object[2] { currentRound, totalRound }));
		Player?.PlaySequencePurely("Start");
	}
}
