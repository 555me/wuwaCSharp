using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BatchReplaceItem : IMessage<BatchReplaceItem>, IMessage, IEquatable<BatchReplaceItem>, IDeepCloneable<BatchReplaceItem>, IBufferMessage
{
	private static readonly MessageParser<BatchReplaceItem> _parser = new MessageParser<BatchReplaceItem>((Func<BatchReplaceItem>)(() => new BatchReplaceItem()));

	private UnknownFieldSet _unknownFields;

	public const int TargetReplaceItemIdFieldNumber = 1;

	private int targetReplaceItemId_;

	public const int TargetNumFieldNumber = 2;

	private int targetNum_;

	public const int ConsumeItemsFieldNumber = 3;

	private static readonly Codec<int, int> _map_consumeItems_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 26u);

	private readonly MapField<int, int> consumeItems_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BatchReplaceItem> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetReplaceItemId
	{
		get
		{
			return targetReplaceItemId_;
		}
		set
		{
			targetReplaceItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetNum
	{
		get
		{
			return targetNum_;
		}
		set
		{
			targetNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> ConsumeItems => consumeItems_;

	public static BatchReplaceItem Create()
	{
		return new BatchReplaceItem();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BatchReplaceItem()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BatchReplaceItem(BatchReplaceItem other)
		: this()
	{
		targetReplaceItemId_ = other.targetReplaceItemId_;
		targetNum_ = other.targetNum_;
		consumeItems_ = other.consumeItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BatchReplaceItem Clone()
	{
		return new BatchReplaceItem(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BatchReplaceItem);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BatchReplaceItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetReplaceItemId != other.TargetReplaceItemId)
		{
			return false;
		}
		if (TargetNum != other.TargetNum)
		{
			return false;
		}
		if (!ConsumeItems.Equals(other.ConsumeItems))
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
		if (TargetReplaceItemId != 0)
		{
			num ^= TargetReplaceItemId.GetHashCode();
		}
		if (TargetNum != 0)
		{
			num ^= TargetNum.GetHashCode();
		}
		num ^= ((object)ConsumeItems).GetHashCode();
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
		if (TargetReplaceItemId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TargetReplaceItemId);
		}
		if (TargetNum != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TargetNum);
		}
		consumeItems_.WriteTo(ref output, _map_consumeItems_codec);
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
		if (TargetReplaceItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetReplaceItemId);
		}
		if (TargetNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetNum);
		}
		num += consumeItems_.CalculateSize(_map_consumeItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BatchReplaceItem other)
	{
		if (other != null)
		{
			if (other.TargetReplaceItemId != 0)
			{
				TargetReplaceItemId = other.TargetReplaceItemId;
			}
			if (other.TargetNum != 0)
			{
				TargetNum = other.TargetNum;
			}
			consumeItems_.MergeFrom((IDictionary<int, int>)other.consumeItems_);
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
				TargetReplaceItemId = input.ReadInt32();
				break;
			case 16u:
				TargetNum = input.ReadInt32();
				break;
			case 26u:
				consumeItems_.AddEntriesFrom(ref input, _map_consumeItems_codec);
				break;
			}
		}
	}
}
