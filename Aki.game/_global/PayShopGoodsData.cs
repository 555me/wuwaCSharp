using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

public class PayShopGoodsData
{
	private enum EGoodType
	{
		ClientItem = -1,
		DiscountItem,
		PayGift
	}

	public int Id;

	public int TabId;

	public int ShopId;

	public int ItemId;

	public int ShopItemQuality;

	public int ItemCount;

	public bool Locked;

	private bool CanBuy = true;

	public int BuyLimit;

	public int BuyLimitGroup;

	public int OnceBuyLimit;

	public int BoughtCount;

	public PayShopGoodsPrice Price = new PayShopGoodsPrice();

	public float? OriDisplayAmount;

	public PayShopDefine.EPayShopUpdateType UpdateType;

	public PayShopDefine.EPayShopItemType ShopItemType;

	public long BeginTime;

	public long EndTime;

	public long BeginPromotionTime;

	public long EndPromotionTime;

	public long UpdateTime;

	public int LabelId;

	public long LabelBeginTime;

	public long LabelEndTime;

	public int Sort;

	public int DiscountSort;

	public bool Show = true;

	public int PromotionShow;

	private string Name = "";

	public string StageImage = "";

	private EGoodType GoodType;

	private string CurrentNameLanguage = "";

	private bool ShowAfterSoldOut;

	public List<int>? UnFinishedCondition;

	public int LimitBuyConditionId;

	private bool NeedRemind;

	private int VersionGroupId;

	private string ProductId = "";

	private List<int> Coupons = new List<int>();

	public int CloudGameTime;

	public string CloudGameIcon = "";

	public string CloudGameDesc = "";

	private long LastUpdateTime;

	public string ShowStageImage = "";

	public string DisclaimerText = "";

	public bool ShowRecommendTag;

	public bool IsShowHaveNum;

	public bool IsBuyMaxButton;

	public EPayGiftType? PayPackageType;

	public int ConfirmLimitCount;

	public long ShowBeginTime;

	public long ShowEndTime;

	public bool ShowBuyCondition;

	public int BuyConditionCurrent;

	public int BuyConditionTarget;

	public void Phrase(PayShopItem data)
	{
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_0183: Expected I4, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018f: Expected I4, but got Unknown
		Id = data.Id;
		TabId = data.TabId;
		ShopId = data.ShopId;
		ItemId = data.ItemId;
		ShopItemQuality = data.Quality;
		ItemCount = data.ItemCount;
		Locked = data.Locked;
		CanBuy = data.CanBuyGoods;
		BuyLimit = data.BuyLimit;
		OnceBuyLimit = data.OnceBuyLimit;
		LimitBuyConditionId = data.BuyLimitConditionId;
		BoughtCount = data.BoughtCount;
		Price.Phrase(data.Price);
		Coupons = new List<int>((IEnumerable<int>)data.Coupons);
		BeginTime = data.BeginTime;
		EndTime = data.EndTime;
		int activityId = data.ActivityId;
		if (activityId > 0)
		{
			ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(activityId);
			if (activityById == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("goodsId", Id);
				buffer[1] = ("activityId", activityId);
				instance.Warn((ELogModule)67, (ELogAuthor)72, "活动商品对应的活动数据为空", (ReadOnlySpan<(string, object)>)buffer);
				return;
			}
			EndTime = activityById.EndShowTime;
		}
		BeginPromotionTime = data.BeginPromotionTime;
		EndPromotionTime = data.EndPromotionTime;
		UpdateTime = data.UpdateTime;
		UpdateType = (PayShopDefine.EPayShopUpdateType)data.UpdateType;
		ShopItemType = (PayShopDefine.EPayShopItemType)data.ShopItemType;
		LastUpdateTime = data.LastUpdateTime;
		LabelId = data.Tag;
		LabelBeginTime = data.TagBeginTime;
		LabelEndTime = data.TagEndTime;
		Sort = data.Sort;
		DiscountSort = data.DiscountSort;
		PromotionShow = data.PromotionShow;
		ShowRecommendTag = data.IsRecommend;
		IsShowHaveNum = data.IsShowHaveNum;
		IsBuyMaxButton = data.IsBuyMaxButton;
		ConfirmLimitCount = data.ConfirmLimitCount;
		ShowBeginTime = data.ShowBeginTime;
		ShowEndTime = data.ShowEndTime;
		ShowBuyCondition = data.ShowBuyCondition;
		BuyConditionCurrent = data.BuyConditionCurrent;
		BuyConditionTarget = data.BuyConditionTarget;
		ShowAfterSoldOut = data.SoldoutShowInShop;
		NeedRemind = data.IsRemind;
		StageImage = data.StageImage;
		ShowStageImage = data.ShowStageImage;
		Show = data.Show;
		DisclaimerText = data.ComplianceDetail;
		CalculateGoodsName();
		CheckVersionGroupConflict();
	}

	public bool GetIfCanBuy()
	{
		if (IfRoleCallBackItem())
		{
			if (IfHaveRoleCallBackItemNeedRole() && IfCanResonant())
			{
				return true;
			}
			return false;
		}
		if (IfRoleItem())
		{
			return IfCanBuyRoleItem();
		}
		if (CheckIfMonthCardItem() && !MonthCardModel.Instance.CheckMonthCardIfCanBuy())
		{
			return false;
		}
		if (!CanBuy)
		{
			return false;
		}
		return true;
	}

	public bool GetCanBuyValue()
	{
		return CanBuy;
	}

	public bool IfRoleItem()
	{
		return InventoryConfig.Instance.GetItemDataTypeByConfigId(ItemId) == InventoryDefine.EItemDataType.RoleItem;
	}

	public bool IfRoleCallBackItem()
	{
		ItemConfig itemConfig = GetItemConfig();
		if (itemConfig == null)
		{
			return false;
		}
		if (itemConfig.ShowTypes != null)
		{
			return Array.IndexOf(itemConfig.ShowTypes, 30) >= 0;
		}
		return false;
	}

	public bool IfCanBuyRoleItem()
	{
		if (RoleModel.Instance.GetRoleInstanceById(ItemId) == null)
		{
			return true;
		}
		return RoleModel.Instance.GetRoleLeftResonantCountWithInventoryItem(ItemId) > 0;
	}

	public bool IfHaveRoleCallBackItemNeedRole()
	{
		if (IfRoleCallBackItem())
		{
			int id = RoleModel.Instance.GetResonantItemRoleId(ItemId)[0];
			if (RoleModel.Instance.GetRoleInstanceById(id) == null)
			{
				return false;
			}
		}
		return true;
	}

	public bool IfCanResonant()
	{
		if (IfRoleCallBackItem())
		{
			int roleId = RoleModel.Instance.GetResonantItemRoleId(ItemId)[0];
			if (RoleModel.Instance.GetRoleLeftResonantCountWithInventoryItem(roleId) <= 0)
			{
				return false;
			}
		}
		return true;
	}

	public int GetBuyConditionId()
	{
		if (GoodType == EGoodType.PayGift)
		{
			if (UnFinishedCondition != null && UnFinishedCondition.Count > 0)
			{
				return UnFinishedCondition[0];
			}
			return 0;
		}
		return LimitBuyConditionId;
	}

	public string? GetUnFinishConditionText()
	{
		if (IfRoleCallBackItem())
		{
			if (!IfHaveRoleCallBackItemNeedRole())
			{
				return ConfigMultiTextLang.GetLocalTextNew("DontHaveRole", (string)null);
			}
			if (!IfCanResonant())
			{
				return ConfigMultiTextLang.GetLocalTextNew("RoleBrenchItemMax", (string)null);
			}
		}
		if (IfRoleItem())
		{
			return ConfigMultiTextLang.GetLocalTextNew("RoleBrenchItemMax", (string)null);
		}
		if (CheckIfMonthCardItem())
		{
			return ConfigMultiTextLang.GetLocalTextNew("Text_MonthlyCardMax_Text", (string)null);
		}
		int buyConditionId = GetBuyConditionId();
		if (buyConditionId != 0)
		{
			return ConfigMultiTextLang.GetLocalTextNew(LevelGeneralCommons.GetConditionGroupHintText(buyConditionId) ?? "", (string)null);
		}
		return "";
	}

	public bool CheckIfMonthCardItem()
	{
		return Id == PayShopConfig.Instance.GetMonthCardShopId();
	}

	private void CalculateGoodsName()
	{
		string text = "";
		if (text == "")
		{
			text = ConfigMultiTextLang.GetLocalTextNew(InventoryConfig.Instance.GetItemConfigData(ItemId)?.Name ?? "", (string)null);
		}
		if (ItemCount > 1)
		{
			text = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("GoodsName"), (string)null), new string[2]
			{
				text,
				ItemCount.ToString()
			});
		}
		CurrentNameLanguage = LanguageSystem.Instance.PackageLanguage;
		Name = text;
	}

	public void PhraseFromPayPackageData(PayPackageData data)
	{
		//IL_01e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		Id = data.Id;
		ItemId = data.ItemId;
		ItemCount = data.ItemCount;
		Locked = data.IsLock;
		CanBuy = data.IsCanBuy;
		BuyLimit = data.BuyLimit;
		BuyLimitGroup = data.BuyLimitGroup;
		BoughtCount = data.BoughtCount;
		Price.Id = data.PayId;
		BeginTime = data.BeginTime;
		EndTime = data.EndTime;
		UpdateTime = data.UpdateTime;
		LastUpdateTime = data.LastUpdateTime;
		UpdateType = data.UpdateType;
		ShopItemType = PayShopDefine.EPayShopItemType.Direct;
		LabelId = data.LabelId;
		LabelBeginTime = 0L;
		LabelEndTime = 0L;
		Sort = data.Sort;
		PromotionShow = 0;
		TabId = data.TabId;
		StageImage = data.StageImage;
		ShowStageImage = data.ShowStageImage;
		GoodType = EGoodType.PayGift;
		NeedRemind = data.IsRemind;
		VersionGroupId = data.VersionGroupId;
		CloudGameTime = data.CloudGameTime;
		CloudGameIcon = data.CloudGameIcon;
		CloudGameDesc = data.CloudGameDesc;
		PayPackageType = data.Type;
		if (data.BuyCondition > 0)
		{
			UnFinishedCondition = new List<int>();
			UnFinishedCondition.Add(data.BuyCondition);
		}
		ProductId = data.ProductId;
		DisclaimerText = data.DisclaimerText;
		RechargeModel.Instance.SetRechargeInfo(data.PayId, data.Amount, data.ProductId);
		OriDisplayAmount = null;
		if (data.OriPayId > 0)
		{
			Nullable payConf = PayItemConfig.Instance.GetPayConf(data.OriPayId);
			if (payConf.HasValue)
			{
				Pay value = payConf.Value;
				OriDisplayAmount = value.Amount;
			}
		}
		Name = data.GetName();
		CheckVersionGroupConflict();
	}

	public void PhraseFromTempData(int id, int count)
	{
		ItemId = id;
		ItemCount = count;
		GoodType = EGoodType.ClientItem;
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(id);
		Name = ConfigMultiTextLang.GetLocalTextNew(itemConfigData.Name, (string)null);
	}

	public ItemConfig? GetItemConfig()
	{
		return InventoryConfig.Instance.GetItemConfigData(ItemId);
	}

	public string GetGoodsName(string language)
	{
		if (CurrentNameLanguage != LanguageSystem.Instance.PackageLanguage)
		{
			CalculateGoodsName();
		}
		return Name;
	}

	public bool IfMayReSell()
	{
		if (UpdateType != PayShopDefine.EPayShopUpdateType.None && UpdateType != PayShopDefine.EPayShopUpdateType.Forever)
		{
			if (EndTime == 0L)
			{
				return true;
			}
			if (UpdateTime < EndTime)
			{
				return true;
			}
		}
		return false;
	}

	public bool InLabelShowTime()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (LabelId == 0)
		{
			return false;
		}
		if (LabelBeginTime > 0 && serverTime >= (double)LabelBeginTime && LabelEndTime == 0L)
		{
			return true;
		}
		if (LabelBeginTime == 0L && LabelEndTime == 0L)
		{
			return true;
		}
		if ((double)LabelEndTime > serverTime)
		{
			return serverTime >= (double)LabelBeginTime;
		}
		return false;
	}

	public int GetSortValue()
	{
		if (NeedDiscountSort())
		{
			return DiscountSort;
		}
		return Sort;
	}

	private bool NeedDiscountSort()
	{
		if (!HasDiscount() || DiscountSort == 0)
		{
			return false;
		}
		if (!GetIfCanBuy() || GetRemainingCount() == 0)
		{
			return false;
		}
		if (IsDirect())
		{
			return false;
		}
		return true;
	}

	public bool IsWeeklyRefresh()
	{
		if (UpdateType != PayShopDefine.EPayShopUpdateType.None)
		{
			return UpdateType != PayShopDefine.EPayShopUpdateType.Forever;
		}
		return false;
	}

	public void SetShowAfterSoldOut(bool show)
	{
		ShowAfterSoldOut = show;
	}

	public bool IfShowAfterSoldOut()
	{
		return ShowAfterSoldOut;
	}

	public bool HasDiscount()
	{
		if (Price.PromotionCount <= 0)
		{
			return false;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		if ((EndPromotionTime == 0L && BeginPromotionTime == 0L) || (EndPromotionTime == 0L && BeginPromotionTime > 0 && serverTime >= (double)BeginPromotionTime))
		{
			return true;
		}
		bool flag = TimeUtil.Instance.IsExceededServerTime(EndPromotionTime);
		bool flag2 = (double)EndPromotionTime > serverTime && serverTime >= (double)BeginPromotionTime;
		return flag & flag2;
	}

	public int? GetOriginalPrice()
	{
		if (HasDiscount())
		{
			return Price.Count;
		}
		return null;
	}

	public int GetDiscount()
	{
		if (PromotionShow > 0)
		{
			return PromotionShow / 100;
		}
		return Price.GetDiscount();
	}

	public int GetDiscountNew()
	{
		if (PromotionShow > 0)
		{
			return PromotionShow / 100;
		}
		return Price.GetDiscountNew();
	}

	public int GetRemainingCount()
	{
		return BuyLimit - BoughtCount;
	}

	public string GetRemainingTextId()
	{
		return PayShopDefine.payShopUpdateTypeTextId[UpdateType];
	}

	public bool HasBuyLimit()
	{
		return BuyLimit > 0;
	}

	public bool HasBuyLimitGroup()
	{
		return BuyLimitGroup > 0;
	}

	public int GetGroupBoughtCount()
	{
		return PayGiftModel.Instance.GetGroupBoughtCount(BuyLimitGroup);
	}

	public int GetGroupRemainingCount()
	{
		return BuyLimit - GetGroupBoughtCount();
	}

	public bool HasOnceBuyLimit()
	{
		return OnceBuyLimit > 0;
	}

	public void SetUnLock()
	{
		Locked = false;
	}

	public bool IsDirect()
	{
		return ShopItemType == PayShopDefine.EPayShopItemType.Direct;
	}

	public int GetNowPrice()
	{
		if (HasDiscount())
		{
			return Price.PromotionCount;
		}
		return Price.Count;
	}

	public bool IsShowInShop()
	{
		if (GoodType == EGoodType.DiscountItem)
		{
			if (Show)
			{
				return !Locked;
			}
			return false;
		}
		if (GoodType == EGoodType.PayGift)
		{
			return !Locked;
		}
		return true;
	}

	public bool IfPayGift()
	{
		return GoodType == EGoodType.PayGift;
	}

	public int? GetGiftId()
	{
		int? result = null;
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(ItemId);
		if (itemConfigData.ItemType == InventoryDefine.EItemType.Gift)
		{
			if (itemConfigData.Parameters.TryGetValue(2, out var value))
			{
				result = value;
			}
			if (!result.HasValue && itemConfigData.Parameters.TryGetValue(4, out var value2))
			{
				result = value2;
			}
		}
		return result;
	}

	public InventoryDefine.EItemType? GetRewardItemType()
	{
		return InventoryConfig.Instance.GetItemConfigData(ItemId).ItemType;
	}

	public string GetProductId()
	{
		return ProductId;
	}

	public bool GetIfNeedRemind()
	{
		if (VersionGroupId > 0)
		{
			int? num = GetVersionRedDotStorage().Get(Id);
			if (NeedRemind)
			{
				return num != VersionGroupId;
			}
			return false;
		}
		bool flag = true;
		if (GoodType != EGoodType.PayGift)
		{
			flag = PayShopModel.Instance.GetPayShopInfoById((PayShopDefine.EPayShopTabType)ShopId)?.EnableServerRedDot ?? false;
		}
		if (!flag)
		{
			return false;
		}
		int? num2 = GetReadTimeStorage().Get(Id);
		uint? num3 = ((!num2.HasValue) ? ((uint?)null) : new uint?((uint)num2.Value));
		long num4 = (long)Math.Floor((double)LastUpdateTime / 1000.0);
		long num5 = (long)Math.Floor((double)UpdateTime / 1000.0);
		if (LastUpdateTime > 0 && num3.HasValue)
		{
			if (num3 > 0 && num3 > num4 && num3 < num5)
			{
				return false;
			}
		}
		else if (num3.HasValue && num3 > 0)
		{
			return false;
		}
		return NeedRemind;
	}

	public int SaveRemindState(long timestamp)
	{
		if (VersionGroupId > 0)
		{
			ServerStorageMap versionRedDotStorage = GetVersionRedDotStorage();
			if (versionRedDotStorage.Get(Id) == VersionGroupId)
			{
				return -1;
			}
			versionRedDotStorage.Set(Id, VersionGroupId);
			return 0;
		}
		bool flag = true;
		if (GoodType != EGoodType.PayGift)
		{
			flag = PayShopModel.Instance.GetPayShopInfoById((PayShopDefine.EPayShopTabType)ShopId)?.EnableServerRedDot ?? false;
		}
		if (!flag)
		{
			return 0;
		}
		ServerStorageMap readTimeStorage = GetReadTimeStorage();
		int? num = readTimeStorage.Get(Id);
		uint? num2 = ((!num.HasValue) ? ((uint?)null) : new uint?((uint)num.Value));
		long num3 = (long)Math.Floor((double)LastUpdateTime / 1000.0);
		long num4 = (long)Math.Floor((double)UpdateTime / 1000.0);
		if (LastUpdateTime == 0L)
		{
			if (num2.HasValue && num2 > 0)
			{
				return -1;
			}
		}
		else if (num2.HasValue && num2 > num3 && num2 < num4)
		{
			return -1;
		}
		long num5 = (long)Math.Floor((double)timestamp / 1000.0);
		readTimeStorage.Set(Id, (int)num5);
		return 0;
	}

	private ServerStorageMap GetVersionRedDotStorage()
	{
		return (ServerStorageMap)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)51);
	}

	private ServerStorageMap GetReadTimeStorage()
	{
		return (ServerStorageMap)ServerStorageModel.Instance.Get((EClientStorageSystemIdType)52);
	}

	private void CheckVersionGroupConflict()
	{
		if (VersionGroupId > 0 && UpdateType != PayShopDefine.EPayShopUpdateType.None)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("goodsId", Id);
			buffer[1] = ("versionGroupId", VersionGroupId);
			buffer[2] = ("updateType", UpdateType);
			instance.Warn((ELogModule)67, (ELogAuthor)106, "版本礼包不应同时配置周期刷新", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public List<int> GetCouponList()
	{
		List<int> list = new List<int>();
		foreach (int coupon in Coupons)
		{
			if (coupon > 0)
			{
				list.Add(coupon);
			}
		}
		return list;
	}
}
