using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ChangeStateResponse)]
public sealed class ChangeStateResponse : IMessage<ChangeStateResponse>, IMessage, IEquatable<ChangeStateResponse>, IDeepCloneable<ChangeStateResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FsmIdFieldNumber = 14;

	private int fsmId_;

	public const int ErrorFieldNumber = 2;

	private DErrorResult error_;

	public const int CurrentStateFieldNumber = 8;

	private int currentState_;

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
	public DErrorResult Error
	{
		get
		{
			return error_;
		}
		set
		{
			error_ = value;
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

	public static ChangeStateResponse Create()
	{
		return new ChangeStateResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateResponse(ChangeStateResponse other)
		: this()
	{
		fsmId_ = other.fsmId_;
		error_ = ((other.error_ != null) ? other.error_.Clone() : null);
		currentState_ = other.currentState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateResponse Clone()
	{
		return new ChangeStateResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChangeStateResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChangeStateResponse other)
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
		if (!object.Equals(Error, other.Error))
		{
			return false;
		}
		if (CurrentState != other.CurrentState)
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
		if (error_ != null)
		{
			num ^= Error.GetHashCode();
		}
		if (CurrentState != 0)
		{
			num ^= CurrentState.GetHashCode();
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
		if (error_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)Error);
		}
		if (CurrentState != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(CurrentState);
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
		if (error_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Error);
		}
		if (CurrentState != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurrentState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ChangeStateResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.FsmId != 0)
		{
			FsmId = other.FsmId;
		}
		if (other.error_ != null)
		{
			if (error_ == null)
			{
				Error = new DErrorResult();
			}
			Error.MergeFrom(other.Error);
		}
		if (other.CurrentState != 0)
		{
			CurrentState = other.CurrentState;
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
			case 18u:
				if (error_ == null)
				{
					Error = new DErrorResult();
				}
				input.ReadMessage((IMessage)(object)Error);
				break;
			case 64u:
				CurrentState = input.ReadInt32();
				break;
			case 112u:
				FsmId = input.ReadInt32();
				break;
			}
		}
	}
}
