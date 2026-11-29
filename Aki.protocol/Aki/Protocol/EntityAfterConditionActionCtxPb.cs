using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EntityAfterConditionActionCtxPb : IMessage<EntityAfterConditionActionCtxPb>, IMessage, IEquatable<EntityAfterConditionActionCtxPb>, IDeepCloneable<EntityAfterConditionActionCtxPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityCtxFieldNumber = 1;

	private EntityCtxPb entityCtx_;

	public const int PreConditionListeningIndexFieldNumber = 2;

	private int preConditionListeningIndex_;

	public const int AfterConditionActionIndexFieldNumber = 3;

	private int afterConditionActionIndex_;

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
	public int PreConditionListeningIndex
	{
		get
		{
			return preConditionListeningIndex_;
		}
		set
		{
			preConditionListeningIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AfterConditionActionIndex
	{
		get
		{
			return afterConditionActionIndex_;
		}
		set
		{
			afterConditionActionIndex_ = value;
		}
	}

	public static EntityAfterConditionActionCtxPb Create()
	{
		return new EntityAfterConditionActionCtxPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityAfterConditionActionCtxPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityAfterConditionActionCtxPb(EntityAfterConditionActionCtxPb other)
		: this()
	{
		entityCtx_ = ((other.entityCtx_ != null) ? other.entityCtx_.Clone() : null);
		preConditionListeningIndex_ = other.preConditionListeningIndex_;
		afterConditionActionIndex_ = other.afterConditionActionIndex_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityAfterConditionActionCtxPb Clone()
	{
		return new EntityAfterConditionActionCtxPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityAfterConditionActionCtxPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityAfterConditionActionCtxPb other)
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
		if (PreConditionListeningIndex != other.PreConditionListeningIndex)
		{
			return false;
		}
		if (AfterConditionActionIndex != other.AfterConditionActionIndex)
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
		if (PreConditionListeningIndex != 0)
		{
			num ^= PreConditionListeningIndex.GetHashCode();
		}
		if (AfterConditionActionIndex != 0)
		{
			num ^= AfterConditionActionIndex.GetHashCode();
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
		if (PreConditionListeningIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(PreConditionListeningIndex);
		}
		if (AfterConditionActionIndex != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(AfterConditionActionIndex);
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
		if (PreConditionListeningIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PreConditionListeningIndex);
		}
		if (AfterConditionActionIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AfterConditionActionIndex);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityAfterConditionActionCtxPb other)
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
		if (other.PreConditionListeningIndex != 0)
		{
			PreConditionListeningIndex = other.PreConditionListeningIndex;
		}
		if (other.AfterConditionActionIndex != 0)
		{
			AfterConditionActionIndex = other.AfterConditionActionIndex;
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
				PreConditionListeningIndex = input.ReadInt32();
				break;
			case 24u:
				AfterConditionActionIndex = input.ReadInt32();
				break;
			}
		}
	}
}
