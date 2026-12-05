using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FloroRanchPlayShopBuyRequest)]
public sealed class FloroRanchPlayShopBuyRequest : IMessage<FloroRanchPlayShopBuyRequest>, IMessage, IEquatable<FloroRanchPlayShopBuyRequest>, IDeepCloneable<FloroRanchPlayShopBuyRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 8;

	private int activityId_;

	public const int SubInsIdFieldNumber = 11;

	private int subInsId_;

	public const int TypeFieldNumber = 13;

	private FloroRanchShopItemType type_;

	public const int BuyIdFieldNumber = 4;

	private int buyId_;

	public const int IncIdFieldNumber = 1;

	private int incId_;

	public const int ItemIncIdFieldNumber = 9;

	private int itemIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int SubInsId
	{
		get
		{
			return subInsId_;
		}
		set
		{
			subInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchShopItemType Type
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
	public int BuyId
	{
		get
		{
			return buyId_;
		}
		set
		{
			buyId_ = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemIncId
	{
		get
		{
			return itemIncId_;
		}
		set
		{
			itemIncId_ = value;
		}
	}

	public static FloroRanchPlayShopBuyRequest Create()
	{
		return new FloroRanchPlayShopBuyRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayShopBuyRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayShopBuyRequest(FloroRanchPlayShopBuyRequest other)
		: this()
	{
		activityId_ = other.activityId_;
		subInsId_ = other.subInsId_;
		type_ = other.type_;
		buyId_ = other.buyId_;
		incId_ = other.incId_;
		itemIncId_ = other.itemIncId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayShopBuyRequest Clone()
	{
		return new FloroRanchPlayShopBuyRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchPlayShopBuyRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchPlayShopBuyRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (SubInsId != other.SubInsId)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (BuyId != other.BuyId)
		{
			return false;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (ItemIncId != other.ItemIncId)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (SubInsId != 0)
		{
			num ^= SubInsId.GetHashCode();
		}
		if (Type != FloroRanchShopItemType.Card)
		{
			num ^= Type.GetHashCode();
		}
		if (BuyId != 0)
		{
			num ^= BuyId.GetHashCode();
		}
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (ItemIncId != 0)
		{
			num ^= ItemIncId.GetHashCode();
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
		if (IncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(IncId);
		}
		if (BuyId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(BuyId);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(ActivityId);
		}
		if (ItemIncId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(ItemIncId);
		}
		if (SubInsId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(SubInsId);
		}
		if (Type != FloroRanchShopItemType.Card)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)Type);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (SubInsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SubInsId);
		}
		if (Type != FloroRanchShopItemType.Card)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (BuyId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BuyId);
		}
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (ItemIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemIncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchPlayShopBuyRequest other)
	{
		if (other != null)
		{
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
			}
			if (other.SubInsId != 0)
			{
				SubInsId = other.SubInsId;
			}
			if (other.Type != FloroRanchShopItemType.Card)
			{
				Type = other.Type;
			}
			if (other.BuyId != 0)
			{
				BuyId = other.BuyId;
			}
			if (other.IncId != 0)
			{
				IncId = other.IncId;
			}
			if (other.ItemIncId != 0)
			{
				ItemIncId = other.ItemIncId;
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
				IncId = input.ReadInt32();
				break;
			case 32u:
				BuyId = input.ReadInt32();
				break;
			case 64u:
				ActivityId = input.ReadInt32();
				break;
			case 72u:
				ItemIncId = input.ReadInt32();
				break;
			case 88u:
				SubInsId = input.ReadInt32();
				break;
			case 104u:
				Type = (FloroRanchShopItemType)input.ReadEnum();
				break;
			}
		}
	}
}
