using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class EntityQuickHackSkillCtxPb : IMessage<EntityQuickHackSkillCtxPb>, IMessage, IEquatable<EntityQuickHackSkillCtxPb>, IDeepCloneable<EntityQuickHackSkillCtxPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SkillIdFieldNumber = 1;

	private int skillId_;

	public const int EntityStateFieldNumber = 2;

	private int entityState_;

	public const int EntityCtxFieldNumber = 3;

	private EntityCtxPb entityCtx_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillId
	{
		get
		{
			return skillId_;
		}
		set
		{
			skillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityState
	{
		get
		{
			return entityState_;
		}
		set
		{
			entityState_ = value;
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

	public static EntityQuickHackSkillCtxPb Create()
	{
		return new EntityQuickHackSkillCtxPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityQuickHackSkillCtxPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityQuickHackSkillCtxPb(EntityQuickHackSkillCtxPb other)
		: this()
	{
		skillId_ = other.skillId_;
		entityState_ = other.entityState_;
		entityCtx_ = ((other.entityCtx_ != null) ? other.entityCtx_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityQuickHackSkillCtxPb Clone()
	{
		return new EntityQuickHackSkillCtxPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityQuickHackSkillCtxPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityQuickHackSkillCtxPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (EntityState != other.EntityState)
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
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		if (EntityState != 0)
		{
			num ^= EntityState.GetHashCode();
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
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SkillId);
		}
		if (EntityState != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(EntityState);
		}
		if (entityCtx_ != null)
		{
			output.WriteRawTag((byte)26);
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
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		if (EntityState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityState);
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
	public void MergeFrom(EntityQuickHackSkillCtxPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SkillId != 0)
		{
			SkillId = other.SkillId;
		}
		if (other.EntityState != 0)
		{
			EntityState = other.EntityState;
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
				SkillId = input.ReadInt32();
				break;
			case 16u:
				EntityState = input.ReadInt32();
				break;
			case 26u:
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
