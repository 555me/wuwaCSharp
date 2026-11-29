using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HonamiStoryItemUidInfo : IMessage<HonamiStoryItemUidInfo>, IMessage, IEquatable<HonamiStoryItemUidInfo>, IDeepCloneable<HonamiStoryItemUidInfo>, IBufferMessage
{
	private static readonly MessageParser<HonamiStoryItemUidInfo> _parser = new MessageParser<HonamiStoryItemUidInfo>((Func<HonamiStoryItemUidInfo>)(() => new HonamiStoryItemUidInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ItemUIdFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_itemUId_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> itemUId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HonamiStoryItemUidInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ItemUId => itemUId_;

	public static HonamiStoryItemUidInfo Create()
	{
		return new HonamiStoryItemUidInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryItemUidInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryItemUidInfo(HonamiStoryItemUidInfo other)
		: this()
	{
		itemUId_ = other.itemUId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryItemUidInfo Clone()
	{
		return new HonamiStoryItemUidInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryItemUidInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryItemUidInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!itemUId_.Equals(other.itemUId_))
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
		num ^= ((object)itemUId_).GetHashCode();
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
		itemUId_.WriteTo(ref output, _repeated_itemUId_codec);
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
		num += itemUId_.CalculateSize(_repeated_itemUId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryItemUidInfo other)
	{
		if (other != null)
		{
			itemUId_.Add((IEnumerable<int>)other.itemUId_);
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
			if (num != 16 && num != 18)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				itemUId_.AddEntriesFrom(ref input, _repeated_itemUId_codec);
			}
		}
	}
}
