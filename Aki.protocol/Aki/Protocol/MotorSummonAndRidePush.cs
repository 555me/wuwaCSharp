using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorSummonAndRidePush)]
public sealed class MotorSummonAndRidePush : IMessage<MotorSummonAndRidePush>, IMessage, IEquatable<MotorSummonAndRidePush>, IDeepCloneable<MotorSummonAndRidePush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 13;

	private long entityId_;

	public const int VehicleIncIdFieldNumber = 10;

	private long vehicleIncId_;

	public const int TransformFieldNumber = 8;

	private Transform transform_;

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

	public static MotorSummonAndRidePush Create()
	{
		return new MotorSummonAndRidePush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorSummonAndRidePush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorSummonAndRidePush(MotorSummonAndRidePush other)
		: this()
	{
		entityId_ = other.entityId_;
		vehicleIncId_ = other.vehicleIncId_;
		transform_ = ((other.transform_ != null) ? other.transform_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorSummonAndRidePush Clone()
	{
		return new MotorSummonAndRidePush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorSummonAndRidePush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorSummonAndRidePush other)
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
		if (transform_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)Transform);
		}
		if (VehicleIncId != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(VehicleIncId);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)104);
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
	public void MergeFrom(MotorSummonAndRidePush other)
	{
		if (other == null)
		{
			return;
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
			case 66u:
				if (transform_ == null)
				{
					Transform = new Transform();
				}
				input.ReadMessage((IMessage)(object)Transform);
				break;
			case 80u:
				VehicleIncId = input.ReadInt64();
				break;
			case 104u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}
