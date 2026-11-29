using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ReconnectResponse)]
public sealed class ReconnectResponse : IMessage<ReconnectResponse>, IMessage, IEquatable<ReconnectResponse>, IDeepCloneable<ReconnectResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 1;

	private ErrorCode errorCode_;

	public const int LastRecvSeqNoFieldNumber = 2;

	private int lastRecvSeqNo_;

	public const int TimestampFieldNumber = 3;

	private long timestamp_;

	public const int IsPermittedSilentLoginFieldNumber = 4;

	private bool isPermittedSilentLogin_;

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
	public int LastRecvSeqNo
	{
		get
		{
			return lastRecvSeqNo_;
		}
		set
		{
			lastRecvSeqNo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Timestamp
	{
		get
		{
			return timestamp_;
		}
		set
		{
			timestamp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsPermittedSilentLogin
	{
		get
		{
			return isPermittedSilentLogin_;
		}
		set
		{
			isPermittedSilentLogin_ = value;
		}
	}

	public static ReconnectResponse Create()
	{
		return new ReconnectResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReconnectResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReconnectResponse(ReconnectResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		lastRecvSeqNo_ = other.lastRecvSeqNo_;
		timestamp_ = other.timestamp_;
		isPermittedSilentLogin_ = other.isPermittedSilentLogin_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReconnectResponse Clone()
	{
		return new ReconnectResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ReconnectResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ReconnectResponse other)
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
		if (LastRecvSeqNo != other.LastRecvSeqNo)
		{
			return false;
		}
		if (Timestamp != other.Timestamp)
		{
			return false;
		}
		if (IsPermittedSilentLogin != other.IsPermittedSilentLogin)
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
		if (LastRecvSeqNo != 0)
		{
			num ^= LastRecvSeqNo.GetHashCode();
		}
		if (Timestamp != 0L)
		{
			num ^= Timestamp.GetHashCode();
		}
		if (IsPermittedSilentLogin)
		{
			num ^= IsPermittedSilentLogin.GetHashCode();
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
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)ErrorCode);
		}
		if (LastRecvSeqNo != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LastRecvSeqNo);
		}
		if (Timestamp != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(Timestamp);
		}
		if (IsPermittedSilentLogin)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsPermittedSilentLogin);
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
		if (LastRecvSeqNo != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastRecvSeqNo);
		}
		if (Timestamp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Timestamp);
		}
		if (IsPermittedSilentLogin)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ReconnectResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.LastRecvSeqNo != 0)
			{
				LastRecvSeqNo = other.LastRecvSeqNo;
			}
			if (other.Timestamp != 0L)
			{
				Timestamp = other.Timestamp;
			}
			if (other.IsPermittedSilentLogin)
			{
				IsPermittedSilentLogin = other.IsPermittedSilentLogin;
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
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 16u:
				LastRecvSeqNo = input.ReadInt32();
				break;
			case 24u:
				Timestamp = input.ReadInt64();
				break;
			case 32u:
				IsPermittedSilentLogin = input.ReadBool();
				break;
			}
		}
	}
}
