using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefenseActivityInfo : IMessage<TrapDefenseActivityInfo>, IMessage, IEquatable<TrapDefenseActivityInfo>, IDeepCloneable<TrapDefenseActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockTechNodesFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_unlockTechNodes_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> unlockTechNodes_ = new RepeatedField<int>();

	public const int SpecialRewardsFieldNumber = 2;

	private static readonly FieldCodec<TrapDefenseRewardInfo> _repeated_specialRewards_codec = FieldCodec.ForMessage<TrapDefenseRewardInfo>(18u, TrapDefenseRewardInfo.Parser);

	private readonly RepeatedField<TrapDefenseRewardInfo> specialRewards_ = new RepeatedField<TrapDefenseRewardInfo>();

	public const int RewardsFieldNumber = 3;

	private static readonly FieldCodec<TrapDefenseRewardInfo> _repeated_rewards_codec = FieldCodec.ForMessage<TrapDefenseRewardInfo>(26u, TrapDefenseRewardInfo.Parser);

	private readonly RepeatedField<TrapDefenseRewardInfo> rewards_ = new RepeatedField<TrapDefenseRewardInfo>();

	public const int AuxiliariesFieldNumber = 4;

	private static readonly FieldCodec<TrapDefenseAuxiliaryInfo> _repeated_auxiliaries_codec = FieldCodec.ForMessage<TrapDefenseAuxiliaryInfo>(34u, TrapDefenseAuxiliaryInfo.Parser);

	private readonly RepeatedField<TrapDefenseAuxiliaryInfo> auxiliaries_ = new RepeatedField<TrapDefenseAuxiliaryInfo>();

	public const int BuildingsFieldNumber = 5;

	private static readonly FieldCodec<TrapDefenseBuildingInfo> _repeated_buildings_codec = FieldCodec.ForMessage<TrapDefenseBuildingInfo>(42u, TrapDefenseBuildingInfo.Parser);

	private readonly RepeatedField<TrapDefenseBuildingInfo> buildings_ = new RepeatedField<TrapDefenseBuildingInfo>();

	public const int ChallengesFieldNumber = 6;

	private static readonly FieldCodec<TrapDefenseChallengeInfo> _repeated_challenges_codec = FieldCodec.ForMessage<TrapDefenseChallengeInfo>(50u, TrapDefenseChallengeInfo.Parser);

	private readonly RepeatedField<TrapDefenseChallengeInfo> challenges_ = new RepeatedField<TrapDefenseChallengeInfo>();

	public const int LimitBeginTimeFieldNumber = 7;

	private long limitBeginTime_;

	public const int LimitEndTimeFieldNumber = 8;

	private long limitEndTime_;

	public const int UnlockBdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_unlockBds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> unlockBds_ = new RepeatedField<int>();

	public const int TotalTechPointFieldNumber = 10;

	private int totalTechPoint_;

	public const int LeftTechPointFieldNumber = 11;

	private int leftTechPoint_;

	public const int LeftLevelUpPointFieldNumber = 12;

	private int leftLevelUpPoint_;

	public const int TotalLevelUpPointFieldNumber = 13;

	private int totalLevelUpPoint_;

	public const int UnlockBdGroupsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_unlockBdGroups_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> unlockBdGroups_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockTechNodes => unlockTechNodes_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrapDefenseRewardInfo> SpecialRewards => specialRewards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrapDefenseRewardInfo> Rewards => rewards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrapDefenseAuxiliaryInfo> Auxiliaries => auxiliaries_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrapDefenseBuildingInfo> Buildings => buildings_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<TrapDefenseChallengeInfo> Challenges => challenges_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitBeginTime
	{
		get
		{
			return limitBeginTime_;
		}
		set
		{
			limitBeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitEndTime
	{
		get
		{
			return limitEndTime_;
		}
		set
		{
			limitEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockBds => unlockBds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalTechPoint
	{
		get
		{
			return totalTechPoint_;
		}
		set
		{
			totalTechPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LeftTechPoint
	{
		get
		{
			return leftTechPoint_;
		}
		set
		{
			leftTechPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LeftLevelUpPoint
	{
		get
		{
			return leftLevelUpPoint_;
		}
		set
		{
			leftLevelUpPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalLevelUpPoint
	{
		get
		{
			return totalLevelUpPoint_;
		}
		set
		{
			totalLevelUpPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockBdGroups => unlockBdGroups_;

	public static TrapDefenseActivityInfo Create()
	{
		return new TrapDefenseActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseActivityInfo(TrapDefenseActivityInfo other)
		: this()
	{
		unlockTechNodes_ = other.unlockTechNodes_.Clone();
		specialRewards_ = other.specialRewards_.Clone();
		rewards_ = other.rewards_.Clone();
		auxiliaries_ = other.auxiliaries_.Clone();
		buildings_ = other.buildings_.Clone();
		challenges_ = other.challenges_.Clone();
		limitBeginTime_ = other.limitBeginTime_;
		limitEndTime_ = other.limitEndTime_;
		unlockBds_ = other.unlockBds_.Clone();
		totalTechPoint_ = other.totalTechPoint_;
		leftTechPoint_ = other.leftTechPoint_;
		leftLevelUpPoint_ = other.leftLevelUpPoint_;
		totalLevelUpPoint_ = other.totalLevelUpPoint_;
		unlockBdGroups_ = other.unlockBdGroups_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseActivityInfo Clone()
	{
		return new TrapDefenseActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!unlockTechNodes_.Equals(other.unlockTechNodes_))
		{
			return false;
		}
		if (!specialRewards_.Equals(other.specialRewards_))
		{
			return false;
		}
		if (!rewards_.Equals(other.rewards_))
		{
			return false;
		}
		if (!auxiliaries_.Equals(other.auxiliaries_))
		{
			return false;
		}
		if (!buildings_.Equals(other.buildings_))
		{
			return false;
		}
		if (!challenges_.Equals(other.challenges_))
		{
			return false;
		}
		if (LimitBeginTime != other.LimitBeginTime)
		{
			return false;
		}
		if (LimitEndTime != other.LimitEndTime)
		{
			return false;
		}
		if (!unlockBds_.Equals(other.unlockBds_))
		{
			return false;
		}
		if (TotalTechPoint != other.TotalTechPoint)
		{
			return false;
		}
		if (LeftTechPoint != other.LeftTechPoint)
		{
			return false;
		}
		if (LeftLevelUpPoint != other.LeftLevelUpPoint)
		{
			return false;
		}
		if (TotalLevelUpPoint != other.TotalLevelUpPoint)
		{
			return false;
		}
		if (!unlockBdGroups_.Equals(other.unlockBdGroups_))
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
		num ^= ((object)unlockTechNodes_).GetHashCode();
		num ^= ((object)specialRewards_).GetHashCode();
		num ^= ((object)rewards_).GetHashCode();
		num ^= ((object)auxiliaries_).GetHashCode();
		num ^= ((object)buildings_).GetHashCode();
		num ^= ((object)challenges_).GetHashCode();
		if (LimitBeginTime != 0L)
		{
			num ^= LimitBeginTime.GetHashCode();
		}
		if (LimitEndTime != 0L)
		{
			num ^= LimitEndTime.GetHashCode();
		}
		num ^= ((object)unlockBds_).GetHashCode();
		if (TotalTechPoint != 0)
		{
			num ^= TotalTechPoint.GetHashCode();
		}
		if (LeftTechPoint != 0)
		{
			num ^= LeftTechPoint.GetHashCode();
		}
		if (LeftLevelUpPoint != 0)
		{
			num ^= LeftLevelUpPoint.GetHashCode();
		}
		if (TotalLevelUpPoint != 0)
		{
			num ^= TotalLevelUpPoint.GetHashCode();
		}
		num ^= ((object)unlockBdGroups_).GetHashCode();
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
		unlockTechNodes_.WriteTo(ref output, _repeated_unlockTechNodes_codec);
		specialRewards_.WriteTo(ref output, _repeated_specialRewards_codec);
		rewards_.WriteTo(ref output, _repeated_rewards_codec);
		auxiliaries_.WriteTo(ref output, _repeated_auxiliaries_codec);
		buildings_.WriteTo(ref output, _repeated_buildings_codec);
		challenges_.WriteTo(ref output, _repeated_challenges_codec);
		if (LimitBeginTime != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(LimitBeginTime);
		}
		if (LimitEndTime != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(LimitEndTime);
		}
		unlockBds_.WriteTo(ref output, _repeated_unlockBds_codec);
		if (TotalTechPoint != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(TotalTechPoint);
		}
		if (LeftTechPoint != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(LeftTechPoint);
		}
		if (LeftLevelUpPoint != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(LeftLevelUpPoint);
		}
		if (TotalLevelUpPoint != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(TotalLevelUpPoint);
		}
		unlockBdGroups_.WriteTo(ref output, _repeated_unlockBdGroups_codec);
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
		num += unlockTechNodes_.CalculateSize(_repeated_unlockTechNodes_codec);
		num += specialRewards_.CalculateSize(_repeated_specialRewards_codec);
		num += rewards_.CalculateSize(_repeated_rewards_codec);
		num += auxiliaries_.CalculateSize(_repeated_auxiliaries_codec);
		num += buildings_.CalculateSize(_repeated_buildings_codec);
		num += challenges_.CalculateSize(_repeated_challenges_codec);
		if (LimitBeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitBeginTime);
		}
		if (LimitEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitEndTime);
		}
		num += unlockBds_.CalculateSize(_repeated_unlockBds_codec);
		if (TotalTechPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalTechPoint);
		}
		if (LeftTechPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeftTechPoint);
		}
		if (LeftLevelUpPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeftLevelUpPoint);
		}
		if (TotalLevelUpPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalLevelUpPoint);
		}
		num += unlockBdGroups_.CalculateSize(_repeated_unlockBdGroups_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseActivityInfo other)
	{
		if (other != null)
		{
			unlockTechNodes_.Add((IEnumerable<int>)other.unlockTechNodes_);
			specialRewards_.Add((IEnumerable<TrapDefenseRewardInfo>)other.specialRewards_);
			rewards_.Add((IEnumerable<TrapDefenseRewardInfo>)other.rewards_);
			auxiliaries_.Add((IEnumerable<TrapDefenseAuxiliaryInfo>)other.auxiliaries_);
			buildings_.Add((IEnumerable<TrapDefenseBuildingInfo>)other.buildings_);
			challenges_.Add((IEnumerable<TrapDefenseChallengeInfo>)other.challenges_);
			if (other.LimitBeginTime != 0L)
			{
				LimitBeginTime = other.LimitBeginTime;
			}
			if (other.LimitEndTime != 0L)
			{
				LimitEndTime = other.LimitEndTime;
			}
			unlockBds_.Add((IEnumerable<int>)other.unlockBds_);
			if (other.TotalTechPoint != 0)
			{
				TotalTechPoint = other.TotalTechPoint;
			}
			if (other.LeftTechPoint != 0)
			{
				LeftTechPoint = other.LeftTechPoint;
			}
			if (other.LeftLevelUpPoint != 0)
			{
				LeftLevelUpPoint = other.LeftLevelUpPoint;
			}
			if (other.TotalLevelUpPoint != 0)
			{
				TotalLevelUpPoint = other.TotalLevelUpPoint;
			}
			unlockBdGroups_.Add((IEnumerable<int>)other.unlockBdGroups_);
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
			case 10u:
				unlockTechNodes_.AddEntriesFrom(ref input, _repeated_unlockTechNodes_codec);
				break;
			case 18u:
				specialRewards_.AddEntriesFrom(ref input, _repeated_specialRewards_codec);
				break;
			case 26u:
				rewards_.AddEntriesFrom(ref input, _repeated_rewards_codec);
				break;
			case 34u:
				auxiliaries_.AddEntriesFrom(ref input, _repeated_auxiliaries_codec);
				break;
			case 42u:
				buildings_.AddEntriesFrom(ref input, _repeated_buildings_codec);
				break;
			case 50u:
				challenges_.AddEntriesFrom(ref input, _repeated_challenges_codec);
				break;
			case 56u:
				LimitBeginTime = input.ReadInt64();
				break;
			case 64u:
				LimitEndTime = input.ReadInt64();
				break;
			case 72u:
			case 74u:
				unlockBds_.AddEntriesFrom(ref input, _repeated_unlockBds_codec);
				break;
			case 80u:
				TotalTechPoint = input.ReadInt32();
				break;
			case 88u:
				LeftTechPoint = input.ReadInt32();
				break;
			case 96u:
				LeftLevelUpPoint = input.ReadInt32();
				break;
			case 104u:
				TotalLevelUpPoint = input.ReadInt32();
				break;
			case 112u:
			case 114u:
				unlockBdGroups_.AddEntriesFrom(ref input, _repeated_unlockBdGroups_codec);
				break;
			}
		}
	}
}
