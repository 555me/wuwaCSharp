using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TimeCheckResponse)]
public sealed class TimeCheckResponse : IMessage<TimeCheckResponse>, IMessage, IEquatable<TimeCheckResponse>, IDeepCloneable<TimeCheckResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CodeFieldNumber = 10;

	private ErrorCode code_;

	public const int ClientTimeFieldNumber = 15;

	private long clientTime_;

	public const int ServerTimeFieldNumber = 1;

	private long serverTime_;

	public const int ServerStopTimeFieldNumber = 4;

	private long serverStopTime_;

	public const int SceneStopTimeFieldNumber = 13;

	private long sceneStopTime_;

	public const int FlowTimeFieldNumber = 7;

	private long flowTime_;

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
	public long ClientTime
	{
		get
		{
			return clientTime_;
		}
		set
		{
			clientTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ServerTime
	{
		get
		{
			return serverTime_;
		}
		set
		{
			serverTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ServerStopTime
	{
		get
		{
			return serverStopTime_;
		}
		set
		{
			serverStopTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SceneStopTime
	{
		get
		{
			return sceneStopTime_;
		}
		set
		{
			sceneStopTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FlowTime
	{
		get
		{
			return flowTime_;
		}
		set
		{
			flowTime_ = value;
		}
	}

	public static TimeCheckResponse Create()
	{
		return new TimeCheckResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeCheckResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeCheckResponse(TimeCheckResponse other)
		: this()
	{
		code_ = other.code_;
		clientTime_ = other.clientTime_;
		serverTime_ = other.serverTime_;
		serverStopTime_ = other.serverStopTime_;
		sceneStopTime_ = other.sceneStopTime_;
		flowTime_ = other.flowTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeCheckResponse Clone()
	{
		return new TimeCheckResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TimeCheckResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TimeCheckResponse other)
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
		if (ClientTime != other.ClientTime)
		{
			return false;
		}
		if (ServerTime != other.ServerTime)
		{
			return false;
		}
		if (ServerStopTime != other.ServerStopTime)
		{
			return false;
		}
		if (SceneStopTime != other.SceneStopTime)
		{
			return false;
		}
		if (FlowTime != other.FlowTime)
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
		if (ClientTime != 0L)
		{
			num ^= ClientTime.GetHashCode();
		}
		if (ServerTime != 0L)
		{
			num ^= ServerTime.GetHashCode();
		}
		if (ServerStopTime != 0L)
		{
			num ^= ServerStopTime.GetHashCode();
		}
		if (SceneStopTime != 0L)
		{
			num ^= SceneStopTime.GetHashCode();
		}
		if (FlowTime != 0L)
		{
			num ^= FlowTime.GetHashCode();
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
		if (ServerTime != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(ServerTime);
		}
		if (ServerStopTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(ServerStopTime);
		}
		if (FlowTime != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(FlowTime);
		}
		if (Code != ErrorCode.Success)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)Code);
		}
		if (SceneStopTime != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(SceneStopTime);
		}
		if (ClientTime != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(ClientTime);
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
		if (ClientTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ClientTime);
		}
		if (ServerTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ServerTime);
		}
		if (ServerStopTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ServerStopTime);
		}
		if (SceneStopTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SceneStopTime);
		}
		if (FlowTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FlowTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TimeCheckResponse other)
	{
		if (other != null)
		{
			if (other.Code != ErrorCode.Success)
			{
				Code = other.Code;
			}
			if (other.ClientTime != 0L)
			{
				ClientTime = other.ClientTime;
			}
			if (other.ServerTime != 0L)
			{
				ServerTime = other.ServerTime;
			}
			if (other.ServerStopTime != 0L)
			{
				ServerStopTime = other.ServerStopTime;
			}
			if (other.SceneStopTime != 0L)
			{
				SceneStopTime = other.SceneStopTime;
			}
			if (other.FlowTime != 0L)
			{
				FlowTime = other.FlowTime;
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
				ServerTime = input.ReadInt64();
				break;
			case 32u:
				ServerStopTime = input.ReadInt64();
				break;
			case 56u:
				FlowTime = input.ReadInt64();
				break;
			case 80u:
				Code = (ErrorCode)input.ReadEnum();
				break;
			case 104u:
				SceneStopTime = input.ReadInt64();
				break;
			case 120u:
				ClientTime = input.ReadInt64();
				break;
			}
		}
	}
}
