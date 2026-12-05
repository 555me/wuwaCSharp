using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueSeasonData : IMessage<RogueSeasonData>, IMessage, IEquatable<RogueSeasonData>, IDeepCloneable<RogueSeasonData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SeasonIdFieldNumber = 1;

	private int seasonId_;

	public const int StartTimeFieldNumber = 2;

	private long startTime_;

	public const int EndTimeFieldNumber = 3;

	private long endTime_;

	public const int RoguelikeTokenListFieldNumber = 4;

	private static readonly FieldCodec<RogueToken> _repeated_roguelikeTokenList_codec = FieldCodec.ForMessage<RogueToken>(34u, RogueToken.Parser);

	private readonly RepeatedField<RogueToken> roguelikeTokenList_ = new RepeatedField<RogueToken>();

	public const int SeasonRewardListFieldNumber = 5;

	private static readonly FieldCodec<RogueSeasonReward> _repeated_seasonRewardList_codec = FieldCodec.ForMessage<RogueSeasonReward>(42u, RogueSeasonReward.Parser);

	private readonly RepeatedField<RogueSeasonReward> seasonRewardList_ = new RepeatedField<RogueSeasonReward>();

	public const int TokenItemCountFieldNumber = 6;

	private int tokenItemCount_;

	public const int BlackFlowerUseCountFieldNumber = 7;

	private int blackFlowerUseCount_;

	public const int BlackFlowerMaxCountFieldNumber = 8;

	private int blackFlowerMaxCount_;

	public const int TowerTrialBestClearCountFieldNumber = 10;

	private int towerTrialBestClearCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SeasonId
	{
		get
		{
			return seasonId_;
		}
		set
		{
			seasonId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long StartTime
	{
		get
		{
			return startTime_;
		}
		set
		{
			startTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndTime
	{
		get
		{
			return endTime_;
		}
		set
		{
			endTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueToken> RoguelikeTokenList => roguelikeTokenList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueSeasonReward> SeasonRewardList => seasonRewardList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TokenItemCount
	{
		get
		{
			return tokenItemCount_;
		}
		set
		{
			tokenItemCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BlackFlowerUseCount
	{
		get
		{
			return blackFlowerUseCount_;
		}
		set
		{
			blackFlowerUseCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BlackFlowerMaxCount
	{
		get
		{
			return blackFlowerMaxCount_;
		}
		set
		{
			blackFlowerMaxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TowerTrialBestClearCount
	{
		get
		{
			return towerTrialBestClearCount_;
		}
		set
		{
			towerTrialBestClearCount_ = value;
		}
	}

	public static RogueSeasonData Create()
	{
		return new RogueSeasonData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueSeasonData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueSeasonData(RogueSeasonData other)
		: this()
	{
		seasonId_ = other.seasonId_;
		startTime_ = other.startTime_;
		endTime_ = other.endTime_;
		roguelikeTokenList_ = other.roguelikeTokenList_.Clone();
		seasonRewardList_ = other.seasonRewardList_.Clone();
		tokenItemCount_ = other.tokenItemCount_;
		blackFlowerUseCount_ = other.blackFlowerUseCount_;
		blackFlowerMaxCount_ = other.blackFlowerMaxCount_;
		towerTrialBestClearCount_ = other.towerTrialBestClearCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueSeasonData Clone()
	{
		return new RogueSeasonData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueSeasonData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueSeasonData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SeasonId != other.SeasonId)
		{
			return false;
		}
		if (StartTime != other.StartTime)
		{
			return false;
		}
		if (EndTime != other.EndTime)
		{
			return false;
		}
		if (!roguelikeTokenList_.Equals(other.roguelikeTokenList_))
		{
			return false;
		}
		if (!seasonRewardList_.Equals(other.seasonRewardList_))
		{
			return false;
		}
		if (TokenItemCount != other.TokenItemCount)
		{
			return false;
		}
		if (BlackFlowerUseCount != other.BlackFlowerUseCount)
		{
			return false;
		}
		if (BlackFlowerMaxCount != other.BlackFlowerMaxCount)
		{
			return false;
		}
		if (TowerTrialBestClearCount != other.TowerTrialBestClearCount)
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
		if (SeasonId != 0)
		{
			num ^= SeasonId.GetHashCode();
		}
		if (StartTime != 0L)
		{
			num ^= StartTime.GetHashCode();
		}
		if (EndTime != 0L)
		{
			num ^= EndTime.GetHashCode();
		}
		num ^= ((object)roguelikeTokenList_).GetHashCode();
		num ^= ((object)seasonRewardList_).GetHashCode();
		if (TokenItemCount != 0)
		{
			num ^= TokenItemCount.GetHashCode();
		}
		if (BlackFlowerUseCount != 0)
		{
			num ^= BlackFlowerUseCount.GetHashCode();
		}
		if (BlackFlowerMaxCount != 0)
		{
			num ^= BlackFlowerMaxCount.GetHashCode();
		}
		if (TowerTrialBestClearCount != 0)
		{
			num ^= TowerTrialBestClearCount.GetHashCode();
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
		if (SeasonId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SeasonId);
		}
		if (StartTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(StartTime);
		}
		if (EndTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(EndTime);
		}
		roguelikeTokenList_.WriteTo(ref output, _repeated_roguelikeTokenList_codec);
		seasonRewardList_.WriteTo(ref output, _repeated_seasonRewardList_codec);
		if (TokenItemCount != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(TokenItemCount);
		}
		if (BlackFlowerUseCount != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(BlackFlowerUseCount);
		}
		if (BlackFlowerMaxCount != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(BlackFlowerMaxCount);
		}
		if (TowerTrialBestClearCount != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(TowerTrialBestClearCount);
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
		if (SeasonId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeasonId);
		}
		if (StartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(StartTime);
		}
		if (EndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndTime);
		}
		num += roguelikeTokenList_.CalculateSize(_repeated_roguelikeTokenList_codec);
		num += seasonRewardList_.CalculateSize(_repeated_seasonRewardList_codec);
		if (TokenItemCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TokenItemCount);
		}
		if (BlackFlowerUseCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BlackFlowerUseCount);
		}
		if (BlackFlowerMaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BlackFlowerMaxCount);
		}
		if (TowerTrialBestClearCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TowerTrialBestClearCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueSeasonData other)
	{
		if (other != null)
		{
			if (other.SeasonId != 0)
			{
				SeasonId = other.SeasonId;
			}
			if (other.StartTime != 0L)
			{
				StartTime = other.StartTime;
			}
			if (other.EndTime != 0L)
			{
				EndTime = other.EndTime;
			}
			roguelikeTokenList_.Add((IEnumerable<RogueToken>)other.roguelikeTokenList_);
			seasonRewardList_.Add((IEnumerable<RogueSeasonReward>)other.seasonRewardList_);
			if (other.TokenItemCount != 0)
			{
				TokenItemCount = other.TokenItemCount;
			}
			if (other.BlackFlowerUseCount != 0)
			{
				BlackFlowerUseCount = other.BlackFlowerUseCount;
			}
			if (other.BlackFlowerMaxCount != 0)
			{
				BlackFlowerMaxCount = other.BlackFlowerMaxCount;
			}
			if (other.TowerTrialBestClearCount != 0)
			{
				TowerTrialBestClearCount = other.TowerTrialBestClearCount;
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
				SeasonId = input.ReadInt32();
				break;
			case 16u:
				StartTime = input.ReadInt64();
				break;
			case 24u:
				EndTime = input.ReadInt64();
				break;
			case 34u:
				roguelikeTokenList_.AddEntriesFrom(ref input, _repeated_roguelikeTokenList_codec);
				break;
			case 42u:
				seasonRewardList_.AddEntriesFrom(ref input, _repeated_seasonRewardList_codec);
				break;
			case 48u:
				TokenItemCount = input.ReadInt32();
				break;
			case 56u:
				BlackFlowerUseCount = input.ReadInt32();
				break;
			case 64u:
				BlackFlowerMaxCount = input.ReadInt32();
				break;
			case 80u:
				TowerTrialBestClearCount = input.ReadInt32();
				break;
			}
		}
	}
}
