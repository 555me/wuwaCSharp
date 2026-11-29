using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RbBlockMovingPbState : IMessage<RbBlockMovingPbState>, IMessage, IEquatable<RbBlockMovingPbState>, IDeepCloneable<RbBlockMovingPbState>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActionFieldNumber = 1;

	private RbBlockMovementPbAction action_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockMovementPbAction Action
	{
		get
		{
			return action_;
		}
		set
		{
			action_ = value;
		}
	}

	public static RbBlockMovingPbState Create()
	{
		return new RbBlockMovingPbState();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockMovingPbState()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockMovingPbState(RbBlockMovingPbState other)
		: this()
	{
		action_ = ((other.action_ != null) ? other.action_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockMovingPbState Clone()
	{
		return new RbBlockMovingPbState(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RbBlockMovingPbState);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RbBlockMovingPbState other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(Action, other.Action))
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
		if (action_ != null)
		{
			num ^= Action.GetHashCode();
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
		if (action_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)Action);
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
		if (action_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Action);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RbBlockMovingPbState other)
	{
		if (other == null)
		{
			return;
		}
		if (other.action_ != null)
		{
			if (action_ == null)
			{
				Action = new RbBlockMovementPbAction();
			}
			Action.MergeFrom(other.Action);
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
			if (num != 10)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (action_ == null)
			{
				Action = new RbBlockMovementPbAction();
			}
			input.ReadMessage((IMessage)(object)Action);
		}
	}
}
