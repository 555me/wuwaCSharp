using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ConditionItem : IMessage<ConditionItem>, IMessage, IEquatable<ConditionItem>, IDeepCloneable<ConditionItem>, IBufferMessage
{
	private static readonly MessageParser<ConditionItem> _parser = new MessageParser<ConditionItem>((Func<ConditionItem>)(() => new ConditionItem()));

	private UnknownFieldSet _unknownFields;

	public const int ItemFinishMapFieldNumber = 1;

	private static readonly Codec<int, ItemFinishList> _map_itemFinishMap_codec = new Codec<int, ItemFinishList>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<ItemFinishList>(18u, ItemFinishList.Parser), 10u);

	private readonly MapField<int, ItemFinishList> itemFinishMap_ = new MapField<int, ItemFinishList>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConditionItem> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, ItemFinishList> ItemFinishMap => itemFinishMap_;

	public static ConditionItem Create()
	{
		return new ConditionItem();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionItem()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionItem(ConditionItem other)
		: this()
	{
		itemFinishMap_ = other.itemFinishMap_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionItem Clone()
	{
		return new ConditionItem(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConditionItem);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConditionItem other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ItemFinishMap.Equals(other.ItemFinishMap))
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
		num ^= ((object)ItemFinishMap).GetHashCode();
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
		itemFinishMap_.WriteTo(ref output, _map_itemFinishMap_codec);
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
		num += itemFinishMap_.CalculateSize(_map_itemFinishMap_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConditionItem other)
	{
		if (other != null)
		{
			itemFinishMap_.MergeFrom((IDictionary<int, ItemFinishList>)other.itemFinishMap_);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				itemFinishMap_.AddEntriesFrom(ref input, _map_itemFinishMap_codec);
			}
		}
	}
}
