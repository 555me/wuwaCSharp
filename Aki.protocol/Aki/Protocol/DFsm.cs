using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DFsm : IMessage<DFsm>, IMessage, IEquatable<DFsm>, IDeepCloneable<DFsm>, IBufferMessage
{
	private static readonly MessageParser<DFsm> _parser = new MessageParser<DFsm>((Func<DFsm>)(() => new DFsm()));

	private UnknownFieldSet _unknownFields;

	public const int FsmIdFieldNumber = 1;

	private int fsmId_;

	public const int CurrentStateFieldNumber = 2;

	private int currentState_;

	public const int FlagFieldNumber = 3;

	private EFsmStateFlag flag_;

	public const int StateElapseTimeFieldNumber = 6;

	private int stateElapseTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DFsm> Parser => _parser;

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
	public int CurrentState
	{
		get
		{
			return currentState_;
		}
		set
		{
			currentState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EFsmStateFlag Flag
	{
		get
		{
			return flag_;
		}
		set
		{
			flag_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int StateElapseTime
	{
		get
		{
			return stateElapseTime_;
		}
		set
		{
			stateElapseTime_ = value;
		}
	}

	public static DFsm Create()
	{
		return new DFsm();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFsm()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFsm(DFsm other)
		: this()
	{
		fsmId_ = other.fsmId_;
		currentState_ = other.currentState_;
		flag_ = other.flag_;
		stateElapseTime_ = other.stateElapseTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DFsm Clone()
	{
		return new DFsm(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DFsm);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DFsm other)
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
		if (CurrentState != other.CurrentState)
		{
			return false;
		}
		if (Flag != other.Flag)
		{
			return false;
		}
		if (StateElapseTime != other.StateElapseTime)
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
		if (CurrentState != 0)
		{
			num ^= CurrentState.GetHashCode();
		}
		if (Flag != EFsmStateFlag.Changed)
		{
			num ^= Flag.GetHashCode();
		}
		if (StateElapseTime != 0)
		{
			num ^= StateElapseTime.GetHashCode();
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
		if (CurrentState != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurrentState);
		}
		if (Flag != EFsmStateFlag.Changed)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)Flag);
		}
		if (StateElapseTime != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(StateElapseTime);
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
		if (CurrentState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentState);
		}
		if (Flag != EFsmStateFlag.Changed)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Flag);
		}
		if (StateElapseTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(StateElapseTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DFsm other)
	{
		if (other != null)
		{
			if (other.FsmId != 0)
			{
				FsmId = other.FsmId;
			}
			if (other.CurrentState != 0)
			{
				CurrentState = other.CurrentState;
			}
			if (other.Flag != EFsmStateFlag.Changed)
			{
				Flag = other.Flag;
			}
			if (other.StateElapseTime != 0)
			{
				StateElapseTime = other.StateElapseTime;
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
				CurrentState = input.ReadInt32();
				break;
			case 24u:
				Flag = (EFsmStateFlag)input.ReadEnum();
				break;
			case 48u:
				StateElapseTime = input.ReadInt32();
				break;
			}
		}
	}
}
