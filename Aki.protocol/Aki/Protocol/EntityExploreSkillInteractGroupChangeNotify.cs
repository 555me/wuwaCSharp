using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityExploreSkillInteractGroupChangeNotify)]
public sealed class EntityExploreSkillInteractGroupChangeNotify : IMessage<EntityExploreSkillInteractGroupChangeNotify>, IMessage, IEquatable<EntityExploreSkillInteractGroupChangeNotify>, IDeepCloneable<EntityExploreSkillInteractGroupChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 13;

	private long entityId_;

	public const int ExploreSkillInteractGroupComponentPbFieldNumber = 11;

	private ExploreSkillInteractGroupComponentPb exploreSkillInteractGroupComponentPb_;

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
	public ExploreSkillInteractGroupComponentPb ExploreSkillInteractGroupComponentPb
	{
		get
		{
			return exploreSkillInteractGroupComponentPb_;
		}
		set
		{
			exploreSkillInteractGroupComponentPb_ = value;
		}
	}

	public static EntityExploreSkillInteractGroupChangeNotify Create()
	{
		return new EntityExploreSkillInteractGroupChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityExploreSkillInteractGroupChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityExploreSkillInteractGroupChangeNotify(EntityExploreSkillInteractGroupChangeNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		exploreSkillInteractGroupComponentPb_ = ((other.exploreSkillInteractGroupComponentPb_ != null) ? other.exploreSkillInteractGroupComponentPb_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityExploreSkillInteractGroupChangeNotify Clone()
	{
		return new EntityExploreSkillInteractGroupChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityExploreSkillInteractGroupChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityExploreSkillInteractGroupChangeNotify other)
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
		if (!object.Equals(ExploreSkillInteractGroupComponentPb, other.ExploreSkillInteractGroupComponentPb))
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
		if (exploreSkillInteractGroupComponentPb_ != null)
		{
			num ^= ExploreSkillInteractGroupComponentPb.GetHashCode();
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
		if (exploreSkillInteractGroupComponentPb_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)ExploreSkillInteractGroupComponentPb);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(EntityId);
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
		if (exploreSkillInteractGroupComponentPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)ExploreSkillInteractGroupComponentPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityExploreSkillInteractGroupChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.exploreSkillInteractGroupComponentPb_ != null)
		{
			if (exploreSkillInteractGroupComponentPb_ == null)
			{
				ExploreSkillInteractGroupComponentPb = new ExploreSkillInteractGroupComponentPb();
			}
			ExploreSkillInteractGroupComponentPb.MergeFrom(other.ExploreSkillInteractGroupComponentPb);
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
			case 90u:
				if (exploreSkillInteractGroupComponentPb_ == null)
				{
					ExploreSkillInteractGroupComponentPb = new ExploreSkillInteractGroupComponentPb();
				}
				input.ReadMessage((IMessage)(object)ExploreSkillInteractGroupComponentPb);
				break;
			case 104u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}
