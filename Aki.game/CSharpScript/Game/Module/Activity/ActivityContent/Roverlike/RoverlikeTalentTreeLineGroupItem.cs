using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeTalentTreeLineGroupItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int ItemDotLock1 = 0;

		public const int ItemDotLock2 = 1;

		public const int ItemDotLock3 = 2;

		public const int ItemDotLock4 = 3;

		public const int ItemDotLock5 = 4;

		public const int ItemDotLock6 = 5;

		public const int ItemDotUnlock1 = 6;

		public const int ItemDotUnlock2 = 7;

		public const int ItemDotUnlock3 = 8;

		public const int ItemDotUnlock4 = 9;

		public const int ItemDotUnlock5 = 10;

		public const int ItemDotUnlock6 = 11;

		public const int ItemDashedLine1 = 12;

		public const int ItemDashedLine2 = 13;

		public const int ItemDashedLine3 = 14;

		public const int ItemDashedLine4 = 15;

		public const int ItemDashedLine5 = 16;

		public const int ItemSolidLine1 = 17;

		public const int ItemSolidLine2 = 18;

		public const int ItemSolidLine3 = 19;

		public const int ItemSolidLine4 = 20;

		public const int ItemSolidLine5 = 21;
	}

	protected override void OnRegisterComponent()
	{
		int num = 22;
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
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIItem));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetItem(12).SetUIActive(false);
		GetItem(13).SetUIActive(false);
		GetItem(14).SetUIActive(false);
		GetItem(15).SetUIActive(false);
		GetItem(16).SetUIActive(false);
		GetItem(6).SetUIActive(false);
		GetItem(7).SetUIActive(false);
		GetItem(8).SetUIActive(false);
		GetItem(9).SetUIActive(false);
		GetItem(10).SetUIActive(false);
		GetItem(11).SetUIActive(false);
	}

	public UUIItem? GetLockDotByIndex(int nodeIndex)
	{
		if (nodeIndex < 0 || nodeIndex >= 6)
		{
			return null;
		}
		return GetItem(nodeIndex);
	}

	public UUIItem? GetUnlockDotByIndex(int nodeIndex)
	{
		if (nodeIndex < 0 || nodeIndex >= 6)
		{
			return null;
		}
		return GetItem(6 + nodeIndex);
	}

	public UUIItem? GetSolidLineByIndexInLineId(int index)
	{
		int num = index - 18;
		if (num < 0 || num >= 5)
		{
			return null;
		}
		return GetItem(17 + num);
	}

	public UUIItem? GetDashedLineByIndexInLineId(int index)
	{
		int num = index - 18;
		if (num < 0 || num >= 5)
		{
			return null;
		}
		return GetItem(12 + num);
	}

	public List<UUIItem> GetAllLines()
	{
		List<UUIItem> list = new List<UUIItem>();
		for (int i = 0; i < 5; i++)
		{
			list.Add(GetItem(17 + i));
			list.Add(GetItem(12 + i));
		}
		return list;
	}

	public List<UUIItem> GetAllDots()
	{
		List<UUIItem> list = new List<UUIItem>();
		for (int i = 0; i < 6; i++)
		{
			list.Add(GetItem(i));
			list.Add(GetItem(6 + i));
		}
		return list;
	}

	public List<int> GetDotNodeIndicesByLineId(int index)
	{
		List<int> list = new List<int>();
		int num = RoverlikeTalentTreeDefine.RoverlikeLineIndex2NodeIndex(index);
		if (num == index)
		{
			return list;
		}
		list.Add(num);
		if (index >= 18)
		{
			list.Add(num + 1);
		}
		return list;
	}
}
