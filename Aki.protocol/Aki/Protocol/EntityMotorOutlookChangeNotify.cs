using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.EntityMotorOutlookChangeNotify)]
public sealed class EntityMotorOutlookChangeNotify : IMessage<EntityMotorOutlookChangeNotify>, IMessage, IEquatable<EntityMotorOutlookChangeNotify>, IDeepCloneable<EntityMotorOutlookChangeNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 14;

	private long entityId_;

	public const int MotorOutlookEquippedFieldNumber = 6;

	private MotorOutlookEquippedPb motorOutlookEquipped_;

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
	public MotorOutlookEquippedPb MotorOutlookEquipped
	{
		get
		{
			return motorOutlookEquipped_;
		}
		set
		{
			motorOutlookEquipped_ = value;
		}
	}

	public static EntityMotorOutlookChangeNotify Create()
	{
		return new EntityMotorOutlookChangeNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityMotorOutlookChangeNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityMotorOutlookChangeNotify(EntityMotorOutlookChangeNotify other)
		: this()
	{
		entityId_ = other.entityId_;
		motorOutlookEquipped_ = ((other.motorOutlookEquipped_ != null) ? other.motorOutlookEquipped_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EntityMotorOutlookChangeNotify Clone()
	{
		return new EntityMotorOutlookChangeNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as EntityMotorOutlookChangeNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EntityMotorOutlookChangeNotify other)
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
		if (!object.Equals(MotorOutlookEquipped, other.MotorOutlookEquipped))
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
		if (motorOutlookEquipped_ != null)
		{
			num ^= MotorOutlookEquipped.GetHashCode();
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
		if (motorOutlookEquipped_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)MotorOutlookEquipped);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)112);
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
		if (motorOutlookEquipped_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MotorOutlookEquipped);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(EntityMotorOutlookChangeNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.EntityId != 0L)
		{
			EntityId = other.EntityId;
		}
		if (other.motorOutlookEquipped_ != null)
		{
			if (motorOutlookEquipped_ == null)
			{
				MotorOutlookEquipped = new MotorOutlookEquippedPb();
			}
			MotorOutlookEquipped.MergeFrom(other.MotorOutlookEquipped);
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
			case 50u:
				if (motorOutlookEquipped_ == null)
				{
					MotorOutlookEquipped = new MotorOutlookEquippedPb();
				}
				input.ReadMessage((IMessage)(object)MotorOutlookEquipped);
				break;
			case 112u:
				EntityId = input.ReadInt64();
				break;
			}
		}
	}
}
