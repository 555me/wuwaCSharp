using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

internal class TrapDefenseResultStarItem : GridProxyAbstract<ITrapDefenseStarInfo>
{
	private LevelSequencePlayer LevelSequencePlayer;

	private ITrapDefenseStarInfo Data;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		LevelSequencePlayer.BindSequenceCloseEvent(OnAnimEnd);
	}

	public override void Refresh(ITrapDefenseStarInfo data, bool isSelected, int gridIndex)
	{
		Data = data;
		UUIItem? item = GetItem(0);
		if (item != null)
		{
			item.SetUIActive(data.IsAchieve && (!data.IsNew || data.HasPlayed));
		}
	}

	public void PlayAnim()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		if (!Data.IsNew || Data.HasPlayed)
		{
			return;
		}
		if (Data.PlayDelay <= 0)
		{
			UUIItem? item = GetItem(0);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			LevelSequencePlayer?.PlayOrReplaySequenceByName("Start");
			return;
		}
		TimerSystem.Instance.Delay((TTimerAction)((float _) =>
		{
			UUIItem? item2 = GetItem(0);
			if (item2 != null)
			{
				item2.SetUIActive(true);
			}
			LevelSequencePlayer?.PlayOrReplaySequenceByName("Start");
		}), (float)Data.PlayDelay, (Stat)null, (string)null, true, 1f);
	}

	private void OnAnimEnd(string name)
	{
		Data.HasPlayed = true;
	}
}
