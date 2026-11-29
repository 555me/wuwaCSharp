using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ShopItemInfoNew : IMessage<ShopItemInfoNew>, IMessage, IEquatable<ShopItemInfoNew>, IDeepCloneable<ShopItemInfoNew>, IBufferMessage
{
	private static readonly MessageParser<ShopItemInfoNew> _parser = new MessageParser<ShopItemInfoNew>((Func<ShopItemInfoNew>)(() => new ShopItemInfoNew()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int BoughtCountFieldNumber = 2;

	private int boughtCount_;

	public const int LockFieldNumber = 3;

	private bool lock_;

	public const int ItemIdFieldNumber = 4;

	private int itemId_;

	public const int ItemNumFieldNumber = 5;

	private int itemNum_;

	public const int CondTextFieldNumber = 6;

	private string condText_ = "";

	public const int MoneyListFieldNumber = 7;

	private static readonly FieldCodec<ShoppMoneyInfo> _repeated_moneyList_codec = FieldCodec.ForMessage<ShoppMoneyInfo>(58u, ShoppMoneyInfo.Parser);

	private readonly RepeatedField<ShoppMoneyInfo> moneyList_ = new RepeatedField<ShoppMoneyInfo>();

	public const int BeginTimeFieldNumber = 8;

	private uint beginTime_;

	public const int EndTimeFieldNumber = 9;

	private uint endTime_;

	public const int LimitNumFieldNumber = 10;

	private int limitNum_;

	public const int OriginalMoneyListFieldNumber = 11;

	private static readonly FieldCodec<ShoppMoneyInfo> _repeated_originalMoneyList_codec = FieldCodec.ForMessage<ShoppMoneyInfo>(90u, ShoppMoneyInfo.Parser);

	private readonly RepeatedField<ShoppMoneyInfo> originalMoneyList_ = new RepeatedField<ShoppMoneyInfo>();

	public const int LabelFieldNumber = 12;

	private string label_ = "";

	public const int SwitchTextFieldNumber = 13;

	private string switchText_ = "";

	public const int PurchaseTextFieldNumber = 14;

	private string purchaseText_ = "";

	public const int UnlockConditionIdFieldNumber = 15;

	private int unlockConditionId_;

	public const int SortIndexFieldNumber = 16;

	private int sortIndex_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ShopItemInfoNew> Parser => _parser;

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
	public bool Lock
	{
		get
		{
			return lock_;
		}
		set
		{
			lock_ = value;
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
	public int ItemNum
	{
		get
		{
			return itemNum_;
		}
		set
		{
			itemNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string CondText
	{
		get
		{
			return condText_;
		}
		set
		{
			condText_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ShoppMoneyInfo> MoneyList => moneyList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BeginTime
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
	public uint EndTime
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
	public int LimitNum
	{
		get
		{
			return limitNum_;
		}
		set
		{
			limitNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ShoppMoneyInfo> OriginalMoneyList => originalMoneyList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Label
	{
		get
		{
			return label_;
		}
		set
		{
			label_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SwitchText
	{
		get
		{
			return switchText_;
		}
		set
		{
			switchText_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PurchaseText
	{
		get
		{
			return purchaseText_;
		}
		set
		{
			purchaseText_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnlockConditionId
	{
		get
		{
			return unlockConditionId_;
		}
		set
		{
			unlockConditionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SortIndex
	{
		get
		{
			return sortIndex_;
		}
		set
		{
			sortIndex_ = value;
		}
	}

	public static ShopItemInfoNew Create()
	{
		return new ShopItemInfoNew();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShopItemInfoNew()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShopItemInfoNew(ShopItemInfoNew other)
		: this()
	{
		id_ = other.id_;
		boughtCount_ = other.boughtCount_;
		lock_ = other.lock_;
		itemId_ = other.itemId_;
		itemNum_ = other.itemNum_;
		condText_ = other.condText_;
		moneyList_ = other.moneyList_.Clone();
		beginTime_ = other.beginTime_;
		endTime_ = other.endTime_;
		limitNum_ = other.limitNum_;
		originalMoneyList_ = other.originalMoneyList_.Clone();
		label_ = other.label_;
		switchText_ = other.switchText_;
		purchaseText_ = other.purchaseText_;
		unlockConditionId_ = other.unlockConditionId_;
		sortIndex_ = other.sortIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShopItemInfoNew Clone()
	{
		return new ShopItemInfoNew(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShopItemInfoNew);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShopItemInfoNew other)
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
		if (BoughtCount != other.BoughtCount)
		{
			return false;
		}
		if (Lock != other.Lock)
		{
			return false;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (ItemNum != other.ItemNum)
		{
			return false;
		}
		if (CondText != other.CondText)
		{
			return false;
		}
		if (!moneyList_.Equals(other.moneyList_))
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
		if (LimitNum != other.LimitNum)
		{
			return false;
		}
		if (!originalMoneyList_.Equals(other.originalMoneyList_))
		{
			return false;
		}
		if (Label != other.Label)
		{
			return false;
		}
		if (SwitchText != other.SwitchText)
		{
			return false;
		}
		if (PurchaseText != other.PurchaseText)
		{
			return false;
		}
		if (UnlockConditionId != other.UnlockConditionId)
		{
			return false;
		}
		if (SortIndex != other.SortIndex)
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
		if (BoughtCount != 0)
		{
			num ^= BoughtCount.GetHashCode();
		}
		if (Lock)
		{
			num ^= Lock.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (ItemNum != 0)
		{
			num ^= ItemNum.GetHashCode();
		}
		if (CondText.Length != 0)
		{
			num ^= CondText.GetHashCode();
		}
		num ^= ((object)moneyList_).GetHashCode();
		if (BeginTime != 0)
		{
			num ^= BeginTime.GetHashCode();
		}
		if (EndTime != 0)
		{
			num ^= EndTime.GetHashCode();
		}
		if (LimitNum != 0)
		{
			num ^= LimitNum.GetHashCode();
		}
		num ^= ((object)originalMoneyList_).GetHashCode();
		if (Label.Length != 0)
		{
			num ^= Label.GetHashCode();
		}
		if (SwitchText.Length != 0)
		{
			num ^= SwitchText.GetHashCode();
		}
		if (PurchaseText.Length != 0)
		{
			num ^= PurchaseText.GetHashCode();
		}
		if (UnlockConditionId != 0)
		{
			num ^= UnlockConditionId.GetHashCode();
		}
		if (SortIndex != 0)
		{
			num ^= SortIndex.GetHashCode();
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
		if (BoughtCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(BoughtCount);
		}
		if (Lock)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(Lock);
		}
		if (ItemId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ItemId);
		}
		if (ItemNum != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ItemNum);
		}
		if (CondText.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(CondText);
		}
		moneyList_.WriteTo(ref output, _repeated_moneyList_codec);
		if (BeginTime != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteUInt32(BeginTime);
		}
		if (EndTime != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteUInt32(EndTime);
		}
		if (LimitNum != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(LimitNum);
		}
		originalMoneyList_.WriteTo(ref output, _repeated_originalMoneyList_codec);
		if (Label.Length != 0)
		{
			output.WriteRawTag((byte)98);
			output.WriteString(Label);
		}
		if (SwitchText.Length != 0)
		{
			output.WriteRawTag((byte)106);
			output.WriteString(SwitchText);
		}
		if (PurchaseText.Length != 0)
		{
			output.WriteRawTag((byte)114);
			output.WriteString(PurchaseText);
		}
		if (UnlockConditionId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(UnlockConditionId);
		}
		if (SortIndex != 0)
		{
			output.WriteRawTag((byte)128, (byte)1);
			output.WriteInt32(SortIndex);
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
		if (BoughtCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BoughtCount);
		}
		if (Lock)
		{
			num += 2;
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (ItemNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemNum);
		}
		if (CondText.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CondText);
		}
		num += moneyList_.CalculateSize(_repeated_moneyList_codec);
		if (BeginTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BeginTime);
		}
		if (EndTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EndTime);
		}
		if (LimitNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LimitNum);
		}
		num += originalMoneyList_.CalculateSize(_repeated_originalMoneyList_codec);
		if (Label.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Label);
		}
		if (SwitchText.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SwitchText);
		}
		if (PurchaseText.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PurchaseText);
		}
		if (UnlockConditionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockConditionId);
		}
		if (SortIndex != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(SortIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShopItemInfoNew other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.BoughtCount != 0)
			{
				BoughtCount = other.BoughtCount;
			}
			if (other.Lock)
			{
				Lock = other.Lock;
			}
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.ItemNum != 0)
			{
				ItemNum = other.ItemNum;
			}
			if (other.CondText.Length != 0)
			{
				CondText = other.CondText;
			}
			moneyList_.Add((IEnumerable<ShoppMoneyInfo>)other.moneyList_);
			if (other.BeginTime != 0)
			{
				BeginTime = other.BeginTime;
			}
			if (other.EndTime != 0)
			{
				EndTime = other.EndTime;
			}
			if (other.LimitNum != 0)
			{
				LimitNum = other.LimitNum;
			}
			originalMoneyList_.Add((IEnumerable<ShoppMoneyInfo>)other.originalMoneyList_);
			if (other.Label.Length != 0)
			{
				Label = other.Label;
			}
			if (other.SwitchText.Length != 0)
			{
				SwitchText = other.SwitchText;
			}
			if (other.PurchaseText.Length != 0)
			{
				PurchaseText = other.PurchaseText;
			}
			if (other.UnlockConditionId != 0)
			{
				UnlockConditionId = other.UnlockConditionId;
			}
			if (other.SortIndex != 0)
			{
				SortIndex = other.SortIndex;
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
				BoughtCount = input.ReadInt32();
				break;
			case 24u:
				Lock = input.ReadBool();
				break;
			case 32u:
				ItemId = input.ReadInt32();
				break;
			case 40u:
				ItemNum = input.ReadInt32();
				break;
			case 50u:
				CondText = input.ReadString();
				break;
			case 58u:
				moneyList_.AddEntriesFrom(ref input, _repeated_moneyList_codec);
				break;
			case 64u:
				BeginTime = input.ReadUInt32();
				break;
			case 72u:
				EndTime = input.ReadUInt32();
				break;
			case 80u:
				LimitNum = input.ReadInt32();
				break;
			case 90u:
				originalMoneyList_.AddEntriesFrom(ref input, _repeated_originalMoneyList_codec);
				break;
			case 98u:
				Label = input.ReadString();
				break;
			case 106u:
				SwitchText = input.ReadString();
				break;
			case 114u:
				PurchaseText = input.ReadString();
				break;
			case 120u:
				UnlockConditionId = input.ReadInt32();
				break;
			case 128u:
				SortIndex = input.ReadInt32();
				break;
			}
		}
	}
}
