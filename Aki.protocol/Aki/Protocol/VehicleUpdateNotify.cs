using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.VehicleUpdateNotify)]
public sealed class VehicleUpdateNotify : IMessage<VehicleUpdateNotify>, IMessage, IEquatable<VehicleUpdateNotify>, IDeepCloneable<VehicleUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 10;

	private int playerId_;

	public const int EntityIdFieldNumber = 6;

	private long entityId_;

	public const int SeatIdFieldNumber = 12;

	private int seatId_;

	public const int ExitTypeFieldNumber = 3;

	private ExitVehicleType exitType_;

	public const int ClientPredictedFieldNumber = 15;

	private bool clientPredicted_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerId
	{
		get
		{
			return playerId_;
		}
		set
		{
			playerId_ = value;
		}
	}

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

	public static VehicleUpdateNotify Create()
	{
		return new VehicleUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleUpdateNotify(VehicleUpdateNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		entityId_ = other.entityId_;
		seatId_ = other.seatId_;
		exitType_ = other.exitType_;
		clientPredicted_ = other.clientPredicted_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleUpdateNotify Clone()
	{
		return new VehicleUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VehicleUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VehicleUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PlayerId != other.PlayerId)
		{
			return false;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (SeatId != other.SeatId)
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
		if (PlayerId != 0)
		{
			num ^= PlayerId.GetHashCode();
		}
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (SeatId != 0)
		{
			num ^= SeatId.GetHashCode();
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
		if (ExitType != ExitVehicleType.Launch)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ExitType);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(EntityId);
		}
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(PlayerId);
		}
		if (SeatId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(SeatId);
		}
		if (ClientPredicted)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(ClientPredicted);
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
		if (PlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerId);
		}
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (SeatId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeatId);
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
	public void MergeFrom(VehicleUpdateNotify other)
	{
		if (other != null)
		{
			if (other.PlayerId != 0)
			{
				PlayerId = other.PlayerId;
			}
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.SeatId != 0)
			{
				SeatId = other.SeatId;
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
			case 24u:
				ExitType = (ExitVehicleType)input.ReadEnum();
				break;
			case 48u:
				EntityId = input.ReadInt64();
				break;
			case 80u:
				PlayerId = input.ReadInt32();
				break;
			case 96u:
				SeatId = input.ReadInt32();
				break;
			case 120u:
				ClientPredicted = input.ReadBool();
				break;
			}
		}
	}
}
