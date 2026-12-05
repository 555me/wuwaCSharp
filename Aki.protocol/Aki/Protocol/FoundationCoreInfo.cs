using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FoundationCoreInfo : IMessage<FoundationCoreInfo>, IMessage, IEquatable<FoundationCoreInfo>, IDeepCloneable<FoundationCoreInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SourceEntityIdFieldNumber = 1;

	private int sourceEntityId_;

	public const int ElementalBoxIdFieldNumber = 2;

	private int elementalBoxId_;

	public const int StateFieldNumber = 3;

	private string state_ = "";

	public const int ElementalTypeFieldNumber = 4;

	private string elementalType_ = "";

	public const int PriorityFieldNumber = 5;

	private int priority_;

	public const int EntityIdFieldNumber = 6;

	private int entityId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SourceEntityId
	{
		get
		{
			return sourceEntityId_;
		}
		set
		{
			sourceEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ElementalBoxId
	{
		get
		{
			return elementalBoxId_;
		}
		set
		{
			elementalBoxId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ElementalType
	{
		get
		{
			return elementalType_;
		}
		set
		{
			elementalType_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Priority
	{
		get
		{
			return priority_;
		}
		set
		{
			priority_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EntityId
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

	public static FoundationCoreInfo Create()
	{
		return new FoundationCoreInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationCoreInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationCoreInfo(FoundationCoreInfo other)
		: this()
	{
		sourceEntityId_ = other.sourceEntityId_;
		elementalBoxId_ = other.elementalBoxId_;
		state_ = other.state_;
		elementalType_ = other.elementalType_;
		priority_ = other.priority_;
		entityId_ = other.entityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FoundationCoreInfo Clone()
	{
		return new FoundationCoreInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FoundationCoreInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FoundationCoreInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SourceEntityId != other.SourceEntityId)
		{
			return false;
		}
		if (ElementalBoxId != other.ElementalBoxId)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (ElementalType != other.ElementalType)
		{
			return false;
		}
		if (Priority != other.Priority)
		{
			return false;
		}
		if (EntityId != other.EntityId)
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
		if (SourceEntityId != 0)
		{
			num ^= SourceEntityId.GetHashCode();
		}
		if (ElementalBoxId != 0)
		{
			num ^= ElementalBoxId.GetHashCode();
		}
		if (State.Length != 0)
		{
			num ^= State.GetHashCode();
		}
		if (ElementalType.Length != 0)
		{
			num ^= ElementalType.GetHashCode();
		}
		if (Priority != 0)
		{
			num ^= Priority.GetHashCode();
		}
		if (EntityId != 0)
		{
			num ^= EntityId.GetHashCode();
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
		if (SourceEntityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(SourceEntityId);
		}
		if (ElementalBoxId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(ElementalBoxId);
		}
		if (State.Length != 0)
		{
			output.WriteRawTag((byte)26);
			output.WriteString(State);
		}
		if (ElementalType.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(ElementalType);
		}
		if (Priority != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(Priority);
		}
		if (EntityId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(EntityId);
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
		if (SourceEntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SourceEntityId);
		}
		if (ElementalBoxId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ElementalBoxId);
		}
		if (State.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(State);
		}
		if (ElementalType.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ElementalType);
		}
		if (Priority != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Priority);
		}
		if (EntityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FoundationCoreInfo other)
	{
		if (other != null)
		{
			if (other.SourceEntityId != 0)
			{
				SourceEntityId = other.SourceEntityId;
			}
			if (other.ElementalBoxId != 0)
			{
				ElementalBoxId = other.ElementalBoxId;
			}
			if (other.State.Length != 0)
			{
				State = other.State;
			}
			if (other.ElementalType.Length != 0)
			{
				ElementalType = other.ElementalType;
			}
			if (other.Priority != 0)
			{
				Priority = other.Priority;
			}
			if (other.EntityId != 0)
			{
				EntityId = other.EntityId;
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
			case 8u:
				SourceEntityId = input.ReadInt32();
				break;
			case 16u:
				ElementalBoxId = input.ReadInt32();
				break;
			case 26u:
				State = input.ReadString();
				break;
			case 34u:
				ElementalType = input.ReadString();
				break;
			case 40u:
				Priority = input.ReadInt32();
				break;
			case 48u:
				EntityId = input.ReadInt32();
				break;
			}
		}
	}
}
