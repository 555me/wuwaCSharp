using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlRoundAddProgressItem : GridProxyAbstract<DangoBrawlProgressItemData>
{
	private enum EComponent
	{
		PnlAddOff,
		PnlAddOn
	}

	public DangoBrawlProgressItemData? Data;

	private LevelSequencePlayer? SeqPlayer;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(GetRootItem());
	}

	public override void Refresh(DangoBrawlProgressItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		GetItem(0).SetUIActive(!data.IsWin);
		GetItem(1).SetUIActive(data.IsWin && !data.NeedAnim);
	}

	public void PlayAnim()
	{
		if (Data != null && Data.NeedAnim)
		{
			GetItem(1).SetUIActive(true);
			SeqPlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
			SeqPlayer?.PlayLevelSequenceByName("TrophyStart");
		}
	}
}
