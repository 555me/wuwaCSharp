using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DiceGameMatchInitNotify)]
public sealed class DiceGameMatchInitNotify : IMessage<DiceGameMatchInitNotify>, IMessage, IEquatable<DiceGameMatchInitNotify>, IDeepCloneable<DiceGameMatchInitNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MatchIdFieldNumber = 5;

	private long matchId_;

	public const int WeatherIdFieldNumber = 1;

	private int weatherId_;

	public const int UnitsFieldNumber = 11;

	private static readonly FieldCodec<DiceGameMatchUnit> _repeated_units_codec = FieldCodec.ForMessage<DiceGameMatchUnit>(90u, DiceGameMatchUnit.Parser);

	private readonly RepeatedField<DiceGameMatchUnit> units_ = new RepeatedField<DiceGameMatchUnit>();

	public const int IsFirstFieldNumber = 7;

	private bool isFirst_;

	public const int LegalGrabListFieldNumber = 12;

	private static readonly FieldCodec<DiceGameLegalGrab> _repeated_legalGrabList_codec = FieldCodec.ForMessage<DiceGameLegalGrab>(98u, DiceGameLegalGrab.Parser);

	private readonly RepeatedField<DiceGameLegalGrab> legalGrabList_ = new RepeatedField<DiceGameLegalGrab>();

	public const int ActionsFieldNumber = 14;

	private static readonly FieldCodec<DiceGameMatchActionMsg> _repeated_actions_codec = FieldCodec.ForMessage<DiceGameMatchActionMsg>(114u, DiceGameMatchActionMsg.Parser);

	private readonly RepeatedField<DiceGameMatchActionMsg> actions_ = new RepeatedField<DiceGameMatchActionMsg>();

	public const int BadgeMaxNumFieldNumber = 13;

	private int badgeMaxNum_;

	public const int IsReconnectFieldNumber = 2;

	private bool isReconnect_;

	public const int CurRoundFieldNumber = 4;

	private int curRound_;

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
	public bool IsFirst
	{
		get
		{
			return isFirst_;
		}
		set
		{
			isFirst_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameLegalGrab> LegalGrabList => legalGrabList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameMatchActionMsg> Actions => actions_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BadgeMaxNum
	{
		get
		{
			return badgeMaxNum_;
		}
		set
		{
			badgeMaxNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsReconnect
	{
		get
		{
			return isReconnect_;
		}
		set
		{
			isReconnect_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurRound
	{
		get
		{
			return curRound_;
		}
		set
		{
			curRound_ = value;
		}
	}

	public static DiceGameMatchInitNotify Create()
	{
		return new DiceGameMatchInitNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchInitNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchInitNotify(DiceGameMatchInitNotify other)
		: this()
	{
		matchId_ = other.matchId_;
		weatherId_ = other.weatherId_;
		units_ = other.units_.Clone();
		isFirst_ = other.isFirst_;
		legalGrabList_ = other.legalGrabList_.Clone();
		actions_ = other.actions_.Clone();
		badgeMaxNum_ = other.badgeMaxNum_;
		isReconnect_ = other.isReconnect_;
		curRound_ = other.curRound_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameMatchInitNotify Clone()
	{
		return new DiceGameMatchInitNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameMatchInitNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameMatchInitNotify other)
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
		if (IsFirst != other.IsFirst)
		{
			return false;
		}
		if (!legalGrabList_.Equals(other.legalGrabList_))
		{
			return false;
		}
		if (!actions_.Equals(other.actions_))
		{
			return false;
		}
		if (BadgeMaxNum != other.BadgeMaxNum)
		{
			return false;
		}
		if (IsReconnect != other.IsReconnect)
		{
			return false;
		}
		if (CurRound != other.CurRound)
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
		if (IsFirst)
		{
			num ^= IsFirst.GetHashCode();
		}
		num ^= ((object)legalGrabList_).GetHashCode();
		num ^= ((object)actions_).GetHashCode();
		if (BadgeMaxNum != 0)
		{
			num ^= BadgeMaxNum.GetHashCode();
		}
		if (IsReconnect)
		{
			num ^= IsReconnect.GetHashCode();
		}
		if (CurRound != 0)
		{
			num ^= CurRound.GetHashCode();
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
		if (WeatherId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(WeatherId);
		}
		if (IsReconnect)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsReconnect);
		}
		if (CurRound != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(CurRound);
		}
		if (MatchId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(MatchId);
		}
		if (IsFirst)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(IsFirst);
		}
		units_.WriteTo(ref output, _repeated_units_codec);
		legalGrabList_.WriteTo(ref output, _repeated_legalGrabList_codec);
		if (BadgeMaxNum != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(BadgeMaxNum);
		}
		actions_.WriteTo(ref output, _repeated_actions_codec);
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
		if (IsFirst)
		{
			num += 2;
		}
		num += legalGrabList_.CalculateSize(_repeated_legalGrabList_codec);
		num += actions_.CalculateSize(_repeated_actions_codec);
		if (BadgeMaxNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BadgeMaxNum);
		}
		if (IsReconnect)
		{
			num += 2;
		}
		if (CurRound != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurRound);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameMatchInitNotify other)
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
			if (other.IsFirst)
			{
				IsFirst = other.IsFirst;
			}
			legalGrabList_.Add((IEnumerable<DiceGameLegalGrab>)other.legalGrabList_);
			actions_.Add((IEnumerable<DiceGameMatchActionMsg>)other.actions_);
			if (other.BadgeMaxNum != 0)
			{
				BadgeMaxNum = other.BadgeMaxNum;
			}
			if (other.IsReconnect)
			{
				IsReconnect = other.IsReconnect;
			}
			if (other.CurRound != 0)
			{
				CurRound = other.CurRound;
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
				WeatherId = input.ReadInt32();
				break;
			case 16u:
				IsReconnect = input.ReadBool();
				break;
			case 32u:
				CurRound = input.ReadInt32();
				break;
			case 40u:
				MatchId = input.ReadInt64();
				break;
			case 56u:
				IsFirst = input.ReadBool();
				break;
			case 90u:
				units_.AddEntriesFrom(ref input, _repeated_units_codec);
				break;
			case 98u:
				legalGrabList_.AddEntriesFrom(ref input, _repeated_legalGrabList_codec);
				break;
			case 104u:
				BadgeMaxNum = input.ReadInt32();
				break;
			case 114u:
				actions_.AddEntriesFrom(ref input, _repeated_actions_codec);
				break;
			}
		}
	}
}
