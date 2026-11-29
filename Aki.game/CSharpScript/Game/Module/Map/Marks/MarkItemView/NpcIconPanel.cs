using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks.MarkItemView;

internal class NpcIconPanel : UiPanelBase
{
	private enum ENpcChildComp
	{
		Item,
		Icon
	}

	private LevelSequencePlayer? LevelSequencer;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencer = new LevelSequencePlayer(RootItem);
	}

	public void SetIcon(string iconPath, Action successCb)
	{
		SetSpriteByPath(iconPath, GetSprite(1), setSize: false, null, (bool success) =>
		{
			successCb();
		});
	}

	public void PlaySequence()
	{
		LevelSequencer?.PlayLevelSequenceByName("Start");
	}
}
