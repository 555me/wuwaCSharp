using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RecallItemBagRemoveNotify)]
public sealed class RecallItemBagRemoveNotify : IMessage<RecallItemBagRemoveNotify>, IMessage, IEquatable<RecallItemBagRemoveNotify>, IDeepCloneable<RecallItemBagRemoveNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RecallIdFieldNumber = 12;

	private int recallId_;

	public const int ItemIdsFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_itemIds_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> itemIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RecallId
	{
		get
		{
			return recallId_;
		}
		set
		{
			recallId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ItemIds => itemIds_;

	public static RecallItemBagRemoveNotify Create()
	{
		return new RecallItemBagRemoveNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallItemBagRemoveNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallItemBagRemoveNotify(RecallItemBagRemoveNotify other)
		: this()
	{
		recallId_ = other.recallId_;
		itemIds_ = other.itemIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallItemBagRemoveNotify Clone()
	{
		return new RecallItemBagRemoveNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RecallItemBagRemoveNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RecallItemBagRemoveNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RecallId != other.RecallId)
		{
			return false;
		}
		if (!itemIds_.Equals(other.itemIds_))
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
		if (RecallId != 0)
		{
			num ^= RecallId.GetHashCode();
		}
		num ^= ((object)itemIds_).GetHashCode();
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
		if (RecallId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(RecallId);
		}
		itemIds_.WriteTo(ref output, _repeated_itemIds_codec);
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
		if (RecallId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecallId);
		}
		num += itemIds_.CalculateSize(_repeated_itemIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RecallItemBagRemoveNotify other)
	{
		if (other != null)
		{
			if (other.RecallId != 0)
			{
				RecallId = other.RecallId;
			}
			itemIds_.Add((IEnumerable<int>)other.itemIds_);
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
			case 96u:
				RecallId = input.ReadInt32();
				break;
			case 120u:
			case 122u:
				itemIds_.AddEntriesFrom(ref input, _repeated_itemIds_codec);
				break;
			}
		}
	}
}
