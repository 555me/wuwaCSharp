using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameMatchBadgeTrialTaskUpdateAction : IMessage<DiceGameMatchBadgeTrialTaskUpdateAction>, IMessage, IEquatable<DiceGameMatchBadgeTrialTaskUpdateAction>, IDeepCloneable<DiceGameMatchBadgeTrialTaskUpdateAction>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TaskInfoFieldNumber = 1;

	private DiceGameBadgeTrialTaskInfo taskInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameBadgeTrialTaskInfo TaskInfo
	{
		get
		{
			return taskInfo_;
		}
		set
		{
			taskInfo_ = value;
		}
	}

	public static DiceGameMatchBadgeTrialTaskUpdateAction Create()
	{
		return new DiceGameMatchBadgeTrialTaskUpdateAction();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchBadgeTrialTaskUpdateAction()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchBadgeTrialTaskUpdateAction(DiceGameMatchBadgeTrialTaskUpdateAction other)
		: this()
	{
		taskInfo_ = ((other.taskInfo_ != null) ? other.taskInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchBadgeTrialTaskUpdateAction Clone()
	{
		return new DiceGameMatchBadgeTrialTaskUpdateAction(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchBadgeTrialTaskUpdateAction);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchBadgeTrialTaskUpdateAction other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TaskInfo, other.TaskInfo))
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
		if (taskInfo_ != null)
		{
			num ^= TaskInfo.GetHashCode();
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
		if (taskInfo_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)TaskInfo);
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
		if (taskInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TaskInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchBadgeTrialTaskUpdateAction other)
	{
		if (other == null)
		{
			return;
		}
		if (other.taskInfo_ != null)
		{
			if (taskInfo_ == null)
			{
				TaskInfo = new DiceGameBadgeTrialTaskInfo();
			}
			TaskInfo.MergeFrom(other.TaskInfo);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (taskInfo_ == null)
			{
				TaskInfo = new DiceGameBadgeTrialTaskInfo();
			}
			input.ReadMessage((IMessage)(object)TaskInfo);
		}
	}
}
