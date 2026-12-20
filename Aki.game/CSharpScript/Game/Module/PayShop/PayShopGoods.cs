using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;

namespace CSharpScript.Game.Module.PayShop;

public class PayShopGoods : PayShopUnionData<PayShopGoodsData>
{
	private bool IsOnSell;

	public PayShopDefine.EPayShopTabType PayShopId = PayShopDefine.EPayShopTabType.Recommend;

	private PayShopItemBaseSt? CachePayShopItemBaseSt;

	private int PayGiftId;

	public PayShopGoods(PayShopDefine.EPayShopTabType payShopId)
	{
		PayShopId = payShopId;
	}

	public void SetPayShopId(PayShopDefine.EPayShopTabType payShopId)
	{
		PayShopId = payShopId;
	}

	public void SetGoodsData(PayShopGoodsData data)
	{
		Data = data;
		IsOnSell = InSellTime();
		CachePayShopItemBaseSt = new PayShopItemBaseSt();
		CachePayShopItemBaseSt.PhraseFromPayItemData(this);
	}

	public void SetPayGiftId(int id)
	{
		PayGiftId = id;
	}

	public PayPackageData? GetGetPayGiftData()
	{
		return PayGiftModel.Instance.GetPayGiftDataById(PayGiftId);
	}

	public PayShopGoodsData? GetGoodsData()
	{
		return Data;
	}

	public bool IsLocked()
	{
		return Data.Locked;
	}

	public string GetConditionTextId()
	{
		int buyConditionId = Data.GetBuyConditionId();
		if (buyConditionId != 0)
		{
			return LevelGeneralCommons.GetConditionGroupHintText(buyConditionId) ?? "";
		}
		return "";
	}

	public int GetDiscountLabel()
	{
		return Data.LabelId;
	}

	public IItemData GetItemData()
	{
		InventoryConfig instance = InventoryConfig.Instance;
		int itemId = Data.ItemId;
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = instance.GetItemConfigData(itemId);
		int quality = ((Data.ShopItemQuality > 0) ? Data.ShopItemQuality : itemConfigData.QualityId);
		EItemQualityType qualityType = ((Data.ShopItemQuality > 0) ? EItemQualityType.PayShop : EItemQualityType.Item);
		return new ItemData
		{
			Quality = quality,
			ItemId = itemId,
			Name = itemConfigData.Name,
			QualityType = qualityType
		};
	}

	public bool IfPayGift()
	{
		return Data.IfPayGift();
	}

	public IPriceData GetPriceData()
	{
		int availableCouponDiscount = GetAvailableCouponDiscount();
		int num = Math.Max(Data.GetNowPrice() - availableCouponDiscount, 0);
		int? originalPrice = Data.GetOriginalPrice();
		if (!originalPrice.HasValue && availableCouponDiscount > 0)
		{
			originalPrice = num + availableCouponDiscount;
		}
		int currencyId = Data.Price.Id;
		int num2 = InventoryModel.Instance.GetItemCountByConfigId(currencyId) - num;
		return new PriceData
		{
			OwnNumber = () => InventoryModel.Instance.GetItemCountByConfigId(currencyId),
			NowPrice = num,
			OriginalPrice = originalPrice,
			CurrencyId = currencyId,
			Enough = (num2 >= 0),
			InDiscountTime = Data.HasDiscount()
		};
	}

	public string GetOriDirectPriceText()
	{
		PayPackageData getPayGiftData = GetGetPayGiftData();
		if (getPayGiftData == null || getPayGiftData.OriPayId <= 0)
		{
			return "";
		}
		string text = KuroSdkModel.Instance?.GetQueryProductShowPrice(getPayGiftData.OriPayId.ToString());
		if (text != null)
		{
			return text;
		}
		string text2 = getPayGiftData.OriAmount;
		if (string.IsNullOrEmpty(text2))
		{
			return "";
		}
		int num = text2.IndexOf('.');
		if (num < 0)
		{
			text2 += ".00";
		}
		else if (num == text2.Length - 2)
		{
			text2 += "0";
		}
		else if (num == text2.Length - 1)
		{
			text2 += "00";
		}
		return PayItemConfig.Instance.GetPayShowCurrency() + text2;
	}

	public string GetDirectPriceText()
	{
		string text = KuroSdkModel.Instance?.GetQueryProductShowPrice(Data.Price.Id.ToString());
		if (text != null)
		{
			return text;
		}
		int id = Data.Price.Id;
		return PayItemConfig.Instance.GetPayShow(id);
	}

	public IRemainingData? GetRemainingData()
	{
		if (!Data.HasBuyLimit())
		{
			return null;
		}
		int remainingCount = Data.GetRemainingCount();
		return new RemainingData(Data.GetRemainingTextId(), remainingCount);
	}

	public void SetUnLock()
	{
		Data.SetUnLock();
	}

	public int GetDiscount()
	{
		return Data.GetDiscount();
	}

	public int GetDiscountNew()
	{
		PayPackageData getPayGiftData = GetGetPayGiftData();
		if (getPayGiftData != null)
		{
			return getPayGiftData.GetDiscount() / 100;
		}
		return Data.GetDiscountNew();
	}

	public bool HasDiscount()
	{
		return GetGetPayGiftData()?.HasDiscount() ?? Data.HasDiscount();
	}

	public bool IsPermanentDiscount()
	{
		if (Data.EndPromotionTime != 0L || Data.BeginPromotionTime != 0L)
		{
			if (Data.EndPromotionTime == 0L)
			{
				return TimeUtil.Instance.GetServerTime() >= (double)Data.BeginTime;
			}
			return false;
		}
		return true;
	}

	public bool IsPermanentSell()
	{
		if (Data.BeginTime != 0L || Data.EndTime != 0L)
		{
			if (TimeUtil.Instance.GetServerTime() >= (double)Data.BeginTime)
			{
				return Data.EndTime == 0;
			}
			return false;
		}
		return true;
	}

	public bool InSellTime()
	{
		if (IsPermanentSell())
		{
			return true;
		}
		if ((double)Data.EndTime > TimeUtil.Instance.GetServerTime())
		{
			return TimeUtil.Instance.GetServerTime() >= (double)Data.BeginTime;
		}
		return false;
	}

	public bool HasShowTime()
	{
		return Data.ShowBeginTime > 0;
	}

	public bool InShowTime()
	{
		if (!HasShowTime())
		{
			return true;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		if ((double)Data.ShowEndTime > serverTime)
		{
			return serverTime >= (double)Data.ShowBeginTime;
		}
		return false;
	}

	public bool IsShowTimePreview()
	{
		if (HasShowTime() && InShowTime())
		{
			return !InSellTime();
		}
		return false;
	}

	public bool InLabelShowTime()
	{
		return Data.InLabelShowTime();
	}

	public bool InUnPermanentSellTime()
	{
		if (IsPermanentSell())
		{
			return false;
		}
		if ((double)Data.EndTime > TimeUtil.Instance.GetServerTime())
		{
			return TimeUtil.Instance.GetServerTime() >= (double)Data.BeginTime;
		}
		return false;
	}

	public bool WillSell()
	{
		if (!IsOnSell && TimeUtil.Instance.GetServerTime() < (double)Data.BeginTime)
		{
			return true;
		}
		return false;
	}

	public IPayShowCountDownRemainTime GetDiscountTimeData()
	{
		long endPromotionTime = Data.EndPromotionTime;
		return (IPayShowCountDownRemainTime)(object)new PayShowCountDownRemainTime<string>
		{
			Value = GetEndTimeShowText(endPromotionTime)
		};
	}

	public IRemainTime GetDiscountRemainTime()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Expected Obj, but got Unknown
		double time = (double)Data.EndPromotionTime - TimeUtil.Instance.GetServerTime();
		IRemainTime val = TimeUtil.Instance.CalculateRemainingTime(time, (ETimeType)1);
		if (val == null)
		{
			val = (IRemainTime)new RemainTime
			{
				TimeValue = 0,
				RemainingTime = 0.0 + TimeUtil.Instance.TimeDeviation,
				TextId = CommonDefine.remainTimeTextId[(ETimeType)1]
			};
		}
		return val;
	}

	public ICountDown GetDiscountCountDown()
	{
		double time = (double)Data.EndPromotionTime - TimeUtil.Instance.GetServerTime();
		return TimeUtil.Instance.GetCountDownData(time);
	}

	public IPayShowCountDownRemainTime GetUpdateTimeRemainData()
	{
		long updateTime = Data.UpdateTime;
		return (IPayShowCountDownRemainTime)(object)new PayShowCountDownRemainTime<string>
		{
			Value = GetEndTimeShowText(updateTime)
		};
	}

	public long GetUpdateRemainTime()
	{
		return (long)((double)Data.UpdateTime - TimeUtil.Instance.GetServerTime() + TimeUtil.Instance.TimeDeviation);
	}

	public bool InUpdateTime()
	{
		if (!Data.HasBuyLimit())
		{
			return false;
		}
		if (Data.UpdateTime == 0L)
		{
			return false;
		}
		return (double)Data.UpdateTime > TimeUtil.Instance.GetServerTime();
	}

	public bool NeedDown()
	{
		if (IsOnSell && !IsPermanentSell() && !InUnPermanentSellTime())
		{
			IsOnSell = false;
			return true;
		}
		return false;
	}

	public bool NeedUpdate()
	{
		if (InSellTime() && !IsOnSell)
		{
			IsOnSell = true;
			return true;
		}
		if (!Data.HasBuyLimit())
		{
			return false;
		}
		if (Data.UpdateTime == 0L)
		{
			return false;
		}
		if ((double)Data.UpdateTime <= TimeUtil.Instance.GetServerTime())
		{
			return InSellTime();
		}
		return false;
	}

	public static string? GetEndTimeShowText(long endTime)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = Math.Max((double)endTime - serverTime, 0.0);
		(int, int) timeTypeData = GetTimeTypeData((long)num);
		if (timeTypeData.Item1 == 0)
		{
			return TextConfig.Instance.GetTextById("NotEnoughOneHour");
		}
		return TimeUtil.Instance.GetCountDownDataFormat2(num, (ETimeType)timeTypeData.Item1, (ETimeType)timeTypeData.Item2).CountDownText;
	}

	public static (int, int) GetTimeTypeData(long remainTime)
	{
		if (remainTime > 86400)
		{
			return (3, 2);
		}
		if (remainTime > 3600)
		{
			return (2, 2);
		}
		return (0, 0);
	}

	public IRemainTime GetTimeRemainData(long time)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		double time2 = (double)time - TimeUtil.Instance.GetServerTime();
		IRemainTime val = TimeUtil.Instance.CalculateRemainingTime(time2, (ETimeType)1);
		if (val == null)
		{
			val = (IRemainTime)new RemainTime
			{
				TimeValue = 0,
				RemainingTime = 0.0,
				TextId = CommonDefine.remainTimeTextId[(ETimeType)1]
			};
		}
		return val;
	}

	public IPayShowCountDownRemainTime GetEndTimeRemainData()
	{
		long endTime = Data.EndTime;
		return (IPayShowCountDownRemainTime)(object)new PayShowCountDownRemainTime<string>
		{
			Value = GetEndTimeShowText(endTime)
		};
	}

	public string? GetDownTipsText()
	{
		if (CheckIfMonthCardItem())
		{
			return TextConfig.Instance.GetTextById("MonthlyCardMax");
		}
		if (IsLimitGoods() && IsSoldOut())
		{
			return TextConfig.Instance.GetTextById("SoldOut");
		}
		if (!IfCanBuy())
		{
			InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(GetGoodsData().ItemId);
			if (Array.IndexOf(GetGoodsData().GetItemConfig().ShowTypes, 30) >= 0 || itemDataTypeByConfigId == InventoryDefine.EItemDataType.RoleItem)
			{
				return TextConfig.Instance.GetTextById("Text_Shop_Role_Text");
			}
			string conditionTextId = GetConditionTextId();
			if (!StringUtils.IsEmpty(conditionTextId))
			{
				return ConfigMultiTextLang.GetLocalTextNew(conditionTextId, (string)null);
			}
		}
		return "";
	}

	public string? GetConditionLimitText()
	{
		if (!Data.GetIfCanBuy())
		{
			return Data.GetUnFinishConditionText();
		}
		return "";
	}

	public string? GetExtraLimitText()
	{
		if (CheckIfMonthCardItem())
		{
			return "Text_MonthlyCardMax_Text";
		}
		if (GetCantBuyReason() == PayShopDefine.EPayShopCantBuyReason.Other)
		{
			InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(GetGoodsData().ItemId);
			if (Array.IndexOf(GetGoodsData().GetItemConfig().ShowTypes, 30) >= 0 || itemDataTypeByConfigId == InventoryDefine.EItemDataType.RoleItem)
			{
				int num = 0;
				num = ((Array.IndexOf(GetGoodsData().GetItemConfig().ShowTypes, 30) < 0) ? GetGoodsData().ItemId : RoleModel.Instance.GetResonantItemRoleId(GetGoodsData().ItemId)[0]);
				if (RoleModel.Instance.GetRoleInstanceById(num) == null)
				{
					return "DontHaveRole";
				}
				return "RoleBrenchItemMax";
			}
			return GetConditionTextId();
		}
		return null;
	}

	public bool GetIfNeedExtraLimitText()
	{
		if (CheckIfMonthCardItem())
		{
			return !MonthCardModel.Instance.IsRemainDayInMaxLimit();
		}
		if (GetCantBuyReason() == PayShopDefine.EPayShopCantBuyReason.Other)
		{
			return true;
		}
		return false;
	}

	public bool GetIfNeedShowDownTipsText()
	{
		if (CheckIfMonthCardItem() && MonthCardModel.Instance.GetRemainDays() > ConfigCommonParamById.GetIntConfig("MonthCardMaxDays").Value)
		{
			return true;
		}
		if (IsLimitGoods() && IsSoldOut())
		{
			return true;
		}
		if (!IfCanBuy())
		{
			return true;
		}
		return false;
	}

	public string GetSpriteTextBgColor()
	{
		if (CheckIfMonthCardItem() && MonthCardModel.Instance.GetRemainDays() > ConfigCommonParamById.GetIntConfig("MonthCardMaxDays").Value)
		{
			return "3E3E3BFF";
		}
		if (IsLimitGoods() && IsSoldOut())
		{
			return "6C6C6CFF";
		}
		return "F9F9F9FF";
	}

	public string GetTextTipsColor()
	{
		if (CheckIfMonthCardItem() && MonthCardModel.Instance.GetRemainDays() > ConfigCommonParamById.GetIntConfig("MonthCardMaxDays").Value)
		{
			return "F9F9F9FF";
		}
		if (IsLimitGoods() && IsSoldOut())
		{
			return "F9F9F9FF";
		}
		return "181818FF";
	}

	public (EPayCountTimeType, IPayShowCountDownRemainTime, double) GetCountDownData()
	{
		IPayShowCountDownRemainTime val = null;
		EPayCountTimeType item = EPayCountTimeType.Default;
		double num = 0.0;
		if (val == null && IsLimitGoods() && GetGoodsData().IsWeeklyRefresh() && GetRemainingData().Count == 0 && GetGoodsData().IfMayReSell())
		{
			val = GetUpdateTimeRemainData();
			item = EPayCountTimeType.Resell;
			IRemainTime timeRemainData = GetTimeRemainData(Data.UpdateTime);
			num = ((timeRemainData != null) ? timeRemainData.RemainingTime : 0.0);
		}
		if (val != null)
		{
			return (item, val, num);
		}
		if (HasDiscount())
		{
			num = GetTimeRemainData(Data.EndPromotionTime).RemainingTime;
			if (num > 0.0)
			{
				val = GetDiscountTimeData();
				item = EPayCountTimeType.Discount;
			}
		}
		if (val != null)
		{
			return (item, val, num);
		}
		val = GetEndTimeRemainData();
		item = EPayCountTimeType.NeverResell;
		IRemainTime timeRemainData2 = GetTimeRemainData(Data.EndTime);
		num = ((timeRemainData2 != null) ? timeRemainData2.RemainingTime : 0.0);
		return (item, val, num);
	}

	public string GetResellText()
	{
		string result = "";
		if (IsLimitGoods() && GetGoodsData().IsWeeklyRefresh())
		{
			if (GetRemainingData().Count == 0 && !GetGoodsData().IfMayReSell())
			{
				result = "DistanceToDown";
			}
			else if (GetRemainingData().Count == 0 && GetGoodsData().IfMayReSell())
			{
				result = "ReSell";
			}
		}
		return result;
	}

	public string GetExchangePopViewResellText()
	{
		string result = "";
		if (IsLimitGoods() && GetGoodsData().IsWeeklyRefresh() && GetRemainingData().Count == 0 && GetGoodsData().IfMayReSell())
		{
			result = "SoldOut";
		}
		return result;
	}

	public string GetBuyLimitText()
	{
		if (IsLimitGoods())
		{
			string text = "";
			if (Data.UpdateType != PayShopDefine.EPayShopUpdateType.None)
			{
				if (Data.UpdateType == PayShopDefine.EPayShopUpdateType.Daily)
				{
					text = "DailyLeftTime";
				}
				else if (Data.UpdateType == PayShopDefine.EPayShopUpdateType.Weekly)
				{
					text = "WeekLeftTime";
				}
				else
				{
					text = ((Data.UpdateType != PayShopDefine.EPayShopUpdateType.Monthly) ? "LimitBuy" : "MonthLeftTime");
				}
			}
			else
			{
				text = "LimitBuy";
			}
			if (text == "LimitBuy")
			{
				int num = Data.BuyLimit - Data.BoughtCount;
				return StringUtils.Format(TextConfig.Instance.GetTextById(text), new string[2]
				{
					num.ToString(),
					Data.BuyLimit.ToString()
				});
			}
			return StringUtils.Format(TextConfig.Instance.GetTextById(text), new string[1] { (Data.BuyLimit - Data.BoughtCount).ToString() });
		}
		return "";
	}

	public string GetExchangeViewShopTipsText()
	{
		if (CheckIfMonthCardItem())
		{
			return MonthCardModel.Instance.GetRemainDayText();
		}
		if (IsLimitGoods())
		{
			string text = "";
			if (Data.UpdateType != PayShopDefine.EPayShopUpdateType.None)
			{
				if (Data.UpdateType == PayShopDefine.EPayShopUpdateType.Daily)
				{
					text = "DayLimitBuy_B";
				}
				else if (Data.UpdateType == PayShopDefine.EPayShopUpdateType.Weekly)
				{
					text = "WeekLimitBuy_B";
				}
				else
				{
					text = ((Data.UpdateType != PayShopDefine.EPayShopUpdateType.Monthly) ? "LimitBuy_B" : "MonthLimitBuy_B");
				}
			}
			else
			{
				text = "LimitBuy_B";
			}
			string text2 = "";
			int num = Data.BuyLimit - Data.BoughtCount;
			text2 = ((GetGoodsData().GetRemainingCount() <= 0) ? StringUtils.Format(TextConfig.Instance.GetTextById("BuyTextNotEnough"), new string[2]
			{
				num.ToString(),
				Data.BuyLimit.ToString()
			}) : StringUtils.Format(TextConfig.Instance.GetTextById("BuyTextEnough"), new string[2]
			{
				num.ToString(),
				Data.BuyLimit.ToString()
			}));
			return StringUtils.Format(TextConfig.Instance.GetTextById(text), new string[1] { text2 });
		}
		return "";
	}

	public string GetShopTipsText()
	{
		if (CheckIfMonthCardItem())
		{
			return MonthCardModel.Instance.GetRemainDayText();
		}
		if (IsLimitGoods())
		{
			string text = "";
			if (Data.UpdateType != PayShopDefine.EPayShopUpdateType.None)
			{
				if (Data.UpdateType == PayShopDefine.EPayShopUpdateType.Daily)
				{
					text = "DayLimitBuy";
				}
				else if (Data.UpdateType == PayShopDefine.EPayShopUpdateType.Weekly)
				{
					text = "WeekLimitBuy";
				}
				else
				{
					text = ((Data.UpdateType != PayShopDefine.EPayShopUpdateType.Monthly) ? "LimitBuy" : "MonthLimitBuy");
				}
			}
			else
			{
				text = "LimitBuy";
			}
			int num = Data.BuyLimit - Data.BoughtCount;
			return StringUtils.Format(TextConfig.Instance.GetTextById(text), new string[2]
			{
				num.ToString(),
				Data.BuyLimit.ToString()
			});
		}
		return "";
	}

	public int GetTabId()
	{
		return Data.TabId;
	}

	public bool IsLimitGoods()
	{
		return Data.HasBuyLimit();
	}

	public bool IfCanBuy()
	{
		return GetCantBuyReason() == PayShopDefine.EPayShopCantBuyReason.None;
	}

	private bool IfCanBuyWithoutTime()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		if (CheckIfMonthCardItem())
		{
			Nullable config = CSharpScript.Game.Module.Item.ItemConfig.Instance.GetConfig(GetGoodsData().ItemId);
			ItemInfo value = config.Value;
			int? num = (value.Parameters().TryGetValue(13, out var value2) ? new int?(value2) : ((int?)null));
			if (!num.HasValue)
			{
				value = config.Value;
				num = (value.Parameters().TryGetValue(14, out var value3) ? new int?(value3) : ((int?)null));
			}
			if (!num.HasValue)
			{
				return true;
			}
			if (!MonthCardModel.Instance.CheckMonthCardIfCanBuy())
			{
				return false;
			}
		}
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfig = GetGoodsData().GetItemConfig();
		if (itemConfig != null && itemConfig.ShowTypes != null && Array.IndexOf(itemConfig.ShowTypes, 30) >= 0)
		{
			int[] resonantItemRoleId = RoleModel.Instance.GetResonantItemRoleId(GetGoodsData().ItemId);
			if (resonantItemRoleId != null && resonantItemRoleId.Length != 0)
			{
				int num2 = resonantItemRoleId[0];
				if (RoleModel.Instance.GetRoleInstanceById(num2) == null)
				{
					return false;
				}
				return RoleModel.Instance.GetRoleLeftResonantCountWithInventoryItem(num2) > 0;
			}
		}
		return Data.GetIfCanBuy();
	}

	public PayShopDefine.EPayShopCantBuyReason GetCantBuyReason()
	{
		if (!IfCanBuyWithoutTime())
		{
			return PayShopDefine.EPayShopCantBuyReason.Other;
		}
		if (!InSellTime())
		{
			return PayShopDefine.EPayShopCantBuyReason.NotInSellTime;
		}
		return PayShopDefine.EPayShopCantBuyReason.None;
	}

	public bool IsSoldOut()
	{
		if (Data.HasBuyLimitGroup())
		{
			return Data.GetGroupRemainingCount() <= 0;
		}
		if (Data.HasBuyLimit())
		{
			return Data.BoughtCount == Data.BuyLimit;
		}
		int rewardRoleSkinId = GetRewardRoleSkinId();
		if (rewardRoleSkinId > 0 && !RoleSkinModel.Instance.GetRoleSkinData(rewardRoleSkinId).IsLocked())
		{
			return true;
		}
		return false;
	}

	public int GetGoodsId()
	{
		return Data.Id;
	}

	public bool IsDirect()
	{
		return Data.IsDirect();
	}

	public void AddBoughtCount(int addCount)
	{
		Data.BoughtCount += addCount;
	}

	public bool IsShowInShop()
	{
		return Data.IsShowInShop();
	}

	public PayShopItemBaseSt ConvertToPayShopBaseSt()
	{
		CachePayShopItemBaseSt.Refresh(this);
		return CachePayShopItemBaseSt;
	}

	public bool CheckIfMonthCardItem()
	{
		return GetGoodsData().CheckIfMonthCardItem();
	}

	public bool GetIfNeedRemind()
	{
		if (IsGoodsFree() || IfNeedRemind())
		{
			return true;
		}
		return false;
	}

	private bool IsGoodsFree()
	{
		if (IsLocked() || !IfCanBuy() || IsSoldOut() || !CheckGoodIfShow() || IsDirect())
		{
			return false;
		}
		return GetPriceData().NowPrice == 0;
	}

	private bool IfNeedRemind()
	{
		if (!IfCanBuy() || IsSoldOut() || !CheckGoodIfShow())
		{
			return false;
		}
		return Data.GetIfNeedRemind();
	}

	public bool GetIfShowRecommendTag()
	{
		return Data.ShowRecommendTag;
	}

	public bool CheckGoodIfShow()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (!IsShowInShop())
		{
			return false;
		}
		if (HasShowTime())
		{
			if (!InShowTime() && !InSellTime())
			{
				return false;
			}
			if (GetCantBuyReason() == PayShopDefine.EPayShopCantBuyReason.NotInSellTime)
			{
				int tabId = GetTabId();
				Nullable config = ConfigPayShopTabByShopIdAndTabId.GetConfig((int)PayShopId, tabId, true);
				if (config.HasValue)
				{
					PayShopTab valueOrDefault = config.GetValueOrDefault();
					if (valueOrDefault.NeedShowShowTime)
					{
						goto IL_00fd;
					}
				}
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("ConfigId", Data.Id);
				buffer[1] = ("tabId", tabId);
				buffer[2] = ("shopId", PayShopId);
				instance.Error((ELogModule)67, (ELogAuthor)10, "商城商品展示时间配置错误，PayShopTab未开启NeedShowShowTime", (ReadOnlySpan<(string, object)>)buffer);
				return false;
			}
		}
		else if (!InSellTime())
		{
			return false;
		}
		goto IL_00fd;
		IL_00fd:
		if (!GetGoodsData().Show)
		{
			return false;
		}
		if (GetGoodsData().HasBuyLimit() && GetGoodsData().GetRemainingCount() == 0 && !GetGoodsData().IsWeeklyRefresh() && !GetGoodsData().IfShowAfterSoldOut())
		{
			return false;
		}
		if (GetGoodsData().HasBuyLimit() && GetGoodsData().GetRemainingCount() == 0 && GetGoodsData().IsWeeklyRefresh() && GetGoodsData().UpdateTime >= GetGoodsData().EndTime && !IsPermanentSell())
		{
			return false;
		}
		return true;
	}

	public void SaveRemindState(long timestamp)
	{
		if (Data.SaveRemindState(timestamp) == 0)
		{
			EventSystem.Instance.Emit(EEventName.RefreshPayShopEntranceRedDot);
			EventSystem.Instance.Emit(EEventName.RefreshPayShopInstanceRedDot, PayShopId);
			EventSystem.Instance.Emit(EEventName.RefreshPayShopTabRedDot, GetTabId());
		}
	}

	public bool CheckIfGiftPackage()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		int itemId = GetGoodsData().ItemId;
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		if (itemConfig.HasValue)
		{
			ItemInfo value = itemConfig.Value;
			if (value.Parameters() != null)
			{
				value = itemConfig.Value;
				int? num = (value.Parameters().TryGetValue(2, out var value2) ? new int?(value2) : ((int?)null));
				if (!num.HasValue)
				{
					value = itemConfig.Value;
					num = (value.Parameters().TryGetValue(4, out var value3) ? new int?(value3) : ((int?)null));
				}
				if (!num.HasValue)
				{
					return false;
				}
				return true;
			}
		}
		return false;
	}

	public int GetPackageRewardId()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		int itemId = GetGoodsData().ItemId;
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		if (itemConfig.HasValue)
		{
			ItemInfo value = itemConfig.Value;
			if (value.Parameters() != null)
			{
				value = itemConfig.Value;
				int? num = (value.Parameters().TryGetValue(2, out var value2) ? new int?(value2) : ((int?)null));
				if (!num.HasValue)
				{
					value = itemConfig.Value;
					num = (value.Parameters().TryGetValue(4, out var value3) ? new int?(value3) : ((int?)null));
				}
				if (!num.HasValue)
				{
					return 0;
				}
				return num.Value;
			}
		}
		return 0;
	}

	public int GetRewardRoleSkinId()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		int itemId = GetGoodsData().ItemId;
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		if (itemConfig.HasValue)
		{
			ItemInfo value = itemConfig.Value;
			if (value.Parameters() != null)
			{
				if (!CheckIfGiftPackage())
				{
					return 0;
				}
				Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(GetPackageRewardId());
				if (!giftPackageConfig.HasValue)
				{
					return 0;
				}
				GiftPackage value2 = giftPackageConfig.Value;
				foreach (KeyValuePair<int, int> item in value2.Content())
				{
					int key = item.Key;
					if (InventoryConfig.Instance.GetItemDataTypeByConfigId(key) == InventoryDefine.EItemDataType.RoleSkinItem)
					{
						return key;
					}
				}
			}
		}
		return 0;
	}

	public int GetRewardFlySkinId()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		int itemId = GetGoodsData().ItemId;
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		if (itemConfig.HasValue)
		{
			ItemInfo value = itemConfig.Value;
			if (value.Parameters() != null)
			{
				if (!CheckIfGiftPackage())
				{
					return 0;
				}
				Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(GetPackageRewardId());
				if (!giftPackageConfig.HasValue)
				{
					return 0;
				}
				GiftPackage value2 = giftPackageConfig.Value;
				foreach (KeyValuePair<int, int> item in value2.Content())
				{
					int key = item.Key;
					if (InventoryConfig.Instance.GetItemDataTypeByConfigId(key) == InventoryDefine.EItemDataType.FlySkinItem)
					{
						return key;
					}
				}
			}
		}
		return 0;
	}

	public int GetRewardOrnamentId()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		int itemId = GetGoodsData().ItemId;
		if (InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId) == InventoryDefine.EItemDataType.OrnamentItem)
		{
			return itemId;
		}
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		if (itemConfig.HasValue)
		{
			ItemInfo value = itemConfig.Value;
			if (value.Parameters() != null)
			{
				if (!CheckIfGiftPackage())
				{
					return 0;
				}
				Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(GetPackageRewardId());
				if (!giftPackageConfig.HasValue)
				{
					return 0;
				}
				GiftPackage value2 = giftPackageConfig.Value;
				if (value2.CheckGoodsMethod == 1)
				{
					return 0;
				}
				value2 = giftPackageConfig.Value;
				foreach (KeyValuePair<int, int> item in value2.Content())
				{
					int key = item.Key;
					if (InventoryConfig.Instance.GetItemDataTypeByConfigId(key) == InventoryDefine.EItemDataType.OrnamentItem)
					{
						return key;
					}
				}
			}
		}
		return 0;
	}

	public bool CheckIfOrnamentGoods()
	{
		return GetRewardOrnamentId() != 0;
	}

	public bool CheckIfRoleSkinGoods()
	{
		return GetRewardRoleSkinId() != 0;
	}

	public bool CheckIfFlySkinGoods()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		int itemId = GetGoodsData().ItemId;
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		if (itemConfig.HasValue)
		{
			ItemInfo value = itemConfig.Value;
			if (value.Parameters() != null)
			{
				if (!CheckIfGiftPackage())
				{
					return false;
				}
				Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(GetPackageRewardId());
				if (!giftPackageConfig.HasValue)
				{
					return false;
				}
				GiftPackage value2 = giftPackageConfig.Value;
				if (value2.CheckGoodsMethod == 1)
				{
					return false;
				}
				value2 = giftPackageConfig.Value;
				foreach (KeyValuePair<int, int> item in value2.Content())
				{
					int key = item.Key;
					if (InventoryConfig.Instance.GetItemDataTypeByConfigId(key) == InventoryDefine.EItemDataType.FlySkinItem)
					{
						return true;
					}
				}
			}
		}
		return false;
	}

	public int GetRewardMechaSkinId()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		int itemId = GetGoodsData().ItemId;
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		if (itemConfig.HasValue)
		{
			ItemInfo value = itemConfig.Value;
			if (value.Parameters() != null)
			{
				if (!CheckIfGiftPackage())
				{
					return 0;
				}
				Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(GetPackageRewardId());
				if (!giftPackageConfig.HasValue)
				{
					return 0;
				}
				GiftPackage value2 = giftPackageConfig.Value;
				Dictionary<int, int> dictionary = value2.Content();
				List<InventoryDefine.EItemDataType> list = new List<InventoryDefine.EItemDataType>
				{
					InventoryDefine.EItemDataType.MechaModelItem,
					InventoryDefine.EItemDataType.MechaPartItem,
					InventoryDefine.EItemDataType.MechaDyeColorItem,
					InventoryDefine.EItemDataType.MechaChromaItem
				};
				foreach (KeyValuePair<int, int> item in dictionary)
				{
					int key = item.Key;
					InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(key);
					if (list.Contains(itemDataTypeByConfigId))
					{
						return key;
					}
				}
			}
		}
		return 0;
	}

	public bool CheckIfMechaSkinGoods()
	{
		return GetRewardMechaSkinId() != 0;
	}

	public CommonItemData? GetAvailableCouponItem()
	{
		foreach (int coupon in Data.GetCouponList())
		{
			CommonItemData commonItemData = InventoryModel.Instance.GetCommonItemData(coupon);
			if (commonItemData != null)
			{
				return commonItemData;
			}
		}
		return null;
	}

	public int GetAvailableCouponDiscount()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		CommonItemData availableCouponItem = GetAvailableCouponItem();
		if (availableCouponItem == null)
		{
			return 0;
		}
		Nullable config = ConfigCouponById.GetConfig(availableCouponItem.GetConfigId(), true);
		if (!config.HasValue)
		{
			return 0;
		}
		Coupon value = config.Value;
		return value.Param;
	}

	public int GetRewardMotorSkinId()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		int itemId = GetGoodsData().ItemId;
		Nullable itemConfig = InventoryConfig.Instance.GetItemConfig(itemId);
		if (itemConfig.HasValue)
		{
			ItemInfo value = itemConfig.Value;
			if (value.Parameters() != null)
			{
				if (!CheckIfGiftPackage())
				{
					return 0;
				}
				Nullable giftPackageConfig = GiftPackageConfig.Instance.GetGiftPackageConfig(GetPackageRewardId());
				if (!giftPackageConfig.HasValue)
				{
					return 0;
				}
				GiftPackage value2 = giftPackageConfig.Value;
				Dictionary<int, int> dictionary = value2.Content();
				List<InventoryDefine.EItemDataType> list = new List<InventoryDefine.EItemDataType>
				{
					InventoryDefine.EItemDataType.MotorStickerItem,
					InventoryDefine.EItemDataType.MotorDecorationItem,
					InventoryDefine.EItemDataType.MotorFrameItem,
					InventoryDefine.EItemDataType.MotorSkinItem
				};
				foreach (KeyValuePair<int, int> item in dictionary)
				{
					int key = item.Key;
					InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(key);
					if (list.Contains(itemDataTypeByConfigId))
					{
						return key;
					}
				}
			}
		}
		return 0;
	}

	public bool CheckIfMotorSkinGoods()
	{
		return GetRewardMotorSkinId() != 0;
	}

	public bool HasCloudGameInfo()
	{
		return Data.CloudGameTime > 0;
	}

	public string GetCloudGameDesc()
	{
		if (!HasCloudGameInfo())
		{
			return "";
		}
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(Data.CloudGameDesc, (string)null), new string[1] { Data.CloudGameTime.ToString() });
	}

	public string GetCloudGameIcon()
	{
		return Data.CloudGameIcon;
	}

	public bool GetIfShowTotalTopUpScore()
	{
		return TotalTopUpController.Instance.GetGoodsScore(GetGoodsId()) > 0;
	}
}
