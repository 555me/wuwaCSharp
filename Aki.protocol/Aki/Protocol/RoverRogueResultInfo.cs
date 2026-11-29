using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueResultInfo : IMessage<RoverRogueResultInfo>, IMessage, IEquatable<RoverRogueResultInfo>, IDeepCloneable<RoverRogueResultInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int InstIdFieldNumber = 1;

	private int instId_;

	public const int GradeFieldNumber = 3;

	private RoverRogueGrade grade_;

	public const int TotalCostTimeFieldNumber = 4;

	private long totalCostTime_;

	public const int CurLayerFieldNumber = 5;

	private int curLayer_;

	public const int MaxLayerFieldNumber = 6;

	private int maxLayer_;

	public const int RoverIdFieldNumber = 7;

	private int roverId_;

	public const int IsDeadTriggerFieldNumber = 8;

	private bool isDeadTrigger_;

	public const int GainCountFieldNumber = 9;

	private int gainCount_;

	public const int RoomPassedCountFieldNumber = 10;

	private int roomPassedCount_;

	public const int RewardsFieldNumber = 11;

	private static readonly FieldCodec<RoverRogueSettleReward> _repeated_rewards_codec = FieldCodec.ForMessage<RoverRogueSettleReward>(90u, RoverRogueSettleReward.Parser);

	private readonly RepeatedField<RoverRogueSettleReward> rewards_ = new RepeatedField<RoverRogueSettleReward>();

	public const int BossRoomFieldNumber = 12;

	private int bossRoom_;

	public const int EliteRoomFieldNumber = 13;

	private int eliteRoom_;

	public const int TotalGoldFieldNumber = 14;

	private int totalGold_;

	public const int GainBlessConfIdFieldNumber = 15;

	private static readonly FieldCodec<int> _repeated_gainBlessConfId_codec = FieldCodec.ForInt32(122u);

	private readonly RepeatedField<int> gainBlessConfId_ = new RepeatedField<int>();

	public const int GainRoleConfIdFieldNumber = 16;

	private static readonly FieldCodec<int> _repeated_gainRoleConfId_codec = FieldCodec.ForInt32(130u);

	private readonly RepeatedField<int> gainRoleConfId_ = new RepeatedField<int>();

	public const int GainItemConfIdFieldNumber = 17;

	private static readonly FieldCodec<int> _repeated_gainItemConfId_codec = FieldCodec.ForInt32(138u);

	private readonly RepeatedField<int> gainItemConfId_ = new RepeatedField<int>();

	public const int GainLootConfIdFieldNumber = 18;

	private static readonly FieldCodec<int> _repeated_gainLootConfId_codec = FieldCodec.ForInt32(146u);

	private readonly RepeatedField<int> gainLootConfId_ = new RepeatedField<int>();

	public const int RoleTypeFieldNumber = 19;

	private int roleType_;

	public const int GainLootInfoFieldNumber = 20;

	private static readonly FieldCodec<RoverRogueGainEntry> _repeated_gainLootInfo_codec = FieldCodec.ForMessage<RoverRogueGainEntry>(162u, RoverRogueGainEntry.Parser);

	private readonly RepeatedField<RoverRogueGainEntry> gainLootInfo_ = new RepeatedField<RoverRogueGainEntry>();

	public const int SettleTypeFieldNumber = 21;

	private RoverRogueInstState settleType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int InstId
	{
		get
		{
			return instId_;
		}
		set
		{
			instId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueGrade Grade
	{
		get
		{
			return grade_;
		}
		set
		{
			grade_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TotalCostTime
	{
		get
		{
			return totalCostTime_;
		}
		set
		{
			totalCostTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurLayer
	{
		get
		{
			return curLayer_;
		}
		set
		{
			curLayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxLayer
	{
		get
		{
			return maxLayer_;
		}
		set
		{
			maxLayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoverId
	{
		get
		{
			return roverId_;
		}
		set
		{
			roverId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsDeadTrigger
	{
		get
		{
			return isDeadTrigger_;
		}
		set
		{
			isDeadTrigger_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GainCount
	{
		get
		{
			return gainCount_;
		}
		set
		{
			gainCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoomPassedCount
	{
		get
		{
			return roomPassedCount_;
		}
		set
		{
			roomPassedCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueSettleReward> Rewards => rewards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BossRoom
	{
		get
		{
			return bossRoom_;
		}
		set
		{
			bossRoom_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EliteRoom
	{
		get
		{
			return eliteRoom_;
		}
		set
		{
			eliteRoom_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalGold
	{
		get
		{
			return totalGold_;
		}
		set
		{
			totalGold_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> GainBlessConfId => gainBlessConfId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> GainRoleConfId => gainRoleConfId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> GainItemConfId => gainItemConfId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> GainLootConfId => gainLootConfId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoleType
	{
		get
		{
			return roleType_;
		}
		set
		{
			roleType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueGainEntry> GainLootInfo => gainLootInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueInstState SettleType
	{
		get
		{
			return settleType_;
		}
		set
		{
			settleType_ = value;
		}
	}

	public static RoverRogueResultInfo Create()
	{
		return new RoverRogueResultInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueResultInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueResultInfo(RoverRogueResultInfo other)
		: this()
	{
		instId_ = other.instId_;
		grade_ = other.grade_;
		totalCostTime_ = other.totalCostTime_;
		curLayer_ = other.curLayer_;
		maxLayer_ = other.maxLayer_;
		roverId_ = other.roverId_;
		isDeadTrigger_ = other.isDeadTrigger_;
		gainCount_ = other.gainCount_;
		roomPassedCount_ = other.roomPassedCount_;
		rewards_ = other.rewards_.Clone();
		bossRoom_ = other.bossRoom_;
		eliteRoom_ = other.eliteRoom_;
		totalGold_ = other.totalGold_;
		gainBlessConfId_ = other.gainBlessConfId_.Clone();
		gainRoleConfId_ = other.gainRoleConfId_.Clone();
		gainItemConfId_ = other.gainItemConfId_.Clone();
		gainLootConfId_ = other.gainLootConfId_.Clone();
		roleType_ = other.roleType_;
		gainLootInfo_ = other.gainLootInfo_.Clone();
		settleType_ = other.settleType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueResultInfo Clone()
	{
		return new RoverRogueResultInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueResultInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueResultInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (Grade != other.Grade)
		{
			return false;
		}
		if (TotalCostTime != other.TotalCostTime)
		{
			return false;
		}
		if (CurLayer != other.CurLayer)
		{
			return false;
		}
		if (MaxLayer != other.MaxLayer)
		{
			return false;
		}
		if (RoverId != other.RoverId)
		{
			return false;
		}
		if (IsDeadTrigger != other.IsDeadTrigger)
		{
			return false;
		}
		if (GainCount != other.GainCount)
		{
			return false;
		}
		if (RoomPassedCount != other.RoomPassedCount)
		{
			return false;
		}
		if (!rewards_.Equals(other.rewards_))
		{
			return false;
		}
		if (BossRoom != other.BossRoom)
		{
			return false;
		}
		if (EliteRoom != other.EliteRoom)
		{
			return false;
		}
		if (TotalGold != other.TotalGold)
		{
			return false;
		}
		if (!gainBlessConfId_.Equals(other.gainBlessConfId_))
		{
			return false;
		}
		if (!gainRoleConfId_.Equals(other.gainRoleConfId_))
		{
			return false;
		}
		if (!gainItemConfId_.Equals(other.gainItemConfId_))
		{
			return false;
		}
		if (!gainLootConfId_.Equals(other.gainLootConfId_))
		{
			return false;
		}
		if (RoleType != other.RoleType)
		{
			return false;
		}
		if (!gainLootInfo_.Equals(other.gainLootInfo_))
		{
			return false;
		}
		if (SettleType != other.SettleType)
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
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (Grade != RoverRogueGrade.B)
		{
			num ^= Grade.GetHashCode();
		}
		if (TotalCostTime != 0L)
		{
			num ^= TotalCostTime.GetHashCode();
		}
		if (CurLayer != 0)
		{
			num ^= CurLayer.GetHashCode();
		}
		if (MaxLayer != 0)
		{
			num ^= MaxLayer.GetHashCode();
		}
		if (RoverId != 0)
		{
			num ^= RoverId.GetHashCode();
		}
		if (IsDeadTrigger)
		{
			num ^= IsDeadTrigger.GetHashCode();
		}
		if (GainCount != 0)
		{
			num ^= GainCount.GetHashCode();
		}
		if (RoomPassedCount != 0)
		{
			num ^= RoomPassedCount.GetHashCode();
		}
		num ^= ((object)rewards_).GetHashCode();
		if (BossRoom != 0)
		{
			num ^= BossRoom.GetHashCode();
		}
		if (EliteRoom != 0)
		{
			num ^= EliteRoom.GetHashCode();
		}
		if (TotalGold != 0)
		{
			num ^= TotalGold.GetHashCode();
		}
		num ^= ((object)gainBlessConfId_).GetHashCode();
		num ^= ((object)gainRoleConfId_).GetHashCode();
		num ^= ((object)gainItemConfId_).GetHashCode();
		num ^= ((object)gainLootConfId_).GetHashCode();
		if (RoleType != 0)
		{
			num ^= RoleType.GetHashCode();
		}
		num ^= ((object)gainLootInfo_).GetHashCode();
		if (SettleType != RoverRogueInstState.RoverRogueInstNotStart)
		{
			num ^= SettleType.GetHashCode();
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
		if (InstId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(InstId);
		}
		if (Grade != RoverRogueGrade.B)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)Grade);
		}
		if (TotalCostTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(TotalCostTime);
		}
		if (CurLayer != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(CurLayer);
		}
		if (MaxLayer != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(MaxLayer);
		}
		if (RoverId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(RoverId);
		}
		if (IsDeadTrigger)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsDeadTrigger);
		}
		if (GainCount != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(GainCount);
		}
		if (RoomPassedCount != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(RoomPassedCount);
		}
		rewards_.WriteTo(ref output, _repeated_rewards_codec);
		if (BossRoom != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(BossRoom);
		}
		if (EliteRoom != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(EliteRoom);
		}
		if (TotalGold != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(TotalGold);
		}
		gainBlessConfId_.WriteTo(ref output, _repeated_gainBlessConfId_codec);
		gainRoleConfId_.WriteTo(ref output, _repeated_gainRoleConfId_codec);
		gainItemConfId_.WriteTo(ref output, _repeated_gainItemConfId_codec);
		gainLootConfId_.WriteTo(ref output, _repeated_gainLootConfId_codec);
		if (RoleType != 0)
		{
			output.WriteRawTag((byte)152, (byte)1);
			output.WriteInt32(RoleType);
		}
		gainLootInfo_.WriteTo(ref output, _repeated_gainLootInfo_codec);
		if (SettleType != RoverRogueInstState.RoverRogueInstNotStart)
		{
			output.WriteRawTag((byte)168, (byte)1);
			output.WriteEnum((int)SettleType);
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
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (Grade != RoverRogueGrade.B)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Grade);
		}
		if (TotalCostTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotalCostTime);
		}
		if (CurLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurLayer);
		}
		if (MaxLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLayer);
		}
		if (RoverId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoverId);
		}
		if (IsDeadTrigger)
		{
			num += 2;
		}
		if (GainCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GainCount);
		}
		if (RoomPassedCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomPassedCount);
		}
		num += rewards_.CalculateSize(_repeated_rewards_codec);
		if (BossRoom != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BossRoom);
		}
		if (EliteRoom != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EliteRoom);
		}
		if (TotalGold != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalGold);
		}
		num += gainBlessConfId_.CalculateSize(_repeated_gainBlessConfId_codec);
		num += gainRoleConfId_.CalculateSize(_repeated_gainRoleConfId_codec);
		num += gainItemConfId_.CalculateSize(_repeated_gainItemConfId_codec);
		num += gainLootConfId_.CalculateSize(_repeated_gainLootConfId_codec);
		if (RoleType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RoleType);
		}
		num += gainLootInfo_.CalculateSize(_repeated_gainLootInfo_codec);
		if (SettleType != RoverRogueInstState.RoverRogueInstNotStart)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)SettleType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueResultInfo other)
	{
		if (other != null)
		{
			if (other.InstId != 0)
			{
				InstId = other.InstId;
			}
			if (other.Grade != RoverRogueGrade.B)
			{
				Grade = other.Grade;
			}
			if (other.TotalCostTime != 0L)
			{
				TotalCostTime = other.TotalCostTime;
			}
			if (other.CurLayer != 0)
			{
				CurLayer = other.CurLayer;
			}
			if (other.MaxLayer != 0)
			{
				MaxLayer = other.MaxLayer;
			}
			if (other.RoverId != 0)
			{
				RoverId = other.RoverId;
			}
			if (other.IsDeadTrigger)
			{
				IsDeadTrigger = other.IsDeadTrigger;
			}
			if (other.GainCount != 0)
			{
				GainCount = other.GainCount;
			}
			if (other.RoomPassedCount != 0)
			{
				RoomPassedCount = other.RoomPassedCount;
			}
			rewards_.Add((IEnumerable<RoverRogueSettleReward>)other.rewards_);
			if (other.BossRoom != 0)
			{
				BossRoom = other.BossRoom;
			}
			if (other.EliteRoom != 0)
			{
				EliteRoom = other.EliteRoom;
			}
			if (other.TotalGold != 0)
			{
				TotalGold = other.TotalGold;
			}
			gainBlessConfId_.Add((IEnumerable<int>)other.gainBlessConfId_);
			gainRoleConfId_.Add((IEnumerable<int>)other.gainRoleConfId_);
			gainItemConfId_.Add((IEnumerable<int>)other.gainItemConfId_);
			gainLootConfId_.Add((IEnumerable<int>)other.gainLootConfId_);
			if (other.RoleType != 0)
			{
				RoleType = other.RoleType;
			}
			gainLootInfo_.Add((IEnumerable<RoverRogueGainEntry>)other.gainLootInfo_);
			if (other.SettleType != RoverRogueInstState.RoverRogueInstNotStart)
			{
				SettleType = other.SettleType;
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
				InstId = input.ReadInt32();
				break;
			case 24u:
				Grade = (RoverRogueGrade)input.ReadEnum();
				break;
			case 32u:
				TotalCostTime = input.ReadInt64();
				break;
			case 40u:
				CurLayer = input.ReadInt32();
				break;
			case 48u:
				MaxLayer = input.ReadInt32();
				break;
			case 56u:
				RoverId = input.ReadInt32();
				break;
			case 64u:
				IsDeadTrigger = input.ReadBool();
				break;
			case 72u:
				GainCount = input.ReadInt32();
				break;
			case 80u:
				RoomPassedCount = input.ReadInt32();
				break;
			case 90u:
				rewards_.AddEntriesFrom(ref input, _repeated_rewards_codec);
				break;
			case 96u:
				BossRoom = input.ReadInt32();
				break;
			case 104u:
				EliteRoom = input.ReadInt32();
				break;
			case 112u:
				TotalGold = input.ReadInt32();
				break;
			case 120u:
			case 122u:
				gainBlessConfId_.AddEntriesFrom(ref input, _repeated_gainBlessConfId_codec);
				break;
			case 128u:
			case 130u:
				gainRoleConfId_.AddEntriesFrom(ref input, _repeated_gainRoleConfId_codec);
				break;
			case 136u:
			case 138u:
				gainItemConfId_.AddEntriesFrom(ref input, _repeated_gainItemConfId_codec);
				break;
			case 144u:
			case 146u:
				gainLootConfId_.AddEntriesFrom(ref input, _repeated_gainLootConfId_codec);
				break;
			case 152u:
				RoleType = input.ReadInt32();
				break;
			case 162u:
				gainLootInfo_.AddEntriesFrom(ref input, _repeated_gainLootInfo_codec);
				break;
			case 168u:
				SettleType = (RoverRogueInstState)input.ReadEnum();
				break;
			}
		}
	}
}
