using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NewJourneyTask : IMessage<NewJourneyTask>, IMessage, IEquatable<NewJourneyTask>, IDeepCloneable<NewJourneyTask>, IBufferMessage
{
	private static readonly MessageParser<NewJourneyTask> _parser = new MessageParser<NewJourneyTask>((Func<NewJourneyTask>)(() => new NewJourneyTask()));

	private UnknownFieldSet _unknownFields;

	public const int TaskIdxFieldNumber = 1;

	private int taskIdx_;

	public const int CanJumpFieldNumber = 2;

	private bool canJump_;

	public const int CompleteFieldNumber = 3;

	private bool complete_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NewJourneyTask> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TaskIdx
	{
		get
		{
			return taskIdx_;
		}
		set
		{
			taskIdx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanJump
	{
		get
		{
			return canJump_;
		}
		set
		{
			canJump_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Complete
	{
		get
		{
			return complete_;
		}
		set
		{
			complete_ = value;
		}
	}

	public static NewJourneyTask Create()
	{
		return new NewJourneyTask();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewJourneyTask()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewJourneyTask(NewJourneyTask other)
		: this()
	{
		taskIdx_ = other.taskIdx_;
		canJump_ = other.canJump_;
		complete_ = other.complete_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NewJourneyTask Clone()
	{
		return new NewJourneyTask(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NewJourneyTask);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NewJourneyTask other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TaskIdx != other.TaskIdx)
		{
			return false;
		}
		if (CanJump != other.CanJump)
		{
			return false;
		}
		if (Complete != other.Complete)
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
		if (TaskIdx != 0)
		{
			num ^= TaskIdx.GetHashCode();
		}
		if (CanJump)
		{
			num ^= CanJump.GetHashCode();
		}
		if (Complete)
		{
			num ^= Complete.GetHashCode();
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
		if (TaskIdx != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TaskIdx);
		}
		if (CanJump)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(CanJump);
		}
		if (Complete)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(Complete);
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
		if (TaskIdx != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TaskIdx);
		}
		if (CanJump)
		{
			num += 2;
		}
		if (Complete)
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
	public void MergeFrom(NewJourneyTask other)
	{
		if (other != null)
		{
			if (other.TaskIdx != 0)
			{
				TaskIdx = other.TaskIdx;
			}
			if (other.CanJump)
			{
				CanJump = other.CanJump;
			}
			if (other.Complete)
			{
				Complete = other.Complete;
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
				TaskIdx = input.ReadInt32();
				break;
			case 16u:
				CanJump = input.ReadBool();
				break;
			case 24u:
				Complete = input.ReadBool();
				break;
			}
		}
	}
}
