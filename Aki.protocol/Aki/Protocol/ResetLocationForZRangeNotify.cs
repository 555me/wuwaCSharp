using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ResetLocationForZRangeNotify)]
public sealed class ResetLocationForZRangeNotify : IMessage<ResetLocationForZRangeNotify>, IMessage, IEquatable<ResetLocationForZRangeNotify>, IDeepCloneable<ResetLocationForZRangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 4;

	private long entityId_;

	public const int ResetLocationFieldNumber = 3;

	private Vector resetLocation_;

	public const int RotationFieldNumber = 11;

	private Rotator rotation_;

	public const int NotifyRotFieldNumber = 15;

	private bool notifyRot_;

	public const int ChangeInitPosFieldNumber = 6;

	private bool changeInitPos_;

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
	public Vector ResetLocation
	{
		get
		{
			return resetLocation_;
		}
		set
		{
			resetLocation_ = value;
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
	public bool NotifyRot
	{
		get
		{
			return notifyRot_;
		}
		set
		{
			notifyRot_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ChangeInitPos
	{
		get
		{
			return changeInitPos_;
		}
		set
		{
			changeInitPos_ = value;
		}
	}

	public static ResetLocationForZRangeNotify Create()
	{
		return new ResetLocationForZRangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResetLocationForZRangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResetLocationForZRangeNotify(ResetLocationForZRangeNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		resetLocation_ = ((other.resetLocation_ != null) ? other.resetLocation_.Clone() : null);
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		notifyRot_ = other.notifyRot_;
		changeInitPos_ = other.changeInitPos_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ResetLocationForZRangeNotify Clone()
	{
		return new ResetLocationForZRangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ResetLocationForZRangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ResetLocationForZRangeNotify other)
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
		if (!object.Equals(ResetLocation, other.ResetLocation))
		{
			return false;
		}
		if (!object.Equals(Rotation, other.Rotation))
		{
			return false;
		}
		if (NotifyRot != other.NotifyRot)
		{
			return false;
		}
		if (ChangeInitPos != other.ChangeInitPos)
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
		if (resetLocation_ != null)
		{
			num ^= ResetLocation.GetHashCode();
		}
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
		}
		if (NotifyRot)
		{
			num ^= NotifyRot.GetHashCode();
		}
		if (ChangeInitPos)
		{
			num ^= ChangeInitPos.GetHashCode();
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
		if (resetLocation_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)ResetLocation);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(EntityId);
		}
		if (ChangeInitPos)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(ChangeInitPos);
		}
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		if (NotifyRot)
		{
			output.WriteRawTag((byte)120);
			output.WriteBool(NotifyRot);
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
		if (resetLocation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ResetLocation);
		}
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		if (NotifyRot)
		{
			num += 2;
		}
		if (ChangeInitPos)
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
	public void MergeFrom(ResetLocationForZRangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.resetLocation_ != null)
		{
			if (resetLocation_ == null)
			{
				ResetLocation = new Vector();
			}
			ResetLocation.MergeFrom(other.ResetLocation);
		}
		if (other.rotation_ != null)
		{
			if (rotation_ == null)
			{
				Rotation = new Rotator();
			}
			Rotation.MergeFrom(other.Rotation);
		}
		if (other.NotifyRot)
		{
			NotifyRot = other.NotifyRot;
		}
		if (other.ChangeInitPos)
		{
			ChangeInitPos = other.ChangeInitPos;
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
			case 26u:
				if (resetLocation_ == null)
				{
					ResetLocation = new Vector();
				}
				input.ReadMessage((IMessage)(object)ResetLocation);
				break;
			case 32u:
				EntityId = input.ReadInt64();
				break;
			case 48u:
				ChangeInitPos = input.ReadBool();
				break;
			case 90u:
				if (rotation_ == null)
				{
					Rotation = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 120u:
				NotifyRot = input.ReadBool();
				break;
			}
		}
	}
}
