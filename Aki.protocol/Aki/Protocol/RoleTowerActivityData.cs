using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerActivityData : IMessage<RoleTowerActivityData>, IMessage, IEquatable<RoleTowerActivityData>, IDeepCloneable<RoleTowerActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RankRewardSettleTimeFieldNumber = 1;

	private long rankRewardSettleTime_;

	public const int ChallengeInfosFieldNumber = 2;

	private static readonly FieldCodec<RoleTowerChallengeInfo> _repeated_challengeInfos_codec = FieldCodec.ForMessage<RoleTowerChallengeInfo>(18u, RoleTowerChallengeInfo.Parser);

	private readonly RepeatedField<RoleTowerChallengeInfo> challengeInfos_ = new RepeatedField<RoleTowerChallengeInfo>();

	public const int UnlockTokensFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unlockTokens_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unlockTokens_ = new RepeatedField<int>();

	public const int ScoreTasksFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_scoreTasks_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> scoreTasks_ = new RepeatedField<int>();

	public const int LimitTasksFieldNumber = 5;

	private static readonly FieldCodec<ConditionTask> _repeated_limitTasks_codec = FieldCodec.ForMessage<ConditionTask>(42u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> limitTasks_ = new RepeatedField<ConditionTask>();

	public const int ScoreFieldNumber = 6;

	private int score_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RankRewardSettleTime
	{
		get
		{
			return rankRewardSettleTime_;
		}
		set
		{
			rankRewardSettleTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerChallengeInfo> ChallengeInfos => challengeInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockTokens => unlockTokens_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ScoreTasks => scoreTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> LimitTasks => limitTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
		}
	}

	public static RoleTowerActivityData Create()
	{
		return new RoleTowerActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerActivityData(RoleTowerActivityData other)
		: this()
	{
		rankRewardSettleTime_ = other.rankRewardSettleTime_;
		challengeInfos_ = other.challengeInfos_.Clone();
		unlockTokens_ = other.unlockTokens_.Clone();
		scoreTasks_ = other.scoreTasks_.Clone();
		limitTasks_ = other.limitTasks_.Clone();
		score_ = other.score_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerActivityData Clone()
	{
		return new RoleTowerActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RankRewardSettleTime != other.RankRewardSettleTime)
		{
			return false;
		}
		if (!challengeInfos_.Equals(other.challengeInfos_))
		{
			return false;
		}
		if (!unlockTokens_.Equals(other.unlockTokens_))
		{
			return false;
		}
		if (!scoreTasks_.Equals(other.scoreTasks_))
		{
			return false;
		}
		if (!limitTasks_.Equals(other.limitTasks_))
		{
			return false;
		}
		if (Score != other.Score)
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
		if (RankRewardSettleTime != 0L)
		{
			num ^= RankRewardSettleTime.GetHashCode();
		}
		num ^= ((object)challengeInfos_).GetHashCode();
		num ^= ((object)unlockTokens_).GetHashCode();
		num ^= ((object)scoreTasks_).GetHashCode();
		num ^= ((object)limitTasks_).GetHashCode();
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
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
		if (RankRewardSettleTime != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(RankRewardSettleTime);
		}
		challengeInfos_.WriteTo(ref output, _repeated_challengeInfos_codec);
		unlockTokens_.WriteTo(ref output, _repeated_unlockTokens_codec);
		scoreTasks_.WriteTo(ref output, _repeated_scoreTasks_codec);
		limitTasks_.WriteTo(ref output, _repeated_limitTasks_codec);
		if (Score != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(Score);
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
		if (RankRewardSettleTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RankRewardSettleTime);
		}
		num += challengeInfos_.CalculateSize(_repeated_challengeInfos_codec);
		num += unlockTokens_.CalculateSize(_repeated_unlockTokens_codec);
		num += scoreTasks_.CalculateSize(_repeated_scoreTasks_codec);
		num += limitTasks_.CalculateSize(_repeated_limitTasks_codec);
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerActivityData other)
	{
		if (other != null)
		{
			if (other.RankRewardSettleTime != 0L)
			{
				RankRewardSettleTime = other.RankRewardSettleTime;
			}
			challengeInfos_.Add((IEnumerable<RoleTowerChallengeInfo>)other.challengeInfos_);
			unlockTokens_.Add((IEnumerable<int>)other.unlockTokens_);
			scoreTasks_.Add((IEnumerable<int>)other.scoreTasks_);
			limitTasks_.Add((IEnumerable<ConditionTask>)other.limitTasks_);
			if (other.Score != 0)
			{
				Score = other.Score;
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
				RankRewardSettleTime = input.ReadInt64();
				break;
			case 18u:
				challengeInfos_.AddEntriesFrom(ref input, _repeated_challengeInfos_codec);
				break;
			case 24u:
			case 26u:
				unlockTokens_.AddEntriesFrom(ref input, _repeated_unlockTokens_codec);
				break;
			case 32u:
			case 34u:
				scoreTasks_.AddEntriesFrom(ref input, _repeated_scoreTasks_codec);
				break;
			case 42u:
				limitTasks_.AddEntriesFrom(ref input, _repeated_limitTasks_codec);
				break;
			case 48u:
				Score = input.ReadInt32();
				break;
			}
		}
	}
}
