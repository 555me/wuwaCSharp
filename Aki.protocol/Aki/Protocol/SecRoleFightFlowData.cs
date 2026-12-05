using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SecRoleFightFlowData : IMessage<SecRoleFightFlowData>, IMessage, IEquatable<SecRoleFightFlowData>, IDeepCloneable<SecRoleFightFlowData>, IBufferMessage
{
	private static readonly MessageParser<SecRoleFightFlowData> _parser = new MessageParser<SecRoleFightFlowData>((Func<SecRoleFightFlowData>)(() => new SecRoleFightFlowData()));

	private UnknownFieldSet _unknownFields;

	public const int SrvFighterIDFieldNumber = 1;

	private int srvFighterID_;

	public const int FighterInfoMaxFieldNumber = 2;

	private SrvFighterInfo fighterInfoMax_;

	public const int ResidentTimeTotalFieldNumber = 3;

	private long residentTimeTotal_;

	public const int RoundFighterDpsTotalFieldNumber = 4;

	private long roundFighterDpsTotal_;

	public const int RoundFighterDpsCountFieldNumber = 5;

	private int roundFighterDpsCount_;

	public const int RoundFighterAtkMissTotalFieldNumber = 6;

	private int roundFighterAtkMissTotal_;

	public const int RoundFighterDamage1MaxFieldNumber = 7;

	private int roundFighterDamage1Max_;

	public const int RoundFighterDamage1MinFieldNumber = 8;

	private int roundFighterDamage1Min_;

	public const int RoundFighterPlayerCritCountFieldNumber = 9;

	private int roundFighterPlayerCritCount_;

	public const int RoundFighterDamage2MaxFieldNumber = 10;

	private int roundFighterDamage2Max_;

	public const int RoundFighterDamage2MinFieldNumber = 11;

	private int roundFighterDamage2Min_;

	public const int RoundFighterButtonClickCountATKFieldNumber = 12;

	private int roundFighterButtonClickCountATK_;

	public const int RoundFighterButtonClickCount1FieldNumber = 13;

	private int roundFighterButtonClickCount1_;

	public const int RoundFighterButtonClickCount2FieldNumber = 14;

	private int roundFighterButtonClickCount2_;

	public const int RoundFighterButtonClickCount3FieldNumber = 15;

	private int roundFighterButtonClickCount3_;

	public const int RoundFighterButtonClickCountJumpFieldNumber = 16;

	private int roundFighterButtonClickCountJump_;

	public const int RoundFighterButtonClickCountDodgeFieldNumber = 17;

	private int roundFighterButtonClickCountDodge_;

	public const int PosListFieldNumber = 18;

	private static readonly FieldCodec<Vector> _repeated_posList_codec = FieldCodec.ForMessage<Vector>(146u, Vector.Parser);

	private readonly RepeatedField<Vector> posList_ = new RepeatedField<Vector>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<SecRoleFightFlowData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SrvFighterID
	{
		get
		{
			return srvFighterID_;
		}
		set
		{
			srvFighterID_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SrvFighterInfo FighterInfoMax
	{
		get
		{
			return fighterInfoMax_;
		}
		set
		{
			fighterInfoMax_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ResidentTimeTotal
	{
		get
		{
			return residentTimeTotal_;
		}
		set
		{
			residentTimeTotal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RoundFighterDpsTotal
	{
		get
		{
			return roundFighterDpsTotal_;
		}
		set
		{
			roundFighterDpsTotal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundFighterDpsCount
	{
		get
		{
			return roundFighterDpsCount_;
		}
		set
		{
			roundFighterDpsCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundFighterAtkMissTotal
	{
		get
		{
			return roundFighterAtkMissTotal_;
		}
		set
		{
			roundFighterAtkMissTotal_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundFighterDamage1Max
	{
		get
		{
			return roundFighterDamage1Max_;
		}
		set
		{
			roundFighterDamage1Max_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundFighterDamage1Min
	{
		get
		{
			return roundFighterDamage1Min_;
		}
		set
		{
			roundFighterDamage1Min_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundFighterPlayerCritCount
	{
		get
		{
			return roundFighterPlayerCritCount_;
		}
		set
		{
			roundFighterPlayerCritCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundFighterDamage2Max
	{
		get
		{
			return roundFighterDamage2Max_;
		}
		set
		{
			roundFighterDamage2Max_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundFighterDamage2Min
	{
		get
		{
			return roundFighterDamage2Min_;
		}
		set
		{
			roundFighterDamage2Min_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundFighterButtonClickCountATK
	{
		get
		{
			return roundFighterButtonClickCountATK_;
		}
		set
		{
			roundFighterButtonClickCountATK_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundFighterButtonClickCount1
	{
		get
		{
			return roundFighterButtonClickCount1_;
		}
		set
		{
			roundFighterButtonClickCount1_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundFighterButtonClickCount2
	{
		get
		{
			return roundFighterButtonClickCount2_;
		}
		set
		{
			roundFighterButtonClickCount2_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundFighterButtonClickCount3
	{
		get
		{
			return roundFighterButtonClickCount3_;
		}
		set
		{
			roundFighterButtonClickCount3_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundFighterButtonClickCountJump
	{
		get
		{
			return roundFighterButtonClickCountJump_;
		}
		set
		{
			roundFighterButtonClickCountJump_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoundFighterButtonClickCountDodge
	{
		get
		{
			return roundFighterButtonClickCountDodge_;
		}
		set
		{
			roundFighterButtonClickCountDodge_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Vector> PosList => posList_;

	public static SecRoleFightFlowData Create()
	{
		return new SecRoleFightFlowData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecRoleFightFlowData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecRoleFightFlowData(SecRoleFightFlowData other)
		: this()
	{
		srvFighterID_ = other.srvFighterID_;
		fighterInfoMax_ = ((other.fighterInfoMax_ != null) ? other.fighterInfoMax_.Clone() : null);
		residentTimeTotal_ = other.residentTimeTotal_;
		roundFighterDpsTotal_ = other.roundFighterDpsTotal_;
		roundFighterDpsCount_ = other.roundFighterDpsCount_;
		roundFighterAtkMissTotal_ = other.roundFighterAtkMissTotal_;
		roundFighterDamage1Max_ = other.roundFighterDamage1Max_;
		roundFighterDamage1Min_ = other.roundFighterDamage1Min_;
		roundFighterPlayerCritCount_ = other.roundFighterPlayerCritCount_;
		roundFighterDamage2Max_ = other.roundFighterDamage2Max_;
		roundFighterDamage2Min_ = other.roundFighterDamage2Min_;
		roundFighterButtonClickCountATK_ = other.roundFighterButtonClickCountATK_;
		roundFighterButtonClickCount1_ = other.roundFighterButtonClickCount1_;
		roundFighterButtonClickCount2_ = other.roundFighterButtonClickCount2_;
		roundFighterButtonClickCount3_ = other.roundFighterButtonClickCount3_;
		roundFighterButtonClickCountJump_ = other.roundFighterButtonClickCountJump_;
		roundFighterButtonClickCountDodge_ = other.roundFighterButtonClickCountDodge_;
		posList_ = other.posList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecRoleFightFlowData Clone()
	{
		return new SecRoleFightFlowData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SecRoleFightFlowData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SecRoleFightFlowData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SrvFighterID != other.SrvFighterID)
		{
			return false;
		}
		if (!object.Equals(FighterInfoMax, other.FighterInfoMax))
		{
			return false;
		}
		if (ResidentTimeTotal != other.ResidentTimeTotal)
		{
			return false;
		}
		if (RoundFighterDpsTotal != other.RoundFighterDpsTotal)
		{
			return false;
		}
		if (RoundFighterDpsCount != other.RoundFighterDpsCount)
		{
			return false;
		}
		if (RoundFighterAtkMissTotal != other.RoundFighterAtkMissTotal)
		{
			return false;
		}
		if (RoundFighterDamage1Max != other.RoundFighterDamage1Max)
		{
			return false;
		}
		if (RoundFighterDamage1Min != other.RoundFighterDamage1Min)
		{
			return false;
		}
		if (RoundFighterPlayerCritCount != other.RoundFighterPlayerCritCount)
		{
			return false;
		}
		if (RoundFighterDamage2Max != other.RoundFighterDamage2Max)
		{
			return false;
		}
		if (RoundFighterDamage2Min != other.RoundFighterDamage2Min)
		{
			return false;
		}
		if (RoundFighterButtonClickCountATK != other.RoundFighterButtonClickCountATK)
		{
			return false;
		}
		if (RoundFighterButtonClickCount1 != other.RoundFighterButtonClickCount1)
		{
			return false;
		}
		if (RoundFighterButtonClickCount2 != other.RoundFighterButtonClickCount2)
		{
			return false;
		}
		if (RoundFighterButtonClickCount3 != other.RoundFighterButtonClickCount3)
		{
			return false;
		}
		if (RoundFighterButtonClickCountJump != other.RoundFighterButtonClickCountJump)
		{
			return false;
		}
		if (RoundFighterButtonClickCountDodge != other.RoundFighterButtonClickCountDodge)
		{
			return false;
		}
		if (!posList_.Equals(other.posList_))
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
		if (SrvFighterID != 0)
		{
			num ^= SrvFighterID.GetHashCode();
		}
		if (fighterInfoMax_ != null)
		{
			num ^= FighterInfoMax.GetHashCode();
		}
		if (ResidentTimeTotal != 0L)
		{
			num ^= ResidentTimeTotal.GetHashCode();
		}
		if (RoundFighterDpsTotal != 0L)
		{
			num ^= RoundFighterDpsTotal.GetHashCode();
		}
		if (RoundFighterDpsCount != 0)
		{
			num ^= RoundFighterDpsCount.GetHashCode();
		}
		if (RoundFighterAtkMissTotal != 0)
		{
			num ^= RoundFighterAtkMissTotal.GetHashCode();
		}
		if (RoundFighterDamage1Max != 0)
		{
			num ^= RoundFighterDamage1Max.GetHashCode();
		}
		if (RoundFighterDamage1Min != 0)
		{
			num ^= RoundFighterDamage1Min.GetHashCode();
		}
		if (RoundFighterPlayerCritCount != 0)
		{
			num ^= RoundFighterPlayerCritCount.GetHashCode();
		}
		if (RoundFighterDamage2Max != 0)
		{
			num ^= RoundFighterDamage2Max.GetHashCode();
		}
		if (RoundFighterDamage2Min != 0)
		{
			num ^= RoundFighterDamage2Min.GetHashCode();
		}
		if (RoundFighterButtonClickCountATK != 0)
		{
			num ^= RoundFighterButtonClickCountATK.GetHashCode();
		}
		if (RoundFighterButtonClickCount1 != 0)
		{
			num ^= RoundFighterButtonClickCount1.GetHashCode();
		}
		if (RoundFighterButtonClickCount2 != 0)
		{
			num ^= RoundFighterButtonClickCount2.GetHashCode();
		}
		if (RoundFighterButtonClickCount3 != 0)
		{
			num ^= RoundFighterButtonClickCount3.GetHashCode();
		}
		if (RoundFighterButtonClickCountJump != 0)
		{
			num ^= RoundFighterButtonClickCountJump.GetHashCode();
		}
		if (RoundFighterButtonClickCountDodge != 0)
		{
			num ^= RoundFighterButtonClickCountDodge.GetHashCode();
		}
		num ^= ((object)posList_).GetHashCode();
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
		if (SrvFighterID != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SrvFighterID);
		}
		if (fighterInfoMax_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)FighterInfoMax);
		}
		if (ResidentTimeTotal != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(ResidentTimeTotal);
		}
		if (RoundFighterDpsTotal != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(RoundFighterDpsTotal);
		}
		if (RoundFighterDpsCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(RoundFighterDpsCount);
		}
		if (RoundFighterAtkMissTotal != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(RoundFighterAtkMissTotal);
		}
		if (RoundFighterDamage1Max != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(RoundFighterDamage1Max);
		}
		if (RoundFighterDamage1Min != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(RoundFighterDamage1Min);
		}
		if (RoundFighterPlayerCritCount != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(RoundFighterPlayerCritCount);
		}
		if (RoundFighterDamage2Max != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(RoundFighterDamage2Max);
		}
		if (RoundFighterDamage2Min != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(RoundFighterDamage2Min);
		}
		if (RoundFighterButtonClickCountATK != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(RoundFighterButtonClickCountATK);
		}
		if (RoundFighterButtonClickCount1 != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(RoundFighterButtonClickCount1);
		}
		if (RoundFighterButtonClickCount2 != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(RoundFighterButtonClickCount2);
		}
		if (RoundFighterButtonClickCount3 != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(RoundFighterButtonClickCount3);
		}
		if (RoundFighterButtonClickCountJump != 0)
		{
			output.WriteRawTag((byte)128, (byte)1);
			output.WriteInt32(RoundFighterButtonClickCountJump);
		}
		if (RoundFighterButtonClickCountDodge != 0)
		{
			output.WriteRawTag((byte)136, (byte)1);
			output.WriteInt32(RoundFighterButtonClickCountDodge);
		}
		posList_.WriteTo(ref output, _repeated_posList_codec);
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
		if (SrvFighterID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SrvFighterID);
		}
		if (fighterInfoMax_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)FighterInfoMax);
		}
		if (ResidentTimeTotal != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ResidentTimeTotal);
		}
		if (RoundFighterDpsTotal != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RoundFighterDpsTotal);
		}
		if (RoundFighterDpsCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundFighterDpsCount);
		}
		if (RoundFighterAtkMissTotal != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundFighterAtkMissTotal);
		}
		if (RoundFighterDamage1Max != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundFighterDamage1Max);
		}
		if (RoundFighterDamage1Min != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundFighterDamage1Min);
		}
		if (RoundFighterPlayerCritCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundFighterPlayerCritCount);
		}
		if (RoundFighterDamage2Max != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundFighterDamage2Max);
		}
		if (RoundFighterDamage2Min != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundFighterDamage2Min);
		}
		if (RoundFighterButtonClickCountATK != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundFighterButtonClickCountATK);
		}
		if (RoundFighterButtonClickCount1 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundFighterButtonClickCount1);
		}
		if (RoundFighterButtonClickCount2 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundFighterButtonClickCount2);
		}
		if (RoundFighterButtonClickCount3 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoundFighterButtonClickCount3);
		}
		if (RoundFighterButtonClickCountJump != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoundFighterButtonClickCountJump);
		}
		if (RoundFighterButtonClickCountDodge != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoundFighterButtonClickCountDodge);
		}
		num += posList_.CalculateSize(_repeated_posList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SecRoleFightFlowData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SrvFighterID != 0)
		{
			SrvFighterID = other.SrvFighterID;
		}
		if (other.fighterInfoMax_ != null)
		{
			if (fighterInfoMax_ == null)
			{
				FighterInfoMax = new SrvFighterInfo();
			}
			FighterInfoMax.MergeFrom(other.FighterInfoMax);
		}
		if (other.ResidentTimeTotal != 0L)
		{
			ResidentTimeTotal = other.ResidentTimeTotal;
		}
		if (other.RoundFighterDpsTotal != 0L)
		{
			RoundFighterDpsTotal = other.RoundFighterDpsTotal;
		}
		if (other.RoundFighterDpsCount != 0)
		{
			RoundFighterDpsCount = other.RoundFighterDpsCount;
		}
		if (other.RoundFighterAtkMissTotal != 0)
		{
			RoundFighterAtkMissTotal = other.RoundFighterAtkMissTotal;
		}
		if (other.RoundFighterDamage1Max != 0)
		{
			RoundFighterDamage1Max = other.RoundFighterDamage1Max;
		}
		if (other.RoundFighterDamage1Min != 0)
		{
			RoundFighterDamage1Min = other.RoundFighterDamage1Min;
		}
		if (other.RoundFighterPlayerCritCount != 0)
		{
			RoundFighterPlayerCritCount = other.RoundFighterPlayerCritCount;
		}
		if (other.RoundFighterDamage2Max != 0)
		{
			RoundFighterDamage2Max = other.RoundFighterDamage2Max;
		}
		if (other.RoundFighterDamage2Min != 0)
		{
			RoundFighterDamage2Min = other.RoundFighterDamage2Min;
		}
		if (other.RoundFighterButtonClickCountATK != 0)
		{
			RoundFighterButtonClickCountATK = other.RoundFighterButtonClickCountATK;
		}
		if (other.RoundFighterButtonClickCount1 != 0)
		{
			RoundFighterButtonClickCount1 = other.RoundFighterButtonClickCount1;
		}
		if (other.RoundFighterButtonClickCount2 != 0)
		{
			RoundFighterButtonClickCount2 = other.RoundFighterButtonClickCount2;
		}
		if (other.RoundFighterButtonClickCount3 != 0)
		{
			RoundFighterButtonClickCount3 = other.RoundFighterButtonClickCount3;
		}
		if (other.RoundFighterButtonClickCountJump != 0)
		{
			RoundFighterButtonClickCountJump = other.RoundFighterButtonClickCountJump;
		}
		if (other.RoundFighterButtonClickCountDodge != 0)
		{
			RoundFighterButtonClickCountDodge = other.RoundFighterButtonClickCountDodge;
		}
		posList_.Add((IEnumerable<Vector>)other.posList_);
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
				SrvFighterID = input.ReadInt32();
				break;
			case 18u:
				if (fighterInfoMax_ == null)
				{
					FighterInfoMax = new SrvFighterInfo();
				}
				input.ReadMessage((IMessage)(object)FighterInfoMax);
				break;
			case 24u:
				ResidentTimeTotal = input.ReadInt64();
				break;
			case 32u:
				RoundFighterDpsTotal = input.ReadInt64();
				break;
			case 40u:
				RoundFighterDpsCount = input.ReadInt32();
				break;
			case 48u:
				RoundFighterAtkMissTotal = input.ReadInt32();
				break;
			case 56u:
				RoundFighterDamage1Max = input.ReadInt32();
				break;
			case 64u:
				RoundFighterDamage1Min = input.ReadInt32();
				break;
			case 72u:
				RoundFighterPlayerCritCount = input.ReadInt32();
				break;
			case 80u:
				RoundFighterDamage2Max = input.ReadInt32();
				break;
			case 88u:
				RoundFighterDamage2Min = input.ReadInt32();
				break;
			case 96u:
				RoundFighterButtonClickCountATK = input.ReadInt32();
				break;
			case 104u:
				RoundFighterButtonClickCount1 = input.ReadInt32();
				break;
			case 112u:
				RoundFighterButtonClickCount2 = input.ReadInt32();
				break;
			case 120u:
				RoundFighterButtonClickCount3 = input.ReadInt32();
				break;
			case 128u:
				RoundFighterButtonClickCountJump = input.ReadInt32();
				break;
			case 136u:
				RoundFighterButtonClickCountDodge = input.ReadInt32();
				break;
			case 146u:
				posList_.AddEntriesFrom(ref input, _repeated_posList_codec);
				break;
			}
		}
	}
}
