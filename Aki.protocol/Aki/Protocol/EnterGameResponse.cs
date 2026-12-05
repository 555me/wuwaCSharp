using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EnterGameResponse)]
public sealed class EnterGameResponse : IMessage<EnterGameResponse>, IMessage, IEquatable<EnterGameResponse>, IDeepCloneable<EnterGameResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 1;

	private ErrorCode code_;

	public const int ClientWaitingModeFieldNumber = 2;

	private int clientWaitingMode_;

	public const int ClientWaitingTimeFieldNumber = 3;

	private int clientWaitingTime_;

	public const int ClientAutoInIntervalFieldNumber = 4;

	private int clientAutoInInterval_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode Code
	{
		get
		{
			return code_;
		}
		set
		{
			code_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ClientWaitingMode
	{
		get
		{
			return clientWaitingMode_;
		}
		set
		{
			clientWaitingMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ClientWaitingTime
	{
		get
		{
			return clientWaitingTime_;
		}
		set
		{
			clientWaitingTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ClientAutoInInterval
	{
		get
		{
			return clientAutoInInterval_;
		}
		set
		{
			clientAutoInInterval_ = value;
		}
	}

	public static EnterGameResponse Create()
	{
		return new EnterGameResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterGameResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterGameResponse(EnterGameResponse other)
		: this()
	{
		code_ = other.code_;
		clientWaitingMode_ = other.clientWaitingMode_;
		clientWaitingTime_ = other.clientWaitingTime_;
		clientAutoInInterval_ = other.clientAutoInInterval_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EnterGameResponse Clone()
	{
		return new EnterGameResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EnterGameResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EnterGameResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Code != other.Code)
		{
			return false;
		}
		if (ClientWaitingMode != other.ClientWaitingMode)
		{
			return false;
		}
		if (ClientWaitingTime != other.ClientWaitingTime)
		{
			return false;
		}
		if (ClientAutoInInterval != other.ClientAutoInInterval)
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
		if (Code != ErrorCode.Success)
		{
			num ^= Code.GetHashCode();
		}
		if (ClientWaitingMode != 0)
		{
			num ^= ClientWaitingMode.GetHashCode();
		}
		if (ClientWaitingTime != 0)
		{
			num ^= ClientWaitingTime.GetHashCode();
		}
		if (ClientAutoInInterval != 0)
		{
			num ^= ClientAutoInInterval.GetHashCode();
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
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Code);
		}
		if (ClientWaitingMode != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ClientWaitingMode);
		}
		if (ClientWaitingTime != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ClientWaitingTime);
		}
		if (ClientAutoInInterval != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ClientAutoInInterval);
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
		if (Code != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Code);
		}
		if (ClientWaitingMode != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClientWaitingMode);
		}
		if (ClientWaitingTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClientWaitingTime);
		}
		if (ClientAutoInInterval != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClientAutoInInterval);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EnterGameResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			if (other.ClientWaitingMode != 0)
			{
				ClientWaitingMode = other.ClientWaitingMode;
			}
			if (other.ClientWaitingTime != 0)
			{
				ClientWaitingTime = other.ClientWaitingTime;
			}
			if (other.ClientAutoInInterval != 0)
			{
				ClientAutoInInterval = other.ClientAutoInInterval;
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
			case 8u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 16u:
				ClientWaitingMode = input.ReadInt32();
				break;
			case 24u:
				ClientWaitingTime = input.ReadInt32();
				break;
			case 32u:
				ClientAutoInInterval = input.ReadInt32();
				break;
			}
		}
	}
}
