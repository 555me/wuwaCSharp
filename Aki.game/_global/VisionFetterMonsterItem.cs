using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class VisionFetterMonsterItem : GridProxyAbstract<VisionFetterMonsterData>
{
	private enum EComponent
	{
		CostText,
		MonsterLayout,
		MonsterItem
	}

	private GenericLayout<VisionDetailMonsterItem, VisionDetailMonsterItemData>? MonsterLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIText)),
			(1, typeof(UUIGridLayout)),
			(2, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		MonsterLayout = new GenericLayout<VisionDetailMonsterItem, VisionDetailMonsterItemData>((UUILayoutBase)(object)GetGridLayout(1), InitMonsterItem);
	}

	private VisionDetailMonsterItem InitMonsterItem()
	{
		return new VisionDetailMonsterItem();
	}

	public override void Refresh(VisionFetterMonsterData data, bool isSelected, int gridIndex)
	{
		RefreshCost(data);
		RefreshMonster(data);
	}

	private void RefreshCost(VisionFetterMonsterData data)
	{
		int cost = data.Cost;
		GetText(0).SetText($"{cost}", true);
	}

	private void RefreshMonster(VisionFetterMonsterData data)
	{
		MonsterLayout.RefreshByData(data.MonsterList);
	}
}
