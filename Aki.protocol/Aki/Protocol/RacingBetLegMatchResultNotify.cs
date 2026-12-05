using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RacingBetLegMatchResultNotify)]
public sealed class RacingBetLegMatchResultNotify : IMessage<RacingBetLegMatchResultNotify>, IMessage, IEquatable<RacingBetLegMatchResultNotify>, IDeepCloneable<RacingBetLegMatchResultNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 2;

	private ErrorCode errorCode_;

	public const int ActivityIdFieldNumber = 4;

	private int activityId_;

	public const int LegMatchIdFieldNumber = 14;

	private int legMatchId_;

	public const int BetDangoIdFieldNumber = 15;

	private int betDangoId_;

	public const int BetCountFieldNumber = 13;

	private int betCount_;

	public const int OddsFieldNumber = 11;

	private int odds_;

	public const int RewardFieldNumber = 9;

	private int reward_;

	public const int WinnerDangoIdFieldNumber = 12;

	private int winnerDangoId_;

	public const int BetDangoRankFieldNumber = 7;

	private int betDangoRank_;

	public const int PromoteInfoFieldNumber = 5;

	private RacingBetsPromoteInfo promoteInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
		}
	}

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
	public int LegMatchId
	{
		get
		{
			return legMatchId_;
		}
		set
		{
			legMatchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BetDangoId
	{
		get
		{
			return betDangoId_;
		}
		set
		{
			betDangoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BetCount
	{
		get
		{
			return betCount_;
		}
		set
		{
			betCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Odds
	{
		get
		{
			return odds_;
		}
		set
		{
			odds_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Reward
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
	public int WinnerDangoId
	{
		get
		{
			return winnerDangoId_;
		}
		set
		{
			winnerDangoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BetDangoRank
	{
		get
		{
			return betDangoRank_;
		}
		set
		{
			betDangoRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsPromoteInfo PromoteInfo
	{
		get
		{
			return promoteInfo_;
		}
		set
		{
			promoteInfo_ = value;
		}
	}

	public static RacingBetLegMatchResultNotify Create()
	{
		return new RacingBetLegMatchResultNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetLegMatchResultNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetLegMatchResultNotify(RacingBetLegMatchResultNotify other)
		: this()
	{
		errorCode_ = other.errorCode_;
		activityId_ = other.activityId_;
		legMatchId_ = other.legMatchId_;
		betDangoId_ = other.betDangoId_;
		betCount_ = other.betCount_;
		odds_ = other.odds_;
		reward_ = other.reward_;
		winnerDangoId_ = other.winnerDangoId_;
		betDangoRank_ = other.betDangoRank_;
		promoteInfo_ = ((other.promoteInfo_ != null) ? other.promoteInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetLegMatchResultNotify Clone()
	{
		return new RacingBetLegMatchResultNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetLegMatchResultNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetLegMatchResultNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (LegMatchId != other.LegMatchId)
		{
			return false;
		}
		if (BetDangoId != other.BetDangoId)
		{
			return false;
		}
		if (BetCount != other.BetCount)
		{
			return false;
		}
		if (Odds != other.Odds)
		{
			return false;
		}
		if (Reward != other.Reward)
		{
			return false;
		}
		if (WinnerDangoId != other.WinnerDangoId)
		{
			return false;
		}
		if (BetDangoRank != other.BetDangoRank)
		{
			return false;
		}
		if (!object.Equals(PromoteInfo, other.PromoteInfo))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (LegMatchId != 0)
		{
			num ^= LegMatchId.GetHashCode();
		}
		if (BetDangoId != 0)
		{
			num ^= BetDangoId.GetHashCode();
		}
		if (BetCount != 0)
		{
			num ^= BetCount.GetHashCode();
		}
		if (Odds != 0)
		{
			num ^= Odds.GetHashCode();
		}
		if (Reward != 0)
		{
			num ^= Reward.GetHashCode();
		}
		if (WinnerDangoId != 0)
		{
			num ^= WinnerDangoId.GetHashCode();
		}
		if (BetDangoRank != 0)
		{
			num ^= BetDangoRank.GetHashCode();
		}
		if (promoteInfo_ != null)
		{
			num ^= PromoteInfo.GetHashCode();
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
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)ErrorCode);
		}
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ActivityId);
		}
		if (promoteInfo_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)PromoteInfo);
		}
		if (BetDangoRank != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(BetDangoRank);
		}
		if (Reward != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(Reward);
		}
		if (Odds != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(Odds);
		}
		if (WinnerDangoId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(WinnerDangoId);
		}
		if (BetCount != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(BetCount);
		}
		if (LegMatchId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(LegMatchId);
		}
		if (BetDangoId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(BetDangoId);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (LegMatchId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LegMatchId);
		}
		if (BetDangoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BetDangoId);
		}
		if (BetCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BetCount);
		}
		if (Odds != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Odds);
		}
		if (Reward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Reward);
		}
		if (WinnerDangoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WinnerDangoId);
		}
		if (BetDangoRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BetDangoRank);
		}
		if (promoteInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PromoteInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetLegMatchResultNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ErrorCode != ErrorCode.Success)
		{
			ErrorCode = other.ErrorCode;
		}
		if (other.ActivityId != 0)
		{
			ActivityId = other.ActivityId;
		}
		if (other.LegMatchId != 0)
		{
			LegMatchId = other.LegMatchId;
		}
		if (other.BetDangoId != 0)
		{
			BetDangoId = other.BetDangoId;
		}
		if (other.BetCount != 0)
		{
			BetCount = other.BetCount;
		}
		if (other.Odds != 0)
		{
			Odds = other.Odds;
		}
		if (other.Reward != 0)
		{
			Reward = other.Reward;
		}
		if (other.WinnerDangoId != 0)
		{
			WinnerDangoId = other.WinnerDangoId;
		}
		if (other.BetDangoRank != 0)
		{
			BetDangoRank = other.BetDangoRank;
		}
		if (other.promoteInfo_ != null)
		{
			if (promoteInfo_ == null)
			{
				PromoteInfo = new RacingBetsPromoteInfo();
			}
			PromoteInfo.MergeFrom(other.PromoteInfo);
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
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 32u:
				ActivityId = input.ReadInt32();
				break;
			case 42u:
				if (promoteInfo_ == null)
				{
					PromoteInfo = new RacingBetsPromoteInfo();
				}
				input.ReadMessage((IMessage)(object)PromoteInfo);
				break;
			case 56u:
				BetDangoRank = input.ReadInt32();
				break;
			case 72u:
				Reward = input.ReadInt32();
				break;
			case 88u:
				Odds = input.ReadInt32();
				break;
			case 96u:
				WinnerDangoId = input.ReadInt32();
				break;
			case 104u:
				BetCount = input.ReadInt32();
				break;
			case 112u:
				LegMatchId = input.ReadInt32();
				break;
			case 120u:
				BetDangoId = input.ReadInt32();
				break;
			}
		}
	}
}
