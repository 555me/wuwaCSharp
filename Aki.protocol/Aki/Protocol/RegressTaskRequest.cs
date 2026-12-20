using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RegressTaskRequest)]
public sealed class RegressTaskRequest : IMessage<RegressTaskRequest>, IMessage, IEquatable<RegressTaskRequest>, IDeepCloneable<RegressTaskRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RewardTypeFieldNumber = 3;

	private RegressTaskTypeEnum rewardType_;

	public const int TaskIdFieldNumber = 14;

	private int taskId_;

	public const int ActivityIdFieldNumber = 5;

	private int activityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegressTaskTypeEnum RewardType
	{
		get
		{
			return rewardType_;
		}
		set
		{
			rewardType_ = value;
		}
	}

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
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	public static RegressTaskRequest Create()
	{
		return new RegressTaskRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegressTaskRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegressTaskRequest(RegressTaskRequest other)
		: this()
	{
		rewardType_ = other.rewardType_;
		taskId_ = other.taskId_;
		activityId_ = other.activityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RegressTaskRequest Clone()
	{
		return new RegressTaskRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RegressTaskRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RegressTaskRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RewardType != other.RewardType)
		{
			return false;
		}
		if (TaskId != other.TaskId)
		{
			return false;
		}
		if (ActivityId != other.ActivityId)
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
		if (RewardType != RegressTaskTypeEnum.TaskReward)
		{
			num ^= RewardType.GetHashCode();
		}
		if (TaskId != 0)
		{
			num ^= TaskId.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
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
		if (RewardType != RegressTaskTypeEnum.TaskReward)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)RewardType);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(ActivityId);
		}
		if (TaskId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(TaskId);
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
		if (RewardType != RegressTaskTypeEnum.TaskReward)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RewardType);
		}
		if (TaskId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TaskId);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RegressTaskRequest other)
	{
		if (other != null)
		{
			if (other.RewardType != RegressTaskTypeEnum.TaskReward)
			{
				RewardType = other.RewardType;
			}
			if (other.TaskId != 0)
			{
				TaskId = other.TaskId;
			}
			if (other.ActivityId != 0)
			{
				ActivityId = other.ActivityId;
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
				RewardType = (RegressTaskTypeEnum)input.ReadEnum();
				break;
			case 40u:
				ActivityId = input.ReadInt32();
				break;
			case 112u:
				TaskId = input.ReadInt32();
				break;
			}
		}
	}
}
