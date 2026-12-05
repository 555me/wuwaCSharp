using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ElevatorStateChangeRequest)]
public sealed class ElevatorStateChangeRequest : IMessage<ElevatorStateChangeRequest>, IMessage, IEquatable<ElevatorStateChangeRequest>, IDeepCloneable<ElevatorStateChangeRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 9;

	private long entityId_;

	public const int StateFieldNumber = 4;

	private ElevatorState state_;

	public const int TagStateFieldNumber = 11;

	private int tagState_;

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
	public ElevatorState State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TagState
	{
		get
		{
			return tagState_;
		}
		set
		{
			tagState_ = value;
		}
	}

	public static ElevatorStateChangeRequest Create()
	{
		return new ElevatorStateChangeRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ElevatorStateChangeRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ElevatorStateChangeRequest(ElevatorStateChangeRequest other)
		: this()
	{
		entityId_ = other.entityId_;
		state_ = other.state_;
		tagState_ = other.tagState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ElevatorStateChangeRequest Clone()
	{
		return new ElevatorStateChangeRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ElevatorStateChangeRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ElevatorStateChangeRequest other)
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
		if (State != other.State)
		{
			return false;
		}
		if (TagState != other.TagState)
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
		if (State != ElevatorState.End)
		{
			num ^= State.GetHashCode();
		}
		if (TagState != 0)
		{
			num ^= TagState.GetHashCode();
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
		if (State != ElevatorState.End)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)State);
		}
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(EntityId);
		}
		if (TagState != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(TagState);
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
		if (State != ElevatorState.End)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)State);
		}
		if (TagState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TagState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ElevatorStateChangeRequest other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.State != ElevatorState.End)
			{
				State = other.State;
			}
			if (other.TagState != 0)
			{
				TagState = other.TagState;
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
				State = (ElevatorState)input.ReadEnum();
				break;
			case 72u:
				EntityId = input.ReadInt64();
				break;
			case 88u:
				TagState = input.ReadInt32();
				break;
			}
		}
	}
}
