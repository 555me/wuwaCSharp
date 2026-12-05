using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlItemGiveCoinInfo : IMessage<DangoBrawlItemGiveCoinInfo>, IMessage, IEquatable<DangoBrawlItemGiveCoinInfo>, IDeepCloneable<DangoBrawlItemGiveCoinInfo>, IBufferMessage
{
	private static readonly MessageParser<DangoBrawlItemGiveCoinInfo> _parser = new MessageParser<DangoBrawlItemGiveCoinInfo>((Func<DangoBrawlItemGiveCoinInfo>)(() => new DangoBrawlItemGiveCoinInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ItemUIdFieldNumber = 1;

	private int itemUId_;

	public const int DeltaFieldNumber = 2;

	private int delta_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DangoBrawlItemGiveCoinInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ItemUId
	{
		get
		{
			return itemUId_;
		}
		set
		{
			itemUId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Delta
	{
		get
		{
			return delta_;
		}
		set
		{
			delta_ = value;
		}
	}

	public static DangoBrawlItemGiveCoinInfo Create()
	{
		return new DangoBrawlItemGiveCoinInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlItemGiveCoinInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlItemGiveCoinInfo(DangoBrawlItemGiveCoinInfo other)
		: this()
	{
		itemUId_ = other.itemUId_;
		delta_ = other.delta_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlItemGiveCoinInfo Clone()
	{
		return new DangoBrawlItemGiveCoinInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlItemGiveCoinInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlItemGiveCoinInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ItemUId != other.ItemUId)
		{
			return false;
		}
		if (Delta != other.Delta)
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
		if (ItemUId != 0)
		{
			num ^= ItemUId.GetHashCode();
		}
		if (Delta != 0)
		{
			num ^= Delta.GetHashCode();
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
		if (ItemUId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ItemUId);
		}
		if (Delta != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Delta);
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
		if (ItemUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ItemUId);
		}
		if (Delta != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Delta);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlItemGiveCoinInfo other)
	{
		if (other != null)
		{
			if (other.ItemUId != 0)
			{
				ItemUId = other.ItemUId;
			}
			if (other.Delta != 0)
			{
				Delta = other.Delta;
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
				ItemUId = input.ReadInt32();
				break;
			case 16u:
				Delta = input.ReadInt32();
				break;
			}
		}
	}
}
