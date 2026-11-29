using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FsmStateChangeContext : IMessage<FsmStateChangeContext>, IMessage, IEquatable<FsmStateChangeContext>, IDeepCloneable<FsmStateChangeContext>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FsmIdFieldNumber = 1;

	private int fsmId_;

	public const int StateFieldNumber = 2;

	private int state_;

	public const int ChangeTypeFieldNumber = 3;

	private EEntityFsmChangeType changeType_;

	public const int IndexFieldNumber = 4;

	private int index_;

	public const int ContextIdFieldNumber = 5;

	private long contextId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FsmId
	{
		get
		{
			return fsmId_;
		}
		set
		{
			fsmId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int State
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
	public EEntityFsmChangeType ChangeType
	{
		get
		{
			return changeType_;
		}
		set
		{
			changeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ContextId
	{
		get
		{
			return contextId_;
		}
		set
		{
			contextId_ = value;
		}
	}

	public static FsmStateChangeContext Create()
	{
		return new FsmStateChangeContext();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmStateChangeContext()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmStateChangeContext(FsmStateChangeContext other)
		: this()
	{
		fsmId_ = other.fsmId_;
		state_ = other.state_;
		changeType_ = other.changeType_;
		index_ = other.index_;
		contextId_ = other.contextId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmStateChangeContext Clone()
	{
		return new FsmStateChangeContext(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FsmStateChangeContext);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FsmStateChangeContext other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (FsmId != other.FsmId)
		{
			return false;
		}
		if (State != other.State)
		{
			return false;
		}
		if (ChangeType != other.ChangeType)
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (ContextId != other.ContextId)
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
		if (FsmId != 0)
		{
			num ^= FsmId.GetHashCode();
		}
		if (State != 0)
		{
			num ^= State.GetHashCode();
		}
		if (ChangeType != EEntityFsmChangeType.Enter)
		{
			num ^= ChangeType.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (ContextId != 0L)
		{
			num ^= ContextId.GetHashCode();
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
		if (FsmId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(FsmId);
		}
		if (State != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(State);
		}
		if (ChangeType != EEntityFsmChangeType.Enter)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)ChangeType);
		}
		if (Index != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Index);
		}
		if (ContextId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(ContextId);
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
		if (FsmId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FsmId);
		}
		if (State != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(State);
		}
		if (ChangeType != EEntityFsmChangeType.Enter)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChangeType);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (ContextId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ContextId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FsmStateChangeContext other)
	{
		if (other != null)
		{
			if (other.FsmId != 0)
			{
				FsmId = other.FsmId;
			}
			if (other.State != 0)
			{
				State = other.State;
			}
			if (other.ChangeType != EEntityFsmChangeType.Enter)
			{
				ChangeType = other.ChangeType;
			}
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.ContextId != 0L)
			{
				ContextId = other.ContextId;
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
				FsmId = input.ReadInt32();
				break;
			case 16u:
				State = input.ReadInt32();
				break;
			case 24u:
				ChangeType = (EEntityFsmChangeType)input.ReadEnum();
				break;
			case 32u:
				Index = input.ReadInt32();
				break;
			case 40u:
				ContextId = input.ReadInt64();
				break;
			}
		}
	}
}
