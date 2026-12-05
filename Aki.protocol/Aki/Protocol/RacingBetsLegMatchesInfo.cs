using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RacingBetsLegMatchesInfo : IMessage<RacingBetsLegMatchesInfo>, IMessage, IEquatable<RacingBetsLegMatchesInfo>, IDeepCloneable<RacingBetsLegMatchesInfo>, IBufferMessage
{
	private static readonly MessageParser<RacingBetsLegMatchesInfo> _parser = new MessageParser<RacingBetsLegMatchesInfo>((Func<RacingBetsLegMatchesInfo>)(() => new RacingBetsLegMatchesInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int DangoInfoFieldNumber = 2;

	private static readonly FieldCodec<RacingBetsDangoInfo> _repeated_dangoInfo_codec = FieldCodec.ForMessage<RacingBetsDangoInfo>(18u, RacingBetsDangoInfo.Parser);

	private readonly RepeatedField<RacingBetsDangoInfo> dangoInfo_ = new RepeatedField<RacingBetsDangoInfo>();

	public const int MatchStartEndTimeFieldNumber = 3;

	private RacingBetsTimeTuple matchStartEndTime_;

	public const int GearStartEndTimeFieldNumber = 4;

	private RacingBetsTimeTuple gearStartEndTime_;

	public const int DangoRankFieldNumber = 5;

	private static readonly FieldCodec<int> _repeated_dangoRank_codec = FieldCodec.ForInt32(42u);

	private readonly RepeatedField<int> dangoRank_ = new RepeatedField<int>();

	public const int NextOddsTimeFieldNumber = 6;

	private long nextOddsTime_;

	public const int OddsVersionFieldNumber = 7;

	private string oddsVersion_ = "";

	public const int LegMatchWholeTimeFieldNumber = 8;

	private RacingBetsTimeTuple legMatchWholeTime_;

	public const int OrganInfoFieldNumber = 9;

	private static readonly FieldCodec<RacingBetsOrganInfo> _repeated_organInfo_codec = FieldCodec.ForMessage<RacingBetsOrganInfo>(74u, RacingBetsOrganInfo.Parser);

	private readonly RepeatedField<RacingBetsOrganInfo> organInfo_ = new RepeatedField<RacingBetsOrganInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RacingBetsLegMatchesInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RacingBetsDangoInfo> DangoInfo => dangoInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsTimeTuple MatchStartEndTime
	{
		get
		{
			return matchStartEndTime_;
		}
		set
		{
			matchStartEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsTimeTuple GearStartEndTime
	{
		get
		{
			return gearStartEndTime_;
		}
		set
		{
			gearStartEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DangoRank => dangoRank_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long NextOddsTime
	{
		get
		{
			return nextOddsTime_;
		}
		set
		{
			nextOddsTime_ = value;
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
	public RacingBetsTimeTuple LegMatchWholeTime
	{
		get
		{
			return legMatchWholeTime_;
		}
		set
		{
			legMatchWholeTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RacingBetsOrganInfo> OrganInfo => organInfo_;

	public static RacingBetsLegMatchesInfo Create()
	{
		return new RacingBetsLegMatchesInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsLegMatchesInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsLegMatchesInfo(RacingBetsLegMatchesInfo other)
		: this()
	{
		id_ = other.id_;
		dangoInfo_ = other.dangoInfo_.Clone();
		matchStartEndTime_ = ((other.matchStartEndTime_ != null) ? other.matchStartEndTime_.Clone() : null);
		gearStartEndTime_ = ((other.gearStartEndTime_ != null) ? other.gearStartEndTime_.Clone() : null);
		dangoRank_ = other.dangoRank_.Clone();
		nextOddsTime_ = other.nextOddsTime_;
		oddsVersion_ = other.oddsVersion_;
		legMatchWholeTime_ = ((other.legMatchWholeTime_ != null) ? other.legMatchWholeTime_.Clone() : null);
		organInfo_ = other.organInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RacingBetsLegMatchesInfo Clone()
	{
		return new RacingBetsLegMatchesInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RacingBetsLegMatchesInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RacingBetsLegMatchesInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (!dangoInfo_.Equals(other.dangoInfo_))
		{
			return false;
		}
		if (!object.Equals(MatchStartEndTime, other.MatchStartEndTime))
		{
			return false;
		}
		if (!object.Equals(GearStartEndTime, other.GearStartEndTime))
		{
			return false;
		}
		if (!dangoRank_.Equals(other.dangoRank_))
		{
			return false;
		}
		if (NextOddsTime != other.NextOddsTime)
		{
			return false;
		}
		if (OddsVersion != other.OddsVersion)
		{
			return false;
		}
		if (!object.Equals(LegMatchWholeTime, other.LegMatchWholeTime))
		{
			return false;
		}
		if (!organInfo_.Equals(other.organInfo_))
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		num ^= ((object)dangoInfo_).GetHashCode();
		if (matchStartEndTime_ != null)
		{
			num ^= MatchStartEndTime.GetHashCode();
		}
		if (gearStartEndTime_ != null)
		{
			num ^= GearStartEndTime.GetHashCode();
		}
		num ^= ((object)dangoRank_).GetHashCode();
		if (NextOddsTime != 0L)
		{
			num ^= NextOddsTime.GetHashCode();
		}
		if (OddsVersion.Length != 0)
		{
			num ^= OddsVersion.GetHashCode();
		}
		if (legMatchWholeTime_ != null)
		{
			num ^= LegMatchWholeTime.GetHashCode();
		}
		num ^= ((object)organInfo_).GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		dangoInfo_.WriteTo(ref output, _repeated_dangoInfo_codec);
		if (matchStartEndTime_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)MatchStartEndTime);
		}
		if (gearStartEndTime_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)GearStartEndTime);
		}
		dangoRank_.WriteTo(ref output, _repeated_dangoRank_codec);
		if (NextOddsTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(NextOddsTime);
		}
		if (OddsVersion.Length != 0)
		{
			output.WriteRawTag((byte)58);
			output.WriteString(OddsVersion);
		}
		if (legMatchWholeTime_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)LegMatchWholeTime);
		}
		organInfo_.WriteTo(ref output, _repeated_organInfo_codec);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		num += dangoInfo_.CalculateSize(_repeated_dangoInfo_codec);
		if (matchStartEndTime_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MatchStartEndTime);
		}
		if (gearStartEndTime_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GearStartEndTime);
		}
		num += dangoRank_.CalculateSize(_repeated_dangoRank_codec);
		if (NextOddsTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(NextOddsTime);
		}
		if (OddsVersion.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OddsVersion);
		}
		if (legMatchWholeTime_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)LegMatchWholeTime);
		}
		num += organInfo_.CalculateSize(_repeated_organInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RacingBetsLegMatchesInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		dangoInfo_.Add((IEnumerable<RacingBetsDangoInfo>)other.dangoInfo_);
		if (other.matchStartEndTime_ != null)
		{
			if (matchStartEndTime_ == null)
			{
				MatchStartEndTime = new RacingBetsTimeTuple();
			}
			MatchStartEndTime.MergeFrom(other.MatchStartEndTime);
		}
		if (other.gearStartEndTime_ != null)
		{
			if (gearStartEndTime_ == null)
			{
				GearStartEndTime = new RacingBetsTimeTuple();
			}
			GearStartEndTime.MergeFrom(other.GearStartEndTime);
		}
		dangoRank_.Add((IEnumerable<int>)other.dangoRank_);
		if (other.NextOddsTime != 0L)
		{
			NextOddsTime = other.NextOddsTime;
		}
		if (other.OddsVersion.Length != 0)
		{
			OddsVersion = other.OddsVersion;
		}
		if (other.legMatchWholeTime_ != null)
		{
			if (legMatchWholeTime_ == null)
			{
				LegMatchWholeTime = new RacingBetsTimeTuple();
			}
			LegMatchWholeTime.MergeFrom(other.LegMatchWholeTime);
		}
		organInfo_.Add((IEnumerable<RacingBetsOrganInfo>)other.organInfo_);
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
				Id = input.ReadInt32();
				break;
			case 18u:
				dangoInfo_.AddEntriesFrom(ref input, _repeated_dangoInfo_codec);
				break;
			case 26u:
				if (matchStartEndTime_ == null)
				{
					MatchStartEndTime = new RacingBetsTimeTuple();
				}
				input.ReadMessage((IMessage)(object)MatchStartEndTime);
				break;
			case 34u:
				if (gearStartEndTime_ == null)
				{
					GearStartEndTime = new RacingBetsTimeTuple();
				}
				input.ReadMessage((IMessage)(object)GearStartEndTime);
				break;
			case 40u:
			case 42u:
				dangoRank_.AddEntriesFrom(ref input, _repeated_dangoRank_codec);
				break;
			case 48u:
				NextOddsTime = input.ReadInt64();
				break;
			case 58u:
				OddsVersion = input.ReadString();
				break;
			case 66u:
				if (legMatchWholeTime_ == null)
				{
					LegMatchWholeTime = new RacingBetsTimeTuple();
				}
				input.ReadMessage((IMessage)(object)LegMatchWholeTime);
				break;
			case 74u:
				organInfo_.AddEntriesFrom(ref input, _repeated_organInfo_codec);
				break;
			}
		}
	}
}
