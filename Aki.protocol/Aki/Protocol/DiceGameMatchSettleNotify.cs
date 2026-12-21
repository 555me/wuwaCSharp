using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DiceGameMatchSettleNotify)]
public sealed class DiceGameMatchSettleNotify : IMessage<DiceGameMatchSettleNotify>, IMessage, IEquatable<DiceGameMatchSettleNotify>, IDeepCloneable<DiceGameMatchSettleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MatchIdFieldNumber = 10;

	private long matchId_;

	public const int SelfWinFieldNumber = 14;

	private bool selfWin_;

	public const int RoundCountFieldNumber = 4;

	private int roundCount_;

	public const int SelfHpLeftFieldNumber = 7;

	private int selfHpLeft_;

	public const int HotDiceCountFieldNumber = 9;

	private int hotDiceCount_;

	public const int MaxHitDamageFieldNumber = 15;

	private int maxHitDamage_;

	public const int MaxHitDiceConfIdsFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_maxHitDiceConfIds_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> maxHitDiceConfIds_ = new RepeatedField<int>();

	public const int FirstClearDropIdFieldNumber = 8;

	private int firstClearDropId_;

	public const int RepeatClearDropIdFieldNumber = 6;

	private int repeatClearDropId_;

	public const int CurrencyDeltaFieldNumber = 13;

	private int currencyDelta_;

	public const int IsRankUpFieldNumber = 2;

	private bool isRankUp_;

	public const int CurRankFieldNumber = 1;

	private int curRank_;

	public const int DamageInfoFieldNumber = 11;

	private DiceGameSettleDamageInfo damageInfo_;

	public const int ShowDropIdListFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_showDropIdList_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> showDropIdList_ = new RepeatedField<int>();

	public const int NewPlayerPresetFieldNumber = 12;

	private int newPlayerPreset_;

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
	public bool SelfWin
	{
		get
		{
			return selfWin_;
		}
		set
		{
			selfWin_ = value;
		}
	}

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
	public int SelfHpLeft
	{
		get
		{
			return selfHpLeft_;
		}
		set
		{
			selfHpLeft_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HotDiceCount
	{
		get
		{
			return hotDiceCount_;
		}
		set
		{
			hotDiceCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxHitDamage
	{
		get
		{
			return maxHitDamage_;
		}
		set
		{
			maxHitDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> MaxHitDiceConfIds => maxHitDiceConfIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FirstClearDropId
	{
		get
		{
			return firstClearDropId_;
		}
		set
		{
			firstClearDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RepeatClearDropId
	{
		get
		{
			return repeatClearDropId_;
		}
		set
		{
			repeatClearDropId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurrencyDelta
	{
		get
		{
			return currencyDelta_;
		}
		set
		{
			currencyDelta_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsRankUp
	{
		get
		{
			return isRankUp_;
		}
		set
		{
			isRankUp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurRank
	{
		get
		{
			return curRank_;
		}
		set
		{
			curRank_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameSettleDamageInfo DamageInfo
	{
		get
		{
			return damageInfo_;
		}
		set
		{
			damageInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> ShowDropIdList => showDropIdList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NewPlayerPreset
	{
		get
		{
			return newPlayerPreset_;
		}
		set
		{
			newPlayerPreset_ = value;
		}
	}

	public static DiceGameMatchSettleNotify Create()
	{
		return new DiceGameMatchSettleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchSettleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchSettleNotify(DiceGameMatchSettleNotify other)
		: this()
	{
		matchId_ = other.matchId_;
		selfWin_ = other.selfWin_;
		roundCount_ = other.roundCount_;
		selfHpLeft_ = other.selfHpLeft_;
		hotDiceCount_ = other.hotDiceCount_;
		maxHitDamage_ = other.maxHitDamage_;
		maxHitDiceConfIds_ = other.maxHitDiceConfIds_.Clone();
		firstClearDropId_ = other.firstClearDropId_;
		repeatClearDropId_ = other.repeatClearDropId_;
		currencyDelta_ = other.currencyDelta_;
		isRankUp_ = other.isRankUp_;
		curRank_ = other.curRank_;
		damageInfo_ = ((other.damageInfo_ != null) ? other.damageInfo_.Clone() : null);
		showDropIdList_ = other.showDropIdList_.Clone();
		newPlayerPreset_ = other.newPlayerPreset_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchSettleNotify Clone()
	{
		return new DiceGameMatchSettleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchSettleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchSettleNotify other)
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
		if (SelfWin != other.SelfWin)
		{
			return false;
		}
		if (RoundCount != other.RoundCount)
		{
			return false;
		}
		if (SelfHpLeft != other.SelfHpLeft)
		{
			return false;
		}
		if (HotDiceCount != other.HotDiceCount)
		{
			return false;
		}
		if (MaxHitDamage != other.MaxHitDamage)
		{
			return false;
		}
		if (!maxHitDiceConfIds_.Equals(other.maxHitDiceConfIds_))
		{
			return false;
		}
		if (FirstClearDropId != other.FirstClearDropId)
		{
			return false;
		}
		if (RepeatClearDropId != other.RepeatClearDropId)
		{
			return false;
		}
		if (CurrencyDelta != other.CurrencyDelta)
		{
			return false;
		}
		if (IsRankUp != other.IsRankUp)
		{
			return false;
		}
		if (CurRank != other.CurRank)
		{
			return false;
		}
		if (!object.Equals(DamageInfo, other.DamageInfo))
		{
			return false;
		}
		if (!showDropIdList_.Equals(other.showDropIdList_))
		{
			return false;
		}
		if (NewPlayerPreset != other.NewPlayerPreset)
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
		if (SelfWin)
		{
			num ^= SelfWin.GetHashCode();
		}
		if (RoundCount != 0)
		{
			num ^= RoundCount.GetHashCode();
		}
		if (SelfHpLeft != 0)
		{
			num ^= SelfHpLeft.GetHashCode();
		}
		if (HotDiceCount != 0)
		{
			num ^= HotDiceCount.GetHashCode();
		}
		if (MaxHitDamage != 0)
		{
			num ^= MaxHitDamage.GetHashCode();
		}
		num ^= ((object)maxHitDiceConfIds_).GetHashCode();
		if (FirstClearDropId != 0)
		{
			num ^= FirstClearDropId.GetHashCode();
		}
		if (RepeatClearDropId != 0)
		{
			num ^= RepeatClearDropId.GetHashCode();
		}
		if (CurrencyDelta != 0)
		{
			num ^= CurrencyDelta.GetHashCode();
		}
		if (IsRankUp)
		{
			num ^= IsRankUp.GetHashCode();
		}
		if (CurRank != 0)
		{
			num ^= CurRank.GetHashCode();
		}
		if (damageInfo_ != null)
		{
			num ^= DamageInfo.GetHashCode();
		}
		num ^= ((object)showDropIdList_).GetHashCode();
		if (NewPlayerPreset != 0)
		{
			num ^= NewPlayerPreset.GetHashCode();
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
		if (CurRank != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CurRank);
		}
		if (IsRankUp)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsRankUp);
		}
		showDropIdList_.WriteTo(ref output, _repeated_showDropIdList_codec);
		if (RoundCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RoundCount);
		}
		maxHitDiceConfIds_.WriteTo(ref output, _repeated_maxHitDiceConfIds_codec);
		if (RepeatClearDropId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(RepeatClearDropId);
		}
		if (SelfHpLeft != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(SelfHpLeft);
		}
		if (FirstClearDropId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(FirstClearDropId);
		}
		if (HotDiceCount != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(HotDiceCount);
		}
		if (MatchId != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(MatchId);
		}
		if (damageInfo_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)DamageInfo);
		}
		if (NewPlayerPreset != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(NewPlayerPreset);
		}
		if (CurrencyDelta != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(CurrencyDelta);
		}
		if (SelfWin)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(SelfWin);
		}
		if (MaxHitDamage != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(MaxHitDamage);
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
		if (SelfWin)
		{
			num += 2;
		}
		if (RoundCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundCount);
		}
		if (SelfHpLeft != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelfHpLeft);
		}
		if (HotDiceCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HotDiceCount);
		}
		if (MaxHitDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxHitDamage);
		}
		num += maxHitDiceConfIds_.CalculateSize(_repeated_maxHitDiceConfIds_codec);
		if (FirstClearDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FirstClearDropId);
		}
		if (RepeatClearDropId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RepeatClearDropId);
		}
		if (CurrencyDelta != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrencyDelta);
		}
		if (IsRankUp)
		{
			num += 2;
		}
		if (CurRank != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurRank);
		}
		if (damageInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DamageInfo);
		}
		num += showDropIdList_.CalculateSize(_repeated_showDropIdList_codec);
		if (NewPlayerPreset != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NewPlayerPreset);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchSettleNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.MatchId != 0L)
		{
			MatchId = other.MatchId;
		}
		if (other.SelfWin)
		{
			SelfWin = other.SelfWin;
		}
		if (other.RoundCount != 0)
		{
			RoundCount = other.RoundCount;
		}
		if (other.SelfHpLeft != 0)
		{
			SelfHpLeft = other.SelfHpLeft;
		}
		if (other.HotDiceCount != 0)
		{
			HotDiceCount = other.HotDiceCount;
		}
		if (other.MaxHitDamage != 0)
		{
			MaxHitDamage = other.MaxHitDamage;
		}
		maxHitDiceConfIds_.Add((IEnumerable<int>)other.maxHitDiceConfIds_);
		if (other.FirstClearDropId != 0)
		{
			FirstClearDropId = other.FirstClearDropId;
		}
		if (other.RepeatClearDropId != 0)
		{
			RepeatClearDropId = other.RepeatClearDropId;
		}
		if (other.CurrencyDelta != 0)
		{
			CurrencyDelta = other.CurrencyDelta;
		}
		if (other.IsRankUp)
		{
			IsRankUp = other.IsRankUp;
		}
		if (other.CurRank != 0)
		{
			CurRank = other.CurRank;
		}
		if (other.damageInfo_ != null)
		{
			if (damageInfo_ == null)
			{
				DamageInfo = new DiceGameSettleDamageInfo();
			}
			DamageInfo.MergeFrom(other.DamageInfo);
		}
		showDropIdList_.Add((IEnumerable<int>)other.showDropIdList_);
		if (other.NewPlayerPreset != 0)
		{
			NewPlayerPreset = other.NewPlayerPreset;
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
				CurRank = input.ReadInt32();
				break;
			case 16u:
				IsRankUp = input.ReadBool();
				break;
			case 24u:
			case 26u:
				showDropIdList_.AddEntriesFrom(ref input, _repeated_showDropIdList_codec);
				break;
			case 32u:
				RoundCount = input.ReadInt32();
				break;
			case 40u:
			case 42u:
				maxHitDiceConfIds_.AddEntriesFrom(ref input, _repeated_maxHitDiceConfIds_codec);
				break;
			case 48u:
				RepeatClearDropId = input.ReadInt32();
				break;
			case 56u:
				SelfHpLeft = input.ReadInt32();
				break;
			case 64u:
				FirstClearDropId = input.ReadInt32();
				break;
			case 72u:
				HotDiceCount = input.ReadInt32();
				break;
			case 80u:
				MatchId = input.ReadInt64();
				break;
			case 90u:
				if (damageInfo_ == null)
				{
					DamageInfo = new DiceGameSettleDamageInfo();
				}
				input.ReadMessage((IMessage)(object)DamageInfo);
				break;
			case 96u:
				NewPlayerPreset = input.ReadInt32();
				break;
			case 104u:
				CurrencyDelta = input.ReadInt32();
				break;
			case 112u:
				SelfWin = input.ReadBool();
				break;
			case 120u:
				MaxHitDamage = input.ReadInt32();
				break;
			}
		}
	}
}
