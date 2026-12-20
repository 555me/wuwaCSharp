using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RecallItemBagDeltaNotify)]
public sealed class RecallItemBagDeltaNotify : IMessage<RecallItemBagDeltaNotify>, IMessage, IEquatable<RecallItemBagDeltaNotify>, IDeepCloneable<RecallItemBagDeltaNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RecallIdFieldNumber = 3;

	private int recallId_;

	public const int ItemsFieldNumber = 8;

	private static readonly FieldCodec<RecallItemBagItem> _repeated_items_codec = FieldCodec.ForMessage<RecallItemBagItem>(66u, RecallItemBagItem.Parser);

	private readonly RepeatedField<RecallItemBagItem> items_ = new RepeatedField<RecallItemBagItem>();

	public const int ReasonFieldNumber = 13;

	private int reason_;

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
	public RepeatedField<RecallItemBagItem> Items => items_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Reason
	{
		get
		{
			return reason_;
		}
		set
		{
			reason_ = value;
		}
	}

	public static RecallItemBagDeltaNotify Create()
	{
		return new RecallItemBagDeltaNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallItemBagDeltaNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallItemBagDeltaNotify(RecallItemBagDeltaNotify other)
		: this()
	{
		recallId_ = other.recallId_;
		items_ = other.items_.Clone();
		reason_ = other.reason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallItemBagDeltaNotify Clone()
	{
		return new RecallItemBagDeltaNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RecallItemBagDeltaNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RecallItemBagDeltaNotify other)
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
		if (!items_.Equals(other.items_))
		{
			return false;
		}
		if (Reason != other.Reason)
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
		num ^= ((object)items_).GetHashCode();
		if (Reason != 0)
		{
			num ^= Reason.GetHashCode();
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
		if (RecallId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RecallId);
		}
		items_.WriteTo(ref output, _repeated_items_codec);
		if (Reason != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(Reason);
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
		if (RecallId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecallId);
		}
		num += items_.CalculateSize(_repeated_items_codec);
		if (Reason != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reason);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RecallItemBagDeltaNotify other)
	{
		if (other != null)
		{
			if (other.RecallId != 0)
			{
				RecallId = other.RecallId;
			}
			items_.Add((IEnumerable<RecallItemBagItem>)other.items_);
			if (other.Reason != 0)
			{
				Reason = other.Reason;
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
			case 24u:
				RecallId = input.ReadInt32();
				break;
			case 66u:
				items_.AddEntriesFrom(ref input, _repeated_items_codec);
				break;
			case 104u:
				Reason = input.ReadInt32();
				break;
			}
		}
	}
}
