using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PayGiftInfo : IMessage<PayGiftInfo>, IMessage, IEquatable<PayGiftInfo>, IDeepCloneable<PayGiftInfo>, IBufferMessage
{
	private static readonly MessageParser<PayGiftInfo> _parser = new MessageParser<PayGiftInfo>((Func<PayGiftInfo>)(() => new PayGiftInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int PayIdFieldNumber = 2;

	private int payId_;

	public const int ItemIdFieldNumber = 3;

	private int itemId_;

	public const int ItemCountFieldNumber = 4;

	private int itemCount_;

	public const int SortFieldNumber = 5;

	private int sort_;

	public const int BuyLimitFieldNumber = 6;

	private int buyLimit_;

	public const int BoughtCountFieldNumber = 7;

	private int boughtCount_;

	public const int StageImageFieldNumber = 8;

	private string stageImage_ = "";

	public const int BeginTimeFieldNumber = 9;

	private long beginTime_;

	public const int EndTimeFieldNumber = 10;

	private long endTime_;

	public const int ProductIdFieldNumber = 11;

	private string productId_ = "";

	public const int AmountFieldNumber = 12;

	private string amount_ = "";

	public const int TabIdFieldNumber = 13;

	private int tabId_;

	public const int TypeFieldNumber = 14;

	private int type_;

	public const int LockedFieldNumber = 15;

	private bool locked_;

	public const int IsCanBuyFieldNumber = 16;

	private bool isCanBuy_;

	public const int IsRemindFieldNumber = 17;

	private bool isRemind_;

	public const int BuyConditionIdFieldNumber = 18;

	private int buyConditionId_;

	public const int CloudGameTimeFieldNumber = 19;

	private int cloudGameTime_;

	public const int CloudGameIconFieldNumber = 20;

	private string cloudGameIcon_ = "";

	public const int DescFieldNumber = 21;

	private string desc_ = "";

	public const int UpdateTypeFieldNumber = 22;

	private PayUpdateType updateType_;

	public const int UpdateTimeFieldNumber = 23;

	private long updateTime_;

	public const int LastUpdateTimeFieldNumber = 24;

	private long lastUpdateTime_;

	public const int TagFieldNumber = 25;

	private int tag_;

	public const int PromotionShowFieldNumber = 26;

	private int promotionShow_;

	public const int ShowStageImageFieldNumber = 27;

	private string showStageImage_ = "";

	public const int CurrencyDiscountTagsFieldNumber = 28;

	private static readonly Codec<string, int> _map_currencyDiscountTags_codec = new Codec<string, int>(FieldCodec.ForString(10u, ""), FieldCodec.ForInt32(16u, 0), 226u);

	private readonly MapField<string, int> currencyDiscountTags_ = new MapField<string, int>();

	public const int ComplianceDetailFieldNumber = 29;

	private string complianceDetail_ = "";

	public const int QualityFieldNumber = 30;

	private int quality_;

	public const int VersionIdFieldNumber = 31;

	private int versionId_;

	public const int ShopIdFieldNumber = 32;

	private int shopId_;

	public const int NeedConsoleRulePromptFieldNumber = 33;

	private bool needConsoleRulePrompt_;

	public const int BuyLimitGroupFieldNumber = 34;

	private int buyLimitGroup_;

	public const int OriPayIdFieldNumber = 35;

	private int oriPayId_;

	public const int OriProductIdFieldNumber = 36;

	private string oriProductId_ = "";

	public const int ShowEndTimeFieldNumber = 37;

	private long showEndTime_;

	public const int OriAmountFieldNumber = 38;

	private string oriAmount_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PayGiftInfo> Parser => _parser;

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
	public int PayId
	{
		get
		{
			return payId_;
		}
		set
		{
			payId_ = value;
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
	public string ProductId
	{
		get
		{
			return productId_;
		}
		set
		{
			productId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Amount
	{
		get
		{
			return amount_;
		}
		set
		{
			amount_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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
	public int Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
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
	public bool IsCanBuy
	{
		get
		{
			return isCanBuy_;
		}
		set
		{
			isCanBuy_ = value;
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
	public int BuyConditionId
	{
		get
		{
			return buyConditionId_;
		}
		set
		{
			buyConditionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CloudGameTime
	{
		get
		{
			return cloudGameTime_;
		}
		set
		{
			cloudGameTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string CloudGameIcon
	{
		get
		{
			return cloudGameIcon_;
		}
		set
		{
			cloudGameIcon_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Desc
	{
		get
		{
			return desc_;
		}
		set
		{
			desc_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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
	public MapField<string, int> CurrencyDiscountTags => currencyDiscountTags_;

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
	public int VersionId
	{
		get
		{
			return versionId_;
		}
		set
		{
			versionId_ = value;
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
	public bool NeedConsoleRulePrompt
	{
		get
		{
			return needConsoleRulePrompt_;
		}
		set
		{
			needConsoleRulePrompt_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BuyLimitGroup
	{
		get
		{
			return buyLimitGroup_;
		}
		set
		{
			buyLimitGroup_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OriPayId
	{
		get
		{
			return oriPayId_;
		}
		set
		{
			oriPayId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OriProductId
	{
		get
		{
			return oriProductId_;
		}
		set
		{
			oriProductId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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
	public string OriAmount
	{
		get
		{
			return oriAmount_;
		}
		set
		{
			oriAmount_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static PayGiftInfo Create()
	{
		return new PayGiftInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayGiftInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayGiftInfo(PayGiftInfo other)
		: this()
	{
		id_ = other.id_;
		payId_ = other.payId_;
		itemId_ = other.itemId_;
		itemCount_ = other.itemCount_;
		sort_ = other.sort_;
		buyLimit_ = other.buyLimit_;
		boughtCount_ = other.boughtCount_;
		stageImage_ = other.stageImage_;
		beginTime_ = other.beginTime_;
		endTime_ = other.endTime_;
		productId_ = other.productId_;
		amount_ = other.amount_;
		tabId_ = other.tabId_;
		type_ = other.type_;
		locked_ = other.locked_;
		isCanBuy_ = other.isCanBuy_;
		isRemind_ = other.isRemind_;
		buyConditionId_ = other.buyConditionId_;
		cloudGameTime_ = other.cloudGameTime_;
		cloudGameIcon_ = other.cloudGameIcon_;
		desc_ = other.desc_;
		updateType_ = other.updateType_;
		updateTime_ = other.updateTime_;
		lastUpdateTime_ = other.lastUpdateTime_;
		tag_ = other.tag_;
		promotionShow_ = other.promotionShow_;
		showStageImage_ = other.showStageImage_;
		currencyDiscountTags_ = other.currencyDiscountTags_.Clone();
		complianceDetail_ = other.complianceDetail_;
		quality_ = other.quality_;
		versionId_ = other.versionId_;
		shopId_ = other.shopId_;
		needConsoleRulePrompt_ = other.needConsoleRulePrompt_;
		buyLimitGroup_ = other.buyLimitGroup_;
		oriPayId_ = other.oriPayId_;
		oriProductId_ = other.oriProductId_;
		showEndTime_ = other.showEndTime_;
		oriAmount_ = other.oriAmount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayGiftInfo Clone()
	{
		return new PayGiftInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PayGiftInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PayGiftInfo other)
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
		if (PayId != other.PayId)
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
		if (Sort != other.Sort)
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
		if (StageImage != other.StageImage)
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
		if (ProductId != other.ProductId)
		{
			return false;
		}
		if (Amount != other.Amount)
		{
			return false;
		}
		if (TabId != other.TabId)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (Locked != other.Locked)
		{
			return false;
		}
		if (IsCanBuy != other.IsCanBuy)
		{
			return false;
		}
		if (IsRemind != other.IsRemind)
		{
			return false;
		}
		if (BuyConditionId != other.BuyConditionId)
		{
			return false;
		}
		if (CloudGameTime != other.CloudGameTime)
		{
			return false;
		}
		if (CloudGameIcon != other.CloudGameIcon)
		{
			return false;
		}
		if (Desc != other.Desc)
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
		if (LastUpdateTime != other.LastUpdateTime)
		{
			return false;
		}
		if (Tag != other.Tag)
		{
			return false;
		}
		if (PromotionShow != other.PromotionShow)
		{
			return false;
		}
		if (ShowStageImage != other.ShowStageImage)
		{
			return false;
		}
		if (!CurrencyDiscountTags.Equals(other.CurrencyDiscountTags))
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
		if (VersionId != other.VersionId)
		{
			return false;
		}
		if (ShopId != other.ShopId)
		{
			return false;
		}
		if (NeedConsoleRulePrompt != other.NeedConsoleRulePrompt)
		{
			return false;
		}
		if (BuyLimitGroup != other.BuyLimitGroup)
		{
			return false;
		}
		if (OriPayId != other.OriPayId)
		{
			return false;
		}
		if (OriProductId != other.OriProductId)
		{
			return false;
		}
		if (ShowEndTime != other.ShowEndTime)
		{
			return false;
		}
		if (OriAmount != other.OriAmount)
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
		if (PayId != 0)
		{
			num ^= PayId.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (ItemCount != 0)
		{
			num ^= ItemCount.GetHashCode();
		}
		if (Sort != 0)
		{
			num ^= Sort.GetHashCode();
		}
		if (BuyLimit != 0)
		{
			num ^= BuyLimit.GetHashCode();
		}
		if (BoughtCount != 0)
		{
			num ^= BoughtCount.GetHashCode();
		}
		if (StageImage.Length != 0)
		{
			num ^= StageImage.GetHashCode();
		}
		if (BeginTime != 0L)
		{
			num ^= BeginTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (ProductId.Length != 0)
		{
			num ^= ProductId.GetHashCode();
		}
		if (Amount.Length != 0)
		{
			num ^= Amount.GetHashCode();
		}
		if (TabId != 0)
		{
			num ^= TabId.GetHashCode();
		}
		if (Type != 0)
		{
			num ^= Type.GetHashCode();
		}
		if (Locked)
		{
			num ^= Locked.GetHashCode();
		}
		if (IsCanBuy)
		{
			num ^= IsCanBuy.GetHashCode();
		}
		if (IsRemind)
		{
			num ^= IsRemind.GetHashCode();
		}
		if (BuyConditionId != 0)
		{
			num ^= BuyConditionId.GetHashCode();
		}
		if (CloudGameTime != 0)
		{
			num ^= CloudGameTime.GetHashCode();
		}
		if (CloudGameIcon.Length != 0)
		{
			num ^= CloudGameIcon.GetHashCode();
		}
		if (Desc.Length != 0)
		{
			num ^= Desc.GetHashCode();
		}
		if (UpdateType != PayUpdateType.None)
		{
			num ^= UpdateType.GetHashCode();
		}
		if (UpdateTime != 0L)
		{
			num ^= UpdateTime.GetHashCode();
		}
		if (LastUpdateTime != 0L)
		{
			num ^= LastUpdateTime.GetHashCode();
		}
		if (Tag != 0)
		{
			num ^= Tag.GetHashCode();
		}
		if (PromotionShow != 0)
		{
			num ^= PromotionShow.GetHashCode();
		}
		if (ShowStageImage.Length != 0)
		{
			num ^= ShowStageImage.GetHashCode();
		}
		num ^= ((object)CurrencyDiscountTags).GetHashCode();
		if (ComplianceDetail.Length != 0)
		{
			num ^= ComplianceDetail.GetHashCode();
		}
		if (Quality != 0)
		{
			num ^= Quality.GetHashCode();
		}
		if (VersionId != 0)
		{
			num ^= VersionId.GetHashCode();
		}
		if (ShopId != 0)
		{
			num ^= ShopId.GetHashCode();
		}
		if (NeedConsoleRulePrompt)
		{
			num ^= NeedConsoleRulePrompt.GetHashCode();
		}
		if (BuyLimitGroup != 0)
		{
			num ^= BuyLimitGroup.GetHashCode();
		}
		if (OriPayId != 0)
		{
			num ^= OriPayId.GetHashCode();
		}
		if (OriProductId.Length != 0)
		{
			num ^= OriProductId.GetHashCode();
		}
		if (ShowEndTime != 0L)
		{
			num ^= ShowEndTime.GetHashCode();
		}
		if (OriAmount.Length != 0)
		{
			num ^= OriAmount.GetHashCode();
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
		if (PayId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PayId);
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
		if (Sort != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Sort);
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
		if (StageImage.Length != 0)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(StageImage);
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
		if (ProductId.Length != 0)
		{
			output.WriteRawTag((byte)90);
			output.WriteString(ProductId);
		}
		if (Amount.Length != 0)
		{
			output.WriteRawTag((byte)98);
			output.WriteString(Amount);
		}
		if (TabId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(TabId);
		}
		if (Type != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(Type);
		}
		if (Locked)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(Locked);
		}
		if (IsCanBuy)
		{
			output.WriteRawTag((byte)128, (byte)1);
			output.WriteBool(IsCanBuy);
		}
		if (IsRemind)
		{
			output.WriteRawTag((byte)136, (byte)1);
			output.WriteBool(IsRemind);
		}
		if (BuyConditionId != 0)
		{
			output.WriteRawTag((byte)144, (byte)1);
			output.WriteInt32(BuyConditionId);
		}
		if (CloudGameTime != 0)
		{
			output.WriteRawTag((byte)152, (byte)1);
			output.WriteInt32(CloudGameTime);
		}
		if (CloudGameIcon.Length != 0)
		{
			output.WriteRawTag((byte)162, (byte)1);
			output.WriteString(CloudGameIcon);
		}
		if (Desc.Length != 0)
		{
			output.WriteRawTag((byte)170, (byte)1);
			output.WriteString(Desc);
		}
		if (UpdateType != PayUpdateType.None)
		{
			output.WriteRawTag((byte)176, (byte)1);
			output.WriteEnum((int)UpdateType);
		}
		if (UpdateTime != 0L)
		{
			output.WriteRawTag((byte)184, (byte)1);
			output.WriteInt64(UpdateTime);
		}
		if (LastUpdateTime != 0L)
		{
			output.WriteRawTag((byte)192, (byte)1);
			output.WriteInt64(LastUpdateTime);
		}
		if (Tag != 0)
		{
			output.WriteRawTag((byte)200, (byte)1);
			output.WriteInt32(Tag);
		}
		if (PromotionShow != 0)
		{
			output.WriteRawTag((byte)208, (byte)1);
			output.WriteInt32(PromotionShow);
		}
		if (ShowStageImage.Length != 0)
		{
			output.WriteRawTag((byte)218, (byte)1);
			output.WriteString(ShowStageImage);
		}
		currencyDiscountTags_.WriteTo(ref output, _map_currencyDiscountTags_codec);
		if (ComplianceDetail.Length != 0)
		{
			output.WriteRawTag((byte)234, (byte)1);
			output.WriteString(ComplianceDetail);
		}
		if (Quality != 0)
		{
			output.WriteRawTag((byte)240, (byte)1);
			output.WriteInt32(Quality);
		}
		if (VersionId != 0)
		{
			output.WriteRawTag((byte)248, (byte)1);
			output.WriteInt32(VersionId);
		}
		if (ShopId != 0)
		{
			output.WriteRawTag((byte)128, (byte)2);
			output.WriteInt32(ShopId);
		}
		if (NeedConsoleRulePrompt)
		{
			output.WriteRawTag((byte)136, (byte)2);
			output.WriteBool(NeedConsoleRulePrompt);
		}
		if (BuyLimitGroup != 0)
		{
			output.WriteRawTag((byte)144, (byte)2);
			output.WriteInt32(BuyLimitGroup);
		}
		if (OriPayId != 0)
		{
			output.WriteRawTag((byte)152, (byte)2);
			output.WriteInt32(OriPayId);
		}
		if (OriProductId.Length != 0)
		{
			output.WriteRawTag((byte)162, (byte)2);
			output.WriteString(OriProductId);
		}
		if (ShowEndTime != 0L)
		{
			output.WriteRawTag((byte)168, (byte)2);
			output.WriteInt64(ShowEndTime);
		}
		if (OriAmount.Length != 0)
		{
			output.WriteRawTag((byte)178, (byte)2);
			output.WriteString(OriAmount);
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
		if (PayId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PayId);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (ItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemCount);
		}
		if (Sort != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sort);
		}
		if (BuyLimit != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuyLimit);
		}
		if (BoughtCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoughtCount);
		}
		if (StageImage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(StageImage);
		}
		if (BeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (ProductId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ProductId);
		}
		if (Amount.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Amount);
		}
		if (TabId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TabId);
		}
		if (Type != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Type);
		}
		if (Locked)
		{
			num += 2;
		}
		if (IsCanBuy)
		{
			num += 3;
		}
		if (IsRemind)
		{
			num += 3;
		}
		if (BuyConditionId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BuyConditionId);
		}
		if (CloudGameTime != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CloudGameTime);
		}
		if (CloudGameIcon.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(CloudGameIcon);
		}
		if (Desc.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(Desc);
		}
		if (UpdateType != PayUpdateType.None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)UpdateType);
		}
		if (UpdateTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(UpdateTime);
		}
		if (LastUpdateTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LastUpdateTime);
		}
		if (Tag != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Tag);
		}
		if (PromotionShow != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PromotionShow);
		}
		if (ShowStageImage.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ShowStageImage);
		}
		num += currencyDiscountTags_.CalculateSize(_map_currencyDiscountTags_codec);
		if (ComplianceDetail.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ComplianceDetail);
		}
		if (Quality != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Quality);
		}
		if (VersionId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(VersionId);
		}
		if (ShopId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ShopId);
		}
		if (NeedConsoleRulePrompt)
		{
			num += 3;
		}
		if (BuyLimitGroup != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(BuyLimitGroup);
		}
		if (OriPayId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(OriPayId);
		}
		if (OriProductId.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(OriProductId);
		}
		if (ShowEndTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(ShowEndTime);
		}
		if (OriAmount.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(OriAmount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PayGiftInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.PayId != 0)
			{
				PayId = other.PayId;
			}
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.ItemCount != 0)
			{
				ItemCount = other.ItemCount;
			}
			if (other.Sort != 0)
			{
				Sort = other.Sort;
			}
			if (other.BuyLimit != 0)
			{
				BuyLimit = other.BuyLimit;
			}
			if (other.BoughtCount != 0)
			{
				BoughtCount = other.BoughtCount;
			}
			if (other.StageImage.Length != 0)
			{
				StageImage = other.StageImage;
			}
			if (other.BeginTime != 0L)
			{
				BeginTime = other.BeginTime;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			if (other.ProductId.Length != 0)
			{
				ProductId = other.ProductId;
			}
			if (other.Amount.Length != 0)
			{
				Amount = other.Amount;
			}
			if (other.TabId != 0)
			{
				TabId = other.TabId;
			}
			if (other.Type != 0)
			{
				Type = other.Type;
			}
			if (other.Locked)
			{
				Locked = other.Locked;
			}
			if (other.IsCanBuy)
			{
				IsCanBuy = other.IsCanBuy;
			}
			if (other.IsRemind)
			{
				IsRemind = other.IsRemind;
			}
			if (other.BuyConditionId != 0)
			{
				BuyConditionId = other.BuyConditionId;
			}
			if (other.CloudGameTime != 0)
			{
				CloudGameTime = other.CloudGameTime;
			}
			if (other.CloudGameIcon.Length != 0)
			{
				CloudGameIcon = other.CloudGameIcon;
			}
			if (other.Desc.Length != 0)
			{
				Desc = other.Desc;
			}
			if (other.UpdateType != PayUpdateType.None)
			{
				UpdateType = other.UpdateType;
			}
			if (other.UpdateTime != 0L)
			{
				UpdateTime = other.UpdateTime;
			}
			if (other.LastUpdateTime != 0L)
			{
				LastUpdateTime = other.LastUpdateTime;
			}
			if (other.Tag != 0)
			{
				Tag = other.Tag;
			}
			if (other.PromotionShow != 0)
			{
				PromotionShow = other.PromotionShow;
			}
			if (other.ShowStageImage.Length != 0)
			{
				ShowStageImage = other.ShowStageImage;
			}
			currencyDiscountTags_.MergeFrom((IDictionary<string, int>)other.currencyDiscountTags_);
			if (other.ComplianceDetail.Length != 0)
			{
				ComplianceDetail = other.ComplianceDetail;
			}
			if (other.Quality != 0)
			{
				Quality = other.Quality;
			}
			if (other.VersionId != 0)
			{
				VersionId = other.VersionId;
			}
			if (other.ShopId != 0)
			{
				ShopId = other.ShopId;
			}
			if (other.NeedConsoleRulePrompt)
			{
				NeedConsoleRulePrompt = other.NeedConsoleRulePrompt;
			}
			if (other.BuyLimitGroup != 0)
			{
				BuyLimitGroup = other.BuyLimitGroup;
			}
			if (other.OriPayId != 0)
			{
				OriPayId = other.OriPayId;
			}
			if (other.OriProductId.Length != 0)
			{
				OriProductId = other.OriProductId;
			}
			if (other.ShowEndTime != 0L)
			{
				ShowEndTime = other.ShowEndTime;
			}
			if (other.OriAmount.Length != 0)
			{
				OriAmount = other.OriAmount;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 16u:
				PayId = input.ReadInt32();
				break;
			case 24u:
				ItemId = input.ReadInt32();
				break;
			case 32u:
				ItemCount = input.ReadInt32();
				break;
			case 40u:
				Sort = input.ReadInt32();
				break;
			case 48u:
				BuyLimit = input.ReadInt32();
				break;
			case 56u:
				BoughtCount = input.ReadInt32();
				break;
			case 66u:
				StageImage = input.ReadString();
				break;
			case 72u:
				BeginTime = input.ReadInt64();
				break;
			case 80u:
				EndTime = input.ReadInt64();
				break;
			case 90u:
				ProductId = input.ReadString();
				break;
			case 98u:
				Amount = input.ReadString();
				break;
			case 104u:
				TabId = input.ReadInt32();
				break;
			case 112u:
				Type = input.ReadInt32();
				break;
			case 120u:
				Locked = input.ReadBool();
				break;
			case 128u:
				IsCanBuy = input.ReadBool();
				break;
			case 136u:
				IsRemind = input.ReadBool();
				break;
			case 144u:
				BuyConditionId = input.ReadInt32();
				break;
			case 152u:
				CloudGameTime = input.ReadInt32();
				break;
			case 162u:
				CloudGameIcon = input.ReadString();
				break;
			case 170u:
				Desc = input.ReadString();
				break;
			case 176u:
				UpdateType = (PayUpdateType)input.ReadEnum();
				break;
			case 184u:
				UpdateTime = input.ReadInt64();
				break;
			case 192u:
				LastUpdateTime = input.ReadInt64();
				break;
			case 200u:
				Tag = input.ReadInt32();
				break;
			case 208u:
				PromotionShow = input.ReadInt32();
				break;
			case 218u:
				ShowStageImage = input.ReadString();
				break;
			case 226u:
				currencyDiscountTags_.AddEntriesFrom(ref input, _map_currencyDiscountTags_codec);
				break;
			case 234u:
				ComplianceDetail = input.ReadString();
				break;
			case 240u:
				Quality = input.ReadInt32();
				break;
			case 248u:
				VersionId = input.ReadInt32();
				break;
			case 256u:
				ShopId = input.ReadInt32();
				break;
			case 264u:
				NeedConsoleRulePrompt = input.ReadBool();
				break;
			case 272u:
				BuyLimitGroup = input.ReadInt32();
				break;
			case 280u:
				OriPayId = input.ReadInt32();
				break;
			case 290u:
				OriProductId = input.ReadString();
				break;
			case 296u:
				ShowEndTime = input.ReadInt64();
				break;
			case 306u:
				OriAmount = input.ReadString();
				break;
			}
		}
	}
}
