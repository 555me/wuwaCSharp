using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolShopGoodsRowItem : GridProxyAbstract<SolarSchoolShopGoodsRowData>
{
	private static class EComponent
	{
		public const int Layout = 0;

		public const int GoodsItem = 1;
	}

	private GenericLayout<SolarSchoolShopTogItem, SolarSchoolShopSlotData>? GoodsLayout;

	public Action<SolarSchoolShopGoodsData>? ClickCallback { get; init; }

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIHorizontalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIHorizontalLayout? horizontalLayout = GetHorizontalLayout(0);
		Func<SolarSchoolShopTogItem> gridProxyCreateFunction = CreateGoodsItem;
		AActor owner = ((UActorComponent)GetItem(1)).GetOwner();
		GoodsLayout = new GenericLayout<SolarSchoolShopTogItem, SolarSchoolShopSlotData>((UUILayoutBase)(object)horizontalLayout, gridProxyCreateFunction, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null));
	}

	public override void Refresh(SolarSchoolShopGoodsRowData data, bool isSelected, int gridIndex)
	{
		GoodsLayout?.RefreshByData(data.Slots);
	}

	public override object GetKey(SolarSchoolShopGoodsRowData data, int displayIndex)
	{
		return displayIndex;
	}

	public void SelectGoods(long goodsKey)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		int num = -1;
		IReadOnlyList<SolarSchoolShopSlotData> readOnlyList = GoodsLayout?.GetDatas();
		if (readOnlyList != null)
		{
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				SolarSchoolShopGoodsData? goods = readOnlyList[i].Goods;
				int? num2;
				if (goods == null)
				{
					num2 = null;
				}
				else
				{
					SolarSchoolShopGoods goods2 = goods.Goods;
					num2 = goods2.Id;
				}
				if (num2 == goodsKey)
				{
					num = i;
					break;
				}
			}
		}
		if (num >= 0)
		{
			GoodsLayout?.SelectGridProxy(num);
		}
		else
		{
			GoodsLayout?.DeselectCurrentGridProxy();
		}
	}

	private SolarSchoolShopTogItem CreateGoodsItem()
	{
		return new SolarSchoolShopTogItem
		{
			ClickCallback = ClickCallback
		};
	}
}
