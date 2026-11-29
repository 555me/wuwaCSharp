using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LoginResponse)]
public sealed class LoginResponse : IMessage<LoginResponse>, IMessage, IEquatable<LoginResponse>, IDeepCloneable<LoginResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 1;

	private ErrorCode code_;

	public const int ReconnectTokenFieldNumber = 2;

	private string reconnectToken_ = "";

	public const int TimestampFieldNumber = 3;

	private long timestamp_;

	public const int PlatformFieldNumber = 4;

	private string platform_ = "";

	public const int ClientWaitingModeFieldNumber = 5;

	private int clientWaitingMode_;

	public const int ClientWaitingTimeFieldNumber = 6;

	private int clientWaitingTime_;

	public const int ClientAutoInIntervalFieldNumber = 7;

	private int clientAutoInInterval_;

	public const int ClientDisplayTimeFieldNumber = 8;

	private int clientDisplayTime_;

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
	public string ReconnectToken
	{
		get
		{
			return reconnectToken_;
		}
		set
		{
			reconnectToken_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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
	public string Platform
	{
		get
		{
			return platform_;
		}
		set
		{
			platform_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ClientDisplayTime
	{
		get
		{
			return clientDisplayTime_;
		}
		set
		{
			clientDisplayTime_ = value;
		}
	}

	public static LoginResponse Create()
	{
		return new LoginResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoginResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoginResponse(LoginResponse other)
		: this()
	{
		code_ = other.code_;
		reconnectToken_ = other.reconnectToken_;
		timestamp_ = other.timestamp_;
		platform_ = other.platform_;
		clientWaitingMode_ = other.clientWaitingMode_;
		clientWaitingTime_ = other.clientWaitingTime_;
		clientAutoInInterval_ = other.clientAutoInInterval_;
		clientDisplayTime_ = other.clientDisplayTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LoginResponse Clone()
	{
		return new LoginResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LoginResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LoginResponse other)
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
		if (ReconnectToken != other.ReconnectToken)
		{
			return false;
		}
		if (Timestamp != other.Timestamp)
		{
			return false;
		}
		if (Platform != other.Platform)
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
		if (ClientDisplayTime != other.ClientDisplayTime)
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
		if (ReconnectToken.Length != 0)
		{
			num ^= ReconnectToken.GetHashCode();
		}
		if (Timestamp != 0L)
		{
			num ^= Timestamp.GetHashCode();
		}
		if (Platform.Length != 0)
		{
			num ^= Platform.GetHashCode();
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
		if (ClientDisplayTime != 0)
		{
			num ^= ClientDisplayTime.GetHashCode();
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
		if (ReconnectToken.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(ReconnectToken);
		}
		if (Timestamp != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(Timestamp);
		}
		if (Platform.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(Platform);
		}
		if (ClientWaitingMode != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ClientWaitingMode);
		}
		if (ClientWaitingTime != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(ClientWaitingTime);
		}
		if (ClientAutoInInterval != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ClientAutoInInterval);
		}
		if (ClientDisplayTime != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(ClientDisplayTime);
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
		if (ReconnectToken.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ReconnectToken);
		}
		if (Timestamp != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Timestamp);
		}
		if (Platform.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Platform);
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
		if (ClientDisplayTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ClientDisplayTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LoginResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			if (other.ReconnectToken.Length != 0)
			{
				ReconnectToken = other.ReconnectToken;
			}
			if (other.Timestamp != 0L)
			{
				Timestamp = other.Timestamp;
			}
			if (other.Platform.Length != 0)
			{
				Platform = other.Platform;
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
			if (other.ClientDisplayTime != 0)
			{
				ClientDisplayTime = other.ClientDisplayTime;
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
			case 18u:
				ReconnectToken = input.ReadString();
				break;
			case 24u:
				Timestamp = input.ReadInt64();
				break;
			case 34u:
				Platform = input.ReadString();
				break;
			case 40u:
				ClientWaitingMode = input.ReadInt32();
				break;
			case 48u:
				ClientWaitingTime = input.ReadInt32();
				break;
			case 56u:
				ClientAutoInInterval = input.ReadInt32();
				break;
			case 64u:
				ClientDisplayTime = input.ReadInt32();
				break;
			}
		}
	}
}
