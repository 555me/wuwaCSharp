using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ElementalAbilityUpdateNotify)]
public sealed class ElementalAbilityUpdateNotify : IMessage<ElementalAbilityUpdateNotify>, IMessage, IEquatable<ElementalAbilityUpdateNotify>, IDeepCloneable<ElementalAbilityUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIncIdFieldNumber = 13;

	private long entityIncId_;

	public const int ElementalTypeFieldNumber = 11;

	private string elementalType_ = "";

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityIncId
	{
		get
		{
			return entityIncId_;
		}
		set
		{
			entityIncId_ = value;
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

	public static ElementalAbilityUpdateNotify Create()
	{
		return new ElementalAbilityUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ElementalAbilityUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ElementalAbilityUpdateNotify(ElementalAbilityUpdateNotify other)
		: this()
	{
		entityIncId_ = other.entityIncId_;
		elementalType_ = other.elementalType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ElementalAbilityUpdateNotify Clone()
	{
		return new ElementalAbilityUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ElementalAbilityUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ElementalAbilityUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityIncId != other.EntityIncId)
		{
			return false;
		}
		if (ElementalType != other.ElementalType)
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
		if (EntityIncId != 0L)
		{
			num ^= EntityIncId.GetHashCode();
		}
		if (ElementalType.Length != 0)
		{
			num ^= ElementalType.GetHashCode();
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
		if (ElementalType.Length != 0)
		{
			output.WriteRawTag((byte)90);
			output.WriteString(ElementalType);
		}
		if (EntityIncId != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(EntityIncId);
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
		if (EntityIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityIncId);
		}
		if (ElementalType.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ElementalType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ElementalAbilityUpdateNotify other)
	{
		if (other != null)
		{
			if (other.EntityIncId != 0L)
			{
				EntityIncId = other.EntityIncId;
			}
			if (other.ElementalType.Length != 0)
			{
				ElementalType = other.ElementalType;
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
			case 90u:
				ElementalType = input.ReadString();
				break;
			case 104u:
				EntityIncId = input.ReadInt64();
				break;
			}
		}
	}
}
