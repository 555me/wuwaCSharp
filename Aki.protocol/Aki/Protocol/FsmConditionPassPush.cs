using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FsmConditionPassPush)]
public sealed class FsmConditionPassPush : IMessage<FsmConditionPassPush>, IMessage, IEquatable<FsmConditionPassPush>, IDeepCloneable<FsmConditionPassPush>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FsmIdFieldNumber = 13;

	private int fsmId_;

	public const int FromStateFieldNumber = 12;

	private int fromState_;

	public const int ToStateFieldNumber = 14;

	private int toState_;

	public const int ConditionIndexFieldNumber = 15;

	private int conditionIndex_;

	public const int ValueFieldNumber = 2;

	private bool value_;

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
	public int FromState
	{
		get
		{
			return fromState_;
		}
		set
		{
			fromState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ToState
	{
		get
		{
			return toState_;
		}
		set
		{
			toState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConditionIndex
	{
		get
		{
			return conditionIndex_;
		}
		set
		{
			conditionIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Value
	{
		get
		{
			return value_;
		}
		set
		{
			value_ = value;
		}
	}

	public static FsmConditionPassPush Create()
	{
		return new FsmConditionPassPush();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmConditionPassPush()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmConditionPassPush(FsmConditionPassPush other)
		: this()
	{
		fsmId_ = other.fsmId_;
		fromState_ = other.fromState_;
		toState_ = other.toState_;
		conditionIndex_ = other.conditionIndex_;
		value_ = other.value_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FsmConditionPassPush Clone()
	{
		return new FsmConditionPassPush(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FsmConditionPassPush);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FsmConditionPassPush other)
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
		if (FromState != other.FromState)
		{
			return false;
		}
		if (ToState != other.ToState)
		{
			return false;
		}
		if (ConditionIndex != other.ConditionIndex)
		{
			return false;
		}
		if (Value != other.Value)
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
		if (FromState != 0)
		{
			num ^= FromState.GetHashCode();
		}
		if (ToState != 0)
		{
			num ^= ToState.GetHashCode();
		}
		if (ConditionIndex != 0)
		{
			num ^= ConditionIndex.GetHashCode();
		}
		if (Value)
		{
			num ^= Value.GetHashCode();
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
		if (Value)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Value);
		}
		if (FromState != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(FromState);
		}
		if (FsmId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(FsmId);
		}
		if (ToState != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(ToState);
		}
		if (ConditionIndex != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(ConditionIndex);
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
		if (FromState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FromState);
		}
		if (ToState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ToState);
		}
		if (ConditionIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConditionIndex);
		}
		if (Value)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FsmConditionPassPush other)
	{
		if (other != null)
		{
			if (other.FsmId != 0)
			{
				FsmId = other.FsmId;
			}
			if (other.FromState != 0)
			{
				FromState = other.FromState;
			}
			if (other.ToState != 0)
			{
				ToState = other.ToState;
			}
			if (other.ConditionIndex != 0)
			{
				ConditionIndex = other.ConditionIndex;
			}
			if (other.Value)
			{
				Value = other.Value;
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
			case 16u:
				Value = input.ReadBool();
				break;
			case 96u:
				FromState = input.ReadInt32();
				break;
			case 104u:
				FsmId = input.ReadInt32();
				break;
			case 112u:
				ToState = input.ReadInt32();
				break;
			case 120u:
				ConditionIndex = input.ReadInt32();
				break;
			}
		}
	}
}
