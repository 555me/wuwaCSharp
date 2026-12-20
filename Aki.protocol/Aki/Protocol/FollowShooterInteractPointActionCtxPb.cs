using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FollowShooterInteractPointActionCtxPb : IMessage<FollowShooterInteractPointActionCtxPb>, IMessage, IEquatable<FollowShooterInteractPointActionCtxPb>, IDeepCloneable<FollowShooterInteractPointActionCtxPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityCtxFieldNumber = 1;

	private EntityCtxPb entityCtx_;

	public const int TypeFieldNumber = 2;

	private FollowShooterInteractPointCtxType type_;

	public const int FollowShooterEntityIncIdFieldNumber = 3;

	private long followShooterEntityIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityCtxPb EntityCtx
	{
		get
		{
			return entityCtx_;
		}
		set
		{
			entityCtx_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterInteractPointCtxType Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FollowShooterEntityIncId
	{
		get
		{
			return followShooterEntityIncId_;
		}
		set
		{
			followShooterEntityIncId_ = value;
		}
	}

	public static FollowShooterInteractPointActionCtxPb Create()
	{
		return new FollowShooterInteractPointActionCtxPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterInteractPointActionCtxPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterInteractPointActionCtxPb(FollowShooterInteractPointActionCtxPb other)
		: this()
	{
		entityCtx_ = ((other.entityCtx_ != null) ? other.entityCtx_.Clone() : null);
		type_ = other.type_;
		followShooterEntityIncId_ = other.followShooterEntityIncId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FollowShooterInteractPointActionCtxPb Clone()
	{
		return new FollowShooterInteractPointActionCtxPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FollowShooterInteractPointActionCtxPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FollowShooterInteractPointActionCtxPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(EntityCtx, other.EntityCtx))
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (FollowShooterEntityIncId != other.FollowShooterEntityIncId)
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
		if (entityCtx_ != null)
		{
			num ^= EntityCtx.GetHashCode();
		}
		if (Type != FollowShooterInteractPointCtxType.Arrived)
		{
			num ^= Type.GetHashCode();
		}
		if (FollowShooterEntityIncId != 0L)
		{
			num ^= FollowShooterEntityIncId.GetHashCode();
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
		if (entityCtx_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)EntityCtx);
		}
		if (Type != FollowShooterInteractPointCtxType.Arrived)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
		}
		if (FollowShooterEntityIncId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(FollowShooterEntityIncId);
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
		if (entityCtx_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityCtx);
		}
		if (Type != FollowShooterInteractPointCtxType.Arrived)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (FollowShooterEntityIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FollowShooterEntityIncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FollowShooterInteractPointActionCtxPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.entityCtx_ != null)
		{
			if (entityCtx_ == null)
			{
				EntityCtx = new EntityCtxPb();
			}
			EntityCtx.MergeFrom(other.EntityCtx);
		}
		if (other.Type != FollowShooterInteractPointCtxType.Arrived)
		{
			Type = other.Type;
		}
		if (other.FollowShooterEntityIncId != 0L)
		{
			FollowShooterEntityIncId = other.FollowShooterEntityIncId;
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
			case 10u:
				if (entityCtx_ == null)
				{
					EntityCtx = new EntityCtxPb();
				}
				input.ReadMessage((IMessage)(object)EntityCtx);
				break;
			case 16u:
				Type = (FollowShooterInteractPointCtxType)input.ReadEnum();
				break;
			case 24u:
				FollowShooterEntityIncId = input.ReadInt64();
				break;
			}
		}
	}
}
