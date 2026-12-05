using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerChallengeSettleInfo : IMessage<RoleTowerChallengeSettleInfo>, IMessage, IEquatable<RoleTowerChallengeSettleInfo>, IDeepCloneable<RoleTowerChallengeSettleInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int ChallengeIdFieldNumber = 2;

	private int challengeId_;

	public const int SettleReasonFieldNumber = 3;

	private RoleTowerSettleReason settleReason_;

	public const int CurrentRecordFieldNumber = 4;

	private RoleTowerBestRecord currentRecord_;

	public const int BestRecordFieldNumber = 5;

	private RoleTowerBestRecord bestRecord_;

	public const int IsBestRecordUpdatedFieldNumber = 6;

	private bool isBestRecordUpdated_;

	public const int CurrentRankPercentFieldNumber = 7;

	private int currentRankPercent_;

	public const int BestRankPercentFieldNumber = 8;

	private int bestRankPercent_;

	public const int RankErrorCodeFieldNumber = 9;

	private ErrorCode rankErrorCode_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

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
	public RoleTowerSettleReason SettleReason
	{
		get
		{
			return settleReason_;
		}
		set
		{
			settleReason_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerBestRecord CurrentRecord
	{
		get
		{
			return currentRecord_;
		}
		set
		{
			currentRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerBestRecord BestRecord
	{
		get
		{
			return bestRecord_;
		}
		set
		{
			bestRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsBestRecordUpdated
	{
		get
		{
			return isBestRecordUpdated_;
		}
		set
		{
			isBestRecordUpdated_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurrentRankPercent
	{
		get
		{
			return currentRankPercent_;
		}
		set
		{
			currentRankPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BestRankPercent
	{
		get
		{
			return bestRankPercent_;
		}
		set
		{
			bestRankPercent_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode RankErrorCode
	{
		get
		{
			return rankErrorCode_;
		}
		set
		{
			rankErrorCode_ = value;
		}
	}

	public static RoleTowerChallengeSettleInfo Create()
	{
		return new RoleTowerChallengeSettleInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeSettleInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeSettleInfo(RoleTowerChallengeSettleInfo other)
		: this()
	{
		activityId_ = other.activityId_;
		challengeId_ = other.challengeId_;
		settleReason_ = other.settleReason_;
		currentRecord_ = ((other.currentRecord_ != null) ? other.currentRecord_.Clone() : null);
		bestRecord_ = ((other.bestRecord_ != null) ? other.bestRecord_.Clone() : null);
		isBestRecordUpdated_ = other.isBestRecordUpdated_;
		currentRankPercent_ = other.currentRankPercent_;
		bestRankPercent_ = other.bestRankPercent_;
		rankErrorCode_ = other.rankErrorCode_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerChallengeSettleInfo Clone()
	{
		return new RoleTowerChallengeSettleInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerChallengeSettleInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerChallengeSettleInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (SettleReason != other.SettleReason)
		{
			return false;
		}
		if (!object.Equals(CurrentRecord, other.CurrentRecord))
		{
			return false;
		}
		if (!object.Equals(BestRecord, other.BestRecord))
		{
			return false;
		}
		if (IsBestRecordUpdated != other.IsBestRecordUpdated)
		{
			return false;
		}
		if (CurrentRankPercent != other.CurrentRankPercent)
		{
			return false;
		}
		if (BestRankPercent != other.BestRankPercent)
		{
			return false;
		}
		if (RankErrorCode != other.RankErrorCode)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (SettleReason != RoleTowerSettleReason.None)
		{
			num ^= SettleReason.GetHashCode();
		}
		if (currentRecord_ != null)
		{
			num ^= CurrentRecord.GetHashCode();
		}
		if (bestRecord_ != null)
		{
			num ^= BestRecord.GetHashCode();
		}
		if (IsBestRecordUpdated)
		{
			num ^= IsBestRecordUpdated.GetHashCode();
		}
		if (CurrentRankPercent != 0)
		{
			num ^= CurrentRankPercent.GetHashCode();
		}
		if (BestRankPercent != 0)
		{
			num ^= BestRankPercent.GetHashCode();
		}
		if (RankErrorCode != ErrorCode.Success)
		{
			num ^= RankErrorCode.GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ActivityId);
		}
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ChallengeId);
		}
		if (SettleReason != RoleTowerSettleReason.None)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)SettleReason);
		}
		if (currentRecord_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)CurrentRecord);
		}
		if (bestRecord_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)BestRecord);
		}
		if (IsBestRecordUpdated)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsBestRecordUpdated);
		}
		if (CurrentRankPercent != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(CurrentRankPercent);
		}
		if (BestRankPercent != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(BestRankPercent);
		}
		if (RankErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)72);
			output.WriteEnum((int)RankErrorCode);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (SettleReason != RoleTowerSettleReason.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)SettleReason);
		}
		if (currentRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CurrentRecord);
		}
		if (bestRecord_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BestRecord);
		}
		if (IsBestRecordUpdated)
		{
			num += 2;
		}
		if (CurrentRankPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentRankPercent);
		}
		if (BestRankPercent != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BestRankPercent);
		}
		if (RankErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RankErrorCode);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerChallengeSettleInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ActivityId != 0)
		{
			ActivityId = other.ActivityId;
		}
		if (other.ChallengeId != 0)
		{
			ChallengeId = other.ChallengeId;
		}
		if (other.SettleReason != RoleTowerSettleReason.None)
		{
			SettleReason = other.SettleReason;
		}
		if (other.currentRecord_ != null)
		{
			if (currentRecord_ == null)
			{
				CurrentRecord = new RoleTowerBestRecord();
			}
			CurrentRecord.MergeFrom(other.CurrentRecord);
		}
		if (other.bestRecord_ != null)
		{
			if (bestRecord_ == null)
			{
				BestRecord = new RoleTowerBestRecord();
			}
			BestRecord.MergeFrom(other.BestRecord);
		}
		if (other.IsBestRecordUpdated)
		{
			IsBestRecordUpdated = other.IsBestRecordUpdated;
		}
		if (other.CurrentRankPercent != 0)
		{
			CurrentRankPercent = other.CurrentRankPercent;
		}
		if (other.BestRankPercent != 0)
		{
			BestRankPercent = other.BestRankPercent;
		}
		if (other.RankErrorCode != ErrorCode.Success)
		{
			RankErrorCode = other.RankErrorCode;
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
			case 8u:
				ActivityId = input.ReadInt32();
				break;
			case 16u:
				ChallengeId = input.ReadInt32();
				break;
			case 24u:
				SettleReason = (RoleTowerSettleReason)input.ReadEnum();
				break;
			case 34u:
				if (currentRecord_ == null)
				{
					CurrentRecord = new RoleTowerBestRecord();
				}
				input.ReadMessage((IMessage)(object)CurrentRecord);
				break;
			case 42u:
				if (bestRecord_ == null)
				{
					BestRecord = new RoleTowerBestRecord();
				}
				input.ReadMessage((IMessage)(object)BestRecord);
				break;
			case 48u:
				IsBestRecordUpdated = input.ReadBool();
				break;
			case 56u:
				CurrentRankPercent = input.ReadInt32();
				break;
			case 64u:
				BestRankPercent = input.ReadInt32();
				break;
			case 72u:
				RankErrorCode = (ErrorCode)input.ReadEnum();
				break;
			}
		}
	}
}
