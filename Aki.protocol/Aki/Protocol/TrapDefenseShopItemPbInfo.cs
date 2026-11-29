using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefenseShopItemPbInfo : IMessage<TrapDefenseShopItemPbInfo>, IMessage, IEquatable<TrapDefenseShopItemPbInfo>, IDeepCloneable<TrapDefenseShopItemPbInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ItemConfigIdFieldNumber = 1;

	private int itemConfigId_;

	public const int StockCountFieldNumber = 2;

	private int stockCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemConfigId
	{
		get
		{
			return itemConfigId_;
		}
		set
		{
			itemConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StockCount
	{
		get
		{
			return stockCount_;
		}
		set
		{
			stockCount_ = value;
		}
	}

	public static TrapDefenseShopItemPbInfo Create()
	{
		return new TrapDefenseShopItemPbInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopItemPbInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopItemPbInfo(TrapDefenseShopItemPbInfo other)
		: this()
	{
		itemConfigId_ = other.itemConfigId_;
		stockCount_ = other.stockCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseShopItemPbInfo Clone()
	{
		return new TrapDefenseShopItemPbInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseShopItemPbInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseShopItemPbInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemConfigId != other.ItemConfigId)
		{
			return false;
		}
		if (StockCount != other.StockCount)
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
		if (ItemConfigId != 0)
		{
			num ^= ItemConfigId.GetHashCode();
		}
		if (StockCount != 0)
		{
			num ^= StockCount.GetHashCode();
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
		if (ItemConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ItemConfigId);
		}
		if (StockCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(StockCount);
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
		if (ItemConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemConfigId);
		}
		if (StockCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StockCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseShopItemPbInfo other)
	{
		if (other != null)
		{
			if (other.ItemConfigId != 0)
			{
				ItemConfigId = other.ItemConfigId;
			}
			if (other.StockCount != 0)
			{
				StockCount = other.StockCount;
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
				ItemConfigId = input.ReadInt32();
				break;
			case 16u:
				StockCount = input.ReadInt32();
				break;
			}
		}
	}
}
