using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlProgressItem : GridProxyAbstract<DangoBrawlProgressItemData>
{
	private enum EComponent
	{
		PnlNor,
		PnlNorLose,
		PnlNorWin,
		PnlLast,
		PnlLastLose,
		PnlLastWin
	}

	public DangoBrawlProgressItemData? Data;

	private LevelSequencePlayer? SeqPlayer;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		SeqPlayer = new LevelSequencePlayer(GetRootItem());
	}

	public override void Refresh(DangoBrawlProgressItemData data, bool isSelected, int gridIndex)
	{
		Data = data;
		GetItem(0).SetUIActive(!data.IsLast);
		GetItem(3).SetUIActive(data.IsLast);
		GetItem(1).SetUIActive(!data.IsWin);
		GetItem(2).SetUIActive(data.IsWin && !data.NeedAnim);
		GetItem(4).SetUIActive(!data.IsWin);
		GetItem(5).SetUIActive(data.IsWin && !data.NeedAnim);
	}

	public void PlayAnim()
	{
		if (Data != null && Data.NeedAnim)
		{
			GetItem(2).SetUIActive(Data.IsWin && !Data.IsLast);
			GetItem(5).SetUIActive(Data.IsWin && Data.IsLast);
			SeqPlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
			SeqPlayer?.PlayLevelSequenceByName("TrophyStart");
		}
	}
}
