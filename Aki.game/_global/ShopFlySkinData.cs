using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Skin;

public class ShopFlySkinData
{
	private PayShopGoods? PayShopGoods;

	private int? SoarWingSkinId;

	private int? ParaglidingSkinId;

	private readonly Dictionary<int, int> OtherRewardMap = new Dictionary<int, int>();

	public static ShopFlySkinData Create(PayShopGoods data)
	{
		ShopFlySkinData shopFlySkinData = new ShopFlySkinData();
		shopFlySkinData.InitData(data);
		return shopFlySkinData;
	}

	public void InitData(PayShopGoods data)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		PayShopGoods = data;
		OtherRewardMap.Clear();
		Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(data.GetPackageRewardId());
		if (!giftPackageConfig.HasValue)
		{
			return;
		}
		GiftPackage value = giftPackageConfig.Value;
		Dictionary<int, int> dictionary = value.Content();
		_ = dictionary.Count;
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			int key = item.Key;
			if (InventoryConfig.Instance.GetItemDataTypeByConfigId(key) == InventoryDefine.EItemDataType.FlySkinItem)
			{
				Nullable flySkinConfig = SkinConfig.Instance.GetFlySkinConfig(key);
				if (flySkinConfig.HasValue)
				{
					FlySkinConfig value2 = flySkinConfig.Value;
					if (value2.SkinType == 0)
					{
						SoarWingSkinId = key;
					}
					else
					{
						ParaglidingSkinId = key;
					}
				}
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
		if (GetPayShopGoods().GetGoodsData() != null && GetPayShopGoods().GetGoodsData().HasBuyLimit())
		{
			PayShopGoodsData? goodsData = GetPayShopGoods().GetGoodsData();
			if (goodsData != null && goodsData.GetRemainingCount() == 0)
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
		return SoarWingSkinId.Value;
	}

	public int GetSoarWingSkinId()
	{
		return SoarWingSkinId.Value;
	}

	public int GetParaglidingSkinId()
	{
		return ParaglidingSkinId.Value;
	}

	public List<TItem> GetAllReward()
	{
		List<TItem> list = new List<TItem>();
		InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(GetSoarWingSkinId(), 0);
		TItem item = new TItem(itemData, 1);
		list.Add(item);
		itemData = new InventoryDefine.GetItemData(GetParaglidingSkinId(), 0);
		item = new TItem(itemData, 1);
		list.Add(item);
		list.AddRange(GetOtherReward());
		return list;
	}

	public List<TItem> GetOtherReward()
	{
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item2 in OtherRewardMap)
		{
			InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(item2.Key, 0);
			TItem item = new TItem(itemData, item2.Value);
			list.Add(item);
		}
		return list;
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

	public FlySkinData GetFlySkinData()
	{
		return FlySkinModel.Instance.GetFlySkinData(GetItemId());
	}

	public string GetPreviewTextureInPayShop()
	{
		return GetFlySkinData().GetPreviewTextureInPayShop();
	}

	public string GetPreviewTextureInPop()
	{
		return GetFlySkinData().GetPreviewTextureInPop();
	}
}
