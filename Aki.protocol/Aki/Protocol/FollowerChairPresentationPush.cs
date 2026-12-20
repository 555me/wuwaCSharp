using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FollowerChairPresentationPush)]
public sealed class FollowerChairPresentationPush : IMessage<FollowerChairPresentationPush>, IMessage, IEquatable<FollowerChairPresentationPush>, IDeepCloneable<FollowerChairPresentationPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 4;

	private long entityId_;

	public const int IsShowFieldNumber = 13;

	private bool isShow_;

	public const int LocationFieldNumber = 10;

	private Vector location_;

	public const int RotationFieldNumber = 11;

	private Rotator rotation_;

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
	public bool IsShow
	{
		get
		{
			return isShow_;
		}
		set
		{
			isShow_ = value;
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

	public static FollowerChairPresentationPush Create()
	{
		return new FollowerChairPresentationPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowerChairPresentationPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowerChairPresentationPush(FollowerChairPresentationPush other)
		: this()
	{
		entityId_ = other.entityId_;
		isShow_ = other.isShow_;
		location_ = ((other.location_ != null) ? other.location_.Clone() : null);
		rotation_ = ((other.rotation_ != null) ? other.rotation_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowerChairPresentationPush Clone()
	{
		return new FollowerChairPresentationPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FollowerChairPresentationPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FollowerChairPresentationPush other)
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
		if (IsShow != other.IsShow)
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
		if (IsShow)
		{
			num ^= IsShow.GetHashCode();
		}
		if (location_ != null)
		{
			num ^= Location.GetHashCode();
		}
		if (rotation_ != null)
		{
			num ^= Rotation.GetHashCode();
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
			output.WriteRawTag((byte)32);
			output.WriteInt64(EntityId);
		}
		if (location_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)Location);
		}
		if (rotation_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)Rotation);
		}
		if (IsShow)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(IsShow);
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
		if (IsShow)
		{
			num += 2;
		}
		if (location_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Location);
		}
		if (rotation_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Rotation);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FollowerChairPresentationPush other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.IsShow)
		{
			IsShow = other.IsShow;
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
			case 32u:
				EntityId = input.ReadInt64();
				break;
			case 82u:
				if (location_ == null)
				{
					Location = new Vector();
				}
				input.ReadMessage((IMessage)(object)Location);
				break;
			case 90u:
				if (rotation_ == null)
				{
					Rotation = new Rotator();
				}
				input.ReadMessage((IMessage)(object)Rotation);
				break;
			case 104u:
				IsShow = input.ReadBool();
				break;
			}
		}
	}
}
