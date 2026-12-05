using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class GolemHackingCodeKeyBarItem : GridProxyAbstract<EGolemHackingBarState>
{
	private enum EDefine
	{
		Success,
		Fail
	}

	public Action? OnAnimEndCallback;

	protected LevelSequencePlayer? SequencePlayer;

	protected EGolemHackingBarState CurState;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SequencePlayer = new LevelSequencePlayer(GetRootItem());
		SequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
	}

	public override void Refresh(EGolemHackingBarState data, bool isSelected, int gridIndex)
	{
		LevelSequencePlayer? sequencePlayer = SequencePlayer;
		if (sequencePlayer != null && sequencePlayer.IsPlayingSequence("Success"))
		{
			SequencePlayer?.StopSequenceByKey("Success");
		}
		LevelSequencePlayer? sequencePlayer2 = SequencePlayer;
		if (sequencePlayer2 != null && sequencePlayer2.IsPlayingSequence("Fail"))
		{
			SequencePlayer?.StopSequenceByKey("Fail");
		}
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(data == EGolemHackingBarState.Success);
		}
		UUISprite? sprite2 = GetSprite(1);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(data == EGolemHackingBarState.Fail);
		}
		if (CurState != data && CurState == EGolemHackingBarState.Default)
		{
			string sequenceName = ((data == EGolemHackingBarState.Success) ? "Success" : "Fail");
			SequencePlayer?.PlayOrReplaySequenceByName(sequenceName);
		}
		else if (data != EGolemHackingBarState.Default)
		{
			OnSequenceClose("");
		}
		CurState = data;
	}

	private void OnSequenceClose(string _)
	{
		OnAnimEndCallback?.Invoke();
	}
}
