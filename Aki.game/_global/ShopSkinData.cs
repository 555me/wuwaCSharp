using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;

public class ShopSkinData
{
	private PayShopGoods? PayShopGoods;

	private int? RewardSkinId;

	private readonly Dictionary<int, int> OtherRewardMap = new Dictionary<int, int>();

	public static ShopSkinData Create(PayShopGoods data)
	{
		ShopSkinData shopSkinData = new ShopSkinData();
		shopSkinData.InitData(data);
		return shopSkinData;
	}

	public void InitData(PayShopGoods data)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		PayShopGoods = data;
		OtherRewardMap.Clear();
		Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(data.GetPackageRewardId());
		if (!giftPackageConfig.HasValue)
		{
			return;
		}
		GiftPackage value = giftPackageConfig.Value;
		foreach (KeyValuePair<int, int> item in value.Content())
		{
			int key = item.Key;
			if (InventoryConfig.Instance.GetItemDataTypeByConfigId(key) == InventoryDefine.EItemDataType.RoleSkinItem)
			{
				RewardSkinId = key;
			}
			else
			{
				OtherRewardMap.Add(key, item.Value);
			}
		}
	}

	public bool GetIfCanBuy()
	{
		if (!GetPayShopGoods().IfCanBuy())
		{
			return false;
		}
		PayShopGoodsData? goodsData = GetPayShopGoods().GetGoodsData();
		if (goodsData != null && goodsData.HasBuyLimit())
		{
			PayShopGoodsData? goodsData2 = GetPayShopGoods().GetGoodsData();
			if (goodsData2 != null && goodsData2.GetRemainingCount() == 0)
			{
				return false;
			}
		}
		return true;
	}

	public PayShopGoods GetCurrentGoodsData()
	{
		return PayShopGoods;
	}

	public int GetItemId()
	{
		return RewardSkinId.Value;
	}

	public TItem[] GetAllReward()
	{
		List<TItem> list = new List<TItem>();
		InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(GetItemId(), 0);
		TItem item = new TItem(itemData, 1);
		list.Add(item);
		list.AddRange(GetOtherReward());
		return list.ToArray();
	}

	public TItem[] GetOtherReward()
	{
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item2 in OtherRewardMap)
		{
			InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(item2.Key, 0);
			TItem item = new TItem(itemData, item2.Value);
			list.Add(item);
		}
		return list.ToArray();
	}

	public PayShopGoods GetPayShopGoods()
	{
		return PayShopGoods;
	}

	public string GetDiscountText()
	{
		PayShopGoods currentGoodsData = GetCurrentGoodsData();
		if (!currentGoodsData.HasDiscount())
		{
			return "";
		}
		int discount = currentGoodsData.GetDiscount();
		if (discount > 0)
		{
			return StringUtils.Format("-{0}%", new string[1] { discount.ToString() });
		}
		return "";
	}

	public object? GetDiscountTimeData()
	{
		PayShopGoods currentGoodsData = GetCurrentGoodsData();
		if (!currentGoodsData.HasDiscount())
		{
			return null;
		}
		(EPayCountTimeType, IPayShowCountDownRemainTime, double) countDownData = currentGoodsData.GetCountDownData();
		if (countDownData.Item1 == EPayCountTimeType.Discount)
		{
			return countDownData.Item2;
		}
		return null;
	}

	public IPriceData GetPriceData()
	{
		return GetCurrentGoodsData().GetPriceData();
	}

	public bool GetIfDirect()
	{
		return GetCurrentGoodsData().IsDirect();
	}

	public string GetDirectPriceText()
	{
		return GetCurrentGoodsData().GetDirectPriceText();
	}

	public RoleSkinData GetRoleSkinData()
	{
		return RoleSkinModel.Instance.GetRoleSkinData(GetItemId());
	}

	public string GetPayShopPreviewRoleTexturePath()
	{
		return GetRoleSkinData().GetPayShopPreviewRoleTexturePath();
	}

	public string GetPayShopPreviewRoleTextureBgPath()
	{
		return GetRoleSkinData().GetPayShopPreviewRoleTextureBgPath();
	}

	public string GetPayShopPreviewWeaponTexturePath()
	{
		return GetRoleSkinData().GetPayShopPreviewWeaponTexturePath();
	}

	public string GetPayShopPreviewBuyRoleTexturePath()
	{
		return GetRoleSkinData().GetPayShopPreviewBuyRoleTexturePath();
	}

	public string GetPayShopPreviewBuyRoleSuitWeaponTexturePath()
	{
		return GetRoleSkinData().GetPayShopPreviewBuyRoleSuitWeaponTexturePath();
	}
}
