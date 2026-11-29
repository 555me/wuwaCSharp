using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoMonopolyTaskData : IMessage<DangoMonopolyTaskData>, IMessage, IEquatable<DangoMonopolyTaskData>, IDeepCloneable<DangoMonopolyTaskData>, IBufferMessage
{
	private static readonly MessageParser<DangoMonopolyTaskData> _parser = new MessageParser<DangoMonopolyTaskData>((Func<DangoMonopolyTaskData>)(() => new DangoMonopolyTaskData()));

	private UnknownFieldSet _unknownFields;

	public const int TaskIdFieldNumber = 1;

	private int taskId_;

	public const int StateFieldNumber = 2;

	private DangoMonopolyTaskState state_;

	public const int ProgressFieldNumber = 3;

	private int progress_;

	public const int TargetFieldNumber = 4;

	private int target_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DangoMonopolyTaskData> Parser => _parser;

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
	public DangoMonopolyTaskState State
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
	public int Progress
	{
		get
		{
			return progress_;
		}
		set
		{
			progress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Target
	{
		get
		{
			return target_;
		}
		set
		{
			target_ = value;
		}
	}

	public static DangoMonopolyTaskData Create()
	{
		return new DangoMonopolyTaskData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyTaskData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyTaskData(DangoMonopolyTaskData other)
		: this()
	{
		taskId_ = other.taskId_;
		state_ = other.state_;
		progress_ = other.progress_;
		target_ = other.target_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoMonopolyTaskData Clone()
	{
		return new DangoMonopolyTaskData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoMonopolyTaskData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoMonopolyTaskData other)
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
		if (Progress != other.Progress)
		{
			return false;
		}
		if (Target != other.Target)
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
		if (State != DangoMonopolyTaskState.NotCompleted)
		{
			num ^= State.GetHashCode();
		}
		if (Progress != 0)
		{
			num ^= Progress.GetHashCode();
		}
		if (Target != 0)
		{
			num ^= Target.GetHashCode();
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
		if (State != DangoMonopolyTaskState.NotCompleted)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)State);
		}
		if (Progress != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Progress);
		}
		if (Target != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Target);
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
		if (State != DangoMonopolyTaskState.NotCompleted)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		if (Progress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Progress);
		}
		if (Target != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Target);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoMonopolyTaskData other)
	{
		if (other != null)
		{
			if (other.TaskId != 0)
			{
				TaskId = other.TaskId;
			}
			if (other.State != DangoMonopolyTaskState.NotCompleted)
			{
				State = other.State;
			}
			if (other.Progress != 0)
			{
				Progress = other.Progress;
			}
			if (other.Target != 0)
			{
				Target = other.Target;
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
				State = (DangoMonopolyTaskState)input.ReadEnum();
				break;
			case 24u:
				Progress = input.ReadInt32();
				break;
			case 32u:
				Target = input.ReadInt32();
				break;
			}
		}
	}
}
