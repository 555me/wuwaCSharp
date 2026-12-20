using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MotorSliderRequest)]
public sealed class MotorSliderRequest : IMessage<MotorSliderRequest>, IMessage, IEquatable<MotorSliderRequest>, IDeepCloneable<MotorSliderRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 4;

	private long entityId_;

	public const int InteractTypeFieldNumber = 11;

	private MotorSliderInteractType interactType_;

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
	public MotorSliderInteractType InteractType
	{
		get
		{
			return interactType_;
		}
		set
		{
			interactType_ = value;
		}
	}

	public static MotorSliderRequest Create()
	{
		return new MotorSliderRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorSliderRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorSliderRequest(MotorSliderRequest other)
		: this()
	{
		entityId_ = other.entityId_;
		interactType_ = other.interactType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MotorSliderRequest Clone()
	{
		return new MotorSliderRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MotorSliderRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MotorSliderRequest other)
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
		if (InteractType != other.InteractType)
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
		if (InteractType != MotorSliderInteractType.Enter)
		{
			num ^= InteractType.GetHashCode();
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
		if (InteractType != MotorSliderInteractType.Enter)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)InteractType);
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
		if (InteractType != MotorSliderInteractType.Enter)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)InteractType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MotorSliderRequest other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.InteractType != MotorSliderInteractType.Enter)
			{
				InteractType = other.InteractType;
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
			case 32u:
				EntityId = input.ReadInt64();
				break;
			case 88u:
				InteractType = (MotorSliderInteractType)input.ReadEnum();
				break;
			}
		}
	}
}
