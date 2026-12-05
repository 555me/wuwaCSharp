using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;

public class ShopItemFullInfo
{
	public ItemConfig ItemInfo;

	public readonly int ItemId;

	public int BoughtCount;

	public int BuyLimit;

	public int StackSize;

	public ItemPrice? DefaultPrice;

	public Dictionary<int, ItemPrice> Price = new Dictionary<int, ItemPrice>();

	public uint BeginTime;

	public uint EndTime;

	public bool IsLocked;

	public string ConditionText = "";

	public int Id;

	public int ShopId;

	public string Label;

	public string SwitchText;

	public string PurchaseText;

	public int SortIndex;

	public string LockInfo
	{
		get
		{
			if (BeginTime != 0 && (double)BeginTime > TimeUtil.Instance.GetServerTime())
			{
				int num = (int)Math.Truncate((double)BeginTime - TimeUtil.Instance.GetServerTime());
				int num2 = num / 86400;
				int num3 = num % 86400 / 3600;
				int num4 = num % 3600 / 60;
				int num5 = num % 60;
				if (num2 > 0)
				{
					return StringUtils.Format(TextConfig.Instance.GetTextById("ShopLockTime1"), new string[1] { num2.ToString() });
				}
				if (num3 > 0)
				{
					return StringUtils.Format(TextConfig.Instance.GetTextById("ShopLockTime2"), new string[1] { num3.ToString() });
				}
				if (num4 > 0)
				{
					return StringUtils.Format(TextConfig.Instance.GetTextById("ShopLockTime3"), new string[1] { num4.ToString() });
				}
				return StringUtils.Format(TextConfig.Instance.GetTextById("ShopLockTime4"), new string[1] { num5.ToString() });
			}
			if (IsLocked)
			{
				return ConditionText;
			}
			return "";
		}
	}

	public ShopItemFullInfo(ItemConfig itemInfo, ShopItemInfoNew boughtInfo, int shopId)
	{
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		ItemInfo = itemInfo;
		BoughtCount = boughtInfo.BoughtCount;
		IsLocked = boughtInfo.Lock;
		BuyLimit = boughtInfo.LimitNum;
		StackSize = boughtInfo.ItemNum;
		for (int i = 0; i < boughtInfo.MoneyList.Count; i++)
		{
			ShoppMoneyInfo val = boughtInfo.MoneyList[i];
			ShoppMoneyInfo val2 = null;
			foreach (ShoppMoneyInfo originalMoney in boughtInfo.OriginalMoneyList)
			{
				if (originalMoney.MoneyId == val.MoneyId)
				{
					val2 = originalMoney;
					break;
				}
			}
			ItemPrice itemPrice = new ItemPrice(val.MoneyId, val.MoneyNum, (val2 != null) ? val2.MoneyNum : (-1));
			Price[val.MoneyId] = itemPrice;
			if (i == 0)
			{
				DefaultPrice = itemPrice;
			}
		}
		Id = boughtInfo.Id;
		Label = boughtInfo.Label;
		BeginTime = boughtInfo.BeginTime;
		EndTime = boughtInfo.EndTime;
		if (boughtInfo.UnlockConditionId != 0)
		{
			Nullable conditionGroupConfig = ConditionConfig.Instance.GetConditionGroupConfig(boughtInfo.UnlockConditionId);
			object obj;
			if (!conditionGroupConfig.HasValue)
			{
				obj = null;
			}
			else
			{
				ConditionGroup valueOrDefault = conditionGroupConfig.GetValueOrDefault();
				obj = valueOrDefault.HintText;
			}
			if (obj == null)
			{
				obj = "";
			}
			ConditionText = (string)obj;
		}
		SwitchText = boughtInfo.SwitchText;
		PurchaseText = boughtInfo.PurchaseText;
		ItemId = boughtInfo.ItemId;
		ShopId = shopId;
		SortIndex = boughtInfo.SortIndex;
	}

	public bool IsUnlocked()
	{
		if (BeginTime != 0 && (double)BeginTime > TimeUtil.Instance.GetServerTime())
		{
			return false;
		}
		return !IsLocked;
	}

	public bool InSellTime()
	{
		if (EndTime != 0)
		{
			if (TimeUtil.Instance.GetServerTime() >= (double)BeginTime)
			{
				return (double)EndTime > TimeUtil.Instance.GetServerTime();
			}
			return false;
		}
		return true;
	}

	public bool IsAffordable(int count = 1)
	{
		if (DefaultPrice == null)
		{
			return false;
		}
		return ShopUtils.GetResource(DefaultPrice.CoinId) >= DefaultPrice.CoinPrice * count;
	}

	public int GetMaxBuyCount()
	{
		if (DefaultPrice == null)
		{
			return -1;
		}
		int num = (int)Math.Truncate((double)(ShopUtils.GetResource(DefaultPrice.CoinId) / DefaultPrice.CoinPrice));
		if (BuyLimit > 0)
		{
			return Math.Min(BuyLimit - BoughtCount, num);
		}
		return num;
	}

	public bool IsOutOfDate()
	{
		if (EndTime != 0 && (double)EndTime < TimeUtil.Instance.GetServerTime())
		{
			return true;
		}
		return false;
	}

	public bool IsSoldOut()
	{
		if (BuyLimit > 0)
		{
			return BoughtCount == BuyLimit;
		}
		return false;
	}

	public bool InSaleTime()
	{
		if (BeginTime != 0 && EndTime != 0)
		{
			double serverTime = TimeUtil.Instance.GetServerTime();
			if ((double)BeginTime < serverTime)
			{
				return serverTime < (double)EndTime;
			}
			return false;
		}
		return false;
	}

	public bool IsOutOfStock()
	{
		if (BuyLimit > 0 && BoughtCount == BuyLimit)
		{
			return true;
		}
		if (EndTime != 0 && (double)EndTime < TimeUtil.Instance.GetServerTime())
		{
			return true;
		}
		return false;
	}

	public bool IsInteractive()
	{
		if (IsUnlocked())
		{
			return !IsOutOfStock();
		}
		return false;
	}

	public int GetMoneyId()
	{
		if (DefaultPrice == null)
		{
			return -1;
		}
		return DefaultPrice.CoinId;
	}

	public int GetDefaultPrice()
	{
		if (DefaultPrice == null)
		{
			return -1;
		}
		return DefaultPrice.CoinPrice;
	}

	public int GetPrice(int moneyId)
	{
		if (Price == null || Price.Count == 0)
		{
			return -1;
		}
		if (Price.TryGetValue(moneyId, out ItemPrice value))
		{
			return value.CoinPrice;
		}
		return 0;
	}

	public int GetOriginalPrice()
	{
		if (DefaultPrice == null)
		{
			return -1;
		}
		return DefaultPrice.OriginalPrice;
	}
}
