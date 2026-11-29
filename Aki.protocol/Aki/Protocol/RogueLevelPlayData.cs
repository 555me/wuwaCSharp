using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueLevelPlayData : IMessage<RogueLevelPlayData>, IMessage, IEquatable<RogueLevelPlayData>, IDeepCloneable<RogueLevelPlayData>, IBufferMessage
{
	private static readonly MessageParser<RogueLevelPlayData> _parser = new MessageParser<RogueLevelPlayData>((Func<RogueLevelPlayData>)(() => new RogueLevelPlayData()));

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int index_;

	public const int LevelPlayIdFieldNumber = 2;

	private int levelPlayId_;

	public const int RewardFieldNumber = 3;

	private SignState reward_;

	public const int IsUnlockFieldNumber = 4;

	private bool isUnlock_;

	public const int UnlockTimeFieldNumber = 5;

	private long unlockTime_;

	public const int RecordFieldNumber = 6;

	private int record_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RogueLevelPlayData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelPlayId
	{
		get
		{
			return levelPlayId_;
		}
		set
		{
			levelPlayId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SignState Reward
	{
		get
		{
			return reward_;
		}
		set
		{
			reward_ = value;
		}
	}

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
	public long UnlockTime
	{
		get
		{
			return unlockTime_;
		}
		set
		{
			unlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Record
	{
		get
		{
			return record_;
		}
		set
		{
			record_ = value;
		}
	}

	public static RogueLevelPlayData Create()
	{
		return new RogueLevelPlayData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueLevelPlayData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueLevelPlayData(RogueLevelPlayData other)
		: this()
	{
		index_ = other.index_;
		levelPlayId_ = other.levelPlayId_;
		reward_ = other.reward_;
		isUnlock_ = other.isUnlock_;
		unlockTime_ = other.unlockTime_;
		record_ = other.record_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueLevelPlayData Clone()
	{
		return new RogueLevelPlayData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueLevelPlayData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueLevelPlayData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (LevelPlayId != other.LevelPlayId)
		{
			return false;
		}
		if (Reward != other.Reward)
		{
			return false;
		}
		if (IsUnlock != other.IsUnlock)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (Record != other.Record)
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
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (LevelPlayId != 0)
		{
			num ^= LevelPlayId.GetHashCode();
		}
		if (Reward != SignState.Lock)
		{
			num ^= Reward.GetHashCode();
		}
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
		}
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (Record != 0)
		{
			num ^= Record.GetHashCode();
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
		if (Index != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Index);
		}
		if (LevelPlayId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LevelPlayId);
		}
		if (Reward != SignState.Lock)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)Reward);
		}
		if (IsUnlock)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsUnlock);
		}
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(UnlockTime);
		}
		if (Record != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(Record);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (LevelPlayId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelPlayId);
		}
		if (Reward != SignState.Lock)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Reward);
		}
		if (IsUnlock)
		{
			num += 2;
		}
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (Record != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Record);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueLevelPlayData other)
	{
		if (other != null)
		{
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.LevelPlayId != 0)
			{
				LevelPlayId = other.LevelPlayId;
			}
			if (other.Reward != SignState.Lock)
			{
				Reward = other.Reward;
			}
			if (other.IsUnlock)
			{
				IsUnlock = other.IsUnlock;
			}
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
			}
			if (other.Record != 0)
			{
				Record = other.Record;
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
				Index = input.ReadInt32();
				break;
			case 16u:
				LevelPlayId = input.ReadInt32();
				break;
			case 24u:
				Reward = (SignState)input.ReadEnum();
				break;
			case 32u:
				IsUnlock = input.ReadBool();
				break;
			case 40u:
				UnlockTime = input.ReadInt64();
				break;
			case 48u:
				Record = input.ReadInt32();
				break;
			}
		}
	}
}
