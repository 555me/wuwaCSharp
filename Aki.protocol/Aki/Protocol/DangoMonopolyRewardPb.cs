using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoMonopolyRewardPb : IMessage<DangoMonopolyRewardPb>, IMessage, IEquatable<DangoMonopolyRewardPb>, IDeepCloneable<DangoMonopolyRewardPb>, IBufferMessage
{
	private static readonly MessageParser<DangoMonopolyRewardPb> _parser = new MessageParser<DangoMonopolyRewardPb>((Func<DangoMonopolyRewardPb>)(() => new DangoMonopolyRewardPb()));

	private UnknownFieldSet _unknownFields;

	public const int ItemIdFieldNumber = 1;

	private int itemId_;

	public const int ItemNumFieldNumber = 2;

	private int itemNum_;

	public const int MultipleFieldNumber = 3;

	private int multiple_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DangoMonopolyRewardPb> Parser => _parser;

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
	public int Multiple
	{
		get
		{
			return multiple_;
		}
		set
		{
			multiple_ = value;
		}
	}

	public static DangoMonopolyRewardPb Create()
	{
		return new DangoMonopolyRewardPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyRewardPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyRewardPb(DangoMonopolyRewardPb other)
		: this()
	{
		itemId_ = other.itemId_;
		itemNum_ = other.itemNum_;
		multiple_ = other.multiple_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyRewardPb Clone()
	{
		return new DangoMonopolyRewardPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoMonopolyRewardPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoMonopolyRewardPb other)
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
		if (ItemNum != other.ItemNum)
		{
			return false;
		}
		if (Multiple != other.Multiple)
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
		if (ItemNum != 0)
		{
			num ^= ItemNum.GetHashCode();
		}
		if (Multiple != 0)
		{
			num ^= Multiple.GetHashCode();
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
		if (ItemNum != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ItemNum);
		}
		if (Multiple != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Multiple);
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
		if (ItemNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemNum);
		}
		if (Multiple != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Multiple);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoMonopolyRewardPb other)
	{
		if (other != null)
		{
			if (other.ItemId != 0)
			{
				ItemId = other.ItemId;
			}
			if (other.ItemNum != 0)
			{
				ItemNum = other.ItemNum;
			}
			if (other.Multiple != 0)
			{
				Multiple = other.Multiple;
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
			case 16u:
				ItemNum = input.ReadInt32();
				break;
			case 24u:
				Multiple = input.ReadInt32();
				break;
			}
		}
	}
}
