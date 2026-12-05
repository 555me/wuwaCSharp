using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseShopGoodsContainerItem : GridProxyAbstract<TrapDefenseShopGoodsListData>
{
	private class EComponentDefine
	{
		public const int TextTitle = 0;

		public const int LayoutItems = 1;

		public const int ItemGrid = 2;
	}

	private GenericLayout<TrapDefenseShopGoodsItem, ITrapDefenseShopGoods> GridLayout;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GridLayout = new GenericLayout<TrapDefenseShopGoodsItem, ITrapDefenseShopGoods>((UUILayoutBase)(object)GetGridLayout(1), () => new TrapDefenseShopGoodsItem());
	}

	public override void Refresh(TrapDefenseShopGoodsListData data, bool isSelected, int gridIndex)
	{
		if (data.Type == ETrapDefenseShopGoodsType.Item)
		{
			int ownItemTypeCount = TrapDefenseModel.Instance.BattleInventoryData.GetOwnItemTypeCount();
			int value = 8;
			LguiUtil.Instance.SetLocalTextNew(GetText(0), ETrapDefenseTextKey.ShopGoodsItem.ToString(), new _003C_003Ez__ReadOnlySingleElementList<object>($"{ownItemTypeCount}/{value}"));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), ETrapDefenseTextKey.ShopGoodsBuff.ToString());
		}
		GridLayout.RefreshByData(data.GoodsList);
	}
}
