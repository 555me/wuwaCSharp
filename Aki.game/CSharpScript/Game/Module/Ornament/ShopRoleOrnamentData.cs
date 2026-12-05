using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;

namespace CSharpScript.Game.Module.Ornament;

public class ShopRoleOrnamentData
{
	private PayShopGoods? PayShopGoods;

	private int OrnamentId;

	private readonly Dictionary<int, int> OtherRewardMap = new Dictionary<int, int>();

	public static ShopRoleOrnamentData Create(PayShopGoods data)
	{
		ShopRoleOrnamentData shopRoleOrnamentData = new ShopRoleOrnamentData();
		shopRoleOrnamentData.InitData(data);
		return shopRoleOrnamentData;
	}

	public void InitData(PayShopGoods data)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		PayShopGoods = data;
		OtherRewardMap.Clear();
		OrnamentId = data.GetRewardOrnamentId();
		if (OrnamentId == 0 || InventoryConfig.Instance.GetItemDataTypeByConfigId(data.GetGoodsData().ItemId) == InventoryDefine.EItemDataType.OrnamentItem)
		{
			return;
		}
		int packageRewardId = data.GetPackageRewardId();
		if (packageRewardId == 0)
		{
			return;
		}
		Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(packageRewardId);
		if (!giftPackageConfig.HasValue)
		{
			return;
		}
		GiftPackage value = giftPackageConfig.Value;
		foreach (KeyValuePair<int, int> item in value.Content())
		{
			int key = item.Key;
			int value2 = item.Value;
			if (InventoryConfig.Instance.GetItemDataTypeByConfigId(key) != InventoryDefine.EItemDataType.OrnamentItem)
			{
				OtherRewardMap[key] = value2;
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

	public PayShopGoods GetPayShopGoods()
	{
		return PayShopGoods;
	}

	public int GetItemId()
	{
		return OrnamentId;
	}

	public List<(int ItemId, int Count)> GetOtherRewardSimple()
	{
		List<(int, int)> list = new List<(int, int)>();
		foreach (KeyValuePair<int, int> item in OtherRewardMap)
		{
			list.Add((item.Key, item.Value));
		}
		return list;
	}

	public List<TItem> GetAllReward()
	{
		List<TItem> list = new List<TItem>();
		list.Add(new TItem(new InventoryDefine.GetItemData(GetItemId(), 0), 1));
		list.AddRange(GetOtherReward());
		return list;
	}

	public List<TItem> GetOtherReward()
	{
		List<TItem> list = new List<TItem>();
		foreach (KeyValuePair<int, int> item in OtherRewardMap)
		{
			list.Add(new TItem(new InventoryDefine.GetItemData(item.Key, 0), item.Value));
		}
		return list;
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

	public string GetTitleName()
	{
		return GetRoleOrnamentData().GetTitleName();
	}

	public string GetPreviewTextureInPayShop()
	{
		return GetRoleOrnamentData().GetPreviewTextureInPayShop();
	}

	public RoleOrnamentData GetRoleOrnamentData()
	{
		return RoleOrnamentModel.Instance.GetRoleOrnamentData(GetItemId());
	}
}
