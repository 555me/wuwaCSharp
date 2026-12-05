using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RecallQuestFinishActionEndRequest)]
public sealed class RecallQuestFinishActionEndRequest : IMessage<RecallQuestFinishActionEndRequest>, IMessage, IEquatable<RecallQuestFinishActionEndRequest>, IDeepCloneable<RecallQuestFinishActionEndRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RecallQuestIdFieldNumber = 13;

	private static readonly FieldCodec<int> _repeated_recallQuestId_codec = FieldCodec.ForInt32(106u);

	private readonly RepeatedField<int> recallQuestId_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RecallQuestId => recallQuestId_;

	public static RecallQuestFinishActionEndRequest Create()
	{
		return new RecallQuestFinishActionEndRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestFinishActionEndRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestFinishActionEndRequest(RecallQuestFinishActionEndRequest other)
		: this()
	{
		recallQuestId_ = other.recallQuestId_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallQuestFinishActionEndRequest Clone()
	{
		return new RecallQuestFinishActionEndRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RecallQuestFinishActionEndRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RecallQuestFinishActionEndRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!recallQuestId_.Equals(other.recallQuestId_))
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
		num ^= ((object)recallQuestId_).GetHashCode();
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
		recallQuestId_.WriteTo(ref output, _repeated_recallQuestId_codec);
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
		num += recallQuestId_.CalculateSize(_repeated_recallQuestId_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RecallQuestFinishActionEndRequest other)
	{
		if (other != null)
		{
			recallQuestId_.Add((IEnumerable<int>)other.recallQuestId_);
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
			if (num != 104 && num != 106)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				recallQuestId_.AddEntriesFrom(ref input, _repeated_recallQuestId_codec);
			}
		}
	}
}
