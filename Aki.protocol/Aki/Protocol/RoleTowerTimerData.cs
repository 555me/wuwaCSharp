using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerTimerData : IMessage<RoleTowerTimerData>, IMessage, IEquatable<RoleTowerTimerData>, IDeepCloneable<RoleTowerTimerData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int StartTimeFieldNumber = 1;

	private long startTime_;

	public const int DurationFieldNumber = 2;

	private long duration_;

	public const int PauseEndTimeFieldNumber = 3;

	private long pauseEndTime_;

	public const int PauseStartTimeFieldNumber = 4;

	private long pauseStartTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long StartTime
	{
		get
		{
			return startTime_;
		}
		set
		{
			startTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Duration
	{
		get
		{
			return duration_;
		}
		set
		{
			duration_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PauseEndTime
	{
		get
		{
			return pauseEndTime_;
		}
		set
		{
			pauseEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PauseStartTime
	{
		get
		{
			return pauseStartTime_;
		}
		set
		{
			pauseStartTime_ = value;
		}
	}

	public static RoleTowerTimerData Create()
	{
		return new RoleTowerTimerData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTimerData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTimerData(RoleTowerTimerData other)
		: this()
	{
		startTime_ = other.startTime_;
		duration_ = other.duration_;
		pauseEndTime_ = other.pauseEndTime_;
		pauseStartTime_ = other.pauseStartTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTimerData Clone()
	{
		return new RoleTowerTimerData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerTimerData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerTimerData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StartTime != other.StartTime)
		{
			return false;
		}
		if (Duration != other.Duration)
		{
			return false;
		}
		if (PauseEndTime != other.PauseEndTime)
		{
			return false;
		}
		if (PauseStartTime != other.PauseStartTime)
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
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (Duration != 0L)
		{
			num ^= Duration.GetHashCode();
		}
		if (PauseEndTime != 0L)
		{
			num ^= PauseEndTime.GetHashCode();
		}
		if (PauseStartTime != 0L)
		{
			num ^= PauseStartTime.GetHashCode();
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
		if (StartTime != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(StartTime);
		}
		if (Duration != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(Duration);
		}
		if (PauseEndTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(PauseEndTime);
		}
		if (PauseStartTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(PauseStartTime);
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
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (Duration != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Duration);
		}
		if (PauseEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PauseEndTime);
		}
		if (PauseStartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PauseStartTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerTimerData other)
	{
		if (other != null)
		{
			if (other.StartTime != 0L)
			{
				StartTime = other.StartTime;
			}
			if (other.Duration != 0L)
			{
				Duration = other.Duration;
			}
			if (other.PauseEndTime != 0L)
			{
				PauseEndTime = other.PauseEndTime;
			}
			if (other.PauseStartTime != 0L)
			{
				PauseStartTime = other.PauseStartTime;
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
				StartTime = input.ReadInt64();
				break;
			case 16u:
				Duration = input.ReadInt64();
				break;
			case 24u:
				PauseEndTime = input.ReadInt64();
				break;
			case 32u:
				PauseStartTime = input.ReadInt64();
				break;
			}
		}
	}
}
