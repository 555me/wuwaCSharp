using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityCalabashSkinChangeNotify)]
public sealed class EntityCalabashSkinChangeNotify : IMessage<EntityCalabashSkinChangeNotify>, IMessage, IEquatable<EntityCalabashSkinChangeNotify>, IDeepCloneable<EntityCalabashSkinChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 6;

	private long entityId_;

	public const int CalabashSkinComponentFieldNumber = 13;

	private CalabashSkinComponentPb calabashSkinComponent_;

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
	public CalabashSkinComponentPb CalabashSkinComponent
	{
		get
		{
			return calabashSkinComponent_;
		}
		set
		{
			calabashSkinComponent_ = value;
		}
	}

	public static EntityCalabashSkinChangeNotify Create()
	{
		return new EntityCalabashSkinChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityCalabashSkinChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityCalabashSkinChangeNotify(EntityCalabashSkinChangeNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		calabashSkinComponent_ = ((other.calabashSkinComponent_ != null) ? other.calabashSkinComponent_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityCalabashSkinChangeNotify Clone()
	{
		return new EntityCalabashSkinChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityCalabashSkinChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityCalabashSkinChangeNotify other)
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
		if (!object.Equals(CalabashSkinComponent, other.CalabashSkinComponent))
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
		if (calabashSkinComponent_ != null)
		{
			num ^= CalabashSkinComponent.GetHashCode();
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
			output.WriteRawTag((byte)48);
			output.WriteInt64(EntityId);
		}
		if (calabashSkinComponent_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)CalabashSkinComponent);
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
		if (calabashSkinComponent_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CalabashSkinComponent);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityCalabashSkinChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.calabashSkinComponent_ != null)
		{
			if (calabashSkinComponent_ == null)
			{
				CalabashSkinComponent = new CalabashSkinComponentPb();
			}
			CalabashSkinComponent.MergeFrom(other.CalabashSkinComponent);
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
			case 48u:
				EntityId = input.ReadInt64();
				break;
			case 106u:
				if (calabashSkinComponent_ == null)
				{
					CalabashSkinComponent = new CalabashSkinComponentPb();
				}
				input.ReadMessage((IMessage)(object)CalabashSkinComponent);
				break;
			}
		}
	}
}
