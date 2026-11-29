using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EntityBeamReceiveCtxPb : IMessage<EntityBeamReceiveCtxPb>, IMessage, IEquatable<EntityBeamReceiveCtxPb>, IDeepCloneable<EntityBeamReceiveCtxPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ReceiveTypeFieldNumber = 1;

	private EntityBeamReceiveType receiveType_;

	public const int EntityCtxFieldNumber = 2;

	private EntityCtxPb entityCtx_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityBeamReceiveType ReceiveType
	{
		get
		{
			return receiveType_;
		}
		set
		{
			receiveType_ = value;
		}
	}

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

	public static EntityBeamReceiveCtxPb Create()
	{
		return new EntityBeamReceiveCtxPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityBeamReceiveCtxPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityBeamReceiveCtxPb(EntityBeamReceiveCtxPb other)
		: this()
	{
		receiveType_ = other.receiveType_;
		entityCtx_ = ((other.entityCtx_ != null) ? other.entityCtx_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityBeamReceiveCtxPb Clone()
	{
		return new EntityBeamReceiveCtxPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityBeamReceiveCtxPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityBeamReceiveCtxPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ReceiveType != other.ReceiveType)
		{
			return false;
		}
		if (!object.Equals(EntityCtx, other.EntityCtx))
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
		if (ReceiveType != EntityBeamReceiveType.BeginAction)
		{
			num ^= ReceiveType.GetHashCode();
		}
		if (entityCtx_ != null)
		{
			num ^= EntityCtx.GetHashCode();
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
		if (ReceiveType != EntityBeamReceiveType.BeginAction)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)ReceiveType);
		}
		if (entityCtx_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)EntityCtx);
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
		if (ReceiveType != EntityBeamReceiveType.BeginAction)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ReceiveType);
		}
		if (entityCtx_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)EntityCtx);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityBeamReceiveCtxPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ReceiveType != EntityBeamReceiveType.BeginAction)
		{
			ReceiveType = other.ReceiveType;
		}
		if (other.entityCtx_ != null)
		{
			if (entityCtx_ == null)
			{
				EntityCtx = new EntityCtxPb();
			}
			EntityCtx.MergeFrom(other.EntityCtx);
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
				ReceiveType = (EntityBeamReceiveType)input.ReadEnum();
				break;
			case 18u:
				if (entityCtx_ == null)
				{
					EntityCtx = new EntityCtxPb();
				}
				input.ReadMessage((IMessage)(object)EntityCtx);
				break;
			}
		}
	}
}
