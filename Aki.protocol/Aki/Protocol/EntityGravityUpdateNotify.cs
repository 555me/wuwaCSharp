using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityGravityUpdateNotify)]
public sealed class EntityGravityUpdateNotify : IMessage<EntityGravityUpdateNotify>, IMessage, IEquatable<EntityGravityUpdateNotify>, IDeepCloneable<EntityGravityUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 7;

	private long entityId_;

	public const int PreGravityDirectionFieldNumber = 4;

	private Vector preGravityDirection_;

	public const int CurGravityDirectionFieldNumber = 15;

	private Vector curGravityDirection_;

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
	public Vector PreGravityDirection
	{
		get
		{
			return preGravityDirection_;
		}
		set
		{
			preGravityDirection_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector CurGravityDirection
	{
		get
		{
			return curGravityDirection_;
		}
		set
		{
			curGravityDirection_ = value;
		}
	}

	public static EntityGravityUpdateNotify Create()
	{
		return new EntityGravityUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityGravityUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityGravityUpdateNotify(EntityGravityUpdateNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		preGravityDirection_ = ((other.preGravityDirection_ != null) ? other.preGravityDirection_.Clone() : null);
		curGravityDirection_ = ((other.curGravityDirection_ != null) ? other.curGravityDirection_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityGravityUpdateNotify Clone()
	{
		return new EntityGravityUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityGravityUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityGravityUpdateNotify other)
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
		if (!object.Equals(PreGravityDirection, other.PreGravityDirection))
		{
			return false;
		}
		if (!object.Equals(CurGravityDirection, other.CurGravityDirection))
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
		if (preGravityDirection_ != null)
		{
			num ^= PreGravityDirection.GetHashCode();
		}
		if (curGravityDirection_ != null)
		{
			num ^= CurGravityDirection.GetHashCode();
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
		if (preGravityDirection_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)PreGravityDirection);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(EntityId);
		}
		if (curGravityDirection_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)CurGravityDirection);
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
		if (preGravityDirection_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PreGravityDirection);
		}
		if (curGravityDirection_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CurGravityDirection);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityGravityUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.preGravityDirection_ != null)
		{
			if (preGravityDirection_ == null)
			{
				PreGravityDirection = new Vector();
			}
			PreGravityDirection.MergeFrom(other.PreGravityDirection);
		}
		if (other.curGravityDirection_ != null)
		{
			if (curGravityDirection_ == null)
			{
				CurGravityDirection = new Vector();
			}
			CurGravityDirection.MergeFrom(other.CurGravityDirection);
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
			case 34u:
				if (preGravityDirection_ == null)
				{
					PreGravityDirection = new Vector();
				}
				input.ReadMessage((IMessage)(object)PreGravityDirection);
				break;
			case 56u:
				EntityId = input.ReadInt64();
				break;
			case 122u:
				if (curGravityDirection_ == null)
				{
					CurGravityDirection = new Vector();
				}
				input.ReadMessage((IMessage)(object)CurGravityDirection);
				break;
			}
		}
	}
}
