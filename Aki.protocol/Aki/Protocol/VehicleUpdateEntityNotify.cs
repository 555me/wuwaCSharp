using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.VehicleUpdateEntityNotify)]
public sealed class VehicleUpdateEntityNotify : IMessage<VehicleUpdateEntityNotify>, IMessage, IEquatable<VehicleUpdateEntityNotify>, IDeepCloneable<VehicleUpdateEntityNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 12;

	private long entityId_;

	public const int VehicleIdFieldNumber = 4;

	private long vehicleId_;

	public const int SeatIdFieldNumber = 10;

	private int seatId_;

	public const int IsGetOnFieldNumber = 5;

	private bool isGetOn_;

	public const int ExitTypeFieldNumber = 7;

	private ExitVehicleType exitType_;

	public const int ClientPredictedFieldNumber = 11;

	private bool clientPredicted_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long VehicleId
	{
		get
		{
			return vehicleId_;
		}
		set
		{
			vehicleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SeatId
	{
		get
		{
			return seatId_;
		}
		set
		{
			seatId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsGetOn
	{
		get
		{
			return isGetOn_;
		}
		set
		{
			isGetOn_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ExitVehicleType ExitType
	{
		get
		{
			return exitType_;
		}
		set
		{
			exitType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ClientPredicted
	{
		get
		{
			return clientPredicted_;
		}
		set
		{
			clientPredicted_ = value;
		}
	}

	public static VehicleUpdateEntityNotify Create()
	{
		return new VehicleUpdateEntityNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleUpdateEntityNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleUpdateEntityNotify(VehicleUpdateEntityNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		vehicleId_ = other.vehicleId_;
		seatId_ = other.seatId_;
		isGetOn_ = other.isGetOn_;
		exitType_ = other.exitType_;
		clientPredicted_ = other.clientPredicted_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleUpdateEntityNotify Clone()
	{
		return new VehicleUpdateEntityNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VehicleUpdateEntityNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VehicleUpdateEntityNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (VehicleId != other.VehicleId)
		{
			return false;
		}
		if (SeatId != other.SeatId)
		{
			return false;
		}
		if (IsGetOn != other.IsGetOn)
		{
			return false;
		}
		if (ExitType != other.ExitType)
		{
			return false;
		}
		if (ClientPredicted != other.ClientPredicted)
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (VehicleId != 0L)
		{
			num ^= VehicleId.GetHashCode();
		}
		if (SeatId != 0)
		{
			num ^= SeatId.GetHashCode();
		}
		if (IsGetOn)
		{
			num ^= IsGetOn.GetHashCode();
		}
		if (ExitType != ExitVehicleType.Launch)
		{
			num ^= ExitType.GetHashCode();
		}
		if (ClientPredicted)
		{
			num ^= ClientPredicted.GetHashCode();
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
		if (VehicleId != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(VehicleId);
		}
		if (IsGetOn)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsGetOn);
		}
		if (ExitType != ExitVehicleType.Launch)
		{
			output.WriteRawTag((byte)56);
			output.WriteEnum((int)ExitType);
		}
		if (SeatId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(SeatId);
		}
		if (ClientPredicted)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(ClientPredicted);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(EntityId);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (VehicleId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(VehicleId);
		}
		if (SeatId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeatId);
		}
		if (IsGetOn)
		{
			num += 2;
		}
		if (ExitType != ExitVehicleType.Launch)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ExitType);
		}
		if (ClientPredicted)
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
	public void MergeFrom(VehicleUpdateEntityNotify other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.VehicleId != 0L)
			{
				VehicleId = other.VehicleId;
			}
			if (other.SeatId != 0)
			{
				SeatId = other.SeatId;
			}
			if (other.IsGetOn)
			{
				IsGetOn = other.IsGetOn;
			}
			if (other.ExitType != ExitVehicleType.Launch)
			{
				ExitType = other.ExitType;
			}
			if (other.ClientPredicted)
			{
				ClientPredicted = other.ClientPredicted;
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
				VehicleId = input.ReadInt64();
				break;
			case 40u:
				IsGetOn = input.ReadBool();
				break;
			case 56u:
				ExitType = (ExitVehicleType)input.ReadEnum();
				break;
			case 80u:
				SeatId = input.ReadInt32();
				break;
			case 88u:
				ClientPredicted = input.ReadBool();
				break;
			case 96u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}
