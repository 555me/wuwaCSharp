using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SettleStepPbData : IMessage<SettleStepPbData>, IMessage, IEquatable<SettleStepPbData>, IDeepCloneable<SettleStepPbData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 2;

	private int challengeId_;

	public const int StageIdFieldNumber = 3;

	private int stageId_;

	public const int FloorIdFieldNumber = 4;

	private int floorId_;

	public const int BranchIndexFieldNumber = 5;

	private int branchIndex_;

	public const int CostTimeMsFieldNumber = 6;

	private long costTimeMs_;

	public const int GainTimeMsFieldNumber = 7;

	private long gainTimeMs_;

	public const int RemainTimeMsFieldNumber = 8;

	private long remainTimeMs_;

	public const int TeamStarInfoFieldNumber = 9;

	private static readonly Codec<int, int> _map_teamStarInfo_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 74u);

	private readonly MapField<int, int> teamStarInfo_ = new MapField<int, int>();

	public const int PhantomInfoFieldNumber = 10;

	private RoleTowerPhantomInfo phantomInfo_;

	public const int GainTokensFieldNumber = 11;

	private static readonly FieldCodec<RoleTowerTokenCount> _repeated_gainTokens_codec = FieldCodec.ForMessage<RoleTowerTokenCount>(90u, RoleTowerTokenCount.Parser);

	private readonly RepeatedField<RoleTowerTokenCount> gainTokens_ = new RepeatedField<RoleTowerTokenCount>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int StageId
	{
		get
		{
			return stageId_;
		}
		set
		{
			stageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FloorId
	{
		get
		{
			return floorId_;
		}
		set
		{
			floorId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BranchIndex
	{
		get
		{
			return branchIndex_;
		}
		set
		{
			branchIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CostTimeMs
	{
		get
		{
			return costTimeMs_;
		}
		set
		{
			costTimeMs_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long GainTimeMs
	{
		get
		{
			return gainTimeMs_;
		}
		set
		{
			gainTimeMs_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RemainTimeMs
	{
		get
		{
			return remainTimeMs_;
		}
		set
		{
			remainTimeMs_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> TeamStarInfo => teamStarInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerPhantomInfo PhantomInfo
	{
		get
		{
			return phantomInfo_;
		}
		set
		{
			phantomInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerTokenCount> GainTokens => gainTokens_;

	public static SettleStepPbData Create()
	{
		return new SettleStepPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SettleStepPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SettleStepPbData(SettleStepPbData other)
		: this()
	{
		challengeId_ = other.challengeId_;
		stageId_ = other.stageId_;
		floorId_ = other.floorId_;
		branchIndex_ = other.branchIndex_;
		costTimeMs_ = other.costTimeMs_;
		gainTimeMs_ = other.gainTimeMs_;
		remainTimeMs_ = other.remainTimeMs_;
		teamStarInfo_ = other.teamStarInfo_.Clone();
		phantomInfo_ = ((other.phantomInfo_ != null) ? other.phantomInfo_.Clone() : null);
		gainTokens_ = other.gainTokens_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SettleStepPbData Clone()
	{
		return new SettleStepPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SettleStepPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SettleStepPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (StageId != other.StageId)
		{
			return false;
		}
		if (FloorId != other.FloorId)
		{
			return false;
		}
		if (BranchIndex != other.BranchIndex)
		{
			return false;
		}
		if (CostTimeMs != other.CostTimeMs)
		{
			return false;
		}
		if (GainTimeMs != other.GainTimeMs)
		{
			return false;
		}
		if (RemainTimeMs != other.RemainTimeMs)
		{
			return false;
		}
		if (!TeamStarInfo.Equals(other.TeamStarInfo))
		{
			return false;
		}
		if (!object.Equals(PhantomInfo, other.PhantomInfo))
		{
			return false;
		}
		if (!gainTokens_.Equals(other.gainTokens_))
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
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (StageId != 0)
		{
			num ^= StageId.GetHashCode();
		}
		if (FloorId != 0)
		{
			num ^= FloorId.GetHashCode();
		}
		if (BranchIndex != 0)
		{
			num ^= BranchIndex.GetHashCode();
		}
		if (CostTimeMs != 0L)
		{
			num ^= CostTimeMs.GetHashCode();
		}
		if (GainTimeMs != 0L)
		{
			num ^= GainTimeMs.GetHashCode();
		}
		if (RemainTimeMs != 0L)
		{
			num ^= RemainTimeMs.GetHashCode();
		}
		num ^= ((object)TeamStarInfo).GetHashCode();
		if (phantomInfo_ != null)
		{
			num ^= PhantomInfo.GetHashCode();
		}
		num ^= ((object)gainTokens_).GetHashCode();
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
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ChallengeId);
		}
		if (StageId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(StageId);
		}
		if (FloorId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(FloorId);
		}
		if (BranchIndex != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(BranchIndex);
		}
		if (CostTimeMs != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(CostTimeMs);
		}
		if (GainTimeMs != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(GainTimeMs);
		}
		if (RemainTimeMs != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(RemainTimeMs);
		}
		teamStarInfo_.WriteTo(ref output, _map_teamStarInfo_codec);
		if (phantomInfo_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)PhantomInfo);
		}
		gainTokens_.WriteTo(ref output, _repeated_gainTokens_codec);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (StageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageId);
		}
		if (FloorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FloorId);
		}
		if (BranchIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BranchIndex);
		}
		if (CostTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CostTimeMs);
		}
		if (GainTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GainTimeMs);
		}
		if (RemainTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RemainTimeMs);
		}
		num += teamStarInfo_.CalculateSize(_map_teamStarInfo_codec);
		if (phantomInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomInfo);
		}
		num += gainTokens_.CalculateSize(_repeated_gainTokens_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SettleStepPbData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ChallengeId != 0)
		{
			ChallengeId = other.ChallengeId;
		}
		if (other.StageId != 0)
		{
			StageId = other.StageId;
		}
		if (other.FloorId != 0)
		{
			FloorId = other.FloorId;
		}
		if (other.BranchIndex != 0)
		{
			BranchIndex = other.BranchIndex;
		}
		if (other.CostTimeMs != 0L)
		{
			CostTimeMs = other.CostTimeMs;
		}
		if (other.GainTimeMs != 0L)
		{
			GainTimeMs = other.GainTimeMs;
		}
		if (other.RemainTimeMs != 0L)
		{
			RemainTimeMs = other.RemainTimeMs;
		}
		teamStarInfo_.MergeFrom((IDictionary<int, int>)other.teamStarInfo_);
		if (other.phantomInfo_ != null)
		{
			if (phantomInfo_ == null)
			{
				PhantomInfo = new RoleTowerPhantomInfo();
			}
			PhantomInfo.MergeFrom(other.PhantomInfo);
		}
		gainTokens_.Add((IEnumerable<RoleTowerTokenCount>)other.gainTokens_);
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
				ChallengeId = input.ReadInt32();
				break;
			case 24u:
				StageId = input.ReadInt32();
				break;
			case 32u:
				FloorId = input.ReadInt32();
				break;
			case 40u:
				BranchIndex = input.ReadInt32();
				break;
			case 48u:
				CostTimeMs = input.ReadInt64();
				break;
			case 56u:
				GainTimeMs = input.ReadInt64();
				break;
			case 64u:
				RemainTimeMs = input.ReadInt64();
				break;
			case 74u:
				teamStarInfo_.AddEntriesFrom(ref input, _map_teamStarInfo_codec);
				break;
			case 82u:
				if (phantomInfo_ == null)
				{
					PhantomInfo = new RoleTowerPhantomInfo();
				}
				input.ReadMessage((IMessage)(object)PhantomInfo);
				break;
			case 90u:
				gainTokens_.AddEntriesFrom(ref input, _repeated_gainTokens_codec);
				break;
			}
		}
	}
}
