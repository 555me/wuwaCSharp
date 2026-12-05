using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OnlineMotorTask : IMessage<OnlineMotorTask>, IMessage, IEquatable<OnlineMotorTask>, IDeepCloneable<OnlineMotorTask>, IBufferMessage
{
	private static readonly MessageParser<OnlineMotorTask> _parser = new MessageParser<OnlineMotorTask>((Func<OnlineMotorTask>)(() => new OnlineMotorTask()));

	private UnknownFieldSet _unknownFields;

	public const int TaskIdFieldNumber = 1;

	private int taskId_;

	public const int StateFieldNumber = 2;

	private ActivityTaskState state_;

	public const int PlayCountFieldNumber = 3;

	private int playCount_;

	public const int ChampionFieldNumber = 4;

	private int champion_;

	public const int SpeedLapFieldNumber = 5;

	private int speedLap_;

	public const int FirstRunnerFieldNumber = 6;

	private int firstRunner_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OnlineMotorTask> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TaskId
	{
		get
		{
			return taskId_;
		}
		set
		{
			taskId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityTaskState State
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
	public int PlayCount
	{
		get
		{
			return playCount_;
		}
		set
		{
			playCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Champion
	{
		get
		{
			return champion_;
		}
		set
		{
			champion_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SpeedLap
	{
		get
		{
			return speedLap_;
		}
		set
		{
			speedLap_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FirstRunner
	{
		get
		{
			return firstRunner_;
		}
		set
		{
			firstRunner_ = value;
		}
	}

	public static OnlineMotorTask Create()
	{
		return new OnlineMotorTask();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorTask()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorTask(OnlineMotorTask other)
		: this()
	{
		taskId_ = other.taskId_;
		state_ = other.state_;
		playCount_ = other.playCount_;
		champion_ = other.champion_;
		speedLap_ = other.speedLap_;
		firstRunner_ = other.firstRunner_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OnlineMotorTask Clone()
	{
		return new OnlineMotorTask(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OnlineMotorTask);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OnlineMotorTask other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TaskId != other.TaskId)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (PlayCount != other.PlayCount)
		{
			return false;
		}
		if (Champion != other.Champion)
		{
			return false;
		}
		if (SpeedLap != other.SpeedLap)
		{
			return false;
		}
		if (FirstRunner != other.FirstRunner)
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
		if (TaskId != 0)
		{
			num ^= TaskId.GetHashCode();
		}
		if (State != ActivityTaskState.ActivityTaskRunning)
		{
			num ^= State.GetHashCode();
		}
		if (PlayCount != 0)
		{
			num ^= PlayCount.GetHashCode();
		}
		if (Champion != 0)
		{
			num ^= Champion.GetHashCode();
		}
		if (SpeedLap != 0)
		{
			num ^= SpeedLap.GetHashCode();
		}
		if (FirstRunner != 0)
		{
			num ^= FirstRunner.GetHashCode();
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
		if (TaskId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TaskId);
		}
		if (State != ActivityTaskState.ActivityTaskRunning)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)State);
		}
		if (PlayCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(PlayCount);
		}
		if (Champion != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Champion);
		}
		if (SpeedLap != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(SpeedLap);
		}
		if (FirstRunner != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(FirstRunner);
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
		if (TaskId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TaskId);
		}
		if (State != ActivityTaskState.ActivityTaskRunning)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		if (PlayCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayCount);
		}
		if (Champion != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Champion);
		}
		if (SpeedLap != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SpeedLap);
		}
		if (FirstRunner != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstRunner);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OnlineMotorTask other)
	{
		if (other != null)
		{
			if (other.TaskId != 0)
			{
				TaskId = other.TaskId;
			}
			if (other.State != ActivityTaskState.ActivityTaskRunning)
			{
				State = other.State;
			}
			if (other.PlayCount != 0)
			{
				PlayCount = other.PlayCount;
			}
			if (other.Champion != 0)
			{
				Champion = other.Champion;
			}
			if (other.SpeedLap != 0)
			{
				SpeedLap = other.SpeedLap;
			}
			if (other.FirstRunner != 0)
			{
				FirstRunner = other.FirstRunner;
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
				TaskId = input.ReadInt32();
				break;
			case 16u:
				State = (ActivityTaskState)input.ReadEnum();
				break;
			case 24u:
				PlayCount = input.ReadInt32();
				break;
			case 32u:
				Champion = input.ReadInt32();
				break;
			case 40u:
				SpeedLap = input.ReadInt32();
				break;
			case 48u:
				FirstRunner = input.ReadInt32();
				break;
			}
		}
	}
}
