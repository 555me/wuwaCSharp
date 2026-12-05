using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorSummonAndRideNotify)]
public sealed class MotorSummonAndRideNotify : IMessage<MotorSummonAndRideNotify>, IMessage, IEquatable<MotorSummonAndRideNotify>, IDeepCloneable<MotorSummonAndRideNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlayerIdFieldNumber = 1;

	private int playerId_;

	public const int EntityIdFieldNumber = 11;

	private long entityId_;

	public const int VehicleIncIdFieldNumber = 14;

	private long vehicleIncId_;

	public const int TransformFieldNumber = 2;

	private Transform transform_;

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
	public long VehicleIncId
	{
		get
		{
			return vehicleIncId_;
		}
		set
		{
			vehicleIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Transform Transform
	{
		get
		{
			return transform_;
		}
		set
		{
			transform_ = value;
		}
	}

	public static MotorSummonAndRideNotify Create()
	{
		return new MotorSummonAndRideNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorSummonAndRideNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorSummonAndRideNotify(MotorSummonAndRideNotify other)
		: this()
	{
		playerId_ = other.playerId_;
		entityId_ = other.entityId_;
		vehicleIncId_ = other.vehicleIncId_;
		transform_ = ((other.transform_ != null) ? other.transform_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorSummonAndRideNotify Clone()
	{
		return new MotorSummonAndRideNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorSummonAndRideNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorSummonAndRideNotify other)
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
		if (VehicleIncId != other.VehicleIncId)
		{
			return false;
		}
		if (!object.Equals(Transform, other.Transform))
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
		if (VehicleIncId != 0L)
		{
			num ^= VehicleIncId.GetHashCode();
		}
		if (transform_ != null)
		{
			num ^= Transform.GetHashCode();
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
		if (PlayerId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PlayerId);
		}
		if (transform_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Transform);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(EntityId);
		}
		if (VehicleIncId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(VehicleIncId);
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
		if (VehicleIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(VehicleIncId);
		}
		if (transform_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Transform);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorSummonAndRideNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.PlayerId != 0)
		{
			PlayerId = other.PlayerId;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.VehicleIncId != 0L)
		{
			VehicleIncId = other.VehicleIncId;
		}
		if (other.transform_ != null)
		{
			if (transform_ == null)
			{
				Transform = new Transform();
			}
			Transform.MergeFrom(other.Transform);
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
				PlayerId = input.ReadInt32();
				break;
			case 18u:
				if (transform_ == null)
				{
					Transform = new Transform();
				}
				input.ReadMessage((IMessage)(object)Transform);
				break;
			case 88u:
				EntityId = input.ReadInt64();
				break;
			case 112u:
				VehicleIncId = input.ReadInt64();
				break;
			}
		}
	}
}
