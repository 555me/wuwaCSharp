using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PayItemResponse)]
public sealed class PayItemResponse : IMessage<PayItemResponse>, IMessage, IEquatable<PayItemResponse>, IDeepCloneable<PayItemResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ReceiptIdFieldNumber = 5;

	private string receiptId_ = "";

	public const int ErrorCodeFieldNumber = 2;

	private ErrorCode errorCode_;

	public const int CallbackUrlFieldNumber = 15;

	private string callbackUrl_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ReceiptId
	{
		get
		{
			return receiptId_;
		}
		set
		{
			receiptId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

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
	public string CallbackUrl
	{
		get
		{
			return callbackUrl_;
		}
		set
		{
			callbackUrl_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static PayItemResponse Create()
	{
		return new PayItemResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayItemResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayItemResponse(PayItemResponse other)
		: this()
	{
		receiptId_ = other.receiptId_;
		errorCode_ = other.errorCode_;
		callbackUrl_ = other.callbackUrl_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PayItemResponse Clone()
	{
		return new PayItemResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PayItemResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PayItemResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ReceiptId != other.ReceiptId)
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (CallbackUrl != other.CallbackUrl)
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
		if (ReceiptId.Length != 0)
		{
			num ^= ReceiptId.GetHashCode();
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (CallbackUrl.Length != 0)
		{
			num ^= CallbackUrl.GetHashCode();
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
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)ErrorCode);
		}
		if (ReceiptId.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(ReceiptId);
		}
		if (CallbackUrl.Length != 0)
		{
			output.WriteRawTag((byte)122);
			output.WriteString(CallbackUrl);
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
		if (ReceiptId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ReceiptId);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (CallbackUrl.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CallbackUrl);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PayItemResponse other)
	{
		if (other != null)
		{
			if (other.ReceiptId.Length != 0)
			{
				ReceiptId = other.ReceiptId;
			}
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.CallbackUrl.Length != 0)
			{
				CallbackUrl = other.CallbackUrl;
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
			case 16u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 42u:
				ReceiptId = input.ReadString();
				break;
			case 122u:
				CallbackUrl = input.ReadString();
				break;
			}
		}
	}
}
