using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KcpConvRequest)]
public sealed class KcpConvRequest : IMessage<KcpConvRequest>, IMessage, IEquatable<KcpConvRequest>, IDeepCloneable<KcpConvRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LoginTraceIdFieldNumber = 1;

	private string loginTraceId_ = "";

	public const int DeviceIdFieldNumber = 2;

	private string deviceId_ = "";

	public const int UdpPortFieldNumber = 3;

	private int udpPort_;

	public const int TokenFieldNumber = 4;

	private string token_ = "";

	public const int DisableCrcFieldNumber = 5;

	private bool disableCrc_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string LoginTraceId
	{
		get
		{
			return loginTraceId_;
		}
		set
		{
			loginTraceId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string DeviceId
	{
		get
		{
			return deviceId_;
		}
		set
		{
			deviceId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UdpPort
	{
		get
		{
			return udpPort_;
		}
		set
		{
			udpPort_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Token
	{
		get
		{
			return token_;
		}
		set
		{
			token_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DisableCrc
	{
		get
		{
			return disableCrc_;
		}
		set
		{
			disableCrc_ = value;
		}
	}

	public static KcpConvRequest Create()
	{
		return new KcpConvRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KcpConvRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KcpConvRequest(KcpConvRequest other)
		: this()
	{
		loginTraceId_ = other.loginTraceId_;
		deviceId_ = other.deviceId_;
		udpPort_ = other.udpPort_;
		token_ = other.token_;
		disableCrc_ = other.disableCrc_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KcpConvRequest Clone()
	{
		return new KcpConvRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KcpConvRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KcpConvRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LoginTraceId != other.LoginTraceId)
		{
			return false;
		}
		if (DeviceId != other.DeviceId)
		{
			return false;
		}
		if (UdpPort != other.UdpPort)
		{
			return false;
		}
		if (Token != other.Token)
		{
			return false;
		}
		if (DisableCrc != other.DisableCrc)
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
		if (LoginTraceId.Length != 0)
		{
			num ^= LoginTraceId.GetHashCode();
		}
		if (DeviceId.Length != 0)
		{
			num ^= DeviceId.GetHashCode();
		}
		if (UdpPort != 0)
		{
			num ^= UdpPort.GetHashCode();
		}
		if (Token.Length != 0)
		{
			num ^= Token.GetHashCode();
		}
		if (DisableCrc)
		{
			num ^= DisableCrc.GetHashCode();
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
		if (LoginTraceId.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(LoginTraceId);
		}
		if (DeviceId.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(DeviceId);
		}
		if (UdpPort != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(UdpPort);
		}
		if (Token.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(Token);
		}
		if (DisableCrc)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(DisableCrc);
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
		if (LoginTraceId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(LoginTraceId);
		}
		if (DeviceId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DeviceId);
		}
		if (UdpPort != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UdpPort);
		}
		if (Token.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Token);
		}
		if (DisableCrc)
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
	public void MergeFrom(KcpConvRequest other)
	{
		if (other != null)
		{
			if (other.LoginTraceId.Length != 0)
			{
				LoginTraceId = other.LoginTraceId;
			}
			if (other.DeviceId.Length != 0)
			{
				DeviceId = other.DeviceId;
			}
			if (other.UdpPort != 0)
			{
				UdpPort = other.UdpPort;
			}
			if (other.Token.Length != 0)
			{
				Token = other.Token;
			}
			if (other.DisableCrc)
			{
				DisableCrc = other.DisableCrc;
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
			case 10u:
				LoginTraceId = input.ReadString();
				break;
			case 18u:
				DeviceId = input.ReadString();
				break;
			case 24u:
				UdpPort = input.ReadInt32();
				break;
			case 34u:
				Token = input.ReadString();
				break;
			case 40u:
				DisableCrc = input.ReadBool();
				break;
			}
		}
	}
}
