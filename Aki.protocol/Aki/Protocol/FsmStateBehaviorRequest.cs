using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FsmStateBehaviorRequest)]
public sealed class FsmStateBehaviorRequest : IMessage<FsmStateBehaviorRequest>, IMessage, IEquatable<FsmStateBehaviorRequest>, IDeepCloneable<FsmStateBehaviorRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FsmIdFieldNumber = 14;

	private int fsmId_;

	public const int StateFieldNumber = 12;

	private int state_;

	public const int IndexFieldNumber = 13;

	private int index_;

	public const int BehaviorTypeFieldNumber = 4;

	private FsmStateBehaviorType behaviorType_;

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
	public FsmStateBehaviorType BehaviorType
	{
		get
		{
			return behaviorType_;
		}
		set
		{
			behaviorType_ = value;
		}
	}

	public static FsmStateBehaviorRequest Create()
	{
		return new FsmStateBehaviorRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmStateBehaviorRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmStateBehaviorRequest(FsmStateBehaviorRequest other)
		: this()
	{
		fsmId_ = other.fsmId_;
		state_ = other.state_;
		index_ = other.index_;
		behaviorType_ = other.behaviorType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmStateBehaviorRequest Clone()
	{
		return new FsmStateBehaviorRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FsmStateBehaviorRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FsmStateBehaviorRequest other)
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
		if (Index != other.Index)
		{
			return false;
		}
		if (BehaviorType != other.BehaviorType)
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
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (BehaviorType != FsmStateBehaviorType.BtEnter)
		{
			num ^= BehaviorType.GetHashCode();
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
		if (BehaviorType != FsmStateBehaviorType.BtEnter)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)BehaviorType);
		}
		if (State != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(State);
		}
		if (Index != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(Index);
		}
		if (FsmId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(FsmId);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (BehaviorType != FsmStateBehaviorType.BtEnter)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BehaviorType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FsmStateBehaviorRequest other)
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
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.BehaviorType != FsmStateBehaviorType.BtEnter)
			{
				BehaviorType = other.BehaviorType;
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
				BehaviorType = (FsmStateBehaviorType)input.ReadEnum();
				break;
			case 96u:
				State = input.ReadInt32();
				break;
			case 104u:
				Index = input.ReadInt32();
				break;
			case 112u:
				FsmId = input.ReadInt32();
				break;
			}
		}
	}
}
