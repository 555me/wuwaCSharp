using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueWhiteCatData : IMessage<RogueWhiteCatData>, IMessage, IEquatable<RogueWhiteCatData>, IDeepCloneable<RogueWhiteCatData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MaxEnergyFieldNumber = 1;

	private int maxEnergy_;

	public const int SignStateListFieldNumber = 3;

	private static readonly FieldCodec<SignState> _repeated_signStateList_codec = FieldCodec.ForEnum<SignState>(26u, (Func<SignState, int>)((SignState x) => (int)x), (Func<int, SignState>)((int x) => (SignState)x));

	private readonly RepeatedField<SignState> signStateList_ = new RepeatedField<SignState>();

	public const int RogueRoleInstDataFieldNumber = 5;

	private static readonly FieldCodec<RogueRoleInstData> _repeated_rogueRoleInstData_codec = FieldCodec.ForMessage<RogueRoleInstData>(42u, Aki.Protocol.RogueRoleInstData.Parser);

	private readonly RepeatedField<RogueRoleInstData> rogueRoleInstData_ = new RepeatedField<RogueRoleInstData>();

	public const int RogueLevelPlayDataFieldNumber = 6;

	private static readonly FieldCodec<RogueLevelPlayData> _repeated_rogueLevelPlayData_codec = FieldCodec.ForMessage<RogueLevelPlayData>(50u, Aki.Protocol.RogueLevelPlayData.Parser);

	private readonly RepeatedField<RogueLevelPlayData> rogueLevelPlayData_ = new RepeatedField<RogueLevelPlayData>();

	public const int BossRewardStateListFieldNumber = 7;

	private static readonly FieldCodec<SignState> _repeated_bossRewardStateList_codec = FieldCodec.ForEnum<SignState>(58u, (Func<SignState, int>)((SignState x) => (int)x), (Func<int, SignState>)((int x) => (SignState)x));

	private readonly RepeatedField<SignState> bossRewardStateList_ = new RepeatedField<SignState>();

	public const int RogueLimitedAwardsFieldNumber = 8;

	private static readonly FieldCodec<RogueLimitedAward> _repeated_rogueLimitedAwards_codec = FieldCodec.ForMessage<RogueLimitedAward>(66u, RogueLimitedAward.Parser);

	private readonly RepeatedField<RogueLimitedAward> rogueLimitedAwards_ = new RepeatedField<RogueLimitedAward>();

	public const int ScoreMapFieldNumber = 9;

	private static readonly Codec<int, int> _map_scoreMap_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 74u);

	private readonly MapField<int, int> scoreMap_ = new MapField<int, int>();

	public const int LimitedStartTimeFieldNumber = 10;

	private long limitedStartTime_;

	public const int LimitedEndTimeFieldNumber = 11;

	private long limitedEndTime_;

	public const int RogueBossInstDatasFieldNumber = 12;

	private static readonly FieldCodec<RogueBossInstData> _repeated_rogueBossInstDatas_codec = FieldCodec.ForMessage<RogueBossInstData>(98u, RogueBossInstData.Parser);

	private readonly RepeatedField<RogueBossInstData> rogueBossInstDatas_ = new RepeatedField<RogueBossInstData>();

	public const int RecordFieldNumber = 13;

	private int record_;

	public const int UnlockButtonsFieldNumber = 14;

	private static readonly FieldCodec<int> _repeated_unlockButtons_codec = FieldCodec.ForInt32(114u);

	private readonly RepeatedField<int> unlockButtons_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxEnergy
	{
		get
		{
			return maxEnergy_;
		}
		set
		{
			maxEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SignState> SignStateList => signStateList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueRoleInstData> RogueRoleInstData => rogueRoleInstData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueLevelPlayData> RogueLevelPlayData => rogueLevelPlayData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<SignState> BossRewardStateList => bossRewardStateList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueLimitedAward> RogueLimitedAwards => rogueLimitedAwards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> ScoreMap => scoreMap_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitedStartTime
	{
		get
		{
			return limitedStartTime_;
		}
		set
		{
			limitedStartTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitedEndTime
	{
		get
		{
			return limitedEndTime_;
		}
		set
		{
			limitedEndTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueBossInstData> RogueBossInstDatas => rogueBossInstDatas_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Record
	{
		get
		{
			return record_;
		}
		set
		{
			record_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockButtons => unlockButtons_;

	public static RogueWhiteCatData Create()
	{
		return new RogueWhiteCatData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWhiteCatData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWhiteCatData(RogueWhiteCatData other)
		: this()
	{
		maxEnergy_ = other.maxEnergy_;
		signStateList_ = other.signStateList_.Clone();
		rogueRoleInstData_ = other.rogueRoleInstData_.Clone();
		rogueLevelPlayData_ = other.rogueLevelPlayData_.Clone();
		bossRewardStateList_ = other.bossRewardStateList_.Clone();
		rogueLimitedAwards_ = other.rogueLimitedAwards_.Clone();
		scoreMap_ = other.scoreMap_.Clone();
		limitedStartTime_ = other.limitedStartTime_;
		limitedEndTime_ = other.limitedEndTime_;
		rogueBossInstDatas_ = other.rogueBossInstDatas_.Clone();
		record_ = other.record_;
		unlockButtons_ = other.unlockButtons_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWhiteCatData Clone()
	{
		return new RogueWhiteCatData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueWhiteCatData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueWhiteCatData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MaxEnergy != other.MaxEnergy)
		{
			return false;
		}
		if (!signStateList_.Equals(other.signStateList_))
		{
			return false;
		}
		if (!rogueRoleInstData_.Equals(other.rogueRoleInstData_))
		{
			return false;
		}
		if (!rogueLevelPlayData_.Equals(other.rogueLevelPlayData_))
		{
			return false;
		}
		if (!bossRewardStateList_.Equals(other.bossRewardStateList_))
		{
			return false;
		}
		if (!rogueLimitedAwards_.Equals(other.rogueLimitedAwards_))
		{
			return false;
		}
		if (!ScoreMap.Equals(other.ScoreMap))
		{
			return false;
		}
		if (LimitedStartTime != other.LimitedStartTime)
		{
			return false;
		}
		if (LimitedEndTime != other.LimitedEndTime)
		{
			return false;
		}
		if (!rogueBossInstDatas_.Equals(other.rogueBossInstDatas_))
		{
			return false;
		}
		if (Record != other.Record)
		{
			return false;
		}
		if (!unlockButtons_.Equals(other.unlockButtons_))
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
		if (MaxEnergy != 0)
		{
			num ^= MaxEnergy.GetHashCode();
		}
		num ^= ((object)signStateList_).GetHashCode();
		num ^= ((object)rogueRoleInstData_).GetHashCode();
		num ^= ((object)rogueLevelPlayData_).GetHashCode();
		num ^= ((object)bossRewardStateList_).GetHashCode();
		num ^= ((object)rogueLimitedAwards_).GetHashCode();
		num ^= ((object)ScoreMap).GetHashCode();
		if (LimitedStartTime != 0L)
		{
			num ^= LimitedStartTime.GetHashCode();
		}
		if (LimitedEndTime != 0L)
		{
			num ^= LimitedEndTime.GetHashCode();
		}
		num ^= ((object)rogueBossInstDatas_).GetHashCode();
		if (Record != 0)
		{
			num ^= Record.GetHashCode();
		}
		num ^= ((object)unlockButtons_).GetHashCode();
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
		if (MaxEnergy != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MaxEnergy);
		}
		signStateList_.WriteTo(ref output, _repeated_signStateList_codec);
		rogueRoleInstData_.WriteTo(ref output, _repeated_rogueRoleInstData_codec);
		rogueLevelPlayData_.WriteTo(ref output, _repeated_rogueLevelPlayData_codec);
		bossRewardStateList_.WriteTo(ref output, _repeated_bossRewardStateList_codec);
		rogueLimitedAwards_.WriteTo(ref output, _repeated_rogueLimitedAwards_codec);
		scoreMap_.WriteTo(ref output, _map_scoreMap_codec);
		if (LimitedStartTime != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(LimitedStartTime);
		}
		if (LimitedEndTime != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(LimitedEndTime);
		}
		rogueBossInstDatas_.WriteTo(ref output, _repeated_rogueBossInstDatas_codec);
		if (Record != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(Record);
		}
		unlockButtons_.WriteTo(ref output, _repeated_unlockButtons_codec);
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
		if (MaxEnergy != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxEnergy);
		}
		num += signStateList_.CalculateSize(_repeated_signStateList_codec);
		num += rogueRoleInstData_.CalculateSize(_repeated_rogueRoleInstData_codec);
		num += rogueLevelPlayData_.CalculateSize(_repeated_rogueLevelPlayData_codec);
		num += bossRewardStateList_.CalculateSize(_repeated_bossRewardStateList_codec);
		num += rogueLimitedAwards_.CalculateSize(_repeated_rogueLimitedAwards_codec);
		num += scoreMap_.CalculateSize(_map_scoreMap_codec);
		if (LimitedStartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitedStartTime);
		}
		if (LimitedEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitedEndTime);
		}
		num += rogueBossInstDatas_.CalculateSize(_repeated_rogueBossInstDatas_codec);
		if (Record != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Record);
		}
		num += unlockButtons_.CalculateSize(_repeated_unlockButtons_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueWhiteCatData other)
	{
		if (other != null)
		{
			if (other.MaxEnergy != 0)
			{
				MaxEnergy = other.MaxEnergy;
			}
			signStateList_.Add((IEnumerable<SignState>)other.signStateList_);
			rogueRoleInstData_.Add((IEnumerable<RogueRoleInstData>)other.rogueRoleInstData_);
			rogueLevelPlayData_.Add((IEnumerable<RogueLevelPlayData>)other.rogueLevelPlayData_);
			bossRewardStateList_.Add((IEnumerable<SignState>)other.bossRewardStateList_);
			rogueLimitedAwards_.Add((IEnumerable<RogueLimitedAward>)other.rogueLimitedAwards_);
			scoreMap_.MergeFrom((IDictionary<int, int>)other.scoreMap_);
			if (other.LimitedStartTime != 0L)
			{
				LimitedStartTime = other.LimitedStartTime;
			}
			if (other.LimitedEndTime != 0L)
			{
				LimitedEndTime = other.LimitedEndTime;
			}
			rogueBossInstDatas_.Add((IEnumerable<RogueBossInstData>)other.rogueBossInstDatas_);
			if (other.Record != 0)
			{
				Record = other.Record;
			}
			unlockButtons_.Add((IEnumerable<int>)other.unlockButtons_);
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
				MaxEnergy = input.ReadInt32();
				break;
			case 24u:
			case 26u:
				signStateList_.AddEntriesFrom(ref input, _repeated_signStateList_codec);
				break;
			case 42u:
				rogueRoleInstData_.AddEntriesFrom(ref input, _repeated_rogueRoleInstData_codec);
				break;
			case 50u:
				rogueLevelPlayData_.AddEntriesFrom(ref input, _repeated_rogueLevelPlayData_codec);
				break;
			case 56u:
			case 58u:
				bossRewardStateList_.AddEntriesFrom(ref input, _repeated_bossRewardStateList_codec);
				break;
			case 66u:
				rogueLimitedAwards_.AddEntriesFrom(ref input, _repeated_rogueLimitedAwards_codec);
				break;
			case 74u:
				scoreMap_.AddEntriesFrom(ref input, _map_scoreMap_codec);
				break;
			case 80u:
				LimitedStartTime = input.ReadInt64();
				break;
			case 88u:
				LimitedEndTime = input.ReadInt64();
				break;
			case 98u:
				rogueBossInstDatas_.AddEntriesFrom(ref input, _repeated_rogueBossInstDatas_codec);
				break;
			case 104u:
				Record = input.ReadInt32();
				break;
			case 112u:
			case 114u:
				unlockButtons_.AddEntriesFrom(ref input, _repeated_unlockButtons_codec);
				break;
			}
		}
	}
}
