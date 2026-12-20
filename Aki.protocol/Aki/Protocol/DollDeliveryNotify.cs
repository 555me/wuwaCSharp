using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DollDeliveryNotify)]
public sealed class DollDeliveryNotify : IMessage<DollDeliveryNotify>, IMessage, IEquatable<DollDeliveryNotify>, IDeepCloneable<DollDeliveryNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ItemIdsFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_itemIds_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> itemIds_ = new RepeatedField<int>();

	public const int DropIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_dropIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> dropIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ItemIds => itemIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DropIds => dropIds_;

	public static DollDeliveryNotify Create()
	{
		return new DollDeliveryNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollDeliveryNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollDeliveryNotify(DollDeliveryNotify other)
		: this()
	{
		itemIds_ = other.itemIds_.Clone();
		dropIds_ = other.dropIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DollDeliveryNotify Clone()
	{
		return new DollDeliveryNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DollDeliveryNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DollDeliveryNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!itemIds_.Equals(other.itemIds_))
		{
			return false;
		}
		if (!dropIds_.Equals(other.dropIds_))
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
		num ^= ((object)itemIds_).GetHashCode();
		num ^= ((object)dropIds_).GetHashCode();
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
		dropIds_.WriteTo(ref output, _repeated_dropIds_codec);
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
		num += itemIds_.CalculateSize(_repeated_itemIds_codec);
		num += dropIds_.CalculateSize(_repeated_dropIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DollDeliveryNotify other)
	{
		if (other != null)
		{
			itemIds_.Add((IEnumerable<int>)other.itemIds_);
			dropIds_.Add((IEnumerable<int>)other.dropIds_);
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
			case 16u:
			case 18u:
				dropIds_.AddEntriesFrom(ref input, _repeated_dropIds_codec);
				break;
			case 104u:
			case 106u:
				itemIds_.AddEntriesFrom(ref input, _repeated_itemIds_codec);
				break;
			}
		}
	}
}
