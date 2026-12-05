using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseLevelBossItem : GridProxyAbstract<int>
{
	private class ELevelDetailBossItemComponent
	{
		public const int ItemBtn = 0;

		public const int BossTex = 1;

		public const int NumArtTxt = 2;
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIArtText));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		string monsterIcon = MonsterInfoConfig.Instance.GetMonsterIcon(data);
		SetTextureByPath(monsterIcon, GetTexture(1));
		int num = gridIndex + 1;
		UUIArtText? artText = GetArtText(2);
		if (artText != null)
		{
			artText.SetText((num < 10) ? $"0{num}" : $"{num}");
		}
	}
}
