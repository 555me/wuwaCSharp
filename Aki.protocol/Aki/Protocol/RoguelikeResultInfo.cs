using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoguelikeResultInfo : IMessage<RoguelikeResultInfo>, IMessage, IEquatable<RoguelikeResultInfo>, IDeepCloneable<RoguelikeResultInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsNewRecordFieldNumber = 1;

	private bool isNewRecord_;

	public const int TimeFieldNumber = 2;

	private uint time_;

	public const int CurLayerFieldNumber = 3;

	private int curLayer_;

	public const int MaxLayerFieldNumber = 4;

	private int maxLayer_;

	public const int KillEnemyCountFieldNumber = 5;

	private int killEnemyCount_;

	public const int GetGainCountFieldNumber = 6;

	private int getGainCount_;

	public const int RewardsFieldNumber = 8;

	private static readonly Codec<int, int> _map_rewards_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 66u);

	private readonly MapField<int, int> rewards_ = new MapField<int, int>();

	public const int RoleEntryFieldNumber = 9;

	private RogueGainEntry roleEntry_;

	public const int PhantomEntryFieldNumber = 10;

	private RogueGainEntry phantomEntry_;

	public const int IsDeadTriggerFieldNumber = 11;

	private bool isDeadTrigger_;

	public const int InstIdFieldNumber = 12;

	private int instId_;

	public const int TotalCostTimeFieldNumber = 13;

	private int totalCostTime_;

	public const int RateFieldNumber = 14;

	private int rate_;

	public const int SelectHotEntryGroupIdFieldNumber = 15;

	private int selectHotEntryGroupId_;

	public const int RogueArchiveStateFieldNumber = 16;

	private RogueArchiveState rogueArchiveState_;

	public const int RogueArchiveInfoFieldNumber = 17;

	private RogueArchiveInfo rogueArchiveInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNewRecord
	{
		get
		{
			return isNewRecord_;
		}
		set
		{
			isNewRecord_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Time
	{
		get
		{
			return time_;
		}
		set
		{
			time_ = value;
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
	public int KillEnemyCount
	{
		get
		{
			return killEnemyCount_;
		}
		set
		{
			killEnemyCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GetGainCount
	{
		get
		{
			return getGainCount_;
		}
		set
		{
			getGainCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> Rewards => rewards_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueGainEntry RoleEntry
	{
		get
		{
			return roleEntry_;
		}
		set
		{
			roleEntry_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueGainEntry PhantomEntry
	{
		get
		{
			return phantomEntry_;
		}
		set
		{
			phantomEntry_ = value;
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
	public int TotalCostTime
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
	public int Rate
	{
		get
		{
			return rate_;
		}
		set
		{
			rate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SelectHotEntryGroupId
	{
		get
		{
			return selectHotEntryGroupId_;
		}
		set
		{
			selectHotEntryGroupId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueArchiveState RogueArchiveState
	{
		get
		{
			return rogueArchiveState_;
		}
		set
		{
			rogueArchiveState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueArchiveInfo RogueArchiveInfo
	{
		get
		{
			return rogueArchiveInfo_;
		}
		set
		{
			rogueArchiveInfo_ = value;
		}
	}

	public static RoguelikeResultInfo Create()
	{
		return new RoguelikeResultInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeResultInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeResultInfo(RoguelikeResultInfo other)
		: this()
	{
		isNewRecord_ = other.isNewRecord_;
		time_ = other.time_;
		curLayer_ = other.curLayer_;
		maxLayer_ = other.maxLayer_;
		killEnemyCount_ = other.killEnemyCount_;
		getGainCount_ = other.getGainCount_;
		rewards_ = other.rewards_.Clone();
		roleEntry_ = ((other.roleEntry_ != null) ? other.roleEntry_.Clone() : null);
		phantomEntry_ = ((other.phantomEntry_ != null) ? other.phantomEntry_.Clone() : null);
		isDeadTrigger_ = other.isDeadTrigger_;
		instId_ = other.instId_;
		totalCostTime_ = other.totalCostTime_;
		rate_ = other.rate_;
		selectHotEntryGroupId_ = other.selectHotEntryGroupId_;
		rogueArchiveState_ = other.rogueArchiveState_;
		rogueArchiveInfo_ = ((other.rogueArchiveInfo_ != null) ? other.rogueArchiveInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeResultInfo Clone()
	{
		return new RoguelikeResultInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoguelikeResultInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoguelikeResultInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IsNewRecord != other.IsNewRecord)
		{
			return false;
		}
		if (Time != other.Time)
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
		if (KillEnemyCount != other.KillEnemyCount)
		{
			return false;
		}
		if (GetGainCount != other.GetGainCount)
		{
			return false;
		}
		if (!Rewards.Equals(other.Rewards))
		{
			return false;
		}
		if (!object.Equals(RoleEntry, other.RoleEntry))
		{
			return false;
		}
		if (!object.Equals(PhantomEntry, other.PhantomEntry))
		{
			return false;
		}
		if (IsDeadTrigger != other.IsDeadTrigger)
		{
			return false;
		}
		if (InstId != other.InstId)
		{
			return false;
		}
		if (TotalCostTime != other.TotalCostTime)
		{
			return false;
		}
		if (Rate != other.Rate)
		{
			return false;
		}
		if (SelectHotEntryGroupId != other.SelectHotEntryGroupId)
		{
			return false;
		}
		if (RogueArchiveState != other.RogueArchiveState)
		{
			return false;
		}
		if (!object.Equals(RogueArchiveInfo, other.RogueArchiveInfo))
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
		if (IsNewRecord)
		{
			num ^= IsNewRecord.GetHashCode();
		}
		if (Time != 0)
		{
			num ^= Time.GetHashCode();
		}
		if (CurLayer != 0)
		{
			num ^= CurLayer.GetHashCode();
		}
		if (MaxLayer != 0)
		{
			num ^= MaxLayer.GetHashCode();
		}
		if (KillEnemyCount != 0)
		{
			num ^= KillEnemyCount.GetHashCode();
		}
		if (GetGainCount != 0)
		{
			num ^= GetGainCount.GetHashCode();
		}
		num ^= ((object)Rewards).GetHashCode();
		if (roleEntry_ != null)
		{
			num ^= RoleEntry.GetHashCode();
		}
		if (phantomEntry_ != null)
		{
			num ^= PhantomEntry.GetHashCode();
		}
		if (IsDeadTrigger)
		{
			num ^= IsDeadTrigger.GetHashCode();
		}
		if (InstId != 0)
		{
			num ^= InstId.GetHashCode();
		}
		if (TotalCostTime != 0)
		{
			num ^= TotalCostTime.GetHashCode();
		}
		if (Rate != 0)
		{
			num ^= Rate.GetHashCode();
		}
		if (SelectHotEntryGroupId != 0)
		{
			num ^= SelectHotEntryGroupId.GetHashCode();
		}
		if (RogueArchiveState != RogueArchiveState.CantSave)
		{
			num ^= RogueArchiveState.GetHashCode();
		}
		if (rogueArchiveInfo_ != null)
		{
			num ^= RogueArchiveInfo.GetHashCode();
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
		if (IsNewRecord)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsNewRecord);
		}
		if (Time != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteUInt32(Time);
		}
		if (CurLayer != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(CurLayer);
		}
		if (MaxLayer != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MaxLayer);
		}
		if (KillEnemyCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(KillEnemyCount);
		}
		if (GetGainCount != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(GetGainCount);
		}
		rewards_.WriteTo(ref output, _map_rewards_codec);
		if (roleEntry_ != null)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)RoleEntry);
		}
		if (phantomEntry_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)PhantomEntry);
		}
		if (IsDeadTrigger)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsDeadTrigger);
		}
		if (InstId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(InstId);
		}
		if (TotalCostTime != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(TotalCostTime);
		}
		if (Rate != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(Rate);
		}
		if (SelectHotEntryGroupId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(SelectHotEntryGroupId);
		}
		if (RogueArchiveState != RogueArchiveState.CantSave)
		{
			output.WriteRawTag((byte)128, (byte)1);
			output.WriteEnum((int)RogueArchiveState);
		}
		if (rogueArchiveInfo_ != null)
		{
			output.WriteRawTag((byte)138, (byte)1);
			output.WriteMessage((IMessage)(object)RogueArchiveInfo);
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
		if (IsNewRecord)
		{
			num += 2;
		}
		if (Time != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Time);
		}
		if (CurLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurLayer);
		}
		if (MaxLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLayer);
		}
		if (KillEnemyCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KillEnemyCount);
		}
		if (GetGainCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GetGainCount);
		}
		num += rewards_.CalculateSize(_map_rewards_codec);
		if (roleEntry_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RoleEntry);
		}
		if (phantomEntry_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomEntry);
		}
		if (IsDeadTrigger)
		{
			num += 2;
		}
		if (InstId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(InstId);
		}
		if (TotalCostTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCostTime);
		}
		if (Rate != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rate);
		}
		if (SelectHotEntryGroupId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SelectHotEntryGroupId);
		}
		if (RogueArchiveState != RogueArchiveState.CantSave)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)RogueArchiveState);
		}
		if (rogueArchiveInfo_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueArchiveInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoguelikeResultInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IsNewRecord)
		{
			IsNewRecord = other.IsNewRecord;
		}
		if (other.Time != 0)
		{
			Time = other.Time;
		}
		if (other.CurLayer != 0)
		{
			CurLayer = other.CurLayer;
		}
		if (other.MaxLayer != 0)
		{
			MaxLayer = other.MaxLayer;
		}
		if (other.KillEnemyCount != 0)
		{
			KillEnemyCount = other.KillEnemyCount;
		}
		if (other.GetGainCount != 0)
		{
			GetGainCount = other.GetGainCount;
		}
		rewards_.MergeFrom((IDictionary<int, int>)other.rewards_);
		if (other.roleEntry_ != null)
		{
			if (roleEntry_ == null)
			{
				RoleEntry = new RogueGainEntry();
			}
			RoleEntry.MergeFrom(other.RoleEntry);
		}
		if (other.phantomEntry_ != null)
		{
			if (phantomEntry_ == null)
			{
				PhantomEntry = new RogueGainEntry();
			}
			PhantomEntry.MergeFrom(other.PhantomEntry);
		}
		if (other.IsDeadTrigger)
		{
			IsDeadTrigger = other.IsDeadTrigger;
		}
		if (other.InstId != 0)
		{
			InstId = other.InstId;
		}
		if (other.TotalCostTime != 0)
		{
			TotalCostTime = other.TotalCostTime;
		}
		if (other.Rate != 0)
		{
			Rate = other.Rate;
		}
		if (other.SelectHotEntryGroupId != 0)
		{
			SelectHotEntryGroupId = other.SelectHotEntryGroupId;
		}
		if (other.RogueArchiveState != RogueArchiveState.CantSave)
		{
			RogueArchiveState = other.RogueArchiveState;
		}
		if (other.rogueArchiveInfo_ != null)
		{
			if (rogueArchiveInfo_ == null)
			{
				RogueArchiveInfo = new RogueArchiveInfo();
			}
			RogueArchiveInfo.MergeFrom(other.RogueArchiveInfo);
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
				IsNewRecord = input.ReadBool();
				break;
			case 16u:
				Time = input.ReadUInt32();
				break;
			case 24u:
				CurLayer = input.ReadInt32();
				break;
			case 32u:
				MaxLayer = input.ReadInt32();
				break;
			case 40u:
				KillEnemyCount = input.ReadInt32();
				break;
			case 48u:
				GetGainCount = input.ReadInt32();
				break;
			case 66u:
				rewards_.AddEntriesFrom(ref input, _map_rewards_codec);
				break;
			case 74u:
				if (roleEntry_ == null)
				{
					RoleEntry = new RogueGainEntry();
				}
				input.ReadMessage((IMessage)(object)RoleEntry);
				break;
			case 82u:
				if (phantomEntry_ == null)
				{
					PhantomEntry = new RogueGainEntry();
				}
				input.ReadMessage((IMessage)(object)PhantomEntry);
				break;
			case 88u:
				IsDeadTrigger = input.ReadBool();
				break;
			case 96u:
				InstId = input.ReadInt32();
				break;
			case 104u:
				TotalCostTime = input.ReadInt32();
				break;
			case 112u:
				Rate = input.ReadInt32();
				break;
			case 120u:
				SelectHotEntryGroupId = input.ReadInt32();
				break;
			case 128u:
				RogueArchiveState = (RogueArchiveState)input.ReadEnum();
				break;
			case 138u:
				if (rogueArchiveInfo_ == null)
				{
					RogueArchiveInfo = new RogueArchiveInfo();
				}
				input.ReadMessage((IMessage)(object)RogueArchiveInfo);
				break;
			}
		}
	}
}
