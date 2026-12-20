using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Skin;

public class ShopMechaSkinData
{
	private PayShopGoods? PayShopGoods;

	private readonly Dictionary<int, int> MainRewardMap = new Dictionary<int, int>();

	private int GiftPackageId;

	private IItemData? OtherReward;

	private bool IsPreviewOnly;

	public static ShopMechaSkinData Create(PayShopGoods data)
	{
		ShopMechaSkinData shopMechaSkinData = new ShopMechaSkinData();
		shopMechaSkinData.InitData(data);
		return shopMechaSkinData;
	}

	public static ShopMechaSkinData CreateForPreview(List<TItem> rewardList)
	{
		ShopMechaSkinData shopMechaSkinData = new ShopMechaSkinData();
		shopMechaSkinData.IsPreviewOnly = true;
		foreach (TItem reward in rewardList)
		{
			shopMechaSkinData.MainRewardMap[reward.ItemData.ItemId] = reward.Count;
		}
		return shopMechaSkinData;
	}

	public bool GetIsPreviewOnly()
	{
		return IsPreviewOnly;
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
		Nullable mechaSkinShowConfig = SkinConfig.Instance.GetMechaSkinShowConfig(GiftPackageId);
		if (!mechaSkinShowConfig.HasValue)
		{
			return;
		}
		GiftPackage value = giftPackageConfig.Value;
		foreach (KeyValuePair<int, int> item in value.Content())
		{
			int key = item.Key;
			MechaSkinShow value2 = mechaSkinShowConfig.Value;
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
		PayShopGoodsData goodsData = GetPayShopGoods().GetGoodsData();
		if (goodsData != null && goodsData.HasBuyLimitGroup())
		{
			return goodsData.GetGroupRemainingCount() > 0;
		}
		if (goodsData != null && goodsData.HasBuyLimit() && goodsData != null && goodsData.GetRemainingCount() == 0)
		{
			return false;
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
		if (!GetCurrentGoodsData().HasDiscount())
		{
			return "";
		}
		return "MechaDiscountKey";
	}

	public IPayShowCountDownRemainTime? GetCountDownData()
	{
		PayShopGoods currentGoodsData = GetCurrentGoodsData();
		if (currentGoodsData.IsDirect())
		{
			if (!currentGoodsData.InUnPermanentSellTime())
			{
				return null;
			}
			return currentGoodsData.GetEndTimeRemainData();
		}
		(EPayCountTimeType, IPayShowCountDownRemainTime, double) countDownData = currentGoodsData.GetCountDownData();
		if (!(countDownData.Item3 > 0.0))
		{
			return null;
		}
		return countDownData.Item2;
	}

	public object? GetDiscountTimeData()
	{
		PayShopGoods currentGoodsData = GetCurrentGoodsData();
		if (currentGoodsData.IsDirect())
		{
			return GetCountDownData();
		}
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

	public MechaSkinData GetMechaSkinData()
	{
		return new MechaSkinData(GiftPackageId);
	}

	public string GetPreviewTextureInPayShopIcon()
	{
		return GetMechaSkinData().GetPreviewTextureIcon();
	}

	public string GetPreviewTextureInPayShopTab()
	{
		return GetMechaSkinData().GetPreviewTextureTab();
	}

	public string GetPreviewTextureInPayShopDetail()
	{
		return GetMechaSkinData().GetPreviewTextureDetail();
	}

	public int GetGiftType()
	{
		return GetMechaSkinData().GetGiftType();
	}

	public string GetOriginalPriceText()
	{
		if (IsPreviewOnly)
		{
			return "";
		}
		if (GetIfDirect())
		{
			return GetCurrentGoodsData().GetOriDirectPriceText();
		}
		return GetPriceData().OriginalPrice?.ToString() ?? "";
	}
}
