using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ItemDeltaPb : IMessage<ItemDeltaPb>, IMessage, IEquatable<ItemDeltaPb>, IDeepCloneable<ItemDeltaPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int itemId_;

	public const int ItemCostFieldNumber = 3;

	private int itemCost_;

	public const int ItemAddFieldNumber = 4;

	private int itemAdd_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int ItemCost
	{
		get
		{
			return itemCost_;
		}
		set
		{
			itemCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemAdd
	{
		get
		{
			return itemAdd_;
		}
		set
		{
			itemAdd_ = value;
		}
	}

	public static ItemDeltaPb Create()
	{
		return new ItemDeltaPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemDeltaPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemDeltaPb(ItemDeltaPb other)
		: this()
	{
		itemId_ = other.itemId_;
		itemCost_ = other.itemCost_;
		itemAdd_ = other.itemAdd_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ItemDeltaPb Clone()
	{
		return new ItemDeltaPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ItemDeltaPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ItemDeltaPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemId != other.ItemId)
		{
			return false;
		}
		if (ItemCost != other.ItemCost)
		{
			return false;
		}
		if (ItemAdd != other.ItemAdd)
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
		if (ItemId != 0)
		{
			num ^= ItemId.GetHashCode();
		}
		if (ItemCost != 0)
		{
			num ^= ItemCost.GetHashCode();
		}
		if (ItemAdd != 0)
		{
			num ^= ItemAdd.GetHashCode();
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
		if (ItemId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ItemId);
		}
		if (ItemCost != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ItemCost);
		}
		if (ItemAdd != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ItemAdd);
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
		if (ItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemId);
		}
		if (ItemCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemCost);
		}
		if (ItemAdd != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemAdd);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ItemDeltaPb other)
	{
		if (other != null)
		{
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.ItemCost != 0)
			{
				ItemCost = other.ItemCost;
			}
			if (other.ItemAdd != 0)
			{
				ItemAdd = other.ItemAdd;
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
				ItemId = input.ReadInt32();
				break;
			case 24u:
				ItemCost = input.ReadInt32();
				break;
			case 32u:
				ItemAdd = input.ReadInt32();
				break;
			}
		}
	}
}
