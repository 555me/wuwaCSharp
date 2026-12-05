using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FishingCompleteResponse)]
public sealed class FishingCompleteResponse : IMessage<FishingCompleteResponse>, IMessage, IEquatable<FishingCompleteResponse>, IDeepCloneable<FishingCompleteResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 10;

	private ErrorCode errorCode_;

	public const int ItemsFieldNumber = 2;

	private static readonly FieldCodec<FishingItemInfo> _repeated_items_codec = FieldCodec.ForMessage<FishingItemInfo>(18u, FishingItemInfo.Parser);

	private readonly RepeatedField<FishingItemInfo> items_ = new RepeatedField<FishingItemInfo>();

	public const int ExtraItemsFieldNumber = 1;

	private static readonly FieldCodec<FishingItemInfo> _repeated_extraItems_codec = FieldCodec.ForMessage<FishingItemInfo>(10u, FishingItemInfo.Parser);

	private readonly RepeatedField<FishingItemInfo> extraItems_ = new RepeatedField<FishingItemInfo>();

	public const int DoubleItemsFieldNumber = 13;

	private static readonly FieldCodec<FishingItemInfo> _repeated_doubleItems_codec = FieldCodec.ForMessage<FishingItemInfo>(106u, FishingItemInfo.Parser);

	private readonly RepeatedField<FishingItemInfo> doubleItems_ = new RepeatedField<FishingItemInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FishingItemInfo> Items => items_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FishingItemInfo> ExtraItems => extraItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FishingItemInfo> DoubleItems => doubleItems_;

	public static FishingCompleteResponse Create()
	{
		return new FishingCompleteResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingCompleteResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingCompleteResponse(FishingCompleteResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		items_ = other.items_.Clone();
		extraItems_ = other.extraItems_.Clone();
		doubleItems_ = other.doubleItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingCompleteResponse Clone()
	{
		return new FishingCompleteResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingCompleteResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingCompleteResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (!items_.Equals(other.items_))
		{
			return false;
		}
		if (!extraItems_.Equals(other.extraItems_))
		{
			return false;
		}
		if (!doubleItems_.Equals(other.doubleItems_))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		num ^= ((object)items_).GetHashCode();
		num ^= ((object)extraItems_).GetHashCode();
		num ^= ((object)doubleItems_).GetHashCode();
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
		extraItems_.WriteTo(ref output, _repeated_extraItems_codec);
		items_.WriteTo(ref output, _repeated_items_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)ErrorCode);
		}
		doubleItems_.WriteTo(ref output, _repeated_doubleItems_codec);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		num += items_.CalculateSize(_repeated_items_codec);
		num += extraItems_.CalculateSize(_repeated_extraItems_codec);
		num += doubleItems_.CalculateSize(_repeated_doubleItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingCompleteResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			items_.Add((IEnumerable<FishingItemInfo>)other.items_);
			extraItems_.Add((IEnumerable<FishingItemInfo>)other.extraItems_);
			doubleItems_.Add((IEnumerable<FishingItemInfo>)other.doubleItems_);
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
				extraItems_.AddEntriesFrom(ref input, _repeated_extraItems_codec);
				break;
			case 18u:
				items_.AddEntriesFrom(ref input, _repeated_items_codec);
				break;
			case 80u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 106u:
				doubleItems_.AddEntriesFrom(ref input, _repeated_doubleItems_codec);
				break;
			}
		}
	}
}
