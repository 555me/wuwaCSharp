using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LongShanTaskInfo : IMessage<LongShanTaskInfo>, IMessage, IEquatable<LongShanTaskInfo>, IDeepCloneable<LongShanTaskInfo>, IBufferMessage
{
	private static readonly MessageParser<LongShanTaskInfo> _parser = new MessageParser<LongShanTaskInfo>((Func<LongShanTaskInfo>)(() => new LongShanTaskInfo()));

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

	public const int UnlockFieldNumber = 6;

	private bool unlock_;

	public const int FinishConditionsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_finishConditions_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> finishConditions_ = new RepeatedField<int>();

	public const int ConditionIdFieldNumber = 8;

	private int conditionId_;

	public const int UnlockConditionIdFieldNumber = 9;

	private int unlockConditionId_;

	public const int UnlockConditionFinishFieldNumber = 10;

	private bool unlockConditionFinish_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LongShanTaskInfo> Parser => _parser;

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
	public bool Unlock
	{
		get
		{
			return unlock_;
		}
		set
		{
			unlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> FinishConditions => finishConditions_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConditionId
	{
		get
		{
			return conditionId_;
		}
		set
		{
			conditionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnlockConditionId
	{
		get
		{
			return unlockConditionId_;
		}
		set
		{
			unlockConditionId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool UnlockConditionFinish
	{
		get
		{
			return unlockConditionFinish_;
		}
		set
		{
			unlockConditionFinish_ = value;
		}
	}

	public static LongShanTaskInfo Create()
	{
		return new LongShanTaskInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongShanTaskInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongShanTaskInfo(LongShanTaskInfo other)
		: this()
	{
		id_ = other.id_;
		current_ = other.current_;
		target_ = other.target_;
		isFinished_ = other.isFinished_;
		isTaken_ = other.isTaken_;
		unlock_ = other.unlock_;
		finishConditions_ = other.finishConditions_.Clone();
		conditionId_ = other.conditionId_;
		unlockConditionId_ = other.unlockConditionId_;
		unlockConditionFinish_ = other.unlockConditionFinish_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LongShanTaskInfo Clone()
	{
		return new LongShanTaskInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LongShanTaskInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LongShanTaskInfo other)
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
		if (Unlock != other.Unlock)
		{
			return false;
		}
		if (!finishConditions_.Equals(other.finishConditions_))
		{
			return false;
		}
		if (ConditionId != other.ConditionId)
		{
			return false;
		}
		if (UnlockConditionId != other.UnlockConditionId)
		{
			return false;
		}
		if (UnlockConditionFinish != other.UnlockConditionFinish)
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
		if (Unlock)
		{
			num ^= Unlock.GetHashCode();
		}
		num ^= ((object)finishConditions_).GetHashCode();
		if (ConditionId != 0)
		{
			num ^= ConditionId.GetHashCode();
		}
		if (UnlockConditionId != 0)
		{
			num ^= UnlockConditionId.GetHashCode();
		}
		if (UnlockConditionFinish)
		{
			num ^= UnlockConditionFinish.GetHashCode();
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
		if (Unlock)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(Unlock);
		}
		finishConditions_.WriteTo(ref output, _repeated_finishConditions_codec);
		if (ConditionId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(ConditionId);
		}
		if (UnlockConditionId != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(UnlockConditionId);
		}
		if (UnlockConditionFinish)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(UnlockConditionFinish);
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
		if (Unlock)
		{
			num += 2;
		}
		num += finishConditions_.CalculateSize(_repeated_finishConditions_codec);
		if (ConditionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConditionId);
		}
		if (UnlockConditionId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnlockConditionId);
		}
		if (UnlockConditionFinish)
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
	public void MergeFrom(LongShanTaskInfo other)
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
			if (other.Unlock)
			{
				Unlock = other.Unlock;
			}
			finishConditions_.Add((IEnumerable<int>)other.finishConditions_);
			if (other.ConditionId != 0)
			{
				ConditionId = other.ConditionId;
			}
			if (other.UnlockConditionId != 0)
			{
				UnlockConditionId = other.UnlockConditionId;
			}
			if (other.UnlockConditionFinish)
			{
				UnlockConditionFinish = other.UnlockConditionFinish;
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
				Unlock = input.ReadBool();
				break;
			case 56u:
			case 58u:
				finishConditions_.AddEntriesFrom(ref input, _repeated_finishConditions_codec);
				break;
			case 64u:
				ConditionId = input.ReadInt32();
				break;
			case 72u:
				UnlockConditionId = input.ReadInt32();
				break;
			case 80u:
				UnlockConditionFinish = input.ReadBool();
				break;
			}
		}
	}
}
