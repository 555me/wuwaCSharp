using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityDressOrnamentChangeNotify)]
public sealed class EntityDressOrnamentChangeNotify : IMessage<EntityDressOrnamentChangeNotify>, IMessage, IEquatable<EntityDressOrnamentChangeNotify>, IDeepCloneable<EntityDressOrnamentChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 4;

	private long entityId_;

	public const int OrnamentComponentPbFieldNumber = 14;

	private OrnamentComponentPb ornamentComponentPb_;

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
	public OrnamentComponentPb OrnamentComponentPb
	{
		get
		{
			return ornamentComponentPb_;
		}
		set
		{
			ornamentComponentPb_ = value;
		}
	}

	public static EntityDressOrnamentChangeNotify Create()
	{
		return new EntityDressOrnamentChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityDressOrnamentChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityDressOrnamentChangeNotify(EntityDressOrnamentChangeNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		ornamentComponentPb_ = ((other.ornamentComponentPb_ != null) ? other.ornamentComponentPb_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityDressOrnamentChangeNotify Clone()
	{
		return new EntityDressOrnamentChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityDressOrnamentChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityDressOrnamentChangeNotify other)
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
		if (!object.Equals(OrnamentComponentPb, other.OrnamentComponentPb))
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
		if (ornamentComponentPb_ != null)
		{
			num ^= OrnamentComponentPb.GetHashCode();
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
		if (ornamentComponentPb_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)OrnamentComponentPb);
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
		if (ornamentComponentPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)OrnamentComponentPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityDressOrnamentChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.ornamentComponentPb_ != null)
		{
			if (ornamentComponentPb_ == null)
			{
				OrnamentComponentPb = new OrnamentComponentPb();
			}
			OrnamentComponentPb.MergeFrom(other.OrnamentComponentPb);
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
			case 114u:
				if (ornamentComponentPb_ == null)
				{
					OrnamentComponentPb = new OrnamentComponentPb();
				}
				input.ReadMessage((IMessage)(object)OrnamentComponentPb);
				break;
			}
		}
	}
}
