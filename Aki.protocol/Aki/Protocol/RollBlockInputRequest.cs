using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RollBlockInputRequest)]
public sealed class RollBlockInputRequest : IMessage<RollBlockInputRequest>, IMessage, IEquatable<RollBlockInputRequest>, IDeepCloneable<RollBlockInputRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int IncIdFieldNumber = 14;

	private int incId_;

	public const int InputFieldNumber = 3;

	private RbInput input_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncId
	{
		get
		{
			return incId_;
		}
		set
		{
			incId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbInput Input
	{
		get
		{
			return input_;
		}
		set
		{
			input_ = value;
		}
	}

	public static RollBlockInputRequest Create()
	{
		return new RollBlockInputRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockInputRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockInputRequest(RollBlockInputRequest other)
		: this()
	{
		incId_ = other.incId_;
		input_ = ((other.input_ != null) ? other.input_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RollBlockInputRequest Clone()
	{
		return new RollBlockInputRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RollBlockInputRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RollBlockInputRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncId != other.IncId)
		{
			return false;
		}
		if (!object.Equals(Input, other.Input))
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
		if (IncId != 0)
		{
			num ^= IncId.GetHashCode();
		}
		if (input_ != null)
		{
			num ^= Input.GetHashCode();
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
		if (input_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)Input);
		}
		if (IncId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(IncId);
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
		if (IncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncId);
		}
		if (input_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Input);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RollBlockInputRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IncId != 0)
		{
			IncId = other.IncId;
		}
		if (other.input_ != null)
		{
			if (input_ == null)
			{
				Input = new RbInput();
			}
			Input.MergeFrom(other.Input);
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
			case 26u:
				if (input_ == null)
				{
					Input = new RbInput();
				}
				input.ReadMessage((IMessage)(object)Input);
				break;
			case 112u:
				IncId = input.ReadInt32();
				break;
			}
		}
	}
}
