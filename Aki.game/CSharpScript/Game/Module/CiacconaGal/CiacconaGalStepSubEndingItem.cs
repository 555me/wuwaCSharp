using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalStepSubEndingItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TextContent = 0;
	}

	private LevelSequencePlayer? SeqPlayer;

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
		SeqPlayer = new LevelSequencePlayer(RootItem);
	}

	public void PlayStart()
	{
		SeqPlayer?.PlayLevelSequenceByName("Start");
	}

	public void Refresh(CiacconaGalSubEndingData subEndingData)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), subEndingData.Desc);
	}
}
