using System;
using System.Runtime.CompilerServices;
using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolShopGoodsData
{
	private const int DiscountRateBase = 1000;

	private const int BonusRateBase = 10000;

	public int ShopId { get; }

	public SolarSchoolShopGoods Goods
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public SolarSchoolItem Item
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public int BuyLimit { get; }

	public int BoughtCount { get; private set; }

	public SolarSchoolShopGoodsData(int shopId, SolarSchoolShopGoods goods, SolarSchoolItem item, int boughtCount)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		ShopId = shopId;
		Goods = goods;
		Item = item;
		BoughtCount = Math.Max(0, boughtCount);
		BuyLimit = Math.Max(0, goods.BuyLimit);
	}

	public int GetPrice()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		int bonus = SolarSchoolGamePlayModel.Instance.GetBonus(ESolarSchoolBonusType.ShopPriceDiscount);
		SolarSchoolShopGoods goods = Goods;
		long num = Math.Max(0, goods.Price);
		if (num > 0)
		{
			goods = Goods;
			if (goods.Discount > 0)
			{
				long val = 1L;
				long num2 = num;
				goods = Goods;
				num = Math.Max(val, num2 * Math.Clamp(goods.Discount, 0, 1000) / 1000);
			}
		}
		num = num * (10000 - Math.Clamp(bonus, 0, 10000)) / 10000;
		goods = Goods;
		if (goods.Price > 0)
		{
			goods = Goods;
			int discount = goods.Discount;
			if (discount > 0 && discount < 1000)
			{
				num = Math.Max(1L, num);
			}
		}
		return (int)num;
	}

	public int GetRemainingCount()
	{
		if (BuyLimit <= 0)
		{
			return int.MaxValue;
		}
		return Math.Max(0, BuyLimit - BoughtCount);
	}

	public bool IsSoldOut()
	{
		return GetRemainingCount() == 0;
	}

	public bool IsDiscounted()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolShopGoods goods = Goods;
		int discount = goods.Discount;
		if (discount > 0)
		{
			return discount < 1000;
		}
		return false;
	}

	public void AddBoughtCount(int count)
	{
		BoughtCount = (int)Math.Min((long)BoughtCount + (long)count, 2147483647L);
	}
}
