using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueResShopToken : IMessage<RogueResShopToken>, IMessage, IEquatable<RogueResShopToken>, IDeepCloneable<RogueResShopToken>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int configId_;

	public const int IsNewFieldNumber = 2;

	private bool isNew_;

	public const int IsSellFieldNumber = 3;

	private bool isSell_;

	public const int ElementUnitsFieldNumber = 4;

	private static readonly FieldCodec<ElementUnit> _repeated_elementUnits_codec = FieldCodec.ForMessage<ElementUnit>(34u, ElementUnit.Parser);

	private readonly RepeatedField<ElementUnit> elementUnits_ = new RepeatedField<ElementUnit>();

	public const int SourcePriceFieldNumber = 5;

	private int sourcePrice_;

	public const int CurPriceFieldNumber = 6;

	private int curPrice_;

	public const int ItemIdFieldNumber = 7;

	private int itemId_;

	public const int IndexFieldNumber = 8;

	private int index_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public bool IsSell
	{
		get
		{
			return isSell_;
		}
		set
		{
			isSell_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ElementUnit> ElementUnits => elementUnits_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SourcePrice
	{
		get
		{
			return sourcePrice_;
		}
		set
		{
			sourcePrice_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurPrice
	{
		get
		{
			return curPrice_;
		}
		set
		{
			curPrice_ = value;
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

	public static RogueResShopToken Create()
	{
		return new RogueResShopToken();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResShopToken()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResShopToken(RogueResShopToken other)
		: this()
	{
		configId_ = other.configId_;
		isNew_ = other.isNew_;
		isSell_ = other.isSell_;
		elementUnits_ = other.elementUnits_.Clone();
		sourcePrice_ = other.sourcePrice_;
		curPrice_ = other.curPrice_;
		itemId_ = other.itemId_;
		index_ = other.index_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResShopToken Clone()
	{
		return new RogueResShopToken(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResShopToken);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResShopToken other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (IsNew != other.IsNew)
		{
			return false;
		}
		if (IsSell != other.IsSell)
		{
			return false;
		}
		if (!elementUnits_.Equals(other.elementUnits_))
		{
			return false;
		}
		if (SourcePrice != other.SourcePrice)
		{
			return false;
		}
		if (CurPrice != other.CurPrice)
		{
			return false;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (Index != other.Index)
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
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
		}
		if (IsSell)
		{
			num ^= IsSell.GetHashCode();
		}
		num ^= ((object)elementUnits_).GetHashCode();
		if (SourcePrice != 0)
		{
			num ^= SourcePrice.GetHashCode();
		}
		if (CurPrice != 0)
		{
			num ^= CurPrice.GetHashCode();
		}
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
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
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConfigId);
		}
		if (IsNew)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsNew);
		}
		if (IsSell)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsSell);
		}
		elementUnits_.WriteTo(ref output, _repeated_elementUnits_codec);
		if (SourcePrice != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(SourcePrice);
		}
		if (CurPrice != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(CurPrice);
		}
		if (ItemId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ItemId);
		}
		if (Index != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(Index);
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
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (IsNew)
		{
			num += 2;
		}
		if (IsSell)
		{
			num += 2;
		}
		num += elementUnits_.CalculateSize(_repeated_elementUnits_codec);
		if (SourcePrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourcePrice);
		}
		if (CurPrice != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurPrice);
		}
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResShopToken other)
	{
		if (other != null)
		{
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
			}
			if (other.IsNew)
			{
				IsNew = other.IsNew;
			}
			if (other.IsSell)
			{
				IsSell = other.IsSell;
			}
			elementUnits_.Add((IEnumerable<ElementUnit>)other.elementUnits_);
			if (other.SourcePrice != 0)
			{
				SourcePrice = other.SourcePrice;
			}
			if (other.CurPrice != 0)
			{
				CurPrice = other.CurPrice;
			}
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.Index != 0)
			{
				Index = other.Index;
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
				ConfigId = input.ReadInt32();
				break;
			case 16u:
				IsNew = input.ReadBool();
				break;
			case 24u:
				IsSell = input.ReadBool();
				break;
			case 34u:
				elementUnits_.AddEntriesFrom(ref input, _repeated_elementUnits_codec);
				break;
			case 40u:
				SourcePrice = input.ReadInt32();
				break;
			case 48u:
				CurPrice = input.ReadInt32();
				break;
			case 56u:
				ItemId = input.ReadInt32();
				break;
			case 64u:
				Index = input.ReadInt32();
				break;
			}
		}
	}
}
