using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DiceGameMatchSnapshotNotify)]
public sealed class DiceGameMatchSnapshotNotify : IMessage<DiceGameMatchSnapshotNotify>, IMessage, IEquatable<DiceGameMatchSnapshotNotify>, IDeepCloneable<DiceGameMatchSnapshotNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MatchIdFieldNumber = 9;

	private long matchId_;

	public const int WeatherIdFieldNumber = 14;

	private int weatherId_;

	public const int UnitsFieldNumber = 12;

	private static readonly FieldCodec<DiceGameMatchUnit> _repeated_units_codec = FieldCodec.ForMessage<DiceGameMatchUnit>(98u, DiceGameMatchUnit.Parser);

	private readonly RepeatedField<DiceGameMatchUnit> units_ = new RepeatedField<DiceGameMatchUnit>();

	public const int IsSelfTurnFieldNumber = 5;

	private bool isSelfTurn_;

	public const int RoundBankFieldNumber = 15;

	private int roundBank_;

	public const int DiceThrowResultFieldNumber = 7;

	private static readonly FieldCodec<DiceGameDiceThrowResult> _repeated_diceThrowResult_codec = FieldCodec.ForMessage<DiceGameDiceThrowResult>(58u, DiceGameDiceThrowResult.Parser);

	private readonly RepeatedField<DiceGameDiceThrowResult> diceThrowResult_ = new RepeatedField<DiceGameDiceThrowResult>();

	public const int ScoreEntryListFieldNumber = 10;

	private static readonly FieldCodec<DiceGameMatchScoreEntry> _repeated_scoreEntryList_codec = FieldCodec.ForMessage<DiceGameMatchScoreEntry>(82u, DiceGameMatchScoreEntry.Parser);

	private readonly RepeatedField<DiceGameMatchScoreEntry> scoreEntryList_ = new RepeatedField<DiceGameMatchScoreEntry>();

	public const int ScoreListFieldNumber = 1;

	private static readonly FieldCodec<DiceGameMatchScoreInfo> _repeated_scoreList_codec = FieldCodec.ForMessage<DiceGameMatchScoreInfo>(10u, DiceGameMatchScoreInfo.Parser);

	private readonly RepeatedField<DiceGameMatchScoreInfo> scoreList_ = new RepeatedField<DiceGameMatchScoreInfo>();

	public const int RoundCountFieldNumber = 3;

	private int roundCount_;

	public const int RoundDirectDamagePointFieldNumber = 13;

	private int roundDirectDamagePoint_;

	public const int RoundCurseDiceIncIdsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_roundCurseDiceIncIds_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> roundCurseDiceIncIds_ = new RepeatedField<int>();

	public const int LegalGrabListFieldNumber = 6;

	private static readonly FieldCodec<DiceGameLegalGrab> _repeated_legalGrabList_codec = FieldCodec.ForMessage<DiceGameLegalGrab>(50u, DiceGameLegalGrab.Parser);

	private readonly RepeatedField<DiceGameLegalGrab> legalGrabList_ = new RepeatedField<DiceGameLegalGrab>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MatchId
	{
		get
		{
			return matchId_;
		}
		set
		{
			matchId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WeatherId
	{
		get
		{
			return weatherId_;
		}
		set
		{
			weatherId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchUnit> Units => units_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSelfTurn
	{
		get
		{
			return isSelfTurn_;
		}
		set
		{
			isSelfTurn_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundBank
	{
		get
		{
			return roundBank_;
		}
		set
		{
			roundBank_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameDiceThrowResult> DiceThrowResult => diceThrowResult_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchScoreEntry> ScoreEntryList => scoreEntryList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchScoreInfo> ScoreList => scoreList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundCount
	{
		get
		{
			return roundCount_;
		}
		set
		{
			roundCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundDirectDamagePoint
	{
		get
		{
			return roundDirectDamagePoint_;
		}
		set
		{
			roundDirectDamagePoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RoundCurseDiceIncIds => roundCurseDiceIncIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameLegalGrab> LegalGrabList => legalGrabList_;

	public static DiceGameMatchSnapshotNotify Create()
	{
		return new DiceGameMatchSnapshotNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchSnapshotNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchSnapshotNotify(DiceGameMatchSnapshotNotify other)
		: this()
	{
		matchId_ = other.matchId_;
		weatherId_ = other.weatherId_;
		units_ = other.units_.Clone();
		isSelfTurn_ = other.isSelfTurn_;
		roundBank_ = other.roundBank_;
		diceThrowResult_ = other.diceThrowResult_.Clone();
		scoreEntryList_ = other.scoreEntryList_.Clone();
		scoreList_ = other.scoreList_.Clone();
		roundCount_ = other.roundCount_;
		roundDirectDamagePoint_ = other.roundDirectDamagePoint_;
		roundCurseDiceIncIds_ = other.roundCurseDiceIncIds_.Clone();
		legalGrabList_ = other.legalGrabList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchSnapshotNotify Clone()
	{
		return new DiceGameMatchSnapshotNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchSnapshotNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchSnapshotNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MatchId != other.MatchId)
		{
			return false;
		}
		if (WeatherId != other.WeatherId)
		{
			return false;
		}
		if (!units_.Equals(other.units_))
		{
			return false;
		}
		if (IsSelfTurn != other.IsSelfTurn)
		{
			return false;
		}
		if (RoundBank != other.RoundBank)
		{
			return false;
		}
		if (!diceThrowResult_.Equals(other.diceThrowResult_))
		{
			return false;
		}
		if (!scoreEntryList_.Equals(other.scoreEntryList_))
		{
			return false;
		}
		if (!scoreList_.Equals(other.scoreList_))
		{
			return false;
		}
		if (RoundCount != other.RoundCount)
		{
			return false;
		}
		if (RoundDirectDamagePoint != other.RoundDirectDamagePoint)
		{
			return false;
		}
		if (!roundCurseDiceIncIds_.Equals(other.roundCurseDiceIncIds_))
		{
			return false;
		}
		if (!legalGrabList_.Equals(other.legalGrabList_))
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
		if (MatchId != 0L)
		{
			num ^= MatchId.GetHashCode();
		}
		if (WeatherId != 0)
		{
			num ^= WeatherId.GetHashCode();
		}
		num ^= ((object)units_).GetHashCode();
		if (IsSelfTurn)
		{
			num ^= IsSelfTurn.GetHashCode();
		}
		if (RoundBank != 0)
		{
			num ^= RoundBank.GetHashCode();
		}
		num ^= ((object)diceThrowResult_).GetHashCode();
		num ^= ((object)scoreEntryList_).GetHashCode();
		num ^= ((object)scoreList_).GetHashCode();
		if (RoundCount != 0)
		{
			num ^= RoundCount.GetHashCode();
		}
		if (RoundDirectDamagePoint != 0)
		{
			num ^= RoundDirectDamagePoint.GetHashCode();
		}
		num ^= ((object)roundCurseDiceIncIds_).GetHashCode();
		num ^= ((object)legalGrabList_).GetHashCode();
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
		scoreList_.WriteTo(ref output, _repeated_scoreList_codec);
		if (RoundCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RoundCount);
		}
		if (IsSelfTurn)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsSelfTurn);
		}
		legalGrabList_.WriteTo(ref output, _repeated_legalGrabList_codec);
		diceThrowResult_.WriteTo(ref output, _repeated_diceThrowResult_codec);
		if (MatchId != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(MatchId);
		}
		scoreEntryList_.WriteTo(ref output, _repeated_scoreEntryList_codec);
		roundCurseDiceIncIds_.WriteTo(ref output, _repeated_roundCurseDiceIncIds_codec);
		units_.WriteTo(ref output, _repeated_units_codec);
		if (RoundDirectDamagePoint != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(RoundDirectDamagePoint);
		}
		if (WeatherId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(WeatherId);
		}
		if (RoundBank != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(RoundBank);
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
		if (MatchId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MatchId);
		}
		if (WeatherId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WeatherId);
		}
		num += units_.CalculateSize(_repeated_units_codec);
		if (IsSelfTurn)
		{
			num += 2;
		}
		if (RoundBank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundBank);
		}
		num += diceThrowResult_.CalculateSize(_repeated_diceThrowResult_codec);
		num += scoreEntryList_.CalculateSize(_repeated_scoreEntryList_codec);
		num += scoreList_.CalculateSize(_repeated_scoreList_codec);
		if (RoundCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundCount);
		}
		if (RoundDirectDamagePoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundDirectDamagePoint);
		}
		num += roundCurseDiceIncIds_.CalculateSize(_repeated_roundCurseDiceIncIds_codec);
		num += legalGrabList_.CalculateSize(_repeated_legalGrabList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchSnapshotNotify other)
	{
		if (other != null)
		{
			if (other.MatchId != 0L)
			{
				MatchId = other.MatchId;
			}
			if (other.WeatherId != 0)
			{
				WeatherId = other.WeatherId;
			}
			units_.Add((IEnumerable<DiceGameMatchUnit>)other.units_);
			if (other.IsSelfTurn)
			{
				IsSelfTurn = other.IsSelfTurn;
			}
			if (other.RoundBank != 0)
			{
				RoundBank = other.RoundBank;
			}
			diceThrowResult_.Add((IEnumerable<DiceGameDiceThrowResult>)other.diceThrowResult_);
			scoreEntryList_.Add((IEnumerable<DiceGameMatchScoreEntry>)other.scoreEntryList_);
			scoreList_.Add((IEnumerable<DiceGameMatchScoreInfo>)other.scoreList_);
			if (other.RoundCount != 0)
			{
				RoundCount = other.RoundCount;
			}
			if (other.RoundDirectDamagePoint != 0)
			{
				RoundDirectDamagePoint = other.RoundDirectDamagePoint;
			}
			roundCurseDiceIncIds_.Add((IEnumerable<int>)other.roundCurseDiceIncIds_);
			legalGrabList_.Add((IEnumerable<DiceGameLegalGrab>)other.legalGrabList_);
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
				scoreList_.AddEntriesFrom(ref input, _repeated_scoreList_codec);
				break;
			case 24u:
				RoundCount = input.ReadInt32();
				break;
			case 40u:
				IsSelfTurn = input.ReadBool();
				break;
			case 50u:
				legalGrabList_.AddEntriesFrom(ref input, _repeated_legalGrabList_codec);
				break;
			case 58u:
				diceThrowResult_.AddEntriesFrom(ref input, _repeated_diceThrowResult_codec);
				break;
			case 72u:
				MatchId = input.ReadInt64();
				break;
			case 82u:
				scoreEntryList_.AddEntriesFrom(ref input, _repeated_scoreEntryList_codec);
				break;
			case 88u:
			case 90u:
				roundCurseDiceIncIds_.AddEntriesFrom(ref input, _repeated_roundCurseDiceIncIds_codec);
				break;
			case 98u:
				units_.AddEntriesFrom(ref input, _repeated_units_codec);
				break;
			case 104u:
				RoundDirectDamagePoint = input.ReadInt32();
				break;
			case 112u:
				WeatherId = input.ReadInt32();
				break;
			case 120u:
				RoundBank = input.ReadInt32();
				break;
			}
		}
	}
}
