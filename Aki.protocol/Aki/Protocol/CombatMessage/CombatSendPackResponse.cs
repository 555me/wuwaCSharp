using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.CombatMessage;

[NetMessage(EMessageId.CombatSendPackResponse)]
public sealed class CombatSendPackResponse : IMessage<CombatSendPackResponse>, IMessage, IEquatable<CombatSendPackResponse>, IDeepCloneable<CombatSendPackResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 14;

	private ErrorCode errorCode_;

	public const int ReceivePackNotifyFieldNumber = 13;

	private CombatReceivePackNotify receivePackNotify_;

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
	public CombatReceivePackNotify ReceivePackNotify
	{
		get
		{
			return receivePackNotify_;
		}
		set
		{
			receivePackNotify_ = value;
		}
	}

	public static CombatSendPackResponse Create()
	{
		return new CombatSendPackResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatSendPackResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatSendPackResponse(CombatSendPackResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		receivePackNotify_ = ((other.receivePackNotify_ != null) ? other.receivePackNotify_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatSendPackResponse Clone()
	{
		return new CombatSendPackResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CombatSendPackResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CombatSendPackResponse other)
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
		if (!object.Equals(ReceivePackNotify, other.ReceivePackNotify))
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
		if (receivePackNotify_ != null)
		{
			num ^= ReceivePackNotify.GetHashCode();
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
		if (receivePackNotify_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)ReceivePackNotify);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)ErrorCode);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (receivePackNotify_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ReceivePackNotify);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CombatSendPackResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.receivePackNotify_ != null)
		{
			if (receivePackNotify_ == null)
			{
				ReceivePackNotify = new CombatReceivePackNotify();
			}
			ReceivePackNotify.MergeFrom(other.ReceivePackNotify);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 106u:
				if (receivePackNotify_ == null)
				{
					ReceivePackNotify = new CombatReceivePackNotify();
				}
				input.ReadMessage((IMessage)(object)ReceivePackNotify);
				break;
			case 112u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
