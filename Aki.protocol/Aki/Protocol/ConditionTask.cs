using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ConditionTask : IMessage<ConditionTask>, IMessage, IEquatable<ConditionTask>, IDeepCloneable<ConditionTask>, IBufferMessage
{
	private static readonly MessageParser<ConditionTask> _parser = new MessageParser<ConditionTask>((Func<ConditionTask>)(() => new ConditionTask()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int CurrentFieldNumber = 2;

	private int current_;

	public const int TargetFieldNumber = 3;

	private int target_;

	public const int StatusFieldNumber = 4;

	private ConditionTaskState status_;

	public const int FinishTimesFieldNumber = 5;

	private int finishTimes_;

	public const int TotalFinishTimesFieldNumber = 6;

	private int totalFinishTimes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConditionTask> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Current
	{
		get
		{
			return current_;
		}
		set
		{
			current_ = value;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionTaskState Status
	{
		get
		{
			return status_;
		}
		set
		{
			status_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FinishTimes
	{
		get
		{
			return finishTimes_;
		}
		set
		{
			finishTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalFinishTimes
	{
		get
		{
			return totalFinishTimes_;
		}
		set
		{
			totalFinishTimes_ = value;
		}
	}

	public static ConditionTask Create()
	{
		return new ConditionTask();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionTask()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionTask(ConditionTask other)
		: this()
	{
		id_ = other.id_;
		current_ = other.current_;
		target_ = other.target_;
		status_ = other.status_;
		finishTimes_ = other.finishTimes_;
		totalFinishTimes_ = other.totalFinishTimes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionTask Clone()
	{
		return new ConditionTask(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConditionTask);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConditionTask other)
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
		if (Current != other.Current)
		{
			return false;
		}
		if (Target != other.Target)
		{
			return false;
		}
		if (Status != other.Status)
		{
			return false;
		}
		if (FinishTimes != other.FinishTimes)
		{
			return false;
		}
		if (TotalFinishTimes != other.TotalFinishTimes)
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (Current != 0)
		{
			num ^= Current.GetHashCode();
		}
		if (Target != 0)
		{
			num ^= Target.GetHashCode();
		}
		if (Status != ConditionTaskState.ConditionTaskRunning)
		{
			num ^= Status.GetHashCode();
		}
		if (FinishTimes != 0)
		{
			num ^= FinishTimes.GetHashCode();
		}
		if (TotalFinishTimes != 0)
		{
			num ^= TotalFinishTimes.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (Current != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Current);
		}
		if (Target != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Target);
		}
		if (Status != ConditionTaskState.ConditionTaskRunning)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)Status);
		}
		if (FinishTimes != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(FinishTimes);
		}
		if (TotalFinishTimes != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(TotalFinishTimes);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (Current != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Current);
		}
		if (Target != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Target);
		}
		if (Status != ConditionTaskState.ConditionTaskRunning)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Status);
		}
		if (FinishTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FinishTimes);
		}
		if (TotalFinishTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalFinishTimes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConditionTask other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.Current != 0)
			{
				Current = other.Current;
			}
			if (other.Target != 0)
			{
				Target = other.Target;
			}
			if (other.Status != ConditionTaskState.ConditionTaskRunning)
			{
				Status = other.Status;
			}
			if (other.FinishTimes != 0)
			{
				FinishTimes = other.FinishTimes;
			}
			if (other.TotalFinishTimes != 0)
			{
				TotalFinishTimes = other.TotalFinishTimes;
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
				Id = input.ReadInt32();
				break;
			case 16u:
				Current = input.ReadInt32();
				break;
			case 24u:
				Target = input.ReadInt32();
				break;
			case 32u:
				Status = (ConditionTaskState)input.ReadEnum();
				break;
			case 40u:
				FinishTimes = input.ReadInt32();
				break;
			case 48u:
				TotalFinishTimes = input.ReadInt32();
				break;
			}
		}
	}
}
