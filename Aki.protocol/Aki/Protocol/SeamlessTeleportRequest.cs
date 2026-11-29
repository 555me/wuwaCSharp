using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SeamlessTeleportRequest)]
public sealed class SeamlessTeleportRequest : IMessage<SeamlessTeleportRequest>, IMessage, IEquatable<SeamlessTeleportRequest>, IDeepCloneable<SeamlessTeleportRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TeleportTypeFieldNumber = 15;

	private SeamlessTeleportType teleportType_;

	public const int TeleportArgsFieldNumber = 14;

	private SeamlessTeleportArgs teleportArgs_;

	public const int LocationFieldNumber = 12;

	private Vector location_;

	public const int RotationFieldNumber = 5;

	private Rotator rotation_;

	public const int VehicleIdFieldNumber = 13;

	private long vehicleId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SeamlessTeleportType TeleportType
	{
		get
		{
			return teleportType_;
		}
		set
		{
			teleportType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SeamlessTeleportArgs TeleportArgs
	{
		get
		{
			return teleportArgs_;
		}
		set
		{
			teleportArgs_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Location
	{
		get
		{
			return location_;
		}
		set
		{
			location_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Rotator Rotation
	{
		get
		{
			return rotation_;
		}
		set
		{
			rotation_ = value;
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

	public static SeamlessTeleportRequest Create()
	{
		return new SeamlessTeleportRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SeamlessTeleportRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SeamlessTeleportRequest(SeamlessTeleportRequest other)
		: this()
	{
		teleportType_ = other.teleportType_;
		teleportArgs_ = ((other.teleportArgs_ != null) ? other.teleportArgs_.Clone() : null);
		location_ = ((other.location_ != null) ? other.location_.Clone() : null);
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		vehicleId_ = other.vehicleId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SeamlessTeleportRequest Clone()
	{
		return new SeamlessTeleportRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SeamlessTeleportRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SeamlessTeleportRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TeleportType != other.TeleportType)
		{
			return false;
		}
		if (!object.Equals(TeleportArgs, other.TeleportArgs))
		{
			return false;
		}
		if (!object.Equals(Location, other.Location))
		{
			return false;
		}
		if (!object.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (VehicleId != other.VehicleId)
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
		if (TeleportType != SeamlessTeleportType.ClientTriggerAction)
		{
			num ^= TeleportType.GetHashCode();
		}
		if (teleportArgs_ != null)
		{
			num ^= TeleportArgs.GetHashCode();
		}
		if (location_ != null)
		{
			num ^= Location.GetHashCode();
		}
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
		}
		if (VehicleId != 0L)
		{
			num ^= VehicleId.GetHashCode();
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
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		if (location_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)Location);
		}
		if (VehicleId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(VehicleId);
		}
		if (teleportArgs_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)TeleportArgs);
		}
		if (TeleportType != SeamlessTeleportType.ClientTriggerAction)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)TeleportType);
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
		if (TeleportType != SeamlessTeleportType.ClientTriggerAction)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)TeleportType);
		}
		if (teleportArgs_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TeleportArgs);
		}
		if (location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Location);
		}
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		if (VehicleId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(VehicleId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SeamlessTeleportRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TeleportType != SeamlessTeleportType.ClientTriggerAction)
		{
			TeleportType = other.TeleportType;
		}
		if (other.teleportArgs_ != null)
		{
			if (teleportArgs_ == null)
			{
				TeleportArgs = new SeamlessTeleportArgs();
			}
			TeleportArgs.MergeFrom(other.TeleportArgs);
		}
		if (other.location_ != null)
		{
			if (location_ == null)
			{
				Location = new Vector();
			}
			Location.MergeFrom(other.Location);
		}
		if (other.rotation_ != null)
		{
			if (rotation_ == null)
			{
				Rotation = new Rotator();
			}
			Rotation.MergeFrom(other.Rotation);
		}
		if (other.VehicleId != 0L)
		{
			VehicleId = other.VehicleId;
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
			case 42u:
				if (rotation_ == null)
				{
					Rotation = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 98u:
				if (location_ == null)
				{
					Location = new Vector();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			case 104u:
				VehicleId = input.ReadInt64();
				break;
			case 114u:
				if (teleportArgs_ == null)
				{
					TeleportArgs = new SeamlessTeleportArgs();
				}
				input.ReadMessage((IMessage)(object)TeleportArgs);
				break;
			case 120u:
				TeleportType = (SeamlessTeleportType)input.ReadEnum();
				break;
			}
		}
	}
}
