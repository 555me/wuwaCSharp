using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PayShopInfo : IMessage<PayShopInfo>, IMessage, IEquatable<PayShopInfo>, IDeepCloneable<PayShopInfo>, IBufferMessage
{
	private static readonly MessageParser<PayShopInfo> _parser = new MessageParser<PayShopInfo>((Func<PayShopInfo>)(() => new PayShopInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int ItemsFieldNumber = 2;

	private static readonly FieldCodec<PayShopItem> _repeated_items_codec = FieldCodec.ForMessage<PayShopItem>(18u, PayShopItem.Parser);

	private readonly RepeatedField<PayShopItem> items_ = new RepeatedField<PayShopItem>();

	public const int UpdateTimeFieldNumber = 3;

	private long updateTime_;

	public const int LastUpdateTimeFieldNumber = 4;

	private long lastUpdateTime_;

	public const int ShopTabViewTypeFieldNumber = 5;

	private int shopTabViewType_;

	public const int DynamicTabIdFieldNumber = 6;

	private int dynamicTabId_;

	public const int SortFieldNumber = 7;

	private int sort_;

	public const int MoneyFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_money_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> money_ = new RepeatedField<int>();

	public const int SortRuleFieldNumber = 9;

	private int sortRule_;

	public const int PayShopTabTogContentFieldNumber = 10;

	private string payShopTabTogContent_ = "";

	public const int EnableServerRedDotFieldNumber = 11;

	private bool enableServerRedDot_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PayShopInfo> Parser => _parser;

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
	public RepeatedField<PayShopItem> Items => items_;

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
	public int ShopTabViewType
	{
		get
		{
			return shopTabViewType_;
		}
		set
		{
			shopTabViewType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DynamicTabId
	{
		get
		{
			return dynamicTabId_;
		}
		set
		{
			dynamicTabId_ = value;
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
	public RepeatedField<int> Money => money_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SortRule
	{
		get
		{
			return sortRule_;
		}
		set
		{
			sortRule_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PayShopTabTogContent
	{
		get
		{
			return payShopTabTogContent_;
		}
		set
		{
			payShopTabTogContent_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EnableServerRedDot
	{
		get
		{
			return enableServerRedDot_;
		}
		set
		{
			enableServerRedDot_ = value;
		}
	}

	public static PayShopInfo Create()
	{
		return new PayShopInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopInfo(PayShopInfo other)
		: this()
	{
		id_ = other.id_;
		items_ = other.items_.Clone();
		updateTime_ = other.updateTime_;
		lastUpdateTime_ = other.lastUpdateTime_;
		shopTabViewType_ = other.shopTabViewType_;
		dynamicTabId_ = other.dynamicTabId_;
		sort_ = other.sort_;
		money_ = other.money_.Clone();
		sortRule_ = other.sortRule_;
		payShopTabTogContent_ = other.payShopTabTogContent_;
		enableServerRedDot_ = other.enableServerRedDot_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayShopInfo Clone()
	{
		return new PayShopInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PayShopInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PayShopInfo other)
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
		if (!items_.Equals(other.items_))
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
		if (ShopTabViewType != other.ShopTabViewType)
		{
			return false;
		}
		if (DynamicTabId != other.DynamicTabId)
		{
			return false;
		}
		if (Sort != other.Sort)
		{
			return false;
		}
		if (!money_.Equals(other.money_))
		{
			return false;
		}
		if (SortRule != other.SortRule)
		{
			return false;
		}
		if (PayShopTabTogContent != other.PayShopTabTogContent)
		{
			return false;
		}
		if (EnableServerRedDot != other.EnableServerRedDot)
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
		num ^= ((object)items_).GetHashCode();
		if (UpdateTime != 0L)
		{
			num ^= UpdateTime.GetHashCode();
		}
		if (LastUpdateTime != 0L)
		{
			num ^= LastUpdateTime.GetHashCode();
		}
		if (ShopTabViewType != 0)
		{
			num ^= ShopTabViewType.GetHashCode();
		}
		if (DynamicTabId != 0)
		{
			num ^= DynamicTabId.GetHashCode();
		}
		if (Sort != 0)
		{
			num ^= Sort.GetHashCode();
		}
		num ^= ((object)money_).GetHashCode();
		if (SortRule != 0)
		{
			num ^= SortRule.GetHashCode();
		}
		if (PayShopTabTogContent.Length != 0)
		{
			num ^= PayShopTabTogContent.GetHashCode();
		}
		if (EnableServerRedDot)
		{
			num ^= EnableServerRedDot.GetHashCode();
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
		items_.WriteTo(ref output, _repeated_items_codec);
		if (UpdateTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(UpdateTime);
		}
		if (LastUpdateTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(LastUpdateTime);
		}
		if (ShopTabViewType != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ShopTabViewType);
		}
		if (DynamicTabId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(DynamicTabId);
		}
		if (Sort != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(Sort);
		}
		money_.WriteTo(ref output, _repeated_money_codec);
		if (SortRule != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(SortRule);
		}
		if (PayShopTabTogContent.Length != 0)
		{
			output.WriteRawTag((byte)82);
			output.WriteString(PayShopTabTogContent);
		}
		if (EnableServerRedDot)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(EnableServerRedDot);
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
		num += items_.CalculateSize(_repeated_items_codec);
		if (UpdateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UpdateTime);
		}
		if (LastUpdateTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LastUpdateTime);
		}
		if (ShopTabViewType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShopTabViewType);
		}
		if (DynamicTabId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DynamicTabId);
		}
		if (Sort != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Sort);
		}
		num += money_.CalculateSize(_repeated_money_codec);
		if (SortRule != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SortRule);
		}
		if (PayShopTabTogContent.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PayShopTabTogContent);
		}
		if (EnableServerRedDot)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PayShopInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			items_.Add((IEnumerable<PayShopItem>)other.items_);
			if (other.UpdateTime != 0L)
			{
				UpdateTime = other.UpdateTime;
			}
			if (other.LastUpdateTime != 0L)
			{
				LastUpdateTime = other.LastUpdateTime;
			}
			if (other.ShopTabViewType != 0)
			{
				ShopTabViewType = other.ShopTabViewType;
			}
			if (other.DynamicTabId != 0)
			{
				DynamicTabId = other.DynamicTabId;
			}
			if (other.Sort != 0)
			{
				Sort = other.Sort;
			}
			money_.Add((IEnumerable<int>)other.money_);
			if (other.SortRule != 0)
			{
				SortRule = other.SortRule;
			}
			if (other.PayShopTabTogContent.Length != 0)
			{
				PayShopTabTogContent = other.PayShopTabTogContent;
			}
			if (other.EnableServerRedDot)
			{
				EnableServerRedDot = other.EnableServerRedDot;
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
			case 18u:
				items_.AddEntriesFrom(ref input, _repeated_items_codec);
				break;
			case 24u:
				UpdateTime = input.ReadInt64();
				break;
			case 32u:
				LastUpdateTime = input.ReadInt64();
				break;
			case 40u:
				ShopTabViewType = input.ReadInt32();
				break;
			case 48u:
				DynamicTabId = input.ReadInt32();
				break;
			case 56u:
				Sort = input.ReadInt32();
				break;
			case 64u:
			case 66u:
				money_.AddEntriesFrom(ref input, _repeated_money_codec);
				break;
			case 72u:
				SortRule = input.ReadInt32();
				break;
			case 82u:
				PayShopTabTogContent = input.ReadString();
				break;
			case 88u:
				EnableServerRedDot = input.ReadBool();
				break;
			}
		}
	}
}
