using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerDetailInformationMonsterItem : UiPanelBase
{
	private class EChildType
	{
		public const int TitleText = 0;

		public const int MonsterItem = 1;

		public const int MonsterScroller = 2;
	}

	protected GenericLayoutNew<TowerDetailInformationMonsterSubItem>? MonsterLayout;

	private TowerDetailMonsterData? MonsterData;

	public TowerDetailInformationMonsterItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIGridLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetItem(1).SetUIParent(((ULGUIBehaviour)GetGridLayout(2)).GetRootComponent(), false);
		MonsterLayout = new GenericLayoutNew<TowerDetailInformationMonsterSubItem>((UUILayoutBase)(object)GetGridLayout(2), CreateMonsterItem);
	}

	private ILayoutItem<TowerDetailInformationMonsterSubItem> CreateMonsterItem(object tempData, UUIItem uiItem, int index)
	{
		TowerDetailMonster towerDetailMonster = (TowerDetailMonster)tempData;
		TowerDetailInformationMonsterSubItem towerDetailInformationMonsterSubItem = new TowerDetailInformationMonsterSubItem(uiItem);
		towerDetailInformationMonsterSubItem.Update(towerDetailMonster.MonsterId, towerDetailMonster.ShowLevel);
		return new LayoutItem<TowerDetailInformationMonsterSubItem>
		{
			Key = index,
			Value = towerDetailInformationMonsterSubItem
		};
	}

	public void Update(TowerDetailMonsterData data, ETowerDetailInformationType showType)
	{
		MonsterData = data;
		RefreshView();
	}

	private void RefreshView()
	{
		List<TowerDetailMonster> monsterInfos = MonsterData.MonsterInfos;
		MonsterLayout.RebuildLayoutByDataNew(monsterInfos);
	}

	protected override void OnBeforeDestroy()
	{
		MonsterLayout.ClearChildren();
	}
}
