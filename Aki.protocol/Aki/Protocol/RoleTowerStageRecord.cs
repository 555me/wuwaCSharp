using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerStageRecord : IMessage<RoleTowerStageRecord>, IMessage, IEquatable<RoleTowerStageRecord>, IDeepCloneable<RoleTowerStageRecord>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerStageRecord> _parser = new MessageParser<RoleTowerStageRecord>((Func<RoleTowerStageRecord>)(() => new RoleTowerStageRecord()));

	private UnknownFieldSet _unknownFields;

	public const int StageIdFieldNumber = 1;

	private int stageId_;

	public const int IsPassedFieldNumber = 2;

	private bool isPassed_;

	public const int GainTimeMsFieldNumber = 3;

	private long gainTimeMs_;

	public const int CostTimeMsFieldNumber = 4;

	private long costTimeMs_;

	public const int RemainTimeMsFieldNumber = 5;

	private long remainTimeMs_;

	public const int RolesFieldNumber = 6;

	private static readonly FieldCodec<RoleTowerRoleBrief> _repeated_roles_codec = FieldCodec.ForMessage<RoleTowerRoleBrief>(50u, RoleTowerRoleBrief.Parser);

	private readonly RepeatedField<RoleTowerRoleBrief> roles_ = new RepeatedField<RoleTowerRoleBrief>();

	public const int FloorRecordsFieldNumber = 7;

	private static readonly FieldCodec<RoleTowerFloorRecord> _repeated_floorRecords_codec = FieldCodec.ForMessage<RoleTowerFloorRecord>(58u, RoleTowerFloorRecord.Parser);

	private readonly RepeatedField<RoleTowerFloorRecord> floorRecords_ = new RepeatedField<RoleTowerFloorRecord>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerStageRecord> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public bool IsPassed
	{
		get
		{
			return isPassed_;
		}
		set
		{
			isPassed_ = value;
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
	public RepeatedField<RoleTowerRoleBrief> Roles => roles_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoleTowerFloorRecord> FloorRecords => floorRecords_;

	public static RoleTowerStageRecord Create()
	{
		return new RoleTowerStageRecord();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStageRecord()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStageRecord(RoleTowerStageRecord other)
		: this()
	{
		stageId_ = other.stageId_;
		isPassed_ = other.isPassed_;
		gainTimeMs_ = other.gainTimeMs_;
		costTimeMs_ = other.costTimeMs_;
		remainTimeMs_ = other.remainTimeMs_;
		roles_ = other.roles_.Clone();
		floorRecords_ = other.floorRecords_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerStageRecord Clone()
	{
		return new RoleTowerStageRecord(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerStageRecord);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerStageRecord other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (StageId != other.StageId)
		{
			return false;
		}
		if (IsPassed != other.IsPassed)
		{
			return false;
		}
		if (GainTimeMs != other.GainTimeMs)
		{
			return false;
		}
		if (CostTimeMs != other.CostTimeMs)
		{
			return false;
		}
		if (RemainTimeMs != other.RemainTimeMs)
		{
			return false;
		}
		if (!roles_.Equals(other.roles_))
		{
			return false;
		}
		if (!floorRecords_.Equals(other.floorRecords_))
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
		if (StageId != 0)
		{
			num ^= StageId.GetHashCode();
		}
		if (IsPassed)
		{
			num ^= IsPassed.GetHashCode();
		}
		if (GainTimeMs != 0L)
		{
			num ^= GainTimeMs.GetHashCode();
		}
		if (CostTimeMs != 0L)
		{
			num ^= CostTimeMs.GetHashCode();
		}
		if (RemainTimeMs != 0L)
		{
			num ^= RemainTimeMs.GetHashCode();
		}
		num ^= ((object)roles_).GetHashCode();
		num ^= ((object)floorRecords_).GetHashCode();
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
		if (StageId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(StageId);
		}
		if (IsPassed)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsPassed);
		}
		if (GainTimeMs != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(GainTimeMs);
		}
		if (CostTimeMs != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(CostTimeMs);
		}
		if (RemainTimeMs != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(RemainTimeMs);
		}
		roles_.WriteTo(ref output, _repeated_roles_codec);
		floorRecords_.WriteTo(ref output, _repeated_floorRecords_codec);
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
		if (StageId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StageId);
		}
		if (IsPassed)
		{
			num += 2;
		}
		if (GainTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GainTimeMs);
		}
		if (CostTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CostTimeMs);
		}
		if (RemainTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RemainTimeMs);
		}
		num += roles_.CalculateSize(_repeated_roles_codec);
		num += floorRecords_.CalculateSize(_repeated_floorRecords_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerStageRecord other)
	{
		if (other != null)
		{
			if (other.StageId != 0)
			{
				StageId = other.StageId;
			}
			if (other.IsPassed)
			{
				IsPassed = other.IsPassed;
			}
			if (other.GainTimeMs != 0L)
			{
				GainTimeMs = other.GainTimeMs;
			}
			if (other.CostTimeMs != 0L)
			{
				CostTimeMs = other.CostTimeMs;
			}
			if (other.RemainTimeMs != 0L)
			{
				RemainTimeMs = other.RemainTimeMs;
			}
			roles_.Add((IEnumerable<RoleTowerRoleBrief>)other.roles_);
			floorRecords_.Add((IEnumerable<RoleTowerFloorRecord>)other.floorRecords_);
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
				StageId = input.ReadInt32();
				break;
			case 16u:
				IsPassed = input.ReadBool();
				break;
			case 24u:
				GainTimeMs = input.ReadInt64();
				break;
			case 32u:
				CostTimeMs = input.ReadInt64();
				break;
			case 40u:
				RemainTimeMs = input.ReadInt64();
				break;
			case 50u:
				roles_.AddEntriesFrom(ref input, _repeated_roles_codec);
				break;
			case 58u:
				floorRecords_.AddEntriesFrom(ref input, _repeated_floorRecords_codec);
				break;
			}
		}
	}
}
