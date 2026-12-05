using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LivenessTask : IMessage<LivenessTask>, IMessage, IEquatable<LivenessTask>, IDeepCloneable<LivenessTask>, IBufferMessage
{
	private static readonly MessageParser<LivenessTask> _parser = new MessageParser<LivenessTask>((Func<LivenessTask>)(() => new LivenessTask()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int CurrentFieldNumber = 2;

	private int current_;

	public const int TargetFieldNumber = 3;

	private int target_;

	public const int IsFinishedFieldNumber = 4;

	private bool isFinished_;

	public const int IsTakenFieldNumber = 5;

	private bool isTaken_;

	public const int IsConditionUnlockFieldNumber = 6;

	private bool isConditionUnlock_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LivenessTask> Parser => _parser;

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
	public bool IsFinished
	{
		get
		{
			return isFinished_;
		}
		set
		{
			isFinished_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsTaken
	{
		get
		{
			return isTaken_;
		}
		set
		{
			isTaken_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsConditionUnlock
	{
		get
		{
			return isConditionUnlock_;
		}
		set
		{
			isConditionUnlock_ = value;
		}
	}

	public static LivenessTask Create()
	{
		return new LivenessTask();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LivenessTask()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LivenessTask(LivenessTask other)
		: this()
	{
		id_ = other.id_;
		current_ = other.current_;
		target_ = other.target_;
		isFinished_ = other.isFinished_;
		isTaken_ = other.isTaken_;
		isConditionUnlock_ = other.isConditionUnlock_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LivenessTask Clone()
	{
		return new LivenessTask(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LivenessTask);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LivenessTask other)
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
		if (IsFinished != other.IsFinished)
		{
			return false;
		}
		if (IsTaken != other.IsTaken)
		{
			return false;
		}
		if (IsConditionUnlock != other.IsConditionUnlock)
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
		if (IsFinished)
		{
			num ^= IsFinished.GetHashCode();
		}
		if (IsTaken)
		{
			num ^= IsTaken.GetHashCode();
		}
		if (IsConditionUnlock)
		{
			num ^= IsConditionUnlock.GetHashCode();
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
		if (IsFinished)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsFinished);
		}
		if (IsTaken)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsTaken);
		}
		if (IsConditionUnlock)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsConditionUnlock);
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
		if (IsFinished)
		{
			num += 2;
		}
		if (IsTaken)
		{
			num += 2;
		}
		if (IsConditionUnlock)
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
	public void MergeFrom(LivenessTask other)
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
			if (other.IsFinished)
			{
				IsFinished = other.IsFinished;
			}
			if (other.IsTaken)
			{
				IsTaken = other.IsTaken;
			}
			if (other.IsConditionUnlock)
			{
				IsConditionUnlock = other.IsConditionUnlock;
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
				IsFinished = input.ReadBool();
				break;
			case 40u:
				IsTaken = input.ReadBool();
				break;
			case 48u:
				IsConditionUnlock = input.ReadBool();
				break;
			}
		}
	}
}
