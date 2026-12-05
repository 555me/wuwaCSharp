using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.ChangeStateConfirmResponse)]
public sealed class ChangeStateConfirmResponse : IMessage<ChangeStateConfirmResponse>, IMessage, IEquatable<ChangeStateConfirmResponse>, IDeepCloneable<ChangeStateConfirmResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int FsmIdFieldNumber = 2;

	private int fsmId_;

	public const int StateFieldNumber = 13;

	private int state_;

	public const int ErrorFieldNumber = 12;

	private DErrorResult error_;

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

	public static ChangeStateConfirmResponse Create()
	{
		return new ChangeStateConfirmResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateConfirmResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateConfirmResponse(ChangeStateConfirmResponse other)
		: this()
	{
		fsmId_ = other.fsmId_;
		state_ = other.state_;
		error_ = ((other.error_ != null) ? other.error_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ChangeStateConfirmResponse Clone()
	{
		return new ChangeStateConfirmResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ChangeStateConfirmResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ChangeStateConfirmResponse other)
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
		if (!object.Equals(Error, other.Error))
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
		if (error_ != null)
		{
			num ^= Error.GetHashCode();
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
			output.WriteRawTag((byte)16);
			output.WriteInt32(FsmId);
		}
		if (error_ != null)
		{
			output.WriteRawTag((byte)98);
			output.WriteMessage((IMessage)(object)Error);
		}
		if (State != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(State);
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
		if (error_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Error);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ChangeStateConfirmResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.FsmId != 0)
		{
			FsmId = other.FsmId;
		}
		if (other.State != 0)
		{
			State = other.State;
		}
		if (other.error_ != null)
		{
			if (error_ == null)
			{
				Error = new DErrorResult();
			}
			Error.MergeFrom(other.Error);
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
			case 16u:
				FsmId = input.ReadInt32();
				break;
			case 98u:
				if (error_ == null)
				{
					Error = new DErrorResult();
				}
				input.ReadMessage((IMessage)(object)Error);
				break;
			case 104u:
				State = input.ReadInt32();
				break;
			}
		}
	}
}
