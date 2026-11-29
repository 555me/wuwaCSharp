using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BuffItemNotify)]
public sealed class BuffItemNotify : IMessage<BuffItemNotify>, IMessage, IEquatable<BuffItemNotify>, IDeepCloneable<BuffItemNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ItemBuffListFieldNumber = 8;

	private static readonly FieldCodec<BuffItem> _repeated_itemBuffList_codec = FieldCodec.ForMessage<BuffItem>(66u, BuffItem.Parser);

	private readonly RepeatedField<BuffItem> itemBuffList_ = new RepeatedField<BuffItem>();

	public const int EquipItemListFieldNumber = 14;

	private static readonly FieldCodec<EquipBuffItem> _repeated_equipItemList_codec = FieldCodec.ForMessage<EquipBuffItem>(114u, EquipBuffItem.Parser);

	private readonly RepeatedField<EquipBuffItem> equipItemList_ = new RepeatedField<EquipBuffItem>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BuffItem> ItemBuffList => itemBuffList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EquipBuffItem> EquipItemList => equipItemList_;

	public static BuffItemNotify Create()
	{
		return new BuffItemNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffItemNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffItemNotify(BuffItemNotify other)
		: this()
	{
		itemBuffList_ = other.itemBuffList_.Clone();
		equipItemList_ = other.equipItemList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BuffItemNotify Clone()
	{
		return new BuffItemNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BuffItemNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BuffItemNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!itemBuffList_.Equals(other.itemBuffList_))
		{
			return false;
		}
		if (!equipItemList_.Equals(other.equipItemList_))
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
		num ^= ((object)itemBuffList_).GetHashCode();
		num ^= ((object)equipItemList_).GetHashCode();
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
		itemBuffList_.WriteTo(ref output, _repeated_itemBuffList_codec);
		equipItemList_.WriteTo(ref output, _repeated_equipItemList_codec);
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
		num += itemBuffList_.CalculateSize(_repeated_itemBuffList_codec);
		num += equipItemList_.CalculateSize(_repeated_equipItemList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BuffItemNotify other)
	{
		if (other != null)
		{
			itemBuffList_.Add((IEnumerable<BuffItem>)other.itemBuffList_);
			equipItemList_.Add((IEnumerable<EquipBuffItem>)other.equipItemList_);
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
			case 66u:
				itemBuffList_.AddEntriesFrom(ref input, _repeated_itemBuffList_codec);
				break;
			case 114u:
				equipItemList_.AddEntriesFrom(ref input, _repeated_equipItemList_codec);
				break;
			}
		}
	}
}
