using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class SceneItemMoveTargetInfo : IMessage<SceneItemMoveTargetInfo>, IMessage, IEquatable<SceneItemMoveTargetInfo>, IDeepCloneable<SceneItemMoveTargetInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 1;

	private long entityId_;

	public const int LocationFieldNumber = 2;

	private Vector location_;

	public const int MoveTimeFieldNumber = 3;

	private float moveTime_;

	public const int StayTimeFieldNumber = 4;

	private float stayTime_;

	public const int MaxSpeedFieldNumber = 5;

	private float maxSpeed_;

	public const int AccelerationFieldNumber = 6;

	private float acceleration_;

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
	public float MoveTime
	{
		get
		{
			return moveTime_;
		}
		set
		{
			moveTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float StayTime
	{
		get
		{
			return stayTime_;
		}
		set
		{
			stayTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float MaxSpeed
	{
		get
		{
			return maxSpeed_;
		}
		set
		{
			maxSpeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float Acceleration
	{
		get
		{
			return acceleration_;
		}
		set
		{
			acceleration_ = value;
		}
	}

	public static SceneItemMoveTargetInfo Create()
	{
		return new SceneItemMoveTargetInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemMoveTargetInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemMoveTargetInfo(SceneItemMoveTargetInfo other)
		: this()
	{
		entityId_ = other.entityId_;
		location_ = ((other.location_ != null) ? other.location_.Clone() : null);
		moveTime_ = other.moveTime_;
		stayTime_ = other.stayTime_;
		maxSpeed_ = other.maxSpeed_;
		acceleration_ = other.acceleration_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SceneItemMoveTargetInfo Clone()
	{
		return new SceneItemMoveTargetInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SceneItemMoveTargetInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SceneItemMoveTargetInfo other)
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
		if (!object.Equals(Location, other.Location))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MoveTime, other.MoveTime))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(StayTime, other.StayTime))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(MaxSpeed, other.MaxSpeed))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(Acceleration, other.Acceleration))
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
		if (location_ != null)
		{
			num ^= Location.GetHashCode();
		}
		if (MoveTime != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MoveTime);
		}
		if (StayTime != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(StayTime);
		}
		if (MaxSpeed != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(MaxSpeed);
		}
		if (Acceleration != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(Acceleration);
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
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(EntityId);
		}
		if (location_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Location);
		}
		if (MoveTime != 0f)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(MoveTime);
		}
		if (StayTime != 0f)
		{
			output.WriteRawTag((byte)37);
			output.WriteFloat(StayTime);
		}
		if (MaxSpeed != 0f)
		{
			output.WriteRawTag((byte)45);
			output.WriteFloat(MaxSpeed);
		}
		if (Acceleration != 0f)
		{
			output.WriteRawTag((byte)53);
			output.WriteFloat(Acceleration);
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
		if (location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Location);
		}
		if (MoveTime != 0f)
		{
			num += 5;
		}
		if (StayTime != 0f)
		{
			num += 5;
		}
		if (MaxSpeed != 0f)
		{
			num += 5;
		}
		if (Acceleration != 0f)
		{
			num += 5;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SceneItemMoveTargetInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.location_ != null)
		{
			if (location_ == null)
			{
				Location = new Vector();
			}
			Location.MergeFrom(other.Location);
		}
		if (other.MoveTime != 0f)
		{
			MoveTime = other.MoveTime;
		}
		if (other.StayTime != 0f)
		{
			StayTime = other.StayTime;
		}
		if (other.MaxSpeed != 0f)
		{
			MaxSpeed = other.MaxSpeed;
		}
		if (other.Acceleration != 0f)
		{
			Acceleration = other.Acceleration;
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
				EntityId = input.ReadInt64();
				break;
			case 18u:
				if (location_ == null)
				{
					Location = new Vector();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			case 29u:
				MoveTime = input.ReadFloat();
				break;
			case 37u:
				StayTime = input.ReadFloat();
				break;
			case 45u:
				MaxSpeed = input.ReadFloat();
				break;
			case 53u:
				Acceleration = input.ReadFloat();
				break;
			}
		}
	}
}
