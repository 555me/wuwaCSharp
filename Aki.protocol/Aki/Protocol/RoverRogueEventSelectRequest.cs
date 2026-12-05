using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoverRogueEventSelectRequest)]
public sealed class RoverRogueEventSelectRequest : IMessage<RoverRogueEventSelectRequest>, IMessage, IEquatable<RoverRogueEventSelectRequest>, IDeepCloneable<RoverRogueEventSelectRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EventIncIdFieldNumber = 10;

	private int eventIncId_;

	public const int ChoiceIdFieldNumber = 7;

	private int choiceId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EventIncId
	{
		get
		{
			return eventIncId_;
		}
		set
		{
			eventIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChoiceId
	{
		get
		{
			return choiceId_;
		}
		set
		{
			choiceId_ = value;
		}
	}

	public static RoverRogueEventSelectRequest Create()
	{
		return new RoverRogueEventSelectRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueEventSelectRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueEventSelectRequest(RoverRogueEventSelectRequest other)
		: this()
	{
		eventIncId_ = other.eventIncId_;
		choiceId_ = other.choiceId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueEventSelectRequest Clone()
	{
		return new RoverRogueEventSelectRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueEventSelectRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueEventSelectRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EventIncId != other.EventIncId)
		{
			return false;
		}
		if (ChoiceId != other.ChoiceId)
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
		if (EventIncId != 0)
		{
			num ^= EventIncId.GetHashCode();
		}
		if (ChoiceId != 0)
		{
			num ^= ChoiceId.GetHashCode();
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
		if (ChoiceId != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(ChoiceId);
		}
		if (EventIncId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(EventIncId);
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
		if (EventIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventIncId);
		}
		if (ChoiceId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChoiceId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueEventSelectRequest other)
	{
		if (other != null)
		{
			if (other.EventIncId != 0)
			{
				EventIncId = other.EventIncId;
			}
			if (other.ChoiceId != 0)
			{
				ChoiceId = other.ChoiceId;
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
			case 56u:
				ChoiceId = input.ReadInt32();
				break;
			case 80u:
				EventIncId = input.ReadInt32();
				break;
			}
		}
	}
}
