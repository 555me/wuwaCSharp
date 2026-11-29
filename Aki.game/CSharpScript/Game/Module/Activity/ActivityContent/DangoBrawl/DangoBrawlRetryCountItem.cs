using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlRetryCountItem : GridProxyAbstract<DangoBrawlRetryCountInfo>
{
	private enum EItemComponent
	{
		SprHeartEmpty,
		SprHeartFull
	}

	private DangoBrawlRetryCountInfo? Data;

	private LevelSequencePlayer? SeqPlayer;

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
		SeqPlayer = new LevelSequencePlayer(GetRootItem());
	}

	public override void Refresh(DangoBrawlRetryCountInfo data, bool isSelected, int gridIndex)
	{
		Data = data;
		bool hasRetry = data.HasRetry;
		((UUIItem)GetSprite(0)).SetUIActive(hasRetry && !data.NeedAnim);
		((UUIItem)GetSprite(1)).SetUIActive(!hasRetry || data.NeedAnim);
	}

	public void PlayAnim()
	{
		if (Data != null && Data.NeedAnim)
		{
			((UUIItem)GetSprite(0)).SetUIActive(true);
			SeqPlayer?.StopCurrentSequence(needEvent: false, toLastFrame: true);
			SeqPlayer?.PlayLevelSequenceByName("Lose");
		}
	}
}
