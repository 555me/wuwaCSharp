using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolMapCelebrateItem : UiPanelBase
{
	private class EComponents
	{
		public const int TxtContent = 0;
	}

	private LevelSequencePlayer? SequencePlayer;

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
		SequencePlayer = new LevelSequencePlayer(RootItem);
	}

	protected override void OnBeforeDestroy()
	{
		SequencePlayer?.Clear();
		SequencePlayer = null;
	}

	public void PlayShow()
	{
		if (!GetActive())
		{
			SetUiActive(visibility: true);
			SequencePlayer?.PlayOrReplaySequenceByName("Start");
		}
	}

	public void SetFestivalText(string txtId)
	{
		LguiUtil.Instance.TrySetLocalTextNew(GetText(0), txtId);
	}
}
