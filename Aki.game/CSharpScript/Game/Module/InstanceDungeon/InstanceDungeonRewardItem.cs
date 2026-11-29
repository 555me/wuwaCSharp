using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonRewardItem : GridProxyAbstract<(int, int)>
{
	private static class EChildType
	{
		public const int TitleText = 0;

		public const int CurrentItem = 1;

		public const int RewardLayout = 2;
	}

	private GenericLayout<CommonItemSmallItemGrid, TItem>? Layout;

	private int SelfLevel = -1;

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
		Layout = new GenericLayout<CommonItemSmallItemGrid, TItem>((UUILayoutBase)(object)GetGridLayout(2), OnRewardLayoutUpdater);
	}

	private CommonItemSmallItemGrid OnRewardLayoutUpdater()
	{
		return new CommonItemSmallItemGrid();
	}

	public override void Refresh((int, int) data, bool isSelected, int gridIndex)
	{
		Dictionary<int, int> dropShowInfo = AdventureGuideConfig.Instance.GetDropShowInfo(data.Item2);
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item2 in dropShowInfo)
		{
			TItem item = new TItem
			{
				ItemData = new InventoryDefine.GetItemData(item2.Key, 0),
				Count = item2.Value
			};
			list.Add(item);
		}
		Layout.RefreshByData(list);
		LguiUtil.Instance.SetLocalTextNew(GetText(0), "InstanceRewardDes", new _003C_003Ez__ReadOnlySingleElementList<object>(data.Item1));
		(SelfLevel, _) = data;
	}

	public void SetCurrentItem(int currentItemLevel)
	{
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(SelfLevel == currentItemLevel);
		}
	}
}
