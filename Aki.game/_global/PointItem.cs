using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PointItem : GridProxyAbstract<IProgressItem>
{
	private class EPointItemComponentDefine
	{
		public const int ShowSprite = 0;
	}

	private LevelSequencePlayer LevelSequencePlayer;

	private bool LastIsPassed;

	protected override void OnRegisterComponent()
	{
		int num = 1;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = (0, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(IProgressItem data, bool isSelected, int gridIndex)
	{
		UUISprite? sprite = GetSprite(0);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(!data.IsPassed);
		}
		if (!LastIsPassed && data.IsPassed)
		{
			ShowPassAnim();
		}
		LastIsPassed = data.IsPassed;
	}

	public void ShowPassAnim()
	{
		if (LevelSequencePlayer == null)
		{
			LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
		}
		LevelSequencePlayer.PlayLevelSequenceByName("DayGone");
	}
}
