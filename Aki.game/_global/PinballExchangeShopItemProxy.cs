using System;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;

public class PinballExchangeShopItemProxy : CommonGameplayShopItemProxy
{
	public override void UpdateFromPayShopGoods(PayShopGoods data)
	{
		GoodsData = data;
		UpdateBottomBgVisible();
		UpdateRaycastTarget();
		UpdateRedDot();
		UpdatePriceData();
		UpdateItemName();
		UpdateQualityData();
		UpdateItemIconData();
		UpdateSoldOutData();
		UpdateBuyLimitCountText();
		UpdateDiscountData();
	}

	public override void UpdateBottomBgVisible()
	{
		BottomBgVisible = false;
	}

	public new void UpdateRaycastTarget()
	{
		RaycastTarget = false;
	}

	public new void UpdateRedDot()
	{
		RedDotVisible = false;
	}

	public override void UpdatePriceData()
	{
		PriceItemVisible = false;
	}

	public override void UpdateQualityData()
	{
		if (GoodsData != null)
		{
			CSharpScript.Game.Module.PayShop.IItemData itemData = GoodsData.GetItemData();
			if (itemData != null)
			{
				string payShopItemQualitySpriteByItemIdAndQuality = PayShopModel.Instance.GetPayShopItemQualitySpriteByItemIdAndQuality(itemData.ItemId, itemData.Quality);
				QualitySpritePath = payShopItemQualitySpriteByItemIdAndQuality;
			}
		}
	}

	public override void UpdateItemIconData()
	{
		if (GoodsData != null)
		{
			ItemId = GoodsData.GetGoodsData().ItemId;
		}
	}

	public override void UpdateItemName()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (GoodsData == null)
		{
			return;
		}
		int num = GoodsData.GetGoodsData()?.ItemId ?? 0;
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(num) == InventoryDefine.EItemDataType.PinballWeaponItem)
		{
			Nullable pinballWeaponConfigById = PinballConfig.Instance.GetPinballWeaponConfigById(num);
			if (pinballWeaponConfigById.HasValue)
			{
				GameplayShopTextData itemNameTextData = ItemNameTextData;
				PinballWeaponConfig value = pinballWeaponConfigById.Value;
				itemNameTextData.SetData(new TableTextArgNew(value.Name));
				return;
			}
		}
		base.UpdateItemName();
	}
}
