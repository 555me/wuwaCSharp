using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoleTowerFloorRecord : IMessage<RoleTowerFloorRecord>, IMessage, IEquatable<RoleTowerFloorRecord>, IDeepCloneable<RoleTowerFloorRecord>, IBufferMessage
{
	private static readonly MessageParser<RoleTowerFloorRecord> _parser = new MessageParser<RoleTowerFloorRecord>((Func<RoleTowerFloorRecord>)(() => new RoleTowerFloorRecord()));

	private UnknownFieldSet _unknownFields;

	public const int FloorIdFieldNumber = 1;

	private int floorId_;

	public const int IsPassedFieldNumber = 2;

	private bool isPassed_;

	public const int BranchIndexFieldNumber = 3;

	private int branchIndex_;

	public const int RemainTimeMsFieldNumber = 4;

	private long remainTimeMs_;

	public const int CostTimeMsFieldNumber = 5;

	private long costTimeMs_;

	public const int GainTimeMsFieldNumber = 6;

	private long gainTimeMs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoleTowerFloorRecord> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	public static RoleTowerFloorRecord Create()
	{
		return new RoleTowerFloorRecord();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerFloorRecord()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerFloorRecord(RoleTowerFloorRecord other)
		: this()
	{
		floorId_ = other.floorId_;
		isPassed_ = other.isPassed_;
		branchIndex_ = other.branchIndex_;
		remainTimeMs_ = other.remainTimeMs_;
		costTimeMs_ = other.costTimeMs_;
		gainTimeMs_ = other.gainTimeMs_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerFloorRecord Clone()
	{
		return new RoleTowerFloorRecord(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerFloorRecord);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerFloorRecord other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FloorId != other.FloorId)
		{
			return false;
		}
		if (IsPassed != other.IsPassed)
		{
			return false;
		}
		if (BranchIndex != other.BranchIndex)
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
		if (GainTimeMs != other.GainTimeMs)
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
		if (FloorId != 0)
		{
			num ^= FloorId.GetHashCode();
		}
		if (IsPassed)
		{
			num ^= IsPassed.GetHashCode();
		}
		if (BranchIndex != 0)
		{
			num ^= BranchIndex.GetHashCode();
		}
		if (RemainTimeMs != 0L)
		{
			num ^= RemainTimeMs.GetHashCode();
		}
		if (CostTimeMs != 0L)
		{
			num ^= CostTimeMs.GetHashCode();
		}
		if (GainTimeMs != 0L)
		{
			num ^= GainTimeMs.GetHashCode();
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
		if (FloorId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FloorId);
		}
		if (IsPassed)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsPassed);
		}
		if (BranchIndex != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(BranchIndex);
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
		if (GainTimeMs != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(GainTimeMs);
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
		if (FloorId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FloorId);
		}
		if (IsPassed)
		{
			num += 2;
		}
		if (BranchIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BranchIndex);
		}
		if (RemainTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RemainTimeMs);
		}
		if (CostTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CostTimeMs);
		}
		if (GainTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GainTimeMs);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerFloorRecord other)
	{
		if (other != null)
		{
			if (other.FloorId != 0)
			{
				FloorId = other.FloorId;
			}
			if (other.IsPassed)
			{
				IsPassed = other.IsPassed;
			}
			if (other.BranchIndex != 0)
			{
				BranchIndex = other.BranchIndex;
			}
			if (other.RemainTimeMs != 0L)
			{
				RemainTimeMs = other.RemainTimeMs;
			}
			if (other.CostTimeMs != 0L)
			{
				CostTimeMs = other.CostTimeMs;
			}
			if (other.GainTimeMs != 0L)
			{
				GainTimeMs = other.GainTimeMs;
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
				FloorId = input.ReadInt32();
				break;
			case 16u:
				IsPassed = input.ReadBool();
				break;
			case 24u:
				BranchIndex = input.ReadInt32();
				break;
			case 32u:
				RemainTimeMs = input.ReadInt64();
				break;
			case 40u:
				CostTimeMs = input.ReadInt64();
				break;
			case 48u:
				GainTimeMs = input.ReadInt64();
				break;
			}
		}
	}
}
