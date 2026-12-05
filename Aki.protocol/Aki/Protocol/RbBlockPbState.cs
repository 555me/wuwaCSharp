using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RbBlockPbState : IMessage<RbBlockPbState>, IMessage, IEquatable<RbBlockPbState>, IDeepCloneable<RbBlockPbState>, IBufferMessage
{
	public enum StateOneofCase
	{
		None,
		MovingState,
		IdleState
	}

	private UnknownFieldSet _unknownFields;

	public const int MovingStateFieldNumber = 1;

	public const int IdleStateFieldNumber = 2;

	private object state_;

	private StateOneofCase stateCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockMovingPbState MovingState
	{
		get
		{
			if (stateCase_ != StateOneofCase.MovingState)
			{
				return null;
			}
			return (RbBlockMovingPbState)state_;
		}
		set
		{
			state_ = value;
			stateCase_ = ((value != null) ? StateOneofCase.MovingState : StateOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockIdlePbState IdleState
	{
		get
		{
			if (stateCase_ != StateOneofCase.IdleState)
			{
				return null;
			}
			return (RbBlockIdlePbState)state_;
		}
		set
		{
			state_ = value;
			stateCase_ = ((value != null) ? StateOneofCase.IdleState : StateOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public StateOneofCase StateCase => stateCase_;

	public static RbBlockPbState Create()
	{
		return new RbBlockPbState();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockPbState()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockPbState(RbBlockPbState other)
		: this()
	{
		switch (other.StateCase)
		{
		case StateOneofCase.MovingState:
			MovingState = other.MovingState.Clone();
			break;
		case StateOneofCase.IdleState:
			IdleState = other.IdleState.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockPbState Clone()
	{
		return new RbBlockPbState(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearState()
	{
		stateCase_ = StateOneofCase.None;
		state_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RbBlockPbState);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RbBlockPbState other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MovingState, other.MovingState))
		{
			return false;
		}
		if (!object.Equals(IdleState, other.IdleState))
		{
			return false;
		}
		if (StateCase != other.StateCase)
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
		if (stateCase_ == StateOneofCase.MovingState)
		{
			num ^= MovingState.GetHashCode();
		}
		if (stateCase_ == StateOneofCase.IdleState)
		{
			num ^= IdleState.GetHashCode();
		}
		num ^= (int)stateCase_;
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
		if (stateCase_ == StateOneofCase.MovingState)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)MovingState);
		}
		if (stateCase_ == StateOneofCase.IdleState)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)IdleState);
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
		if (stateCase_ == StateOneofCase.MovingState)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MovingState);
		}
		if (stateCase_ == StateOneofCase.IdleState)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)IdleState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RbBlockPbState other)
	{
		if (other == null)
		{
			return;
		}
		switch (other.StateCase)
		{
		case StateOneofCase.MovingState:
			if (MovingState == null)
			{
				MovingState = new RbBlockMovingPbState();
			}
			MovingState.MergeFrom(other.MovingState);
			break;
		case StateOneofCase.IdleState:
			if (IdleState == null)
			{
				IdleState = new RbBlockIdlePbState();
			}
			IdleState.MergeFrom(other.IdleState);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 10u:
			{
				RbBlockMovingPbState rbBlockMovingPbState = new RbBlockMovingPbState();
				if (stateCase_ == StateOneofCase.MovingState)
				{
					rbBlockMovingPbState.MergeFrom(MovingState);
				}
				input.ReadMessage((IMessage)(object)rbBlockMovingPbState);
				MovingState = rbBlockMovingPbState;
				break;
			}
			case 18u:
			{
				RbBlockIdlePbState rbBlockIdlePbState = new RbBlockIdlePbState();
				if (stateCase_ == StateOneofCase.IdleState)
				{
					rbBlockIdlePbState.MergeFrom(IdleState);
				}
				input.ReadMessage((IMessage)(object)rbBlockIdlePbState);
				IdleState = rbBlockIdlePbState;
				break;
			}
			}
		}
	}
}
