using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueTowerTrialResultInfo : IMessage<RogueTowerTrialResultInfo>, IMessage, IEquatable<RogueTowerTrialResultInfo>, IDeepCloneable<RogueTowerTrialResultInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IsNewRecordFieldNumber = 1;

	private bool isNewRecord_;

	public const int TotalCostTimeFieldNumber = 13;

	private int totalCostTime_;

	public const int IdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_ids_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> ids_ = new RepeatedField<int>();

	public const int ChallengingBossIdFieldNumber = 3;

	private int challengingBossId_;

	public const int MaxCountFieldNumber = 4;

	private int maxCount_;

	public const int SlotIdFieldNumber = 5;

	private int slotId_;

	public const int HistoryMaxKillsFieldNumber = 6;

	private int historyMaxKills_;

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
	public RepeatedField<int> Ids => ids_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChallengingBossId
	{
		get
		{
			return challengingBossId_;
		}
		set
		{
			challengingBossId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxCount
	{
		get
		{
			return maxCount_;
		}
		set
		{
			maxCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SlotId
	{
		get
		{
			return slotId_;
		}
		set
		{
			slotId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HistoryMaxKills
	{
		get
		{
			return historyMaxKills_;
		}
		set
		{
			historyMaxKills_ = value;
		}
	}

	public static RogueTowerTrialResultInfo Create()
	{
		return new RogueTowerTrialResultInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueTowerTrialResultInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueTowerTrialResultInfo(RogueTowerTrialResultInfo other)
		: this()
	{
		isNewRecord_ = other.isNewRecord_;
		totalCostTime_ = other.totalCostTime_;
		ids_ = other.ids_.Clone();
		challengingBossId_ = other.challengingBossId_;
		maxCount_ = other.maxCount_;
		slotId_ = other.slotId_;
		historyMaxKills_ = other.historyMaxKills_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueTowerTrialResultInfo Clone()
	{
		return new RogueTowerTrialResultInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueTowerTrialResultInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueTowerTrialResultInfo other)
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
		if (TotalCostTime != other.TotalCostTime)
		{
			return false;
		}
		if (!ids_.Equals(other.ids_))
		{
			return false;
		}
		if (ChallengingBossId != other.ChallengingBossId)
		{
			return false;
		}
		if (MaxCount != other.MaxCount)
		{
			return false;
		}
		if (SlotId != other.SlotId)
		{
			return false;
		}
		if (HistoryMaxKills != other.HistoryMaxKills)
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
		if (TotalCostTime != 0)
		{
			num ^= TotalCostTime.GetHashCode();
		}
		num ^= ((object)ids_).GetHashCode();
		if (ChallengingBossId != 0)
		{
			num ^= ChallengingBossId.GetHashCode();
		}
		if (MaxCount != 0)
		{
			num ^= MaxCount.GetHashCode();
		}
		if (SlotId != 0)
		{
			num ^= SlotId.GetHashCode();
		}
		if (HistoryMaxKills != 0)
		{
			num ^= HistoryMaxKills.GetHashCode();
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
		ids_.WriteTo(ref output, _repeated_ids_codec);
		if (ChallengingBossId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(ChallengingBossId);
		}
		if (MaxCount != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(MaxCount);
		}
		if (SlotId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(SlotId);
		}
		if (HistoryMaxKills != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(HistoryMaxKills);
		}
		if (TotalCostTime != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(TotalCostTime);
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
		if (TotalCostTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalCostTime);
		}
		num += ids_.CalculateSize(_repeated_ids_codec);
		if (ChallengingBossId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengingBossId);
		}
		if (MaxCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxCount);
		}
		if (SlotId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotId);
		}
		if (HistoryMaxKills != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HistoryMaxKills);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueTowerTrialResultInfo other)
	{
		if (other != null)
		{
			if (other.IsNewRecord)
			{
				IsNewRecord = other.IsNewRecord;
			}
			if (other.TotalCostTime != 0)
			{
				TotalCostTime = other.TotalCostTime;
			}
			ids_.Add((IEnumerable<int>)other.ids_);
			if (other.ChallengingBossId != 0)
			{
				ChallengingBossId = other.ChallengingBossId;
			}
			if (other.MaxCount != 0)
			{
				MaxCount = other.MaxCount;
			}
			if (other.SlotId != 0)
			{
				SlotId = other.SlotId;
			}
			if (other.HistoryMaxKills != 0)
			{
				HistoryMaxKills = other.HistoryMaxKills;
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
				IsNewRecord = input.ReadBool();
				break;
			case 16u:
			case 18u:
				ids_.AddEntriesFrom(ref input, _repeated_ids_codec);
				break;
			case 24u:
				ChallengingBossId = input.ReadInt32();
				break;
			case 32u:
				MaxCount = input.ReadInt32();
				break;
			case 40u:
				SlotId = input.ReadInt32();
				break;
			case 48u:
				HistoryMaxKills = input.ReadInt32();
				break;
			case 104u:
				TotalCostTime = input.ReadInt32();
				break;
			}
		}
	}
}
