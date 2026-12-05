using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoverRogueEventNotify)]
public sealed class RoverRogueEventNotify : IMessage<RoverRogueEventNotify>, IMessage, IEquatable<RoverRogueEventNotify>, IDeepCloneable<RoverRogueEventNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EventIncIdFieldNumber = 1;

	private int eventIncId_;

	public const int ChoiceListFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_choiceList_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> choiceList_ = new RepeatedField<int>();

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
	public RepeatedField<int> ChoiceList => choiceList_;

	public static RoverRogueEventNotify Create()
	{
		return new RoverRogueEventNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueEventNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueEventNotify(RoverRogueEventNotify other)
		: this()
	{
		eventIncId_ = other.eventIncId_;
		choiceList_ = other.choiceList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueEventNotify Clone()
	{
		return new RoverRogueEventNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueEventNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueEventNotify other)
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
		if (!choiceList_.Equals(other.choiceList_))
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
		num ^= ((object)choiceList_).GetHashCode();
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
		if (EventIncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(EventIncId);
		}
		choiceList_.WriteTo(ref output, _repeated_choiceList_codec);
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
		num += choiceList_.CalculateSize(_repeated_choiceList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueEventNotify other)
	{
		if (other != null)
		{
			if (other.EventIncId != 0)
			{
				EventIncId = other.EventIncId;
			}
			choiceList_.Add((IEnumerable<int>)other.choiceList_);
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
				EventIncId = input.ReadInt32();
				break;
			case 72u:
			case 74u:
				choiceList_.AddEntriesFrom(ref input, _repeated_choiceList_codec);
				break;
			}
		}
	}
}
