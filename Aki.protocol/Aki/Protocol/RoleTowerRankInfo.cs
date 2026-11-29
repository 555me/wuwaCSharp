using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerRankInfo : IMessage<RoleTowerRankInfo>, IMessage, IEquatable<RoleTowerRankInfo>, IDeepCloneable<RoleTowerRankInfo>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerRankInfo> _parser = new MessageParser<RoleTowerRankInfo>((Func<RoleTowerRankInfo>)(() => new RoleTowerRankInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 2;

	private int challengeId_;

	public const int RankTypeFieldNumber = 3;

	private RoleTowerRankType rankType_;

	public const int RewardSettleTimeFieldNumber = 5;

	private long rewardSettleTime_;

	public const int FriendEntriesFieldNumber = 6;

	private static readonly FieldCodec<RoleTowerRankEntry> _repeated_friendEntries_codec = FieldCodec.ForMessage<RoleTowerRankEntry>(50u, RoleTowerRankEntry.Parser);

	private readonly RepeatedField<RoleTowerRankEntry> friendEntries_ = new RepeatedField<RoleTowerRankEntry>();

	public const int SelfServerEntryFieldNumber = 7;

	private RoleTowerRankEntry selfServerEntry_;

	public const int CanGetServerRankRewardFieldNumber = 8;

	private bool canGetServerRankReward_;

	public const int StateFieldNumber = 9;

	private ConditionTaskState state_;

	public const int RewardPreviewFieldNumber = 10;

	private static readonly FieldCodec<RewardItem> _repeated_rewardPreview_codec = FieldCodec.ForMessage<RewardItem>(82u, RewardItem.Parser);

	private readonly RepeatedField<RewardItem> rewardPreview_ = new RepeatedField<RewardItem>();

	public const int NextRefreshTimeFieldNumber = 11;

	private long nextRefreshTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerRankInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChallengeId
	{
		get
		{
			return challengeId_;
		}
		set
		{
			challengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRankType RankType
	{
		get
		{
			return rankType_;
		}
		set
		{
			rankType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RewardSettleTime
	{
		get
		{
			return rewardSettleTime_;
		}
		set
		{
			rewardSettleTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerRankEntry> FriendEntries => friendEntries_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRankEntry SelfServerEntry
	{
		get
		{
			return selfServerEntry_;
		}
		set
		{
			selfServerEntry_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanGetServerRankReward
	{
		get
		{
			return canGetServerRankReward_;
		}
		set
		{
			canGetServerRankReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionTaskState State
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
	public RepeatedField<RewardItem> RewardPreview => rewardPreview_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NextRefreshTime
	{
		get
		{
			return nextRefreshTime_;
		}
		set
		{
			nextRefreshTime_ = value;
		}
	}

	public static RoleTowerRankInfo Create()
	{
		return new RoleTowerRankInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRankInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRankInfo(RoleTowerRankInfo other)
		: this()
	{
		challengeId_ = other.challengeId_;
		rankType_ = other.rankType_;
		rewardSettleTime_ = other.rewardSettleTime_;
		friendEntries_ = other.friendEntries_.Clone();
		selfServerEntry_ = ((other.selfServerEntry_ != null) ? other.selfServerEntry_.Clone() : null);
		canGetServerRankReward_ = other.canGetServerRankReward_;
		state_ = other.state_;
		rewardPreview_ = other.rewardPreview_.Clone();
		nextRefreshTime_ = other.nextRefreshTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerRankInfo Clone()
	{
		return new RoleTowerRankInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerRankInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerRankInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (RankType != other.RankType)
		{
			return false;
		}
		if (RewardSettleTime != other.RewardSettleTime)
		{
			return false;
		}
		if (!friendEntries_.Equals(other.friendEntries_))
		{
			return false;
		}
		if (!object.Equals(SelfServerEntry, other.SelfServerEntry))
		{
			return false;
		}
		if (CanGetServerRankReward != other.CanGetServerRankReward)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (!rewardPreview_.Equals(other.rewardPreview_))
		{
			return false;
		}
		if (NextRefreshTime != other.NextRefreshTime)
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
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (RankType != RoleTowerRankType.Friend)
		{
			num ^= RankType.GetHashCode();
		}
		if (RewardSettleTime != 0L)
		{
			num ^= RewardSettleTime.GetHashCode();
		}
		num ^= ((object)friendEntries_).GetHashCode();
		if (selfServerEntry_ != null)
		{
			num ^= SelfServerEntry.GetHashCode();
		}
		if (CanGetServerRankReward)
		{
			num ^= CanGetServerRankReward.GetHashCode();
		}
		if (State != ConditionTaskState.ConditionTaskRunning)
		{
			num ^= State.GetHashCode();
		}
		num ^= ((object)rewardPreview_).GetHashCode();
		if (NextRefreshTime != 0L)
		{
			num ^= NextRefreshTime.GetHashCode();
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
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ChallengeId);
		}
		if (RankType != RoleTowerRankType.Friend)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)RankType);
		}
		if (RewardSettleTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(RewardSettleTime);
		}
		friendEntries_.WriteTo(ref output, _repeated_friendEntries_codec);
		if (selfServerEntry_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)SelfServerEntry);
		}
		if (CanGetServerRankReward)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(CanGetServerRankReward);
		}
		if (State != ConditionTaskState.ConditionTaskRunning)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)State);
		}
		rewardPreview_.WriteTo(ref output, _repeated_rewardPreview_codec);
		if (NextRefreshTime != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(NextRefreshTime);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (RankType != RoleTowerRankType.Friend)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RankType);
		}
		if (RewardSettleTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RewardSettleTime);
		}
		num += friendEntries_.CalculateSize(_repeated_friendEntries_codec);
		if (selfServerEntry_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SelfServerEntry);
		}
		if (CanGetServerRankReward)
		{
			num += 2;
		}
		if (State != ConditionTaskState.ConditionTaskRunning)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		num += rewardPreview_.CalculateSize(_repeated_rewardPreview_codec);
		if (NextRefreshTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextRefreshTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerRankInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ChallengeId != 0)
		{
			ChallengeId = other.ChallengeId;
		}
		if (other.RankType != RoleTowerRankType.Friend)
		{
			RankType = other.RankType;
		}
		if (other.RewardSettleTime != 0L)
		{
			RewardSettleTime = other.RewardSettleTime;
		}
		friendEntries_.Add((IEnumerable<RoleTowerRankEntry>)other.friendEntries_);
		if (other.selfServerEntry_ != null)
		{
			if (selfServerEntry_ == null)
			{
				SelfServerEntry = new RoleTowerRankEntry();
			}
			SelfServerEntry.MergeFrom(other.SelfServerEntry);
		}
		if (other.CanGetServerRankReward)
		{
			CanGetServerRankReward = other.CanGetServerRankReward;
		}
		if (other.State != ConditionTaskState.ConditionTaskRunning)
		{
			State = other.State;
		}
		rewardPreview_.Add((IEnumerable<RewardItem>)other.rewardPreview_);
		if (other.NextRefreshTime != 0L)
		{
			NextRefreshTime = other.NextRefreshTime;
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
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 16u:
				ChallengeId = input.ReadInt32();
				break;
			case 24u:
				RankType = (RoleTowerRankType)input.ReadEnum();
				break;
			case 40u:
				RewardSettleTime = input.ReadInt64();
				break;
			case 50u:
				friendEntries_.AddEntriesFrom(ref input, _repeated_friendEntries_codec);
				break;
			case 58u:
				if (selfServerEntry_ == null)
				{
					SelfServerEntry = new RoleTowerRankEntry();
				}
				input.ReadMessage((IMessage)(object)SelfServerEntry);
				break;
			case 64u:
				CanGetServerRankReward = input.ReadBool();
				break;
			case 72u:
				State = (ConditionTaskState)input.ReadEnum();
				break;
			case 82u:
				rewardPreview_.AddEntriesFrom(ref input, _repeated_rewardPreview_codec);
				break;
			case 88u:
				NextRefreshTime = input.ReadInt64();
				break;
			}
		}
	}
}
