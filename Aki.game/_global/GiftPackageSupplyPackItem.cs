using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class GiftPackageSupplyPackItem : UiPanelBase
{
	private class EGiftPackageSupplyPackItem
	{
		public const int ScrollView = 0;

		public const int GiftItem = 1;

		public const int LeftTimeText = 2;

		public const int EndTimeItem = 3;

		public const int DownItemText = 4;

		public const int EndTimeText = 5;

		public const int TitleItem = 6;

		public const int LeftLimitText = 7;
	}

	private const string COLOR = "FED12E";

	private bool LeftBuyShowState;

	private bool LeftTimeShowState;

	private readonly PayShopGoods? Goods;

	private GenericScrollView<GiftPackageItem>? ScrollView;

	private List<int[]> RewardList = new List<int[]>();

	private int PackId;

	public GiftPackageSupplyPackItem(int packId, UUIItem uiItem, PayShopGoods goods)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		PackId = packId;
		Goods = goods;
		UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_GiftPackageSupplyPack", uiItem));
	}

	protected override void OnRegisterComponent()
	{
		int num = 8;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ScrollView = new GenericScrollView<GiftPackageItem>(GetScrollViewWithScrollbar(0), InitItem);
		Refresh();
	}

	public void Refresh()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (InAsyncLoading())
		{
			return;
		}
		Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(PackId);
		int num = 0;
		GiftPackage value = giftPackageConfig.Value;
		foreach (KeyValuePair<int, int> item in value.Content())
		{
			int key = item.Key;
			int value2 = item.Value;
			if (InventoryConfig.Instance.GetItemDataTypeByConfigId(key) == InventoryDefine.EItemDataType.RoleSkinItem)
			{
				num = key;
				break;
			}
			RewardList.Add(new int[2] { key, value2 });
		}
		if (num > 0)
		{
			RewardList = new List<int[]>();
			TItem[] allReward = ShopSkinData.Create(Goods).GetAllReward();
			for (int i = 0; i < allReward.Length; i++)
			{
				TItem tItem = allReward[i];
				RewardList.Add(new int[2]
				{
					tItem.ItemData.ItemId,
					tItem.Count
				});
			}
		}
		ScrollView.RefreshByData(RewardList);
		SetEndTime();
		RefreshTitle();
		RefreshLeftTimeText();
		RefreshTimeItemShowState();
	}

	private ILayoutItem<GiftPackageItem> InitItem(object data, UUIItem uiItem, int index)
	{
		GiftPackageItem giftPackageItem = new GiftPackageItem();
		giftPackageItem.Initialize(uiItem);
		giftPackageItem.SetBelongViewName(EUiViewName.GiftPackageDetailsView);
		if (data != null && ((int[])data).Length >= 2)
		{
			giftPackageItem.UpdateItem(((int[])data)[0], ((int[])data)[1]);
		}
		return new LayoutItem<GiftPackageItem>
		{
			Key = index,
			Value = giftPackageItem
		};
	}

	private void RefreshTitle()
	{
	}

	private void RefreshTimeItemShowState()
	{
		GetItem(6).SetUIActive(LeftBuyShowState || LeftTimeShowState);
	}

	private void RefreshLeftTimeText()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetText(2)).SetUIActive(false);
		((UUIItem)GetText(7)).SetUIActive(false);
		string exchangeViewShopTipsText = Goods.GetExchangeViewShopTipsText();
		UUIText val = null;
		val = ((!LeftTimeShowState) ? GetText(7) : GetText(2));
		((UUIItem)val).SetUIActive(exchangeViewShopTipsText != "");
		val.SetText(exchangeViewShopTipsText, true);
		((UUIItem)val).SetColor(FColor.FromHex("FED12E"));
		LeftBuyShowState = exchangeViewShopTipsText != "";
	}

	protected void SetEndTime()
	{
		(EPayCountTimeType, IPayShowCountDownRemainTime, double) countDownData = Goods.GetCountDownData();
		if (countDownData.Item3 == 0.0)
		{
			GetItem(3).SetUIActive(false);
			LeftTimeShowState = false;
			return;
		}
		IPayShowCountDownRemainTime item = Goods.GetCountDownData().Item2;
		if (countDownData.Item1 == EPayCountTimeType.NeverResell)
		{
			GetText(4).ShowTextNew("DownShopItem");
			((UUIItem)GetText(4)).SetUIActive(true);
		}
		else if (countDownData.Item1 == EPayCountTimeType.Resell)
		{
			GetText(4).ShowTextNew("ReUpShopItem");
			((UUIItem)GetText(4)).SetUIActive(true);
		}
		else if (countDownData.Item1 == EPayCountTimeType.Discount)
		{
			GetText(4).ShowTextNew("DiscountItem");
			((UUIItem)GetText(4)).SetUIActive(true);
		}
		else
		{
			((UUIItem)GetText(4)).SetUIActive(false);
		}
		LeftTimeShowState = item != null;
		if (item != null)
		{
			GetItem(3).SetUIActive(true);
			UUIText text = GetText(5);
			if (item is PayShowCountDownRemainTime<string> val)
			{
				text.SetText(val.Value, true);
				return;
			}
			IRemainTime val2 = (IRemainTime)(object)((item is IRemainTime) ? item : null);
			if (val2 != null)
			{
				LguiUtil.Instance.SetLocalText(text, val2.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val2.TimeValue));
			}
		}
		else
		{
			GetItem(3).SetUIActive(false);
		}
	}

	protected override void OnBeforeDestroy()
	{
	}
}
