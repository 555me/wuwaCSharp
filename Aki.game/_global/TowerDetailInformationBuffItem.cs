using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerDetailInformationBuffItem : UiPanelBase
{
	private class EChildType
	{
		public const int BuffItem = 0;

		public const int BuffScroller = 1;
	}

	private TowerDetailBuffData? BuffData;

	private GenericLayoutNew<TowerDetailInformationBuffSubItem>? BuffScroller;

	public TowerDetailInformationBuffItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIVerticalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		BuffScroller = new GenericLayoutNew<TowerDetailInformationBuffSubItem>((UUILayoutBase)(object)GetVerticalLayout(1), CreateBuffItem);
	}

	private ILayoutItem<TowerDetailInformationBuffSubItem> CreateBuffItem(object tempData, UUIItem uiItem, int index)
	{
		TowerDetailBuff data = (TowerDetailBuff)tempData;
		TowerDetailInformationBuffSubItem towerDetailInformationBuffSubItem = new TowerDetailInformationBuffSubItem(uiItem);
		towerDetailInformationBuffSubItem.Update(data);
		return new LayoutItem<TowerDetailInformationBuffSubItem>
		{
			Key = index,
			Value = towerDetailInformationBuffSubItem
		};
	}

	public void Update(TowerDetailBuffData data)
	{
		BuffData = data;
		RefreshView();
	}

	private void RefreshView()
	{
		BuffScroller.RebuildLayoutByDataNew(BuffData.Buffs);
	}

	protected override void OnBeforeDestroy()
	{
		BuffScroller.ClearChildren();
	}
}
