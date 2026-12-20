using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PayShopItem : IMessage<PayShopItem>, IMessage, IEquatable<PayShopItem>, IDeepCloneable<PayShopItem>, IBufferMessage
{
	private static readonly MessageParser<PayShopItem> _parser = new MessageParser<PayShopItem>((Func<PayShopItem>)(() => new PayShopItem()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int ItemIdFieldNumber = 3;

	private int itemId_;

	public const int ItemCountFieldNumber = 4;

	private int itemCount_;

	public const int LockedFieldNumber = 5;

	private bool locked_;

	public const int BuyLimitFieldNumber = 6;

	private int buyLimit_;

	public const int BoughtCountFieldNumber = 7;

	private int boughtCount_;

	public const int PriceFieldNumber = 8;

	private PayShopPrice price_;

	public const int BeginTimeFieldNumber = 9;

	private long beginTime_;

	public const int EndTimeFieldNumber = 10;

	private long endTime_;

	public const int BeginPromotionTimeFieldNumber = 11;

	private long beginPromotionTime_;

	public const int EndPromotionTimeFieldNumber = 12;

	private long endPromotionTime_;

	public const int UpdateTypeFieldNumber = 13;

	private PayUpdateType updateType_;

	public const int UpdateTimeFieldNumber = 14;

	private long updateTime_;

	public const int ShopItemTypeFieldNumber = 15;

	private PayShopItemType shopItemType_;

	public const int TagBeginTimeFieldNumber = 17;

	private long tagBeginTime_;

	public const int TagEndTimeFieldNumber = 18;

	private long tagEndTime_;

	public const int CanBuyGoodsFieldNumber = 22;

	private bool canBuyGoods_;

	public const int IsRemindFieldNumber = 23;

	private bool isRemind_;

	public const int BuyLimitConditionIdFieldNumber = 24;

	private int buyLimitConditionId_;

	public const int CouponsFieldNumber = 25;

	private static readonly FieldCodec<int> _repeated_coupons_codec = FieldCodec.ForInt32(202u);

	private readonly RepeatedField<int> coupons_ = new RepeatedField<int>();

	public const int LastUpdateTimeFieldNumber = 26;

	private long lastUpdateTime_;

	public const int StageImageFieldNumber = 27;

	private string stageImage_ = "";

	public const int ShowStageImageFieldNumber = 28;

	private string showStageImage_ = "";

	public const int TabIdFieldNumber = 29;

	private int tabId_;

	public const int ShopIdFieldNumber = 30;

	private int shopId_;

	public const int TagFieldNumber = 31;

	private int tag_;

	public const int SortFieldNumber = 32;

	private int sort_;

	public const int PromotionShowFieldNumber = 33;

	private int promotionShow_;

	public const int SoldoutShowInShopFieldNumber = 34;

	private bool soldoutShowInShop_;

	public const int ActivityIdFieldNumber = 35;

	private int activityId_;

	public const int ShowFieldNumber = 36;

	private bool show_;

	public const int ComplianceDetailFieldNumber = 37;

	private string complianceDetail_ = "";

	public const int QualityFieldNumber = 38;

	private int quality_;

	public const int DiscountSortFieldNumber = 39;

	private int discountSort_;

	public const int OnceBuyLimitFieldNumber = 40;

	private int onceBuyLimit_;

	public const int IsRecommendFieldNumber = 41;

	private bool isRecommend_;

	public const int IsShowHaveNumFieldNumber = 42;

	private bool isShowHaveNum_;

	public const int IsBuyMaxButtonFieldNumber = 43;

	private bool isBuyMaxButton_;

	public const int ConfirmLimitCountFieldNumber = 44;

	private int confirmLimitCount_;

	public const int ShowBeginTimeFieldNumber = 45;

	private long showBeginTime_;

	public const int ShowEndTimeFieldNumber = 46;

	private long showEndTime_;

	public const int ShowBuyConditionFieldNumber = 47;

	private bool showBuyCondition_;

	public const int BuyConditionCurrentFieldNumber = 48;

	private int buyConditionCurrent_;

	public const int BuyConditionTargetFieldNumber = 49;

	private int buyConditionTarget_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PayShopItem> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemId
	{
		get
		{
			return itemId_;
		}
		set
		{
			itemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemCount
	{
		get
		{
			return itemCount_;
		}
		set
		{
			itemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Locked
	{
		get
		{
			return locked_;
		}
		set
		{
			locked_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuyLimit
	{
		get
		{
			return buyLimit_;
		}
		set
		{
			buyLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BoughtCount
	{
		get
		{
			return boughtCount_;
		}
		set
		{
			boughtCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopPrice Price
	{
		get
		{
			return price_;
		}
		set
		{
			price_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BeginTime
	{
		get
		{
			return beginTime_;
		}
		set
		{
			beginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BeginPromotionTime
	{
		get
		{
			return beginPromotionTime_;
		}
		set
		{
			beginPromotionTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndPromotionTime
	{
		get
		{
			return endPromotionTime_;
		}
		set
		{
			endPromotionTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayUpdateType UpdateType
	{
		get
		{
			return updateType_;
		}
		set
		{
			updateType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UpdateTime
	{
		get
		{
			return updateTime_;
		}
		set
		{
			updateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopItemType ShopItemType
	{
		get
		{
			return shopItemType_;
		}
		set
		{
			shopItemType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TagBeginTime
	{
		get
		{
			return tagBeginTime_;
		}
		set
		{
			tagBeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TagEndTime
	{
		get
		{
			return tagEndTime_;
		}
		set
		{
			tagEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanBuyGoods
	{
		get
		{
			return canBuyGoods_;
		}
		set
		{
			canBuyGoods_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsRemind
	{
		get
		{
			return isRemind_;
		}
		set
		{
			isRemind_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuyLimitConditionId
	{
		get
		{
			return buyLimitConditionId_;
		}
		set
		{
			buyLimitConditionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Coupons => coupons_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LastUpdateTime
	{
		get
		{
			return lastUpdateTime_;
		}
		set
		{
			lastUpdateTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string StageImage
	{
		get
		{
			return stageImage_;
		}
		set
		{
			stageImage_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ShowStageImage
	{
		get
		{
			return showStageImage_;
		}
		set
		{
			showStageImage_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TabId
	{
		get
		{
			return tabId_;
		}
		set
		{
			tabId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShopId
	{
		get
		{
			return shopId_;
		}
		set
		{
			shopId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Tag
	{
		get
		{
			return tag_;
		}
		set
		{
			tag_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Sort
	{
		get
		{
			return sort_;
		}
		set
		{
			sort_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PromotionShow
	{
		get
		{
			return promotionShow_;
		}
		set
		{
			promotionShow_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool SoldoutShowInShop
	{
		get
		{
			return soldoutShowInShop_;
		}
		set
		{
			soldoutShowInShop_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Show
	{
		get
		{
			return show_;
		}
		set
		{
			show_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ComplianceDetail
	{
		get
		{
			return complianceDetail_;
		}
		set
		{
			complianceDetail_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Quality
	{
		get
		{
			return quality_;
		}
		set
		{
			quality_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DiscountSort
	{
		get
		{
			return discountSort_;
		}
		set
		{
			discountSort_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OnceBuyLimit
	{
		get
		{
			return onceBuyLimit_;
		}
		set
		{
			onceBuyLimit_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsRecommend
	{
		get
		{
			return isRecommend_;
		}
		set
		{
			isRecommend_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsShowHaveNum
	{
		get
		{
			return isShowHaveNum_;
		}
		set
		{
			isShowHaveNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsBuyMaxButton
	{
		get
		{
			return isBuyMaxButton_;
		}
		set
		{
			isBuyMaxButton_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfirmLimitCount
	{
		get
		{
			return confirmLimitCount_;
		}
		set
		{
			confirmLimitCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ShowBeginTime
	{
		get
		{
			return showBeginTime_;
		}
		set
		{
			showBeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ShowEndTime
	{
		get
		{
			return showEndTime_;
		}
		set
		{
			showEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ShowBuyCondition
	{
		get
		{
			return showBuyCondition_;
		}
		set
		{
			showBuyCondition_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuyConditionCurrent
	{
		get
		{
			return buyConditionCurrent_;
		}
		set
		{
			buyConditionCurrent_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuyConditionTarget
	{
		get
		{
			return buyConditionTarget_;
		}
		set
		{
			buyConditionTarget_ = value;
		}
	}

	public static PayShopItem Create()
	{
		return new PayShopItem();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopItem()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopItem(PayShopItem other)
		: this()
	{
		id_ = other.id_;
		itemId_ = other.itemId_;
		itemCount_ = other.itemCount_;
		locked_ = other.locked_;
		buyLimit_ = other.buyLimit_;
		boughtCount_ = other.boughtCount_;
		price_ = ((other.price_ != null) ? other.price_.Clone() : null);
		beginTime_ = other.beginTime_;
		endTime_ = other.endTime_;
		beginPromotionTime_ = other.beginPromotionTime_;
		endPromotionTime_ = other.endPromotionTime_;
		updateType_ = other.updateType_;
		updateTime_ = other.updateTime_;
		shopItemType_ = other.shopItemType_;
		tagBeginTime_ = other.tagBeginTime_;
		tagEndTime_ = other.tagEndTime_;
		canBuyGoods_ = other.canBuyGoods_;
		isRemind_ = other.isRemind_;
		buyLimitConditionId_ = other.buyLimitConditionId_;
		coupons_ = other.coupons_.Clone();
		lastUpdateTime_ = other.lastUpdateTime_;
		stageImage_ = other.stageImage_;
		showStageImage_ = other.showStageImage_;
		tabId_ = other.tabId_;
		shopId_ = other.shopId_;
		tag_ = other.tag_;
		sort_ = other.sort_;
		promotionShow_ = other.promotionShow_;
		soldoutShowInShop_ = other.soldoutShowInShop_;
		activityId_ = other.activityId_;
		show_ = other.show_;
		complianceDetail_ = other.complianceDetail_;
		quality_ = other.quality_;
		discountSort_ = other.discountSort_;
		onceBuyLimit_ = other.onceBuyLimit_;
		isRecommend_ = other.isRecommend_;
		isShowHaveNum_ = other.isShowHaveNum_;
		isBuyMaxButton_ = other.isBuyMaxButton_;
		confirmLimitCount_ = other.confirmLimitCount_;
		showBeginTime_ = other.showBeginTime_;
		showEndTime_ = other.showEndTime_;
		showBuyCondition_ = other.showBuyCondition_;
		buyConditionCurrent_ = other.buyConditionCurrent_;
		buyConditionTarget_ = other.buyConditionTarget_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopItem Clone()
	{
		return new PayShopItem(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PayShopItem);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PayShopItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (ItemCount != other.ItemCount)
		{
			return false;
		}
		if (Locked != other.Locked)
		{
			return false;
		}
		if (BuyLimit != other.BuyLimit)
		{
			return false;
		}
		if (BoughtCount != other.BoughtCount)
		{
			return false;
		}
		if (!object.Equals(Price, other.Price))
		{
			return false;
		}
		if (BeginTime != other.BeginTime)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (BeginPromotionTime != other.BeginPromotionTime)
		{
			return false;
		}
		if (EndPromotionTime != other.EndPromotionTime)
		{
			return false;
		}
		if (UpdateType != other.UpdateType)
		{
			return false;
		}
		if (UpdateTime != other.UpdateTime)
		{
			return false;
		}
		if (ShopItemType != other.ShopItemType)
		{
			return false;
		}
		if (TagBeginTime != other.TagBeginTime)
		{
			return false;
		}
		if (TagEndTime != other.TagEndTime)
		{
			return false;
		}
		if (CanBuyGoods != other.CanBuyGoods)
		{
			return false;
		}
		if (IsRemind != other.IsRemind)
		{
			return false;
		}
		if (BuyLimitConditionId != other.BuyLimitConditionId)
		{
			return false;
		}
		if (!coupons_.Equals(other.coupons_))
		{
			return false;
		}
		if (LastUpdateTime != other.LastUpdateTime)
		{
			return false;
		}
		if (StageImage != other.StageImage)
		{
			return false;
		}
		if (ShowStageImage != other.ShowStageImage)
		{
			return false;
		}
		if (TabId != other.TabId)
		{
			return false;
		}
		if (ShopId != other.ShopId)
		{
			return false;
		}
		if (Tag != other.Tag)
		{
			return false;
		}
		if (Sort != other.Sort)
		{
			return false;
		}
		if (PromotionShow != other.PromotionShow)
		{
			return false;
		}
		if (SoldoutShowInShop != other.SoldoutShowInShop)
		{
			return false;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (Show != other.Show)
		{
			return false;
		}
		if (ComplianceDetail != other.ComplianceDetail)
		{
			return false;
		}
		if (Quality != other.Quality)
		{
			return false;
		}
		if (DiscountSort != other.DiscountSort)
		{
			return false;
		}
		if (OnceBuyLimit != other.OnceBuyLimit)
		{
			return false;
		}
		if (IsRecommend != other.IsRecommend)
		{
			return false;
		}
		if (IsShowHaveNum != other.IsShowHaveNum)
		{
			return false;
		}
		if (IsBuyMaxButton != other.IsBuyMaxButton)
		{
			return false;
		}
		if (ConfirmLimitCount != other.ConfirmLimitCount)
		{
			return false;
		}
		if (ShowBeginTime != other.ShowBeginTime)
		{
			return false;
		}
		if (ShowEndTime != other.ShowEndTime)
		{
			return false;
		}
		if (ShowBuyCondition != other.ShowBuyCondition)
		{
			return false;
		}
		if (BuyConditionCurrent != other.BuyConditionCurrent)
		{
			return false;
		}
		if (BuyConditionTarget != other.BuyConditionTarget)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (ItemCount != 0)
		{
			num ^= ItemCount.GetHashCode();
		}
		if (Locked)
		{
			num ^= Locked.GetHashCode();
		}
		if (BuyLimit != 0)
		{
			num ^= BuyLimit.GetHashCode();
		}
		if (BoughtCount != 0)
		{
			num ^= BoughtCount.GetHashCode();
		}
		if (price_ != null)
		{
			num ^= Price.GetHashCode();
		}
		if (BeginTime != 0L)
		{
			num ^= BeginTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (BeginPromotionTime != 0L)
		{
			num ^= BeginPromotionTime.GetHashCode();
		}
		if (EndPromotionTime != 0L)
		{
			num ^= EndPromotionTime.GetHashCode();
		}
		if (UpdateType != PayUpdateType.None)
		{
			num ^= UpdateType.GetHashCode();
		}
		if (UpdateTime != 0L)
		{
			num ^= UpdateTime.GetHashCode();
		}
		if (ShopItemType != PayShopItemType.Normal)
		{
			num ^= ShopItemType.GetHashCode();
		}
		if (TagBeginTime != 0L)
		{
			num ^= TagBeginTime.GetHashCode();
		}
		if (TagEndTime != 0L)
		{
			num ^= TagEndTime.GetHashCode();
		}
		if (CanBuyGoods)
		{
			num ^= CanBuyGoods.GetHashCode();
		}
		if (IsRemind)
		{
			num ^= IsRemind.GetHashCode();
		}
		if (BuyLimitConditionId != 0)
		{
			num ^= BuyLimitConditionId.GetHashCode();
		}
		num ^= ((object)coupons_).GetHashCode();
		if (LastUpdateTime != 0L)
		{
			num ^= LastUpdateTime.GetHashCode();
		}
		if (StageImage.Length != 0)
		{
			num ^= StageImage.GetHashCode();
		}
		if (ShowStageImage.Length != 0)
		{
			num ^= ShowStageImage.GetHashCode();
		}
		if (TabId != 0)
		{
			num ^= TabId.GetHashCode();
		}
		if (ShopId != 0)
		{
			num ^= ShopId.GetHashCode();
		}
		if (Tag != 0)
		{
			num ^= Tag.GetHashCode();
		}
		if (Sort != 0)
		{
			num ^= Sort.GetHashCode();
		}
		if (PromotionShow != 0)
		{
			num ^= PromotionShow.GetHashCode();
		}
		if (SoldoutShowInShop)
		{
			num ^= SoldoutShowInShop.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (Show)
		{
			num ^= Show.GetHashCode();
		}
		if (ComplianceDetail.Length != 0)
		{
			num ^= ComplianceDetail.GetHashCode();
		}
		if (Quality != 0)
		{
			num ^= Quality.GetHashCode();
		}
		if (DiscountSort != 0)
		{
			num ^= DiscountSort.GetHashCode();
		}
		if (OnceBuyLimit != 0)
		{
			num ^= OnceBuyLimit.GetHashCode();
		}
		if (IsRecommend)
		{
			num ^= IsRecommend.GetHashCode();
		}
		if (IsShowHaveNum)
		{
			num ^= IsShowHaveNum.GetHashCode();
		}
		if (IsBuyMaxButton)
		{
			num ^= IsBuyMaxButton.GetHashCode();
		}
		if (ConfirmLimitCount != 0)
		{
			num ^= ConfirmLimitCount.GetHashCode();
		}
		if (ShowBeginTime != 0L)
		{
			num ^= ShowBeginTime.GetHashCode();
		}
		if (ShowEndTime != 0L)
		{
			num ^= ShowEndTime.GetHashCode();
		}
		if (ShowBuyCondition)
		{
			num ^= ShowBuyCondition.GetHashCode();
		}
		if (BuyConditionCurrent != 0)
		{
			num ^= BuyConditionCurrent.GetHashCode();
		}
		if (BuyConditionTarget != 0)
		{
			num ^= BuyConditionTarget.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (ItemId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ItemId);
		}
		if (ItemCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ItemCount);
		}
		if (Locked)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(Locked);
		}
		if (BuyLimit != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(BuyLimit);
		}
		if (BoughtCount != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(BoughtCount);
		}
		if (price_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)Price);
		}
		if (BeginTime != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(BeginTime);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(EndTime);
		}
		if (BeginPromotionTime != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(BeginPromotionTime);
		}
		if (EndPromotionTime != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(EndPromotionTime);
		}
		if (UpdateType != PayUpdateType.None)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)UpdateType);
		}
		if (UpdateTime != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(UpdateTime);
		}
		if (ShopItemType != PayShopItemType.Normal)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)ShopItemType);
		}
		if (TagBeginTime != 0L)
		{
			output.WriteRawTag((byte)136, (byte)1);
			output.WriteInt64(TagBeginTime);
		}
		if (TagEndTime != 0L)
		{
			output.WriteRawTag((byte)144, (byte)1);
			output.WriteInt64(TagEndTime);
		}
		if (CanBuyGoods)
		{
			output.WriteRawTag((byte)176, (byte)1);
			output.WriteBool(CanBuyGoods);
		}
		if (IsRemind)
		{
			output.WriteRawTag((byte)184, (byte)1);
			output.WriteBool(IsRemind);
		}
		if (BuyLimitConditionId != 0)
		{
			output.WriteRawTag((byte)192, (byte)1);
			output.WriteInt32(BuyLimitConditionId);
		}
		coupons_.WriteTo(ref output, _repeated_coupons_codec);
		if (LastUpdateTime != 0L)
		{
			output.WriteRawTag((byte)208, (byte)1);
			output.WriteInt64(LastUpdateTime);
		}
		if (StageImage.Length != 0)
		{
			output.WriteRawTag((byte)218, (byte)1);
			output.WriteString(StageImage);
		}
		if (ShowStageImage.Length != 0)
		{
			output.WriteRawTag((byte)226, (byte)1);
			output.WriteString(ShowStageImage);
		}
		if (TabId != 0)
		{
			output.WriteRawTag((byte)232, (byte)1);
			output.WriteInt32(TabId);
		}
		if (ShopId != 0)
		{
			output.WriteRawTag((byte)240, (byte)1);
			output.WriteInt32(ShopId);
		}
		if (Tag != 0)
		{
			output.WriteRawTag((byte)248, (byte)1);
			output.WriteInt32(Tag);
		}
		if (Sort != 0)
		{
			output.WriteRawTag((byte)128, (byte)2);
			output.WriteInt32(Sort);
		}
		if (PromotionShow != 0)
		{
			output.WriteRawTag((byte)136, (byte)2);
			output.WriteInt32(PromotionShow);
		}
		if (SoldoutShowInShop)
		{
			output.WriteRawTag((byte)144, (byte)2);
			output.WriteBool(SoldoutShowInShop);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)152, (byte)2);
			output.WriteInt32(ActivityId);
		}
		if (Show)
		{
			output.WriteRawTag((byte)160, (byte)2);
			output.WriteBool(Show);
		}
		if (ComplianceDetail.Length != 0)
		{
			output.WriteRawTag((byte)170, (byte)2);
			output.WriteString(ComplianceDetail);
		}
		if (Quality != 0)
		{
			output.WriteRawTag((byte)176, (byte)2);
			output.WriteInt32(Quality);
		}
		if (DiscountSort != 0)
		{
			output.WriteRawTag((byte)184, (byte)2);
			output.WriteInt32(DiscountSort);
		}
		if (OnceBuyLimit != 0)
		{
			output.WriteRawTag((byte)192, (byte)2);
			output.WriteInt32(OnceBuyLimit);
		}
		if (IsRecommend)
		{
			output.WriteRawTag((byte)200, (byte)2);
			output.WriteBool(IsRecommend);
		}
		if (IsShowHaveNum)
		{
			output.WriteRawTag((byte)208, (byte)2);
			output.WriteBool(IsShowHaveNum);
		}
		if (IsBuyMaxButton)
		{
			output.WriteRawTag((byte)216, (byte)2);
			output.WriteBool(IsBuyMaxButton);
		}
		if (ConfirmLimitCount != 0)
		{
			output.WriteRawTag((byte)224, (byte)2);
			output.WriteInt32(ConfirmLimitCount);
		}
		if (ShowBeginTime != 0L)
		{
			output.WriteRawTag((byte)232, (byte)2);
			output.WriteInt64(ShowBeginTime);
		}
		if (ShowEndTime != 0L)
		{
			output.WriteRawTag((byte)240, (byte)2);
			output.WriteInt64(ShowEndTime);
		}
		if (ShowBuyCondition)
		{
			output.WriteRawTag((byte)248, (byte)2);
			output.WriteBool(ShowBuyCondition);
		}
		if (BuyConditionCurrent != 0)
		{
			output.WriteRawTag((byte)128, (byte)3);
			output.WriteInt32(BuyConditionCurrent);
		}
		if (BuyConditionTarget != 0)
		{
			output.WriteRawTag((byte)136, (byte)3);
			output.WriteInt32(BuyConditionTarget);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (ItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemCount);
		}
		if (Locked)
		{
			num += 2;
		}
		if (BuyLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuyLimit);
		}
		if (BoughtCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoughtCount);
		}
		if (price_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Price);
		}
		if (BeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (BeginPromotionTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginPromotionTime);
		}
		if (EndPromotionTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndPromotionTime);
		}
		if (UpdateType != PayUpdateType.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)UpdateType);
		}
		if (UpdateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UpdateTime);
		}
		if (ShopItemType != PayShopItemType.Normal)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ShopItemType);
		}
		if (TagBeginTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(TagBeginTime);
		}
		if (TagEndTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(TagEndTime);
		}
		if (CanBuyGoods)
		{
			num += 3;
		}
		if (IsRemind)
		{
			num += 3;
		}
		if (BuyLimitConditionId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BuyLimitConditionId);
		}
		num += coupons_.CalculateSize(_repeated_coupons_codec);
		if (LastUpdateTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LastUpdateTime);
		}
		if (StageImage.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(StageImage);
		}
		if (ShowStageImage.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ShowStageImage);
		}
		if (TabId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(TabId);
		}
		if (ShopId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ShopId);
		}
		if (Tag != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Tag);
		}
		if (Sort != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Sort);
		}
		if (PromotionShow != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PromotionShow);
		}
		if (SoldoutShowInShop)
		{
			num += 3;
		}
		if (ActivityId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (Show)
		{
			num += 3;
		}
		if (ComplianceDetail.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ComplianceDetail);
		}
		if (Quality != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Quality);
		}
		if (DiscountSort != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(DiscountSort);
		}
		if (OnceBuyLimit != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OnceBuyLimit);
		}
		if (IsRecommend)
		{
			num += 3;
		}
		if (IsShowHaveNum)
		{
			num += 3;
		}
		if (IsBuyMaxButton)
		{
			num += 3;
		}
		if (ConfirmLimitCount != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ConfirmLimitCount);
		}
		if (ShowBeginTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(ShowBeginTime);
		}
		if (ShowEndTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(ShowEndTime);
		}
		if (ShowBuyCondition)
		{
			num += 3;
		}
		if (BuyConditionCurrent != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BuyConditionCurrent);
		}
		if (BuyConditionTarget != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BuyConditionTarget);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PayShopItem other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.ItemId != 0)
		{
			ItemId = other.ItemId;
		}
		if (other.ItemCount != 0)
		{
			ItemCount = other.ItemCount;
		}
		if (other.Locked)
		{
			Locked = other.Locked;
		}
		if (other.BuyLimit != 0)
		{
			BuyLimit = other.BuyLimit;
		}
		if (other.BoughtCount != 0)
		{
			BoughtCount = other.BoughtCount;
		}
		if (other.price_ != null)
		{
			if (price_ == null)
			{
				Price = new PayShopPrice();
			}
			Price.MergeFrom(other.Price);
		}
		if (other.BeginTime != 0L)
		{
			BeginTime = other.BeginTime;
		}
		if (other.EndTime != 0L)
		{
			EndTime = other.EndTime;
		}
		if (other.BeginPromotionTime != 0L)
		{
			BeginPromotionTime = other.BeginPromotionTime;
		}
		if (other.EndPromotionTime != 0L)
		{
			EndPromotionTime = other.EndPromotionTime;
		}
		if (other.UpdateType != PayUpdateType.None)
		{
			UpdateType = other.UpdateType;
		}
		if (other.UpdateTime != 0L)
		{
			UpdateTime = other.UpdateTime;
		}
		if (other.ShopItemType != PayShopItemType.Normal)
		{
			ShopItemType = other.ShopItemType;
		}
		if (other.TagBeginTime != 0L)
		{
			TagBeginTime = other.TagBeginTime;
		}
		if (other.TagEndTime != 0L)
		{
			TagEndTime = other.TagEndTime;
		}
		if (other.CanBuyGoods)
		{
			CanBuyGoods = other.CanBuyGoods;
		}
		if (other.IsRemind)
		{
			IsRemind = other.IsRemind;
		}
		if (other.BuyLimitConditionId != 0)
		{
			BuyLimitConditionId = other.BuyLimitConditionId;
		}
		coupons_.Add((IEnumerable<int>)other.coupons_);
		if (other.LastUpdateTime != 0L)
		{
			LastUpdateTime = other.LastUpdateTime;
		}
		if (other.StageImage.Length != 0)
		{
			StageImage = other.StageImage;
		}
		if (other.ShowStageImage.Length != 0)
		{
			ShowStageImage = other.ShowStageImage;
		}
		if (other.TabId != 0)
		{
			TabId = other.TabId;
		}
		if (other.ShopId != 0)
		{
			ShopId = other.ShopId;
		}
		if (other.Tag != 0)
		{
			Tag = other.Tag;
		}
		if (other.Sort != 0)
		{
			Sort = other.Sort;
		}
		if (other.PromotionShow != 0)
		{
			PromotionShow = other.PromotionShow;
		}
		if (other.SoldoutShowInShop)
		{
			SoldoutShowInShop = other.SoldoutShowInShop;
		}
		if (other.ActivityId != 0)
		{
			ActivityId = other.ActivityId;
		}
		if (other.Show)
		{
			Show = other.Show;
		}
		if (other.ComplianceDetail.Length != 0)
		{
			ComplianceDetail = other.ComplianceDetail;
		}
		if (other.Quality != 0)
		{
			Quality = other.Quality;
		}
		if (other.DiscountSort != 0)
		{
			DiscountSort = other.DiscountSort;
		}
		if (other.OnceBuyLimit != 0)
		{
			OnceBuyLimit = other.OnceBuyLimit;
		}
		if (other.IsRecommend)
		{
			IsRecommend = other.IsRecommend;
		}
		if (other.IsShowHaveNum)
		{
			IsShowHaveNum = other.IsShowHaveNum;
		}
		if (other.IsBuyMaxButton)
		{
			IsBuyMaxButton = other.IsBuyMaxButton;
		}
		if (other.ConfirmLimitCount != 0)
		{
			ConfirmLimitCount = other.ConfirmLimitCount;
		}
		if (other.ShowBeginTime != 0L)
		{
			ShowBeginTime = other.ShowBeginTime;
		}
		if (other.ShowEndTime != 0L)
		{
			ShowEndTime = other.ShowEndTime;
		}
		if (other.ShowBuyCondition)
		{
			ShowBuyCondition = other.ShowBuyCondition;
		}
		if (other.BuyConditionCurrent != 0)
		{
			BuyConditionCurrent = other.BuyConditionCurrent;
		}
		if (other.BuyConditionTarget != 0)
		{
			BuyConditionTarget = other.BuyConditionTarget;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				Id = input.ReadInt32();
				break;
			case 24u:
				ItemId = input.ReadInt32();
				break;
			case 32u:
				ItemCount = input.ReadInt32();
				break;
			case 40u:
				Locked = input.ReadBool();
				break;
			case 48u:
				BuyLimit = input.ReadInt32();
				break;
			case 56u:
				BoughtCount = input.ReadInt32();
				break;
			case 66u:
				if (price_ == null)
				{
					Price = new PayShopPrice();
				}
				input.ReadMessage((IMessage)(object)Price);
				break;
			case 72u:
				BeginTime = input.ReadInt64();
				break;
			case 80u:
				EndTime = input.ReadInt64();
				break;
			case 88u:
				BeginPromotionTime = input.ReadInt64();
				break;
			case 96u:
				EndPromotionTime = input.ReadInt64();
				break;
			case 104u:
				UpdateType = (PayUpdateType)input.ReadEnum();
				break;
			case 112u:
				UpdateTime = input.ReadInt64();
				break;
			case 120u:
				ShopItemType = (PayShopItemType)input.ReadEnum();
				break;
			case 136u:
				TagBeginTime = input.ReadInt64();
				break;
			case 144u:
				TagEndTime = input.ReadInt64();
				break;
			case 176u:
				CanBuyGoods = input.ReadBool();
				break;
			case 184u:
				IsRemind = input.ReadBool();
				break;
			case 192u:
				BuyLimitConditionId = input.ReadInt32();
				break;
			case 200u:
			case 202u:
				coupons_.AddEntriesFrom(ref input, _repeated_coupons_codec);
				break;
			case 208u:
				LastUpdateTime = input.ReadInt64();
				break;
			case 218u:
				StageImage = input.ReadString();
				break;
			case 226u:
				ShowStageImage = input.ReadString();
				break;
			case 232u:
				TabId = input.ReadInt32();
				break;
			case 240u:
				ShopId = input.ReadInt32();
				break;
			case 248u:
				Tag = input.ReadInt32();
				break;
			case 256u:
				Sort = input.ReadInt32();
				break;
			case 264u:
				PromotionShow = input.ReadInt32();
				break;
			case 272u:
				SoldoutShowInShop = input.ReadBool();
				break;
			case 280u:
				ActivityId = input.ReadInt32();
				break;
			case 288u:
				Show = input.ReadBool();
				break;
			case 298u:
				ComplianceDetail = input.ReadString();
				break;
			case 304u:
				Quality = input.ReadInt32();
				break;
			case 312u:
				DiscountSort = input.ReadInt32();
				break;
			case 320u:
				OnceBuyLimit = input.ReadInt32();
				break;
			case 328u:
				IsRecommend = input.ReadBool();
				break;
			case 336u:
				IsShowHaveNum = input.ReadBool();
				break;
			case 344u:
				IsBuyMaxButton = input.ReadBool();
				break;
			case 352u:
				ConfirmLimitCount = input.ReadInt32();
				break;
			case 360u:
				ShowBeginTime = input.ReadInt64();
				break;
			case 368u:
				ShowEndTime = input.ReadInt64();
				break;
			case 376u:
				ShowBuyCondition = input.ReadBool();
				break;
			case 384u:
				BuyConditionCurrent = input.ReadInt32();
				break;
			case 392u:
				BuyConditionTarget = input.ReadInt32();
				break;
			}
		}
	}
}
