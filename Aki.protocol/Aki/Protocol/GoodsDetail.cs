using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class GoodsDetail : IMessage<GoodsDetail>, IMessage, IEquatable<GoodsDetail>, IDeepCloneable<GoodsDetail>, IBufferMessage
{
	private static readonly MessageParser<GoodsDetail> _parser = new MessageParser<GoodsDetail>((Func<GoodsDetail>)(() => new GoodsDetail()));

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int index_;

	public const int IsLockFieldNumber = 2;

	private bool isLock_;

	public const int IsNewFieldNumber = 3;

	private bool isNew_;

	public const int IsSellFieldNumber = 4;

	private bool isSell_;

	public const int SourcePriceFieldNumber = 5;

	private int sourcePrice_;

	public const int CurPriceFieldNumber = 6;

	private int curPrice_;

	public const int ItemIdFieldNumber = 7;

	private int itemId_;

	public const int SurvivorsGainDataFieldNumber = 8;

	private SurvivorsGainData survivorsGainData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GoodsDetail> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public bool IsLock
	{
		get
		{
			return isLock_;
		}
		set
		{
			isLock_ = value;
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
	public SurvivorsGainData SurvivorsGainData
	{
		get
		{
			return survivorsGainData_;
		}
		set
		{
			survivorsGainData_ = value;
		}
	}

	public static GoodsDetail Create()
	{
		return new GoodsDetail();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GoodsDetail()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GoodsDetail(GoodsDetail other)
		: this()
	{
		index_ = other.index_;
		isLock_ = other.isLock_;
		isNew_ = other.isNew_;
		isSell_ = other.isSell_;
		sourcePrice_ = other.sourcePrice_;
		curPrice_ = other.curPrice_;
		itemId_ = other.itemId_;
		survivorsGainData_ = ((other.survivorsGainData_ != null) ? other.survivorsGainData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GoodsDetail Clone()
	{
		return new GoodsDetail(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as GoodsDetail);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GoodsDetail other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (IsLock != other.IsLock)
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
		if (!object.Equals(SurvivorsGainData, other.SurvivorsGainData))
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
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (IsLock)
		{
			num ^= IsLock.GetHashCode();
		}
		if (IsNew)
		{
			num ^= IsNew.GetHashCode();
		}
		if (IsSell)
		{
			num ^= IsSell.GetHashCode();
		}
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
		if (survivorsGainData_ != null)
		{
			num ^= SurvivorsGainData.GetHashCode();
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
		if (Index != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Index);
		}
		if (IsLock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsLock);
		}
		if (IsNew)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsNew);
		}
		if (IsSell)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsSell);
		}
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
		if (survivorsGainData_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)SurvivorsGainData);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (IsLock)
		{
			num += 2;
		}
		if (IsNew)
		{
			num += 2;
		}
		if (IsSell)
		{
			num += 2;
		}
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
		if (survivorsGainData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SurvivorsGainData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GoodsDetail other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Index != 0)
		{
			Index = other.Index;
		}
		if (other.IsLock)
		{
			IsLock = other.IsLock;
		}
		if (other.IsNew)
		{
			IsNew = other.IsNew;
		}
		if (other.IsSell)
		{
			IsSell = other.IsSell;
		}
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
		if (other.survivorsGainData_ != null)
		{
			if (survivorsGainData_ == null)
			{
				SurvivorsGainData = new SurvivorsGainData();
			}
			SurvivorsGainData.MergeFrom(other.SurvivorsGainData);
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
				Index = input.ReadInt32();
				break;
			case 16u:
				IsLock = input.ReadBool();
				break;
			case 24u:
				IsNew = input.ReadBool();
				break;
			case 32u:
				IsSell = input.ReadBool();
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
			case 66u:
				if (survivorsGainData_ == null)
				{
					SurvivorsGainData = new SurvivorsGainData();
				}
				input.ReadMessage((IMessage)(object)SurvivorsGainData);
				break;
			}
		}
	}
}
