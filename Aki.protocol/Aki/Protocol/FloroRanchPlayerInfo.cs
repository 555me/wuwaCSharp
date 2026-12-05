using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloroRanchPlayerInfo : IMessage<FloroRanchPlayerInfo>, IMessage, IEquatable<FloroRanchPlayerInfo>, IDeepCloneable<FloroRanchPlayerInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockCardsFieldNumber = 1;

	private static readonly FieldCodec<FloroUnLockInfo> _repeated_unlockCards_codec = FieldCodec.ForMessage<FloroUnLockInfo>(10u, FloroUnLockInfo.Parser);

	private readonly RepeatedField<FloroUnLockInfo> unlockCards_ = new RepeatedField<FloroUnLockInfo>();

	public const int UnlockTechFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_unlockTech_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> unlockTech_ = new RepeatedField<int>();

	public const int UnlockToysFieldNumber = 3;

	private static readonly FieldCodec<FloroUnLockInfo> _repeated_unlockToys_codec = FieldCodec.ForMessage<FloroUnLockInfo>(26u, FloroUnLockInfo.Parser);

	private readonly RepeatedField<FloroUnLockInfo> unlockToys_ = new RepeatedField<FloroUnLockInfo>();

	public const int UnlockSkillIdsFieldNumber = 5;

	private static readonly FieldCodec<FloroUnLockInfo> _repeated_unlockSkillIds_codec = FieldCodec.ForMessage<FloroUnLockInfo>(42u, FloroUnLockInfo.Parser);

	private readonly RepeatedField<FloroUnLockInfo> unlockSkillIds_ = new RepeatedField<FloroUnLockInfo>();

	public const int RewardMilestonesFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_rewardMilestones_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> rewardMilestones_ = new RepeatedField<int>();

	public const int RaceUnLockInfoFieldNumber = 9;

	private static readonly FieldCodec<FloroUnLockInfo> _repeated_raceUnLockInfo_codec = FieldCodec.ForMessage<FloroUnLockInfo>(74u, FloroUnLockInfo.Parser);

	private readonly RepeatedField<FloroUnLockInfo> raceUnLockInfo_ = new RepeatedField<FloroUnLockInfo>();

	public const int FloroSubInsInfoFieldNumber = 10;

	private static readonly FieldCodec<FloroSubInsInfo> _repeated_floroSubInsInfo_codec = FieldCodec.ForMessage<FloroSubInsInfo>(82u, Aki.Protocol.FloroSubInsInfo.Parser);

	private readonly RepeatedField<FloroSubInsInfo> floroSubInsInfo_ = new RepeatedField<FloroSubInsInfo>();

	public const int ConditionTasksFieldNumber = 11;

	private static readonly FieldCodec<ConditionTask> _repeated_conditionTasks_codec = FieldCodec.ForMessage<ConditionTask>(90u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> conditionTasks_ = new RepeatedField<ConditionTask>();

	public const int SubInsHistoryFieldNumber = 13;

	private static readonly FieldCodec<FloroRanchSubInsRecord> _repeated_subInsHistory_codec = FieldCodec.ForMessage<FloroRanchSubInsRecord>(106u, FloroRanchSubInsRecord.Parser);

	private readonly RepeatedField<FloroRanchSubInsRecord> subInsHistory_ = new RepeatedField<FloroRanchSubInsRecord>();

	public const int ReadSubInsIdFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_readSubInsId_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> readSubInsId_ = new RepeatedField<int>();

	public const int AnimationFieldNumber = 15;

	private bool animation_;

	public const int LimitOpenTimeFieldNumber = 16;

	private long limitOpenTime_;

	public const int LimitCloseTimeFieldNumber = 17;

	private long limitCloseTime_;

	public const int InsUnLockConditionFieldNumber = 18;

	private static readonly FieldCodec<FloroUnLockInfo> _repeated_insUnLockCondition_codec = FieldCodec.ForMessage<FloroUnLockInfo>(146u, FloroUnLockInfo.Parser);

	private readonly RepeatedField<FloroUnLockInfo> insUnLockCondition_ = new RepeatedField<FloroUnLockInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroUnLockInfo> UnlockCards => unlockCards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockTech => unlockTech_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroUnLockInfo> UnlockToys => unlockToys_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroUnLockInfo> UnlockSkillIds => unlockSkillIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardMilestones => rewardMilestones_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroUnLockInfo> RaceUnLockInfo => raceUnLockInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroSubInsInfo> FloroSubInsInfo => floroSubInsInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> ConditionTasks => conditionTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroRanchSubInsRecord> SubInsHistory => subInsHistory_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ReadSubInsId => readSubInsId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Animation
	{
		get
		{
			return animation_;
		}
		set
		{
			animation_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitOpenTime
	{
		get
		{
			return limitOpenTime_;
		}
		set
		{
			limitOpenTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitCloseTime
	{
		get
		{
			return limitCloseTime_;
		}
		set
		{
			limitCloseTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroUnLockInfo> InsUnLockCondition => insUnLockCondition_;

	public static FloroRanchPlayerInfo Create()
	{
		return new FloroRanchPlayerInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayerInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayerInfo(FloroRanchPlayerInfo other)
		: this()
	{
		unlockCards_ = other.unlockCards_.Clone();
		unlockTech_ = other.unlockTech_.Clone();
		unlockToys_ = other.unlockToys_.Clone();
		unlockSkillIds_ = other.unlockSkillIds_.Clone();
		rewardMilestones_ = other.rewardMilestones_.Clone();
		raceUnLockInfo_ = other.raceUnLockInfo_.Clone();
		floroSubInsInfo_ = other.floroSubInsInfo_.Clone();
		conditionTasks_ = other.conditionTasks_.Clone();
		subInsHistory_ = other.subInsHistory_.Clone();
		readSubInsId_ = other.readSubInsId_.Clone();
		animation_ = other.animation_;
		limitOpenTime_ = other.limitOpenTime_;
		limitCloseTime_ = other.limitCloseTime_;
		insUnLockCondition_ = other.insUnLockCondition_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlayerInfo Clone()
	{
		return new FloroRanchPlayerInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchPlayerInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchPlayerInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!unlockCards_.Equals(other.unlockCards_))
		{
			return false;
		}
		if (!unlockTech_.Equals(other.unlockTech_))
		{
			return false;
		}
		if (!unlockToys_.Equals(other.unlockToys_))
		{
			return false;
		}
		if (!unlockSkillIds_.Equals(other.unlockSkillIds_))
		{
			return false;
		}
		if (!rewardMilestones_.Equals(other.rewardMilestones_))
		{
			return false;
		}
		if (!raceUnLockInfo_.Equals(other.raceUnLockInfo_))
		{
			return false;
		}
		if (!floroSubInsInfo_.Equals(other.floroSubInsInfo_))
		{
			return false;
		}
		if (!conditionTasks_.Equals(other.conditionTasks_))
		{
			return false;
		}
		if (!subInsHistory_.Equals(other.subInsHistory_))
		{
			return false;
		}
		if (!readSubInsId_.Equals(other.readSubInsId_))
		{
			return false;
		}
		if (Animation != other.Animation)
		{
			return false;
		}
		if (LimitOpenTime != other.LimitOpenTime)
		{
			return false;
		}
		if (LimitCloseTime != other.LimitCloseTime)
		{
			return false;
		}
		if (!insUnLockCondition_.Equals(other.insUnLockCondition_))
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
		num ^= ((object)unlockCards_).GetHashCode();
		num ^= ((object)unlockTech_).GetHashCode();
		num ^= ((object)unlockToys_).GetHashCode();
		num ^= ((object)unlockSkillIds_).GetHashCode();
		num ^= ((object)rewardMilestones_).GetHashCode();
		num ^= ((object)raceUnLockInfo_).GetHashCode();
		num ^= ((object)floroSubInsInfo_).GetHashCode();
		num ^= ((object)conditionTasks_).GetHashCode();
		num ^= ((object)subInsHistory_).GetHashCode();
		num ^= ((object)readSubInsId_).GetHashCode();
		if (Animation)
		{
			num ^= Animation.GetHashCode();
		}
		if (LimitOpenTime != 0L)
		{
			num ^= LimitOpenTime.GetHashCode();
		}
		if (LimitCloseTime != 0L)
		{
			num ^= LimitCloseTime.GetHashCode();
		}
		num ^= ((object)insUnLockCondition_).GetHashCode();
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
		unlockCards_.WriteTo(ref output, _repeated_unlockCards_codec);
		unlockTech_.WriteTo(ref output, _repeated_unlockTech_codec);
		unlockToys_.WriteTo(ref output, _repeated_unlockToys_codec);
		unlockSkillIds_.WriteTo(ref output, _repeated_unlockSkillIds_codec);
		rewardMilestones_.WriteTo(ref output, _repeated_rewardMilestones_codec);
		raceUnLockInfo_.WriteTo(ref output, _repeated_raceUnLockInfo_codec);
		floroSubInsInfo_.WriteTo(ref output, _repeated_floroSubInsInfo_codec);
		conditionTasks_.WriteTo(ref output, _repeated_conditionTasks_codec);
		subInsHistory_.WriteTo(ref output, _repeated_subInsHistory_codec);
		readSubInsId_.WriteTo(ref output, _repeated_readSubInsId_codec);
		if (Animation)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(Animation);
		}
		if (LimitOpenTime != 0L)
		{
			output.WriteRawTag((byte)128, (byte)1);
			output.WriteInt64(LimitOpenTime);
		}
		if (LimitCloseTime != 0L)
		{
			output.WriteRawTag((byte)136, (byte)1);
			output.WriteInt64(LimitCloseTime);
		}
		insUnLockCondition_.WriteTo(ref output, _repeated_insUnLockCondition_codec);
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
		num += unlockCards_.CalculateSize(_repeated_unlockCards_codec);
		num += unlockTech_.CalculateSize(_repeated_unlockTech_codec);
		num += unlockToys_.CalculateSize(_repeated_unlockToys_codec);
		num += unlockSkillIds_.CalculateSize(_repeated_unlockSkillIds_codec);
		num += rewardMilestones_.CalculateSize(_repeated_rewardMilestones_codec);
		num += raceUnLockInfo_.CalculateSize(_repeated_raceUnLockInfo_codec);
		num += floroSubInsInfo_.CalculateSize(_repeated_floroSubInsInfo_codec);
		num += conditionTasks_.CalculateSize(_repeated_conditionTasks_codec);
		num += subInsHistory_.CalculateSize(_repeated_subInsHistory_codec);
		num += readSubInsId_.CalculateSize(_repeated_readSubInsId_codec);
		if (Animation)
		{
			num += 2;
		}
		if (LimitOpenTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LimitOpenTime);
		}
		if (LimitCloseTime != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LimitCloseTime);
		}
		num += insUnLockCondition_.CalculateSize(_repeated_insUnLockCondition_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchPlayerInfo other)
	{
		if (other != null)
		{
			unlockCards_.Add((IEnumerable<FloroUnLockInfo>)other.unlockCards_);
			unlockTech_.Add((IEnumerable<int>)other.unlockTech_);
			unlockToys_.Add((IEnumerable<FloroUnLockInfo>)other.unlockToys_);
			unlockSkillIds_.Add((IEnumerable<FloroUnLockInfo>)other.unlockSkillIds_);
			rewardMilestones_.Add((IEnumerable<int>)other.rewardMilestones_);
			raceUnLockInfo_.Add((IEnumerable<FloroUnLockInfo>)other.raceUnLockInfo_);
			floroSubInsInfo_.Add((IEnumerable<FloroSubInsInfo>)other.floroSubInsInfo_);
			conditionTasks_.Add((IEnumerable<ConditionTask>)other.conditionTasks_);
			subInsHistory_.Add((IEnumerable<FloroRanchSubInsRecord>)other.subInsHistory_);
			readSubInsId_.Add((IEnumerable<int>)other.readSubInsId_);
			if (other.Animation)
			{
				Animation = other.Animation;
			}
			if (other.LimitOpenTime != 0L)
			{
				LimitOpenTime = other.LimitOpenTime;
			}
			if (other.LimitCloseTime != 0L)
			{
				LimitCloseTime = other.LimitCloseTime;
			}
			insUnLockCondition_.Add((IEnumerable<FloroUnLockInfo>)other.insUnLockCondition_);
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
			case 10u:
				unlockCards_.AddEntriesFrom(ref input, _repeated_unlockCards_codec);
				break;
			case 16u:
			case 18u:
				unlockTech_.AddEntriesFrom(ref input, _repeated_unlockTech_codec);
				break;
			case 26u:
				unlockToys_.AddEntriesFrom(ref input, _repeated_unlockToys_codec);
				break;
			case 42u:
				unlockSkillIds_.AddEntriesFrom(ref input, _repeated_unlockSkillIds_codec);
				break;
			case 56u:
			case 58u:
				rewardMilestones_.AddEntriesFrom(ref input, _repeated_rewardMilestones_codec);
				break;
			case 74u:
				raceUnLockInfo_.AddEntriesFrom(ref input, _repeated_raceUnLockInfo_codec);
				break;
			case 82u:
				floroSubInsInfo_.AddEntriesFrom(ref input, _repeated_floroSubInsInfo_codec);
				break;
			case 90u:
				conditionTasks_.AddEntriesFrom(ref input, _repeated_conditionTasks_codec);
				break;
			case 106u:
				subInsHistory_.AddEntriesFrom(ref input, _repeated_subInsHistory_codec);
				break;
			case 112u:
			case 114u:
				readSubInsId_.AddEntriesFrom(ref input, _repeated_readSubInsId_codec);
				break;
			case 120u:
				Animation = input.ReadBool();
				break;
			case 128u:
				LimitOpenTime = input.ReadInt64();
				break;
			case 136u:
				LimitCloseTime = input.ReadInt64();
				break;
			case 146u:
				insUnLockCondition_.AddEntriesFrom(ref input, _repeated_insUnLockCondition_codec);
				break;
			}
		}
	}
}
