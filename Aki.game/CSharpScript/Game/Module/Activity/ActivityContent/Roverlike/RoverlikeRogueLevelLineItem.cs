using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public class RoverlikeRogueLevelLineItem : GridProxyAbstract<IRoverlikeRogueLevelLineData>
{
	private class EComponents
	{
		public const int SpriteLight = 0;

		public const int PanelPos = 1;

		public const int SpritePosLight = 2;

		public const int PanelMonster = 3;

		public const int PanelMonsterDark = 4;

		public const int PanelMonsterLight = 5;

		public const int PanelMonsterBoss = 6;

		public const int PanelBossDark = 7;

		public const int PanelBossLight = 8;

		public const int SpritePosDone = 9;

		public const int PanelMonsterDone = 10;

		public const int PanelBossDone = 11;
	}

	private LevelSequencePlayer? LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 12;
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
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	public void PlayCurrentNodeSequence(string sequenceName)
	{
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(5);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		UUIItem? item3 = GetItem(8);
		if (item3 != null)
		{
			item3.SetUIActive(true);
		}
		LevelSequencePlayer?.PlayOrReplaySequenceByName(sequenceName);
	}

	public override void Refresh(IRoverlikeRogueLevelLineData data, bool isSelected, int gridIndex)
	{
		bool isPassed = data.IsPassed;
		bool uIActive = data.IsCurrent && data.ShowCurrent;
		bool uIActive2 = !data.IsPassed && !data.IsCurrent;
		bool uIActive3 = data.LayerType == ERoverlikeRoadLayerType.Normal;
		bool uIActive4 = data.LayerType == ERoverlikeRoadLayerType.Elite;
		bool uIActive5 = data.LayerType == ERoverlikeRoadLayerType.Boss;
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(uIActive3);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(uIActive4);
		}
		UUIItem? item3 = GetItem(6);
		if (item3 != null)
		{
			item3.SetUIActive(uIActive5);
		}
		UUIItem? item4 = GetItem(2);
		if (item4 != null)
		{
			item4.SetUIActive(uIActive);
		}
		UUIItem? item5 = GetItem(9);
		if (item5 != null)
		{
			item5.SetUIActive(isPassed);
		}
		UUIItem? item6 = GetItem(5);
		if (item6 != null)
		{
			item6.SetUIActive(uIActive);
		}
		UUIItem? item7 = GetItem(10);
		if (item7 != null)
		{
			item7.SetUIActive(isPassed);
		}
		UUIItem? item8 = GetItem(4);
		if (item8 != null)
		{
			item8.SetUIActive(uIActive2);
		}
		UUIItem? item9 = GetItem(8);
		if (item9 != null)
		{
			item9.SetUIActive(uIActive);
		}
		UUIItem? item10 = GetItem(11);
		if (item10 != null)
		{
			item10.SetUIActive(isPassed);
		}
		UUIItem? item11 = GetItem(7);
		if (item11 != null)
		{
			item11.SetUIActive(uIActive2);
		}
		UUIItem? item12 = GetItem(0);
		if (item12 != null)
		{
			item12.SetUIActive(data.IsPassed);
		}
	}

	public override object GetKey(IRoverlikeRogueLevelLineData data, int gridIndex)
	{
		return gridIndex;
	}
}
