using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BeControlledThrowRequest)]
public sealed class BeControlledThrowRequest : IMessage<BeControlledThrowRequest>, IMessage, IEquatable<BeControlledThrowRequest>, IDeepCloneable<BeControlledThrowRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 1;

	private long entityId_;

	public const int ThrowTypeFieldNumber = 7;

	private int throwType_;

	public const int ControlStateFieldNumber = 15;

	private EControlState controlState_;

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
	public int ThrowType
	{
		get
		{
			return throwType_;
		}
		set
		{
			throwType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EControlState ControlState
	{
		get
		{
			return controlState_;
		}
		set
		{
			controlState_ = value;
		}
	}

	public static BeControlledThrowRequest Create()
	{
		return new BeControlledThrowRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeControlledThrowRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeControlledThrowRequest(BeControlledThrowRequest other)
		: this()
	{
		entityId_ = other.entityId_;
		throwType_ = other.throwType_;
		controlState_ = other.controlState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BeControlledThrowRequest Clone()
	{
		return new BeControlledThrowRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BeControlledThrowRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BeControlledThrowRequest other)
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
		if (ThrowType != other.ThrowType)
		{
			return false;
		}
		if (ControlState != other.ControlState)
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
		if (ThrowType != 0)
		{
			num ^= ThrowType.GetHashCode();
		}
		if (ControlState != EControlState.LetGo)
		{
			num ^= ControlState.GetHashCode();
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
			output.WriteRawTag((byte)8);
			output.WriteInt64(EntityId);
		}
		if (ThrowType != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ThrowType);
		}
		if (ControlState != EControlState.LetGo)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)ControlState);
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
		if (ThrowType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ThrowType);
		}
		if (ControlState != EControlState.LetGo)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ControlState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BeControlledThrowRequest other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.ThrowType != 0)
			{
				ThrowType = other.ThrowType;
			}
			if (other.ControlState != EControlState.LetGo)
			{
				ControlState = other.ControlState;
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
				EntityId = input.ReadInt64();
				break;
			case 56u:
				ThrowType = input.ReadInt32();
				break;
			case 120u:
				ControlState = (EControlState)input.ReadEnum();
				break;
			}
		}
	}
}
