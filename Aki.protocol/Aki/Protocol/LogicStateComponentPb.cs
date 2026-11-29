using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LogicStateComponentPb : IMessage<LogicStateComponentPb>, IMessage, IEquatable<LogicStateComponentPb>, IDeepCloneable<LogicStateComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PositionStateFieldNumber = 1;

	private int positionState_;

	public const int MoveStateFieldNumber = 2;

	private int moveState_;

	public const int DirectionStateFieldNumber = 3;

	private int directionState_;

	public const int PositionSubStateFieldNumber = 4;

	private int positionSubState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PositionState
	{
		get
		{
			return positionState_;
		}
		set
		{
			positionState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MoveState
	{
		get
		{
			return moveState_;
		}
		set
		{
			moveState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DirectionState
	{
		get
		{
			return directionState_;
		}
		set
		{
			directionState_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PositionSubState
	{
		get
		{
			return positionSubState_;
		}
		set
		{
			positionSubState_ = value;
		}
	}

	public static LogicStateComponentPb Create()
	{
		return new LogicStateComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LogicStateComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LogicStateComponentPb(LogicStateComponentPb other)
		: this()
	{
		positionState_ = other.positionState_;
		moveState_ = other.moveState_;
		directionState_ = other.directionState_;
		positionSubState_ = other.positionSubState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LogicStateComponentPb Clone()
	{
		return new LogicStateComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LogicStateComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LogicStateComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PositionState != other.PositionState)
		{
			return false;
		}
		if (MoveState != other.MoveState)
		{
			return false;
		}
		if (DirectionState != other.DirectionState)
		{
			return false;
		}
		if (PositionSubState != other.PositionSubState)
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
		if (PositionState != 0)
		{
			num ^= PositionState.GetHashCode();
		}
		if (MoveState != 0)
		{
			num ^= MoveState.GetHashCode();
		}
		if (DirectionState != 0)
		{
			num ^= DirectionState.GetHashCode();
		}
		if (PositionSubState != 0)
		{
			num ^= PositionSubState.GetHashCode();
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
		if (PositionState != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PositionState);
		}
		if (MoveState != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MoveState);
		}
		if (DirectionState != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(DirectionState);
		}
		if (PositionSubState != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(PositionSubState);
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
		if (PositionState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PositionState);
		}
		if (MoveState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoveState);
		}
		if (DirectionState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DirectionState);
		}
		if (PositionSubState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PositionSubState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LogicStateComponentPb other)
	{
		if (other != null)
		{
			if (other.PositionState != 0)
			{
				PositionState = other.PositionState;
			}
			if (other.MoveState != 0)
			{
				MoveState = other.MoveState;
			}
			if (other.DirectionState != 0)
			{
				DirectionState = other.DirectionState;
			}
			if (other.PositionSubState != 0)
			{
				PositionSubState = other.PositionSubState;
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
				PositionState = input.ReadInt32();
				break;
			case 16u:
				MoveState = input.ReadInt32();
				break;
			case 24u:
				DirectionState = input.ReadInt32();
				break;
			case 32u:
				PositionSubState = input.ReadInt32();
				break;
			}
		}
	}
}
