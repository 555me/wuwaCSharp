using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityHonamiStoryEnhanceLevelNotify)]
public sealed class EntityHonamiStoryEnhanceLevelNotify : IMessage<EntityHonamiStoryEnhanceLevelNotify>, IMessage, IEquatable<EntityHonamiStoryEnhanceLevelNotify>, IDeepCloneable<EntityHonamiStoryEnhanceLevelNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 6;

	private long entityId_;

	public const int HonamiStoryEnhanceLevelComponentPbFieldNumber = 4;

	private HonamiStoryEnhanceLevelComponentPb honamiStoryEnhanceLevelComponentPb_;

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
	public HonamiStoryEnhanceLevelComponentPb HonamiStoryEnhanceLevelComponentPb
	{
		get
		{
			return honamiStoryEnhanceLevelComponentPb_;
		}
		set
		{
			honamiStoryEnhanceLevelComponentPb_ = value;
		}
	}

	public static EntityHonamiStoryEnhanceLevelNotify Create()
	{
		return new EntityHonamiStoryEnhanceLevelNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityHonamiStoryEnhanceLevelNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityHonamiStoryEnhanceLevelNotify(EntityHonamiStoryEnhanceLevelNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		honamiStoryEnhanceLevelComponentPb_ = ((other.honamiStoryEnhanceLevelComponentPb_ != null) ? other.honamiStoryEnhanceLevelComponentPb_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityHonamiStoryEnhanceLevelNotify Clone()
	{
		return new EntityHonamiStoryEnhanceLevelNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityHonamiStoryEnhanceLevelNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityHonamiStoryEnhanceLevelNotify other)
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
		if (!object.Equals(HonamiStoryEnhanceLevelComponentPb, other.HonamiStoryEnhanceLevelComponentPb))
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
		if (honamiStoryEnhanceLevelComponentPb_ != null)
		{
			num ^= HonamiStoryEnhanceLevelComponentPb.GetHashCode();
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
		if (honamiStoryEnhanceLevelComponentPb_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)HonamiStoryEnhanceLevelComponentPb);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)48);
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
		if (honamiStoryEnhanceLevelComponentPb_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HonamiStoryEnhanceLevelComponentPb);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityHonamiStoryEnhanceLevelNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.honamiStoryEnhanceLevelComponentPb_ != null)
		{
			if (honamiStoryEnhanceLevelComponentPb_ == null)
			{
				HonamiStoryEnhanceLevelComponentPb = new HonamiStoryEnhanceLevelComponentPb();
			}
			HonamiStoryEnhanceLevelComponentPb.MergeFrom(other.HonamiStoryEnhanceLevelComponentPb);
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
				if (honamiStoryEnhanceLevelComponentPb_ == null)
				{
					HonamiStoryEnhanceLevelComponentPb = new HonamiStoryEnhanceLevelComponentPb();
				}
				input.ReadMessage((IMessage)(object)HonamiStoryEnhanceLevelComponentPb);
				break;
			case 48u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}
