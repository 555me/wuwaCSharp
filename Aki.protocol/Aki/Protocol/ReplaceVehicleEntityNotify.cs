using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ReplaceVehicleEntityNotify)]
public sealed class ReplaceVehicleEntityNotify : IMessage<ReplaceVehicleEntityNotify>, IMessage, IEquatable<ReplaceVehicleEntityNotify>, IDeepCloneable<ReplaceVehicleEntityNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 10;

	private long entityId_;

	public const int LocationFieldNumber = 5;

	private Vector location_;

	public const int RotationFieldNumber = 6;

	private Rotator rotation_;

	public const int IsReplaceFieldNumber = 12;

	private bool isReplace_;

	public const int GravityDirectionFieldNumber = 15;

	private Vector gravityDirection_;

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
	public bool IsReplace
	{
		get
		{
			return isReplace_;
		}
		set
		{
			isReplace_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector GravityDirection
	{
		get
		{
			return gravityDirection_;
		}
		set
		{
			gravityDirection_ = value;
		}
	}

	public static ReplaceVehicleEntityNotify Create()
	{
		return new ReplaceVehicleEntityNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReplaceVehicleEntityNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReplaceVehicleEntityNotify(ReplaceVehicleEntityNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		location_ = ((other.location_ != null) ? other.location_.Clone() : null);
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		isReplace_ = other.isReplace_;
		gravityDirection_ = ((other.gravityDirection_ != null) ? other.gravityDirection_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ReplaceVehicleEntityNotify Clone()
	{
		return new ReplaceVehicleEntityNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ReplaceVehicleEntityNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ReplaceVehicleEntityNotify other)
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
		if (!object.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (IsReplace != other.IsReplace)
		{
			return false;
		}
		if (!object.Equals(GravityDirection, other.GravityDirection))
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
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
		}
		if (IsReplace)
		{
			num ^= IsReplace.GetHashCode();
		}
		if (gravityDirection_ != null)
		{
			num ^= GravityDirection.GetHashCode();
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
		if (location_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Location);
		}
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(EntityId);
		}
		if (IsReplace)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(IsReplace);
		}
		if (gravityDirection_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)GravityDirection);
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
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		if (IsReplace)
		{
			num += 2;
		}
		if (gravityDirection_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)GravityDirection);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ReplaceVehicleEntityNotify other)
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
		if (other.rotation_ != null)
		{
			if (rotation_ == null)
			{
				Rotation = new Rotator();
			}
			Rotation.MergeFrom(other.Rotation);
		}
		if (other.IsReplace)
		{
			IsReplace = other.IsReplace;
		}
		if (other.gravityDirection_ != null)
		{
			if (gravityDirection_ == null)
			{
				GravityDirection = new Vector();
			}
			GravityDirection.MergeFrom(other.GravityDirection);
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
				if (location_ == null)
				{
					Location = new Vector();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			case 50u:
				if (rotation_ == null)
				{
					Rotation = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 80u:
				EntityId = input.ReadInt64();
				break;
			case 96u:
				IsReplace = input.ReadBool();
				break;
			case 122u:
				if (gravityDirection_ == null)
				{
					GravityDirection = new Vector();
				}
				input.ReadMessage((IMessage)(object)GravityDirection);
				break;
			}
		}
	}
}
