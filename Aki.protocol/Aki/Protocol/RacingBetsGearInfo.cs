using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsGearInfo : IMessage<RacingBetsGearInfo>, IMessage, IEquatable<RacingBetsGearInfo>, IDeepCloneable<RacingBetsGearInfo>, IBufferMessage
{
	private static readonly MessageParser<RacingBetsGearInfo> _parser = new MessageParser<RacingBetsGearInfo>((Func<RacingBetsGearInfo>)(() => new RacingBetsGearInfo()));

	private UnknownFieldSet _unknownFields;

	public const int LegMatchesIdFieldNumber = 1;

	private int legMatchesId_;

	public const int DangoIdFieldNumber = 2;

	private int dangoId_;

	public const int BettingGearIdFieldNumber = 3;

	private int bettingGearId_;

	public const int BettingGearCashFieldNumber = 4;

	private int bettingGearCash_;

	public const int OddsFieldNumber = 5;

	private int odds_;

	public const int OddsVersionFieldNumber = 6;

	private string oddsVersion_ = "";

	public const int LeaveCancelNumFieldNumber = 7;

	private int leaveCancelNum_;

	public const int OddsRewardFieldNumber = 8;

	private int oddsReward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RacingBetsGearInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LegMatchesId
	{
		get
		{
			return legMatchesId_;
		}
		set
		{
			legMatchesId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DangoId
	{
		get
		{
			return dangoId_;
		}
		set
		{
			dangoId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BettingGearId
	{
		get
		{
			return bettingGearId_;
		}
		set
		{
			bettingGearId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BettingGearCash
	{
		get
		{
			return bettingGearCash_;
		}
		set
		{
			bettingGearCash_ = value;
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
	public string OddsVersion
	{
		get
		{
			return oddsVersion_;
		}
		set
		{
			oddsVersion_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LeaveCancelNum
	{
		get
		{
			return leaveCancelNum_;
		}
		set
		{
			leaveCancelNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OddsReward
	{
		get
		{
			return oddsReward_;
		}
		set
		{
			oddsReward_ = value;
		}
	}

	public static RacingBetsGearInfo Create()
	{
		return new RacingBetsGearInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsGearInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsGearInfo(RacingBetsGearInfo other)
		: this()
	{
		legMatchesId_ = other.legMatchesId_;
		dangoId_ = other.dangoId_;
		bettingGearId_ = other.bettingGearId_;
		bettingGearCash_ = other.bettingGearCash_;
		odds_ = other.odds_;
		oddsVersion_ = other.oddsVersion_;
		leaveCancelNum_ = other.leaveCancelNum_;
		oddsReward_ = other.oddsReward_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsGearInfo Clone()
	{
		return new RacingBetsGearInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsGearInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsGearInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LegMatchesId != other.LegMatchesId)
		{
			return false;
		}
		if (DangoId != other.DangoId)
		{
			return false;
		}
		if (BettingGearId != other.BettingGearId)
		{
			return false;
		}
		if (BettingGearCash != other.BettingGearCash)
		{
			return false;
		}
		if (Odds != other.Odds)
		{
			return false;
		}
		if (OddsVersion != other.OddsVersion)
		{
			return false;
		}
		if (LeaveCancelNum != other.LeaveCancelNum)
		{
			return false;
		}
		if (OddsReward != other.OddsReward)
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
		if (LegMatchesId != 0)
		{
			num ^= LegMatchesId.GetHashCode();
		}
		if (DangoId != 0)
		{
			num ^= DangoId.GetHashCode();
		}
		if (BettingGearId != 0)
		{
			num ^= BettingGearId.GetHashCode();
		}
		if (BettingGearCash != 0)
		{
			num ^= BettingGearCash.GetHashCode();
		}
		if (Odds != 0)
		{
			num ^= Odds.GetHashCode();
		}
		if (OddsVersion.Length != 0)
		{
			num ^= OddsVersion.GetHashCode();
		}
		if (LeaveCancelNum != 0)
		{
			num ^= LeaveCancelNum.GetHashCode();
		}
		if (OddsReward != 0)
		{
			num ^= OddsReward.GetHashCode();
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
		if (LegMatchesId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LegMatchesId);
		}
		if (DangoId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(DangoId);
		}
		if (BettingGearId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(BettingGearId);
		}
		if (BettingGearCash != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(BettingGearCash);
		}
		if (Odds != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Odds);
		}
		if (OddsVersion.Length != 0)
		{
			output.WriteRawTag((byte)50);
			output.WriteString(OddsVersion);
		}
		if (LeaveCancelNum != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(LeaveCancelNum);
		}
		if (OddsReward != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(OddsReward);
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
		if (LegMatchesId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LegMatchesId);
		}
		if (DangoId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DangoId);
		}
		if (BettingGearId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BettingGearId);
		}
		if (BettingGearCash != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BettingGearCash);
		}
		if (Odds != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Odds);
		}
		if (OddsVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OddsVersion);
		}
		if (LeaveCancelNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LeaveCancelNum);
		}
		if (OddsReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OddsReward);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsGearInfo other)
	{
		if (other != null)
		{
			if (other.LegMatchesId != 0)
			{
				LegMatchesId = other.LegMatchesId;
			}
			if (other.DangoId != 0)
			{
				DangoId = other.DangoId;
			}
			if (other.BettingGearId != 0)
			{
				BettingGearId = other.BettingGearId;
			}
			if (other.BettingGearCash != 0)
			{
				BettingGearCash = other.BettingGearCash;
			}
			if (other.Odds != 0)
			{
				Odds = other.Odds;
			}
			if (other.OddsVersion.Length != 0)
			{
				OddsVersion = other.OddsVersion;
			}
			if (other.LeaveCancelNum != 0)
			{
				LeaveCancelNum = other.LeaveCancelNum;
			}
			if (other.OddsReward != 0)
			{
				OddsReward = other.OddsReward;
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
				LegMatchesId = input.ReadInt32();
				break;
			case 16u:
				DangoId = input.ReadInt32();
				break;
			case 24u:
				BettingGearId = input.ReadInt32();
				break;
			case 32u:
				BettingGearCash = input.ReadInt32();
				break;
			case 40u:
				Odds = input.ReadInt32();
				break;
			case 50u:
				OddsVersion = input.ReadString();
				break;
			case 56u:
				LeaveCancelNum = input.ReadInt32();
				break;
			case 64u:
				OddsReward = input.ReadInt32();
				break;
			}
		}
	}
}
