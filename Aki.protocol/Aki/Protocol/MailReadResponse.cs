using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MailReadResponse)]
public sealed class MailReadResponse : IMessage<MailReadResponse>, IMessage, IEquatable<MailReadResponse>, IDeepCloneable<MailReadResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 5;

	private string id_ = "";

	public const int StateFieldNumber = 13;

	private int state_;

	public const int ErrorCodeFieldNumber = 14;

	private ErrorCode errorCode_;

	public const int ReadTimeFieldNumber = 15;

	private long readTime_;

	public const int ExpiryTimeFieldNumber = 3;

	private long expiryTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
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
	public long ReadTime
	{
		get
		{
			return readTime_;
		}
		set
		{
			readTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ExpiryTime
	{
		get
		{
			return expiryTime_;
		}
		set
		{
			expiryTime_ = value;
		}
	}

	public static MailReadResponse Create()
	{
		return new MailReadResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailReadResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailReadResponse(MailReadResponse other)
		: this()
	{
		id_ = other.id_;
		state_ = other.state_;
		errorCode_ = other.errorCode_;
		readTime_ = other.readTime_;
		expiryTime_ = other.expiryTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MailReadResponse Clone()
	{
		return new MailReadResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MailReadResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MailReadResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (ReadTime != other.ReadTime)
		{
			return false;
		}
		if (ExpiryTime != other.ExpiryTime)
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
		if (Id.Length != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (ReadTime != 0L)
		{
			num ^= ReadTime.GetHashCode();
		}
		if (ExpiryTime != 0L)
		{
			num ^= ExpiryTime.GetHashCode();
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
		if (ExpiryTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(ExpiryTime);
		}
		if (Id.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(Id);
		}
		if (State != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(State);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)112);
			output.WriteEnum((int)ErrorCode);
		}
		if (ReadTime != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(ReadTime);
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
		if (Id.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Id);
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (ReadTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ReadTime);
		}
		if (ExpiryTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ExpiryTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MailReadResponse other)
	{
		if (other != null)
		{
			if (other.Id.Length != 0)
			{
				Id = other.Id;
			}
			if (other.State != 0)
			{
				State = other.State;
			}
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.ReadTime != 0L)
			{
				ReadTime = other.ReadTime;
			}
			if (other.ExpiryTime != 0L)
			{
				ExpiryTime = other.ExpiryTime;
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
			case 24u:
				ExpiryTime = input.ReadInt64();
				break;
			case 42u:
				Id = input.ReadString();
				break;
			case 104u:
				State = input.ReadInt32();
				break;
			case 112u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 120u:
				ReadTime = input.ReadInt64();
				break;
			}
		}
	}
}
