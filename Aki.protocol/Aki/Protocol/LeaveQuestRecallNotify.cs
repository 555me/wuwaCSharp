using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.LeaveQuestRecallNotify)]
public sealed class LeaveQuestRecallNotify : IMessage<LeaveQuestRecallNotify>, IMessage, IEquatable<LeaveQuestRecallNotify>, IDeepCloneable<LeaveQuestRecallNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DestroyRecallQuestIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_destroyRecallQuestIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> destroyRecallQuestIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DestroyRecallQuestIds => destroyRecallQuestIds_;

	public static LeaveQuestRecallNotify Create()
	{
		return new LeaveQuestRecallNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LeaveQuestRecallNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LeaveQuestRecallNotify(LeaveQuestRecallNotify other)
		: this()
	{
		destroyRecallQuestIds_ = other.destroyRecallQuestIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LeaveQuestRecallNotify Clone()
	{
		return new LeaveQuestRecallNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LeaveQuestRecallNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LeaveQuestRecallNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!destroyRecallQuestIds_.Equals(other.destroyRecallQuestIds_))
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
		num ^= ((object)destroyRecallQuestIds_).GetHashCode();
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
		destroyRecallQuestIds_.WriteTo(ref output, _repeated_destroyRecallQuestIds_codec);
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
		num += destroyRecallQuestIds_.CalculateSize(_repeated_destroyRecallQuestIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LeaveQuestRecallNotify other)
	{
		if (other != null)
		{
			destroyRecallQuestIds_.Add((IEnumerable<int>)other.destroyRecallQuestIds_);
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
			if (num != 32 && num != 34)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				destroyRecallQuestIds_.AddEntriesFrom(ref input, _repeated_destroyRecallQuestIds_codec);
			}
		}
	}
}
