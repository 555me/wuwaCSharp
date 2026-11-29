using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerDetailView : UiViewBase
{
	private class EChildType
	{
		public const int CurrentSelectTowerTitle = 0;

		public const int InformationItem = 1;

		public const int InformationScroller = 2;

		public const int SwitchItem = 3;

		public const int SwitchScroller = 4;

		public const int BackBtn = 5;
	}

	private GenericScrollView<TowerDetailInformationItem>? InformationScroller;

	private GenericLayoutNew<TowerDetailSwitchItem>? SwitchScroller;

	private int CurrentId;

	public TowerDetailView(UiViewInfo info)
		: base(info)
	{
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIHorizontalLayout));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		InformationScroller = new GenericScrollView<TowerDetailInformationItem>(GetScrollViewWithScrollbar(2), CreateInformationItem);
		SwitchScroller = new GenericLayoutNew<TowerDetailSwitchItem>((UUILayoutBase)(object)GetHorizontalLayout(4), CreateSwitchItem);
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add(EEventName.OnClickSingleTimeTowerDetailSwitchBtn, (Action)OnClickSwitchItem);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnClickSingleTimeTowerDetailSwitchBtn, (Action)OnClickSwitchItem);
	}

	private ILayoutItem<TowerDetailInformationItem> CreateInformationItem(object tempData, UUIItem uiItem, int index)
	{
		TowerInformationData data = (TowerInformationData)tempData;
		TowerDetailInformationItem towerDetailInformationItem = new TowerDetailInformationItem(uiItem);
		towerDetailInformationItem.Update(data);
		return new LayoutItem<TowerDetailInformationItem>
		{
			Key = index,
			Value = towerDetailInformationItem
		};
	}

	private ILayoutItem<TowerDetailSwitchItem> CreateSwitchItem(object tempData, UUIItem uiItem, int index)
	{
		TowerSwitchData data = (TowerSwitchData)tempData;
		TowerDetailSwitchItem towerDetailSwitchItem = new TowerDetailSwitchItem(uiItem);
		towerDetailSwitchItem.Update(data);
		return new LayoutItem<TowerDetailSwitchItem>
		{
			Key = index,
			Value = towerDetailSwitchItem
		};
	}

	protected override void OnAfterShow()
	{
		CurrentId = TowerDetailModel.Instance.CurrentSelectDetailId;
		RefreshView();
	}

	private void RefreshView()
	{
		RefreshTitleInfo();
		RefreshSwitchScroller();
		RefreshInformationScroller();
	}

	private void RefreshSwitchScroller()
	{
		List<TowerSwitchData> switchData = TowerDetailModel.Instance.SwitchData;
		SwitchScroller.RebuildLayoutByDataNew(switchData);
	}

	private void RefreshInformationScroller()
	{
		List<TowerSwitchData> switchData = TowerDetailModel.Instance.SwitchData;
		TowerSwitchData switchData2 = null;
		for (int i = 0; i < switchData.Count; i++)
		{
			TowerSwitchData towerSwitchData = switchData[i];
			if (towerSwitchData.Index == CurrentId)
			{
				switchData2 = towerSwitchData;
			}
		}
		List<TowerInformationData> list = new List<TowerInformationData>();
		List<TowerDetailBuffData> buffs = TowerDetailModel.Instance.GetBuffs(switchData2);
		if (buffs != null)
		{
			for (int j = 0; j < buffs.Count; j++)
			{
				TowerDetailBuffData towerDetailBuffData = buffs[j];
				TowerInformationData towerInformationData = new TowerInformationData();
				towerInformationData.Type = ETowerDetailInformationType.Buff;
				towerInformationData.TowerDetailBuffData = towerDetailBuffData;
				towerInformationData.Title = towerDetailBuffData.Title;
				towerInformationData.Priority = towerDetailBuffData.Priority;
				list.Add(towerInformationData);
			}
		}
		List<TowerDetailMonsterData> monsters = TowerDetailModel.Instance.GetMonsters(switchData2);
		if (monsters != null)
		{
			for (int k = 0; k < monsters.Count; k++)
			{
				TowerDetailMonsterData towerDetailMonsterData = monsters[k];
				TowerInformationData towerInformationData2 = new TowerInformationData();
				towerInformationData2.Type = ETowerDetailInformationType.Monster;
				towerInformationData2.MonsterData = towerDetailMonsterData;
				towerInformationData2.Title = towerDetailMonsterData.Title;
				towerInformationData2.Priority = towerDetailMonsterData.Priority;
				list.Add(towerInformationData2);
			}
		}
		list.Sort(SortFunc);
		InformationScroller.RefreshByData(list);
	}

	public int SortFunc(TowerInformationData a, TowerInformationData b)
	{
		return a.Priority - b.Priority;
	}

	private void OnClickSwitchItem()
	{
		CurrentId = TowerDetailModel.Instance.CurrentSelectDetailId;
		RefreshSwitchScroller();
		RefreshInformationScroller();
	}

	private void RefreshTitleInfo()
	{
		string towerTitle = TowerDetailModel.Instance.TowerTitle;
		GetText(0).SetText(towerTitle, true);
	}

	protected override void OnBeforeDestroy()
	{
		InformationScroller.ClearChildren();
		SwitchScroller.ClearChildren();
	}
}
