using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Skin;

public class ShopMotorSkinData
{
	private PayShopGoods? PayShopGoods;

	private readonly Dictionary<int, int> MainRewardMap = new Dictionary<int, int>();

	private int GiftPackageId;

	private IItemData? OtherReward;

	public static ShopMotorSkinData Create(PayShopGoods data)
	{
		ShopMotorSkinData shopMotorSkinData = new ShopMotorSkinData();
		shopMotorSkinData.InitData(data);
		return shopMotorSkinData;
	}

	public void InitData(PayShopGoods data)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		PayShopGoods = data;
		MainRewardMap.Clear();
		Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(data.GetPackageRewardId());
		if (!giftPackageConfig.HasValue)
		{
			return;
		}
		GiftPackageId = data.GetPackageRewardId();
		Nullable motorSkinShowConfig = SkinConfig.Instance.GetMotorSkinShowConfig(GiftPackageId);
		if (!motorSkinShowConfig.HasValue)
		{
			return;
		}
		GiftPackage value = giftPackageConfig.Value;
		foreach (KeyValuePair<int, int> item in value.Content())
		{
			int key = item.Key;
			MotorSkinShow value2 = motorSkinShowConfig.Value;
			if (key == value2.FreeItem)
			{
				OtherReward = new ItemData
				{
					ItemId = key,
					Count = item.Value
				};
			}
			else
			{
				MainRewardMap[key] = item.Value;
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
		return PayShopGoods.GetPackageRewardId();
	}

	public List<TItem> GetAllReward()
	{
		List<TItem> list = new List<TItem>();
		list.AddRange(GetMainReward());
		if (OtherReward != null)
		{
			list.Add(new TItem(new InventoryDefine.GetItemData(OtherReward.ItemId, 0), OtherReward.Count));
		}
		return list;
	}

	public List<TItem> GetMainReward()
	{
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item2 in MainRewardMap)
		{
			InventoryDefine.GetItemData itemData = new InventoryDefine.GetItemData(item2.Key, 0);
			TItem item = new TItem(itemData, item2.Value);
			list.Add(item);
		}
		return list;
	}

	public TItem? GetOtherReward()
	{
		if (OtherReward == null)
		{
			return null;
		}
		return new TItem(new InventoryDefine.GetItemData(OtherReward.ItemId, 0), OtherReward.Count);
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

	public MotorSkinData GetMotorSkinData()
	{
		return new MotorSkinData(GiftPackageId);
	}
}
