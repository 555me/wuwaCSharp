using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomItemAddNotify)]
public sealed class PhantomItemAddNotify : IMessage<PhantomItemAddNotify>, IMessage, IEquatable<PhantomItemAddNotify>, IDeepCloneable<PhantomItemAddNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PhantomItemListFieldNumber = 15;

	private static readonly FieldCodec<PhantomItem> _repeated_phantomItemList_codec = FieldCodec.ForMessage<PhantomItem>(122u, PhantomItem.Parser);

	private readonly RepeatedField<PhantomItem> phantomItemList_ = new RepeatedField<PhantomItem>();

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
	public RepeatedField<PhantomItem> PhantomItemList => phantomItemList_;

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

	public static PhantomItemAddNotify Create()
	{
		return new PhantomItemAddNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomItemAddNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomItemAddNotify(PhantomItemAddNotify other)
		: this()
	{
		phantomItemList_ = other.phantomItemList_.Clone();
		reason_ = other.reason_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomItemAddNotify Clone()
	{
		return new PhantomItemAddNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomItemAddNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomItemAddNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!phantomItemList_.Equals(other.phantomItemList_))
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
		num ^= ((object)phantomItemList_).GetHashCode();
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
		if (Reason != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(Reason);
		}
		phantomItemList_.WriteTo(ref output, _repeated_phantomItemList_codec);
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
		num += phantomItemList_.CalculateSize(_repeated_phantomItemList_codec);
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
	public void MergeFrom(PhantomItemAddNotify other)
	{
		if (other != null)
		{
			phantomItemList_.Add((IEnumerable<PhantomItem>)other.phantomItemList_);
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
			case 104u:
				Reason = input.ReadInt32();
				break;
			case 122u:
				phantomItemList_.AddEntriesFrom(ref input, _repeated_phantomItemList_codec);
				break;
			}
		}
	}
}
