using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class GiftPackageMonthlyCardItem : UiPanelBase
{
	private class EGiftPackageMonthlyCardItem
	{
		public const int ImmediateRewardItem = 0;

		public const int DailyRewardItem = 1;

		public const int TipText = 2;

		public const int CloudGameDesc = 3;
	}

	private GiftPackageItem? ImmediateRewardItem;

	private GiftPackageItem? DailyRewardItem;

	private int MothCardId;

	public GiftPackageMonthlyCardItem(int mothCardId, UUIItem uiItem)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		MothCardId = mothCardId;
		UniTaskExtensions.Forget(CreateThenShowByResourceIdAsync("UiItem_GiftPackageMonthlyCard", uiItem));
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ImmediateRewardItem = new GiftPackageItem();
		ImmediateRewardItem.Initialize(GetItem(0));
		ImmediateRewardItem.SetBelongViewName(EUiViewName.GiftPackageDetailsView);
		DailyRewardItem = new GiftPackageItem();
		DailyRewardItem.Initialize(GetItem(1));
		ImmediateRewardItem.SetBelongViewName(EUiViewName.GiftPackageDetailsView);
		InitDailyRewardItem();
		Refresh();
		RefreshCloudGameInfo();
	}

	public void InitDailyRewardItem()
	{
		int? intConfig = ConfigCommonParamById.GetIntConfig("MonthCardDailyItemId");
		int? intConfig2 = ConfigCommonParamById.GetIntConfig("MonthCardDailyItemCount");
		DailyRewardItem.UpdateItem(intConfig.Value, intConfig2.Value);
	}

	public void Update(int monthCardId)
	{
		MothCardId = monthCardId;
		Refresh();
	}

	public void Refresh()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!InAsyncLoading())
		{
			MonthCardContent value = MonthCardConfig.Instance.GetConfig(MothCardId).Value;
			ImmediateRewardItem.UpdateItem(value.ItemId, value.Count);
		}
	}

	private void RefreshCloudGameInfo()
	{
		PayShopGoods payShopGoodsById = PayGiftModel.Instance.GetPayShopGoodsById(42);
		bool flag = payShopGoodsById.HasCloudGameInfo();
		UUIText text = GetText(3);
		((UUIItem)text).SetUIActive(flag);
		if (flag)
		{
			text.SetText(payShopGoodsById.GetCloudGameDesc(), true);
		}
	}
}
