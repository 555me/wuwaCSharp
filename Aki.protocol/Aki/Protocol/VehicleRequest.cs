using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.VehicleRequest)]
public sealed class VehicleRequest : IMessage<VehicleRequest>, IMessage, IEquatable<VehicleRequest>, IDeepCloneable<VehicleRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	private int _hasBits0;

	public const int EntityIdFieldNumber = 8;

	private long entityId_;

	public const int HostPlayerIdFieldNumber = 1;

	private int hostPlayerId_;

	public const int IsGetOnFieldNumber = 12;

	private bool isGetOn_;

	public const int SeatIdFieldNumber = 3;

	private int seatId_;

	public const int ExitTypeFieldNumber = 4;

	private static readonly ExitVehicleType ExitTypeDefaultValue;

	private ExitVehicleType exitType_;

	public const int ClientPredictedFieldNumber = 9;

	private bool clientPredicted_;

	public const int ReasonMsgFieldNumber = 14;

	private string reasonMsg_ = "";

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
	public int HostPlayerId
	{
		get
		{
			return hostPlayerId_;
		}
		set
		{
			hostPlayerId_ = value;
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
			if ((_hasBits0 & 1) != 0)
			{
				return exitType_;
			}
			return ExitTypeDefaultValue;
		}
		set
		{
			_hasBits0 |= 1;
			exitType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasExitType => (_hasBits0 & 1) != 0;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ReasonMsg
	{
		get
		{
			return reasonMsg_;
		}
		set
		{
			reasonMsg_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	public static VehicleRequest Create()
	{
		return new VehicleRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleRequest(VehicleRequest other)
		: this()
	{
		_hasBits0 = other._hasBits0;
		entityId_ = other.entityId_;
		hostPlayerId_ = other.hostPlayerId_;
		isGetOn_ = other.isGetOn_;
		seatId_ = other.seatId_;
		exitType_ = other.exitType_;
		clientPredicted_ = other.clientPredicted_;
		reasonMsg_ = other.reasonMsg_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public VehicleRequest Clone()
	{
		return new VehicleRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearExitType()
	{
		_hasBits0 &= -2;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as VehicleRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(VehicleRequest other)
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
		if (HostPlayerId != other.HostPlayerId)
		{
			return false;
		}
		if (IsGetOn != other.IsGetOn)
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
		if (ReasonMsg != other.ReasonMsg)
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
		if (HostPlayerId != 0)
		{
			num ^= HostPlayerId.GetHashCode();
		}
		if (IsGetOn)
		{
			num ^= IsGetOn.GetHashCode();
		}
		if (SeatId != 0)
		{
			num ^= SeatId.GetHashCode();
		}
		if (HasExitType)
		{
			num ^= ExitType.GetHashCode();
		}
		if (ClientPredicted)
		{
			num ^= ClientPredicted.GetHashCode();
		}
		if (ReasonMsg.Length != 0)
		{
			num ^= ReasonMsg.GetHashCode();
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
		if (HostPlayerId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(HostPlayerId);
		}
		if (SeatId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SeatId);
		}
		if (HasExitType)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)ExitType);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(EntityId);
		}
		if (ClientPredicted)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(ClientPredicted);
		}
		if (IsGetOn)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(IsGetOn);
		}
		if (ReasonMsg.Length != 0)
		{
			output.WriteRawTag((byte)114);
			output.WriteString(ReasonMsg);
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
		if (HostPlayerId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HostPlayerId);
		}
		if (IsGetOn)
		{
			num += 2;
		}
		if (SeatId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SeatId);
		}
		if (HasExitType)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ExitType);
		}
		if (ClientPredicted)
		{
			num += 2;
		}
		if (ReasonMsg.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ReasonMsg);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(VehicleRequest other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.HostPlayerId != 0)
			{
				HostPlayerId = other.HostPlayerId;
			}
			if (other.IsGetOn)
			{
				IsGetOn = other.IsGetOn;
			}
			if (other.SeatId != 0)
			{
				SeatId = other.SeatId;
			}
			if (other.HasExitType)
			{
				ExitType = other.ExitType;
			}
			if (other.ClientPredicted)
			{
				ClientPredicted = other.ClientPredicted;
			}
			if (other.ReasonMsg.Length != 0)
			{
				ReasonMsg = other.ReasonMsg;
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
				HostPlayerId = input.ReadInt32();
				break;
			case 24u:
				SeatId = input.ReadInt32();
				break;
			case 32u:
				ExitType = (ExitVehicleType)input.ReadEnum();
				break;
			case 64u:
				EntityId = input.ReadInt64();
				break;
			case 72u:
				ClientPredicted = input.ReadBool();
				break;
			case 96u:
				IsGetOn = input.ReadBool();
				break;
			case 114u:
				ReasonMsg = input.ReadString();
				break;
			}
		}
	}
}
