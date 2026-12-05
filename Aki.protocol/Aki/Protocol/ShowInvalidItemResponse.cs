using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ShowInvalidItemResponse)]
public sealed class ShowInvalidItemResponse : IMessage<ShowInvalidItemResponse>, IMessage, IEquatable<ShowInvalidItemResponse>, IDeepCloneable<ShowInvalidItemResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InvalidItemListFieldNumber = 1;

	private static readonly FieldCodec<InvalidItem> _repeated_invalidItemList_codec = FieldCodec.ForMessage<InvalidItem>(10u, InvalidItem.Parser);

	private readonly RepeatedField<InvalidItem> invalidItemList_ = new RepeatedField<InvalidItem>();

	public const int ExpireConvertItemInfoListFieldNumber = 13;

	private static readonly FieldCodec<ExpireConvertItemInfo> _repeated_expireConvertItemInfoList_codec = FieldCodec.ForMessage<ExpireConvertItemInfo>(106u, ExpireConvertItemInfo.Parser);

	private readonly RepeatedField<ExpireConvertItemInfo> expireConvertItemInfoList_ = new RepeatedField<ExpireConvertItemInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<InvalidItem> InvalidItemList => invalidItemList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ExpireConvertItemInfo> ExpireConvertItemInfoList => expireConvertItemInfoList_;

	public static ShowInvalidItemResponse Create()
	{
		return new ShowInvalidItemResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShowInvalidItemResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShowInvalidItemResponse(ShowInvalidItemResponse other)
		: this()
	{
		invalidItemList_ = other.invalidItemList_.Clone();
		expireConvertItemInfoList_ = other.expireConvertItemInfoList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ShowInvalidItemResponse Clone()
	{
		return new ShowInvalidItemResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ShowInvalidItemResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ShowInvalidItemResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!invalidItemList_.Equals(other.invalidItemList_))
		{
			return false;
		}
		if (!expireConvertItemInfoList_.Equals(other.expireConvertItemInfoList_))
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
		num ^= ((object)invalidItemList_).GetHashCode();
		num ^= ((object)expireConvertItemInfoList_).GetHashCode();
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
		invalidItemList_.WriteTo(ref output, _repeated_invalidItemList_codec);
		expireConvertItemInfoList_.WriteTo(ref output, _repeated_expireConvertItemInfoList_codec);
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
		num += invalidItemList_.CalculateSize(_repeated_invalidItemList_codec);
		num += expireConvertItemInfoList_.CalculateSize(_repeated_expireConvertItemInfoList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ShowInvalidItemResponse other)
	{
		if (other != null)
		{
			invalidItemList_.Add((IEnumerable<InvalidItem>)other.invalidItemList_);
			expireConvertItemInfoList_.Add((IEnumerable<ExpireConvertItemInfo>)other.expireConvertItemInfoList_);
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
				invalidItemList_.AddEntriesFrom(ref input, _repeated_invalidItemList_codec);
				break;
			case 106u:
				expireConvertItemInfoList_.AddEntriesFrom(ref input, _repeated_expireConvertItemInfoList_codec);
				break;
			}
		}
	}
}
