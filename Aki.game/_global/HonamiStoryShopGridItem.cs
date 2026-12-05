using System;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.PayShop;

public class HonamiStoryShopGridItem : ActivityGrid
{
	protected override void OnStart()
	{
		base.OnStart();
		SetExtraFunction(ClearNewFlagState);
		SetRedDotState(state: false);
	}

	public override void Refresh(IPayShopUnionData data, bool isSelected, int gridIndex)
	{
		if (!(data is PayShopGoods payShopGoods))
		{
			return;
		}
		base.Refresh(data, isSelected, gridIndex);
		PayShopGoods payShopGoods2 = payShopGoods;
		bool redDotState = !NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.PayShopTabItemChecked, payShopGoods2.GetGoodsId());
		SetRedDotState(redDotState);
		PayShopExchangeExtraData payShopExchangeExtraData = new PayShopExchangeExtraData();
		int itemId = payShopGoods2.GetGoodsData().ItemId;
		if (HonamiStoryUtil.CheckIsPluginBoxItem(itemId))
		{
			Nullable pluginBoxConfig = HonamiStoryConfig.Instance.GetHonamiStoryPluginBoxItemById(itemId);
			payShopExchangeExtraData.GetMaxBuyCount = () =>
			{
				//IL_0006: Unknown result type (might be due to invalid IL or missing references)
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				HonamiStoryPluginBoxItem value = pluginBoxConfig.Value;
				return value.BuyLimit;
			};
		}
		payShopExchangeExtraData.CheckIfCanBuy = () =>
		{
			if (HonamiStoryModel.Instance.GetBackPackData(1).GetOverflowCapacity() > 0)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("HonamiStory_WarehouseFullShop");
				return false;
			}
			return true;
		};
		SetExchangeExtraData(payShopExchangeExtraData);
	}

	private void ClearNewFlagState(PayShopItem item, PayShopGoods data)
	{
		SetRedDotState(state: false);
		NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.PayShopTabItemChecked, data.GetGoodsId());
		NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.PayShopTabItemChecked);
	}
}
