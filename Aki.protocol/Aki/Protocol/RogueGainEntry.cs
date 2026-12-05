using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueGainEntry : IMessage<RogueGainEntry>, IMessage, IEquatable<RogueGainEntry>, IDeepCloneable<RogueGainEntry>, IBufferMessage
{
	private static readonly MessageParser<RogueGainEntry> _parser = new MessageParser<RogueGainEntry>((Func<RogueGainEntry>)(() => new RogueGainEntry()));

	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int TypeFieldNumber = 1;

	private RoguelikeGainDataType type_;

	public const int IndexFieldNumber = 2;

	private int index_;

	public const int ConfigIdFieldNumber = 3;

	private int configId_;

	public const int ElementDictFieldNumber = 4;

	private static readonly Codec<int, int> _map_elementDict_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 34u);

	private readonly MapField<int, int> elementDict_ = new MapField<int, int>();

	public const int AffixEntryListFieldNumber = 5;

	private static readonly FieldCodec<AffixEntry> _repeated_affixEntryList_codec = FieldCodec.ForMessage<AffixEntry>(42u, AffixEntry.Parser);

	private readonly RepeatedField<AffixEntry> affixEntryList_ = new RepeatedField<AffixEntry>();

	public const int DiscountInfoFieldNumber = 6;

	private DiscountInfo discountInfo_;

	public const int IsSellFieldNumber = 7;

	private static readonly bool IsSellDefaultValue = false;

	private bool isSell_;

	public const int IsSelectFieldNumber = 8;

	private bool isSelect_;

	public const int IsNewFieldNumber = 9;

	private bool isNew_;

	public const int CostFieldNumber = 10;

	private int cost_;

	public const int RestCountFieldNumber = 11;

	private int restCount_;

	public const int IsValidFieldNumber = 12;

	private bool isValid_;

	public const int IncIdFieldNumber = 13;

	private int incId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RogueGainEntry> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeGainDataType Type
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
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> ElementDict => elementDict_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AffixEntry> AffixEntryList => affixEntryList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiscountInfo DiscountInfo
	{
		get
		{
			return discountInfo_;
		}
		set
		{
			discountInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSell
	{
		get
		{
			if ((_hasBits0 & 1) != 0)
			{
				return isSell_;
			}
			return IsSellDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			isSell_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasIsSell => (_hasBits0 & 1) != 0;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSelect
	{
		get
		{
			return isSelect_;
		}
		set
		{
			isSelect_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNew
	{
		get
		{
			return isNew_;
		}
		set
		{
			isNew_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Cost
	{
		get
		{
			return cost_;
		}
		set
		{
			cost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RestCount
	{
		get
		{
			return restCount_;
		}
		set
		{
			restCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsValid
	{
		get
		{
			return isValid_;
		}
		set
		{
			isValid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	public static RogueGainEntry Create()
	{
		return new RogueGainEntry();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueGainEntry()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueGainEntry(RogueGainEntry other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		type_ = other.type_;
		index_ = other.index_;
		configId_ = other.configId_;
		elementDict_ = other.elementDict_.Clone();
		affixEntryList_ = other.affixEntryList_.Clone();
		discountInfo_ = ((other.discountInfo_ != null) ? other.discountInfo_.Clone() : null);
		isSell_ = other.isSell_;
		isSelect_ = other.isSelect_;
		isNew_ = other.isNew_;
		cost_ = other.cost_;
		restCount_ = other.restCount_;
		isValid_ = other.isValid_;
		incId_ = other.incId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueGainEntry Clone()
	{
		return new RogueGainEntry(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearIsSell()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueGainEntry);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueGainEntry other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (!ElementDict.Equals(other.ElementDict))
		{
			return false;
		}
		if (!affixEntryList_.Equals(other.affixEntryList_))
		{
			return false;
		}
		if (!object.Equals(DiscountInfo, other.DiscountInfo))
		{
			return false;
		}
		if (IsSell != other.IsSell)
		{
			return false;
		}
		if (IsSelect != other.IsSelect)
		{
			return false;
		}
		if (IsNew != other.IsNew)
		{
			return false;
		}
		if (Cost != other.Cost)
		{
			return false;
		}
		if (RestCount != other.RestCount)
		{
			return false;
		}
		if (IsValid != other.IsValid)
		{
			return false;
		}
		if (IncId != other.IncId)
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
		if (Type != RoguelikeGainDataType.Unkonw)
		{
			num ^= Type.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		num ^= ((object)ElementDict).GetHashCode();
		num ^= ((object)affixEntryList_).GetHashCode();
		if (discountInfo_ != null)
		{
			num ^= DiscountInfo.GetHashCode();
		}
		if (HasIsSell)
		{
			num ^= IsSell.GetHashCode();
		}
		if (IsSelect)
		{
			num ^= IsSelect.GetHashCode();
		}
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
		}
		if (Cost != 0)
		{
			num ^= Cost.GetHashCode();
		}
		if (RestCount != 0)
		{
			num ^= RestCount.GetHashCode();
		}
		if (IsValid)
		{
			num ^= IsValid.GetHashCode();
		}
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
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
		if (Type != RoguelikeGainDataType.Unkonw)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Type);
		}
		if (Index != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Index);
		}
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ConfigId);
		}
		elementDict_.WriteTo(ref output, _map_elementDict_codec);
		affixEntryList_.WriteTo(ref output, _repeated_affixEntryList_codec);
		if (discountInfo_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)DiscountInfo);
		}
		if (HasIsSell)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(IsSell);
		}
		if (IsSelect)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsSelect);
		}
		if (IsNew)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsNew);
		}
		if (Cost != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(Cost);
		}
		if (RestCount != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(RestCount);
		}
		if (IsValid)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(IsValid);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(IncId);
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
		if (Type != RoguelikeGainDataType.Unkonw)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		num += elementDict_.CalculateSize(_map_elementDict_codec);
		num += affixEntryList_.CalculateSize(_repeated_affixEntryList_codec);
		if (discountInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DiscountInfo);
		}
		if (HasIsSell)
		{
			num += 2;
		}
		if (IsSelect)
		{
			num += 2;
		}
		if (IsNew)
		{
			num += 2;
		}
		if (Cost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Cost);
		}
		if (RestCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RestCount);
		}
		if (IsValid)
		{
			num += 2;
		}
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueGainEntry other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Type != RoguelikeGainDataType.Unkonw)
		{
			Type = other.Type;
		}
		if (other.Index != 0)
		{
			Index = other.Index;
		}
		if (other.ConfigId != 0)
		{
			ConfigId = other.ConfigId;
		}
		elementDict_.MergeFrom((IDictionary<int, int>)other.elementDict_);
		affixEntryList_.Add((IEnumerable<AffixEntry>)other.affixEntryList_);
		if (other.discountInfo_ != null)
		{
			if (discountInfo_ == null)
			{
				DiscountInfo = new DiscountInfo();
			}
			DiscountInfo.MergeFrom(other.DiscountInfo);
		}
		if (other.HasIsSell)
		{
			IsSell = other.IsSell;
		}
		if (other.IsSelect)
		{
			IsSelect = other.IsSelect;
		}
		if (other.IsNew)
		{
			IsNew = other.IsNew;
		}
		if (other.Cost != 0)
		{
			Cost = other.Cost;
		}
		if (other.RestCount != 0)
		{
			RestCount = other.RestCount;
		}
		if (other.IsValid)
		{
			IsValid = other.IsValid;
		}
		if (other.IncId != 0)
		{
			IncId = other.IncId;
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
				Type = (RoguelikeGainDataType)input.ReadEnum();
				break;
			case 16u:
				Index = input.ReadInt32();
				break;
			case 24u:
				ConfigId = input.ReadInt32();
				break;
			case 34u:
				elementDict_.AddEntriesFrom(ref input, _map_elementDict_codec);
				break;
			case 42u:
				affixEntryList_.AddEntriesFrom(ref input, _repeated_affixEntryList_codec);
				break;
			case 50u:
				if (discountInfo_ == null)
				{
					DiscountInfo = new DiscountInfo();
				}
				input.ReadMessage((IMessage)(object)DiscountInfo);
				break;
			case 56u:
				IsSell = input.ReadBool();
				break;
			case 64u:
				IsSelect = input.ReadBool();
				break;
			case 72u:
				IsNew = input.ReadBool();
				break;
			case 80u:
				Cost = input.ReadInt32();
				break;
			case 88u:
				RestCount = input.ReadInt32();
				break;
			case 96u:
				IsValid = input.ReadBool();
				break;
			case 104u:
				IncId = input.ReadInt32();
				break;
			}
		}
	}
}
