using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;

public class DollGrabMachineEndSuccessfulItem : UiPanelBase
{
	private LevelSequencePlayer? SequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
	}

	protected override void OnBeforeShow()
	{
		SequencePlayer = new LevelSequencePlayer(RootItem);
		SequencePlayer?.PlayLevelSequenceByName("Start");
	}
}
