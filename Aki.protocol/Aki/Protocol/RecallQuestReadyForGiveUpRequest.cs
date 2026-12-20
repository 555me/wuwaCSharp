using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RecallQuestReadyForGiveUpRequest)]
public sealed class RecallQuestReadyForGiveUpRequest : IMessage<RecallQuestReadyForGiveUpRequest>, IMessage, IEquatable<RecallQuestReadyForGiveUpRequest>, IDeepCloneable<RecallQuestReadyForGiveUpRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RecallQuestIdFieldNumber = 12;

	private int recallQuestId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RecallQuestId
	{
		get
		{
			return recallQuestId_;
		}
		set
		{
			recallQuestId_ = value;
		}
	}

	public static RecallQuestReadyForGiveUpRequest Create()
	{
		return new RecallQuestReadyForGiveUpRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestReadyForGiveUpRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestReadyForGiveUpRequest(RecallQuestReadyForGiveUpRequest other)
		: this()
	{
		recallQuestId_ = other.recallQuestId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestReadyForGiveUpRequest Clone()
	{
		return new RecallQuestReadyForGiveUpRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RecallQuestReadyForGiveUpRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RecallQuestReadyForGiveUpRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RecallQuestId != other.RecallQuestId)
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
		if (RecallQuestId != 0)
		{
			num ^= RecallQuestId.GetHashCode();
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
		if (RecallQuestId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(RecallQuestId);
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
		if (RecallQuestId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RecallQuestId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RecallQuestReadyForGiveUpRequest other)
	{
		if (other != null)
		{
			if (other.RecallQuestId != 0)
			{
				RecallQuestId = other.RecallQuestId;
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
			if (num != 96)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				RecallQuestId = input.ReadInt32();
			}
		}
	}
}
