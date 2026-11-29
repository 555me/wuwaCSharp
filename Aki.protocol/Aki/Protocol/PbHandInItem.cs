using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PbHandInItem : IMessage<PbHandInItem>, IMessage, IEquatable<PbHandInItem>, IDeepCloneable<PbHandInItem>, IBufferMessage
{
	private static readonly MessageParser<PbHandInItem> _parser = new MessageParser<PbHandInItem>((Func<PbHandInItem>)(() => new PbHandInItem()));

	private UnknownFieldSet _unknownFields;

	public const int HandItemInfoFieldNumber = 1;

	private static readonly FieldCodec<PbHandInItemInfo> _repeated_handItemInfo_codec = FieldCodec.ForMessage<PbHandInItemInfo>(10u, PbHandInItemInfo.Parser);

	private readonly RepeatedField<PbHandInItemInfo> handItemInfo_ = new RepeatedField<PbHandInItemInfo>();

	public const int CountFieldNumber = 2;

	private int count_;

	public const int PbHandInItemTypeFieldNumber = 3;

	private PbHandInItemType pbHandInItemType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PbHandInItem> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PbHandInItemInfo> HandItemInfo => handItemInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Count
	{
		get
		{
			return count_;
		}
		set
		{
			count_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbHandInItemType PbHandInItemType
	{
		get
		{
			return pbHandInItemType_;
		}
		set
		{
			pbHandInItemType_ = value;
		}
	}

	public static PbHandInItem Create()
	{
		return new PbHandInItem();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbHandInItem()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbHandInItem(PbHandInItem other)
		: this()
	{
		handItemInfo_ = other.handItemInfo_.Clone();
		count_ = other.count_;
		pbHandInItemType_ = other.pbHandInItemType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PbHandInItem Clone()
	{
		return new PbHandInItem(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PbHandInItem);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PbHandInItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!handItemInfo_.Equals(other.handItemInfo_))
		{
			return false;
		}
		if (Count != other.Count)
		{
			return false;
		}
		if (PbHandInItemType != other.PbHandInItemType)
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
		num ^= ((object)handItemInfo_).GetHashCode();
		if (Count != 0)
		{
			num ^= Count.GetHashCode();
		}
		if (PbHandInItemType != PbHandInItemType.ItemIds)
		{
			num ^= PbHandInItemType.GetHashCode();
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
		handItemInfo_.WriteTo(ref output, _repeated_handItemInfo_codec);
		if (Count != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Count);
		}
		if (PbHandInItemType != PbHandInItemType.ItemIds)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)PbHandInItemType);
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
		num += handItemInfo_.CalculateSize(_repeated_handItemInfo_codec);
		if (Count != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Count);
		}
		if (PbHandInItemType != PbHandInItemType.ItemIds)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)PbHandInItemType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PbHandInItem other)
	{
		if (other != null)
		{
			handItemInfo_.Add((IEnumerable<PbHandInItemInfo>)other.handItemInfo_);
			if (other.Count != 0)
			{
				Count = other.Count;
			}
			if (other.PbHandInItemType != PbHandInItemType.ItemIds)
			{
				PbHandInItemType = other.PbHandInItemType;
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
			case 10u:
				handItemInfo_.AddEntriesFrom(ref input, _repeated_handItemInfo_codec);
				break;
			case 16u:
				Count = input.ReadInt32();
				break;
			case 24u:
				PbHandInItemType = (PbHandInItemType)input.ReadEnum();
				break;
			}
		}
	}
}
