using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleTowerFloorSettleNotify)]
public sealed class RoleTowerFloorSettleNotify : IMessage<RoleTowerFloorSettleNotify>, IMessage, IEquatable<RoleTowerFloorSettleNotify>, IDeepCloneable<RoleTowerFloorSettleNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FloorIdFieldNumber = 5;

	private int floorId_;

	public const int TotalGainTimeMsFieldNumber = 4;

	private long totalGainTimeMs_;

	public const int TotalCostTimeMsFieldNumber = 15;

	private long totalCostTimeMs_;

	public const int RemainTimeMsFieldNumber = 14;

	private long remainTimeMs_;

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
	public long TotalGainTimeMs
	{
		get
		{
			return totalGainTimeMs_;
		}
		set
		{
			totalGainTimeMs_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TotalCostTimeMs
	{
		get
		{
			return totalCostTimeMs_;
		}
		set
		{
			totalCostTimeMs_ = value;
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

	public static RoleTowerFloorSettleNotify Create()
	{
		return new RoleTowerFloorSettleNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerFloorSettleNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerFloorSettleNotify(RoleTowerFloorSettleNotify other)
		: this()
	{
		floorId_ = other.floorId_;
		totalGainTimeMs_ = other.totalGainTimeMs_;
		totalCostTimeMs_ = other.totalCostTimeMs_;
		remainTimeMs_ = other.remainTimeMs_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerFloorSettleNotify Clone()
	{
		return new RoleTowerFloorSettleNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerFloorSettleNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerFloorSettleNotify other)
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
		if (TotalGainTimeMs != other.TotalGainTimeMs)
		{
			return false;
		}
		if (TotalCostTimeMs != other.TotalCostTimeMs)
		{
			return false;
		}
		if (RemainTimeMs != other.RemainTimeMs)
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
		if (TotalGainTimeMs != 0L)
		{
			num ^= TotalGainTimeMs.GetHashCode();
		}
		if (TotalCostTimeMs != 0L)
		{
			num ^= TotalCostTimeMs.GetHashCode();
		}
		if (RemainTimeMs != 0L)
		{
			num ^= RemainTimeMs.GetHashCode();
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
		if (TotalGainTimeMs != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(TotalGainTimeMs);
		}
		if (FloorId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(FloorId);
		}
		if (RemainTimeMs != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(RemainTimeMs);
		}
		if (TotalCostTimeMs != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(TotalCostTimeMs);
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
		if (TotalGainTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotalGainTimeMs);
		}
		if (TotalCostTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotalCostTimeMs);
		}
		if (RemainTimeMs != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RemainTimeMs);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerFloorSettleNotify other)
	{
		if (other != null)
		{
			if (other.FloorId != 0)
			{
				FloorId = other.FloorId;
			}
			if (other.TotalGainTimeMs != 0L)
			{
				TotalGainTimeMs = other.TotalGainTimeMs;
			}
			if (other.TotalCostTimeMs != 0L)
			{
				TotalCostTimeMs = other.TotalCostTimeMs;
			}
			if (other.RemainTimeMs != 0L)
			{
				RemainTimeMs = other.RemainTimeMs;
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
			case 32u:
				TotalGainTimeMs = input.ReadInt64();
				break;
			case 40u:
				FloorId = input.ReadInt32();
				break;
			case 112u:
				RemainTimeMs = input.ReadInt64();
				break;
			case 120u:
				TotalCostTimeMs = input.ReadInt64();
				break;
			}
		}
	}
}
