using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerBestRecord : IMessage<RoleTowerBestRecord>, IMessage, IEquatable<RoleTowerBestRecord>, IDeepCloneable<RoleTowerBestRecord>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 1;

	private int challengeId_;

	public const int MainRoleIdFieldNumber = 2;

	private int mainRoleId_;

	public const int PassedFloorCountFieldNumber = 3;

	private int passedFloorCount_;

	public const int RemainTimeMsFieldNumber = 4;

	private long remainTimeMs_;

	public const int CostTimeMsFieldNumber = 5;

	private long costTimeMs_;

	public const int SettleTimeFieldNumber = 6;

	private long settleTime_;

	public const int IsAllPassedFieldNumber = 7;

	private bool isAllPassed_;

	public const int StageRecordsFieldNumber = 8;

	private static readonly FieldCodec<RoleTowerStageRecord> _repeated_stageRecords_codec = FieldCodec.ForMessage<RoleTowerStageRecord>(66u, RoleTowerStageRecord.Parser);

	private readonly RepeatedField<RoleTowerStageRecord> stageRecords_ = new RepeatedField<RoleTowerStageRecord>();

	public const int IsNewRecordFieldNumber = 9;

	private bool isNewRecord_;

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
	public int MainRoleId
	{
		get
		{
			return mainRoleId_;
		}
		set
		{
			mainRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PassedFloorCount
	{
		get
		{
			return passedFloorCount_;
		}
		set
		{
			passedFloorCount_ = value;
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
	public long SettleTime
	{
		get
		{
			return settleTime_;
		}
		set
		{
			settleTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsAllPassed
	{
		get
		{
			return isAllPassed_;
		}
		set
		{
			isAllPassed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerStageRecord> StageRecords => stageRecords_;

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

	public static RoleTowerBestRecord Create()
	{
		return new RoleTowerBestRecord();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerBestRecord()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerBestRecord(RoleTowerBestRecord other)
		: this()
	{
		challengeId_ = other.challengeId_;
		mainRoleId_ = other.mainRoleId_;
		passedFloorCount_ = other.passedFloorCount_;
		remainTimeMs_ = other.remainTimeMs_;
		costTimeMs_ = other.costTimeMs_;
		settleTime_ = other.settleTime_;
		isAllPassed_ = other.isAllPassed_;
		stageRecords_ = other.stageRecords_.Clone();
		isNewRecord_ = other.isNewRecord_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerBestRecord Clone()
	{
		return new RoleTowerBestRecord(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerBestRecord);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerBestRecord other)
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
		if (MainRoleId != other.MainRoleId)
		{
			return false;
		}
		if (PassedFloorCount != other.PassedFloorCount)
		{
			return false;
		}
		if (RemainTimeMs != other.RemainTimeMs)
		{
			return false;
		}
		if (CostTimeMs != other.CostTimeMs)
		{
			return false;
		}
		if (SettleTime != other.SettleTime)
		{
			return false;
		}
		if (IsAllPassed != other.IsAllPassed)
		{
			return false;
		}
		if (!stageRecords_.Equals(other.stageRecords_))
		{
			return false;
		}
		if (IsNewRecord != other.IsNewRecord)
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
		if (MainRoleId != 0)
		{
			num ^= MainRoleId.GetHashCode();
		}
		if (PassedFloorCount != 0)
		{
			num ^= PassedFloorCount.GetHashCode();
		}
		if (RemainTimeMs != 0L)
		{
			num ^= RemainTimeMs.GetHashCode();
		}
		if (CostTimeMs != 0L)
		{
			num ^= CostTimeMs.GetHashCode();
		}
		if (SettleTime != 0L)
		{
			num ^= SettleTime.GetHashCode();
		}
		if (IsAllPassed)
		{
			num ^= IsAllPassed.GetHashCode();
		}
		num ^= ((object)stageRecords_).GetHashCode();
		if (IsNewRecord)
		{
			num ^= IsNewRecord.GetHashCode();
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
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ChallengeId);
		}
		if (MainRoleId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MainRoleId);
		}
		if (PassedFloorCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(PassedFloorCount);
		}
		if (RemainTimeMs != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(RemainTimeMs);
		}
		if (CostTimeMs != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(CostTimeMs);
		}
		if (SettleTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(SettleTime);
		}
		if (IsAllPassed)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(IsAllPassed);
		}
		stageRecords_.WriteTo(ref output, _repeated_stageRecords_codec);
		if (IsNewRecord)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsNewRecord);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (MainRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MainRoleId);
		}
		if (PassedFloorCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PassedFloorCount);
		}
		if (RemainTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RemainTimeMs);
		}
		if (CostTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CostTimeMs);
		}
		if (SettleTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SettleTime);
		}
		if (IsAllPassed)
		{
			num += 2;
		}
		num += stageRecords_.CalculateSize(_repeated_stageRecords_codec);
		if (IsNewRecord)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerBestRecord other)
	{
		if (other != null)
		{
			if (other.ChallengeId != 0)
			{
				ChallengeId = other.ChallengeId;
			}
			if (other.MainRoleId != 0)
			{
				MainRoleId = other.MainRoleId;
			}
			if (other.PassedFloorCount != 0)
			{
				PassedFloorCount = other.PassedFloorCount;
			}
			if (other.RemainTimeMs != 0L)
			{
				RemainTimeMs = other.RemainTimeMs;
			}
			if (other.CostTimeMs != 0L)
			{
				CostTimeMs = other.CostTimeMs;
			}
			if (other.SettleTime != 0L)
			{
				SettleTime = other.SettleTime;
			}
			if (other.IsAllPassed)
			{
				IsAllPassed = other.IsAllPassed;
			}
			stageRecords_.Add((IEnumerable<RoleTowerStageRecord>)other.stageRecords_);
			if (other.IsNewRecord)
			{
				IsNewRecord = other.IsNewRecord;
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
				ChallengeId = input.ReadInt32();
				break;
			case 16u:
				MainRoleId = input.ReadInt32();
				break;
			case 24u:
				PassedFloorCount = input.ReadInt32();
				break;
			case 32u:
				RemainTimeMs = input.ReadInt64();
				break;
			case 40u:
				CostTimeMs = input.ReadInt64();
				break;
			case 48u:
				SettleTime = input.ReadInt64();
				break;
			case 56u:
				IsAllPassed = input.ReadBool();
				break;
			case 66u:
				stageRecords_.AddEntriesFrom(ref input, _repeated_stageRecords_codec);
				break;
			case 72u:
				IsNewRecord = input.ReadBool();
				break;
			}
		}
	}
}
