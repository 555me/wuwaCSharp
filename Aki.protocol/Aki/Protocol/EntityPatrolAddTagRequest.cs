using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityPatrolAddTagRequest)]
public sealed class EntityPatrolAddTagRequest : IMessage<EntityPatrolAddTagRequest>, IMessage, IEquatable<EntityPatrolAddTagRequest>, IDeepCloneable<EntityPatrolAddTagRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 7;

	private long entityId_;

	public const int SplineEntityConfigIdFieldNumber = 3;

	private int splineEntityConfigId_;

	public const int IndexFieldNumber = 8;

	private int index_;

	public const int TagIdFieldNumber = 11;

	private int tagId_;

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
	public int SplineEntityConfigId
	{
		get
		{
			return splineEntityConfigId_;
		}
		set
		{
			splineEntityConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TagId
	{
		get
		{
			return tagId_;
		}
		set
		{
			tagId_ = value;
		}
	}

	public static EntityPatrolAddTagRequest Create()
	{
		return new EntityPatrolAddTagRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityPatrolAddTagRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityPatrolAddTagRequest(EntityPatrolAddTagRequest other)
		: this()
	{
		entityId_ = other.entityId_;
		splineEntityConfigId_ = other.splineEntityConfigId_;
		index_ = other.index_;
		tagId_ = other.tagId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityPatrolAddTagRequest Clone()
	{
		return new EntityPatrolAddTagRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityPatrolAddTagRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityPatrolAddTagRequest other)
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
		if (SplineEntityConfigId != other.SplineEntityConfigId)
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (TagId != other.TagId)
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
		if (SplineEntityConfigId != 0)
		{
			num ^= SplineEntityConfigId.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (TagId != 0)
		{
			num ^= TagId.GetHashCode();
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
		if (SplineEntityConfigId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SplineEntityConfigId);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(EntityId);
		}
		if (Index != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(Index);
		}
		if (TagId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(TagId);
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
		if (SplineEntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SplineEntityConfigId);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (TagId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TagId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityPatrolAddTagRequest other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.SplineEntityConfigId != 0)
			{
				SplineEntityConfigId = other.SplineEntityConfigId;
			}
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.TagId != 0)
			{
				TagId = other.TagId;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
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
			case 24u:
				SplineEntityConfigId = input.ReadInt32();
				break;
			case 56u:
				EntityId = input.ReadInt64();
				break;
			case 64u:
				Index = input.ReadInt32();
				break;
			case 88u:
				TagId = input.ReadInt32();
				break;
			}
		}
	}
}
