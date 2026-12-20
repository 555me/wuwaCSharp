using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MechaSyncLevelInfo : IMessage<MechaSyncLevelInfo>, IMessage, IEquatable<MechaSyncLevelInfo>, IDeepCloneable<MechaSyncLevelInfo>, IBufferMessage
{
	private static readonly MessageParser<MechaSyncLevelInfo> _parser = new MessageParser<MechaSyncLevelInfo>((Func<MechaSyncLevelInfo>)(() => new MechaSyncLevelInfo()));

	private UnknownFieldSet _unknownFields;

	public const int LevelIdFieldNumber = 1;

	private int levelId_;

	public const int UnlockTimeFieldNumber = 2;

	private long unlockTime_;

	public const int StateFieldNumber = 3;

	private MechaSyncLevelState state_;

	public const int BestScoreFieldNumber = 4;

	private int bestScore_;

	public const int LastRoleIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_lastRoleIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> lastRoleIds_ = new RepeatedField<int>();

	public const int LastSkillBranchIdFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_lastSkillBranchId_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> lastSkillBranchId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MechaSyncLevelInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LevelId
	{
		get
		{
			return levelId_;
		}
		set
		{
			levelId_ = value;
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
	public MechaSyncLevelState State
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
	public int BestScore
	{
		get
		{
			return bestScore_;
		}
		set
		{
			bestScore_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LastRoleIds => lastRoleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LastSkillBranchId => lastSkillBranchId_;

	public static MechaSyncLevelInfo Create()
	{
		return new MechaSyncLevelInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSyncLevelInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSyncLevelInfo(MechaSyncLevelInfo other)
		: this()
	{
		levelId_ = other.levelId_;
		unlockTime_ = other.unlockTime_;
		state_ = other.state_;
		bestScore_ = other.bestScore_;
		lastRoleIds_ = other.lastRoleIds_.Clone();
		lastSkillBranchId_ = other.lastSkillBranchId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaSyncLevelInfo Clone()
	{
		return new MechaSyncLevelInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaSyncLevelInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaSyncLevelInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LevelId != other.LevelId)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (BestScore != other.BestScore)
		{
			return false;
		}
		if (!lastRoleIds_.Equals(other.lastRoleIds_))
		{
			return false;
		}
		if (!lastSkillBranchId_.Equals(other.lastSkillBranchId_))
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
		if (LevelId != 0)
		{
			num ^= LevelId.GetHashCode();
		}
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (State != MechaSyncLevelState.MechaSyncLevelLocked)
		{
			num ^= State.GetHashCode();
		}
		if (BestScore != 0)
		{
			num ^= BestScore.GetHashCode();
		}
		num ^= ((object)lastRoleIds_).GetHashCode();
		num ^= ((object)lastSkillBranchId_).GetHashCode();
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
		if (LevelId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LevelId);
		}
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(UnlockTime);
		}
		if (State != MechaSyncLevelState.MechaSyncLevelLocked)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)State);
		}
		if (BestScore != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(BestScore);
		}
		lastRoleIds_.WriteTo(ref output, _repeated_lastRoleIds_codec);
		lastSkillBranchId_.WriteTo(ref output, _repeated_lastSkillBranchId_codec);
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
		if (LevelId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LevelId);
		}
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (State != MechaSyncLevelState.MechaSyncLevelLocked)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		if (BestScore != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BestScore);
		}
		num += lastRoleIds_.CalculateSize(_repeated_lastRoleIds_codec);
		num += lastSkillBranchId_.CalculateSize(_repeated_lastSkillBranchId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaSyncLevelInfo other)
	{
		if (other != null)
		{
			if (other.LevelId != 0)
			{
				LevelId = other.LevelId;
			}
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
			}
			if (other.State != MechaSyncLevelState.MechaSyncLevelLocked)
			{
				State = other.State;
			}
			if (other.BestScore != 0)
			{
				BestScore = other.BestScore;
			}
			lastRoleIds_.Add((IEnumerable<int>)other.lastRoleIds_);
			lastSkillBranchId_.Add((IEnumerable<int>)other.lastSkillBranchId_);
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
				LevelId = input.ReadInt32();
				break;
			case 16u:
				UnlockTime = input.ReadInt64();
				break;
			case 24u:
				State = (MechaSyncLevelState)input.ReadEnum();
				break;
			case 32u:
				BestScore = input.ReadInt32();
				break;
			case 40u:
			case 42u:
				lastRoleIds_.AddEntriesFrom(ref input, _repeated_lastRoleIds_codec);
				break;
			case 48u:
			case 50u:
				lastSkillBranchId_.AddEntriesFrom(ref input, _repeated_lastSkillBranchId_codec);
				break;
			}
		}
	}
}
