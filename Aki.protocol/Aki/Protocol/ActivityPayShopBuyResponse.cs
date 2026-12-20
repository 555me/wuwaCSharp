using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ActivityPayShopBuyResponse)]
public sealed class ActivityPayShopBuyResponse : IMessage<ActivityPayShopBuyResponse>, IMessage, IEquatable<ActivityPayShopBuyResponse>, IDeepCloneable<ActivityPayShopBuyResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BuyItemsFieldNumber = 15;

	private static readonly FieldCodec<ActivityBuyItem> _repeated_buyItems_codec = FieldCodec.ForMessage<ActivityBuyItem>(122u, ActivityBuyItem.Parser);

	private readonly RepeatedField<ActivityBuyItem> buyItems_ = new RepeatedField<ActivityBuyItem>();

	public const int ErrorCodeFieldNumber = 9;

	private ErrorCode errorCode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ActivityBuyItem> BuyItems => buyItems_;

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

	public static ActivityPayShopBuyResponse Create()
	{
		return new ActivityPayShopBuyResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityPayShopBuyResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityPayShopBuyResponse(ActivityPayShopBuyResponse other)
		: this()
	{
		buyItems_ = other.buyItems_.Clone();
		errorCode_ = other.errorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityPayShopBuyResponse Clone()
	{
		return new ActivityPayShopBuyResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ActivityPayShopBuyResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ActivityPayShopBuyResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!buyItems_.Equals(other.buyItems_))
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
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
		num ^= ((object)buyItems_).GetHashCode();
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)ErrorCode);
		}
		buyItems_.WriteTo(ref output, _repeated_buyItems_codec);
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
		num += buyItems_.CalculateSize(_repeated_buyItems_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ActivityPayShopBuyResponse other)
	{
		if (other != null)
		{
			buyItems_.Add((IEnumerable<ActivityBuyItem>)other.buyItems_);
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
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
			case 72u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 122u:
				buyItems_.AddEntriesFrom(ref input, _repeated_buyItems_codec);
				break;
			}
		}
	}
}
