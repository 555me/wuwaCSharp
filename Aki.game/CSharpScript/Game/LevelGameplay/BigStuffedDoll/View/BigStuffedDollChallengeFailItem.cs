using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll.View;

public class BigStuffedDollChallengeFailItem : UiPanelBase
{
	private class EViewComponent
	{
		public const int TextTip = 0;
	}

	protected LevelSequencePlayer? LevelSequencePlayer;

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
		base.OnStart();
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnSequenceClose);
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer?.Clear();
		LevelSequencePlayer = null;
	}

	public void ShowTip(string key)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(0);
		LguiUtil.Instance.SetLocalTextNew(text, key);
		ShowAsync();
		LevelSequencePlayer.PlayLevelSequenceByName("Start");
	}

	private void OnSequenceClose(string sequenceName)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (!(sequenceName == "Start"))
		{
			if (sequenceName == "Close")
			{
				HideAsync();
				BigStuffedDollModel.Instance.SetGameStage(EGameStage.Destroy);
			}
		}
		else
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Close");
		}
	}
}
