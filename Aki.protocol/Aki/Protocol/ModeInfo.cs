using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ModeInfo : IMessage<ModeInfo>, IMessage, IEquatable<ModeInfo>, IDeepCloneable<ModeInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsUnlockFieldNumber = 1;

	private bool isUnlock_;

	public const int ConditionGroupIdFieldNumber = 2;

	private int conditionGroupId_;

	public const int WaveIdFieldNumber = 3;

	private int waveId_;

	public const int KillMonsterCountFieldNumber = 4;

	private int killMonsterCount_;

	public const int IsFinishFieldNumber = 5;

	private bool isFinish_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUnlock
	{
		get
		{
			return isUnlock_;
		}
		set
		{
			isUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConditionGroupId
	{
		get
		{
			return conditionGroupId_;
		}
		set
		{
			conditionGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WaveId
	{
		get
		{
			return waveId_;
		}
		set
		{
			waveId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KillMonsterCount
	{
		get
		{
			return killMonsterCount_;
		}
		set
		{
			killMonsterCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsFinish
	{
		get
		{
			return isFinish_;
		}
		set
		{
			isFinish_ = value;
		}
	}

	public static ModeInfo Create()
	{
		return new ModeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModeInfo(ModeInfo other)
		: this()
	{
		isUnlock_ = other.isUnlock_;
		conditionGroupId_ = other.conditionGroupId_;
		waveId_ = other.waveId_;
		killMonsterCount_ = other.killMonsterCount_;
		isFinish_ = other.isFinish_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ModeInfo Clone()
	{
		return new ModeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ModeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ModeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsUnlock != other.IsUnlock)
		{
			return false;
		}
		if (ConditionGroupId != other.ConditionGroupId)
		{
			return false;
		}
		if (WaveId != other.WaveId)
		{
			return false;
		}
		if (KillMonsterCount != other.KillMonsterCount)
		{
			return false;
		}
		if (IsFinish != other.IsFinish)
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
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
		}
		if (ConditionGroupId != 0)
		{
			num ^= ConditionGroupId.GetHashCode();
		}
		if (WaveId != 0)
		{
			num ^= WaveId.GetHashCode();
		}
		if (KillMonsterCount != 0)
		{
			num ^= KillMonsterCount.GetHashCode();
		}
		if (IsFinish)
		{
			num ^= IsFinish.GetHashCode();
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
		if (IsUnlock)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsUnlock);
		}
		if (ConditionGroupId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ConditionGroupId);
		}
		if (WaveId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(WaveId);
		}
		if (KillMonsterCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(KillMonsterCount);
		}
		if (IsFinish)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsFinish);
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
		if (IsUnlock)
		{
			num += 2;
		}
		if (ConditionGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConditionGroupId);
		}
		if (WaveId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaveId);
		}
		if (KillMonsterCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillMonsterCount);
		}
		if (IsFinish)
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
	public void MergeFrom(ModeInfo other)
	{
		if (other != null)
		{
			if (other.IsUnlock)
			{
				IsUnlock = other.IsUnlock;
			}
			if (other.ConditionGroupId != 0)
			{
				ConditionGroupId = other.ConditionGroupId;
			}
			if (other.WaveId != 0)
			{
				WaveId = other.WaveId;
			}
			if (other.KillMonsterCount != 0)
			{
				KillMonsterCount = other.KillMonsterCount;
			}
			if (other.IsFinish)
			{
				IsFinish = other.IsFinish;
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
				IsUnlock = input.ReadBool();
				break;
			case 16u:
				ConditionGroupId = input.ReadInt32();
				break;
			case 24u:
				WaveId = input.ReadInt32();
				break;
			case 32u:
				KillMonsterCount = input.ReadInt32();
				break;
			case 40u:
				IsFinish = input.ReadBool();
				break;
			}
		}
	}
}
