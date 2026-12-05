using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TimerInfoPb : IMessage<TimerInfoPb>, IMessage, IEquatable<TimerInfoPb>, IDeepCloneable<TimerInfoPb>, IBufferMessage
{
	private static readonly MessageParser<TimerInfoPb> _parser = new MessageParser<TimerInfoPb>((Func<TimerInfoPb>)(() => new TimerInfoPb()));

	private UnknownFieldSet _unknownFields;

	public const int TimerTypeFieldNumber = 1;

	private string timerType_ = "";

	public const int NodeIdFieldNumber = 2;

	private int nodeId_;

	public const int EndTimeFieldNumber = 3;

	private long endTime_;

	public const int PauseTimeFieldNumber = 4;

	private long pauseTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TimerInfoPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string TimerType
	{
		get
		{
			return timerType_;
		}
		set
		{
			timerType_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NodeId
	{
		get
		{
			return nodeId_;
		}
		set
		{
			nodeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PauseTime
	{
		get
		{
			return pauseTime_;
		}
		set
		{
			pauseTime_ = value;
		}
	}

	public static TimerInfoPb Create()
	{
		return new TimerInfoPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimerInfoPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimerInfoPb(TimerInfoPb other)
		: this()
	{
		timerType_ = other.timerType_;
		nodeId_ = other.nodeId_;
		endTime_ = other.endTime_;
		pauseTime_ = other.pauseTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimerInfoPb Clone()
	{
		return new TimerInfoPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TimerInfoPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TimerInfoPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TimerType != other.TimerType)
		{
			return false;
		}
		if (NodeId != other.NodeId)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (PauseTime != other.PauseTime)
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
		if (TimerType.Length != 0)
		{
			num ^= TimerType.GetHashCode();
		}
		if (NodeId != 0)
		{
			num ^= NodeId.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		if (PauseTime != 0L)
		{
			num ^= PauseTime.GetHashCode();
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
		if (TimerType.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(TimerType);
		}
		if (NodeId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(NodeId);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(EndTime);
		}
		if (PauseTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(PauseTime);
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
		if (TimerType.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(TimerType);
		}
		if (NodeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NodeId);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		if (PauseTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PauseTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TimerInfoPb other)
	{
		if (other != null)
		{
			if (other.TimerType.Length != 0)
			{
				TimerType = other.TimerType;
			}
			if (other.NodeId != 0)
			{
				NodeId = other.NodeId;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			if (other.PauseTime != 0L)
			{
				PauseTime = other.PauseTime;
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
				TimerType = input.ReadString();
				break;
			case 16u:
				NodeId = input.ReadInt32();
				break;
			case 24u:
				EndTime = input.ReadInt64();
				break;
			case 32u:
				PauseTime = input.ReadInt64();
				break;
			}
		}
	}
}
