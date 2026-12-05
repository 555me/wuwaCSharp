using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ChangeStateNotify)]
public sealed class ChangeStateNotify : IMessage<ChangeStateNotify>, IMessage, IEquatable<ChangeStateNotify>, IDeepCloneable<ChangeStateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FsmIdFieldNumber = 12;

	private int fsmId_;

	public const int FromStateFieldNumber = 7;

	private int fromState_;

	public const int ToStateFieldNumber = 4;

	private int toState_;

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

	public static ChangeStateNotify Create()
	{
		return new ChangeStateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateNotify(ChangeStateNotify other)
		: this()
	{
		fsmId_ = other.fsmId_;
		fromState_ = other.fromState_;
		toState_ = other.toState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateNotify Clone()
	{
		return new ChangeStateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChangeStateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChangeStateNotify other)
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
		if (ToState != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ToState);
		}
		if (FromState != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(FromState);
		}
		if (FsmId != 0)
		{
			output.WriteRawTag((byte)96);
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
		if (FromState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FromState);
		}
		if (ToState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ToState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ChangeStateNotify other)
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
				ToState = input.ReadInt32();
				break;
			case 56u:
				FromState = input.ReadInt32();
				break;
			case 96u:
				FsmId = input.ReadInt32();
				break;
			}
		}
	}
}
