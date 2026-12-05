using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.QuestTreeInfoNotify)]
public sealed class QuestTreeInfoNotify : IMessage<QuestTreeInfoNotify>, IMessage, IEquatable<QuestTreeInfoNotify>, IDeepCloneable<QuestTreeInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int UnlockChapterIdsFieldNumber = 12;

	private static readonly FieldCodec<int> _repeated_unlockChapterIds_codec = FieldCodec.ForInt32(98u);

	private readonly RepeatedField<int> unlockChapterIds_ = new RepeatedField<int>();

	public const int UnlockChapterNodeIdsFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_unlockChapterNodeIds_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> unlockChapterNodeIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockChapterIds => unlockChapterIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockChapterNodeIds => unlockChapterNodeIds_;

	public static QuestTreeInfoNotify Create()
	{
		return new QuestTreeInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestTreeInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestTreeInfoNotify(QuestTreeInfoNotify other)
		: this()
	{
		unlockChapterIds_ = other.unlockChapterIds_.Clone();
		unlockChapterNodeIds_ = other.unlockChapterNodeIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public QuestTreeInfoNotify Clone()
	{
		return new QuestTreeInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as QuestTreeInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(QuestTreeInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!unlockChapterIds_.Equals(other.unlockChapterIds_))
		{
			return false;
		}
		if (!unlockChapterNodeIds_.Equals(other.unlockChapterNodeIds_))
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
		num ^= ((object)unlockChapterIds_).GetHashCode();
		num ^= ((object)unlockChapterNodeIds_).GetHashCode();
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
		unlockChapterNodeIds_.WriteTo(ref output, _repeated_unlockChapterNodeIds_codec);
		unlockChapterIds_.WriteTo(ref output, _repeated_unlockChapterIds_codec);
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
		num += unlockChapterIds_.CalculateSize(_repeated_unlockChapterIds_codec);
		num += unlockChapterNodeIds_.CalculateSize(_repeated_unlockChapterNodeIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(QuestTreeInfoNotify other)
	{
		if (other != null)
		{
			unlockChapterIds_.Add((IEnumerable<int>)other.unlockChapterIds_);
			unlockChapterNodeIds_.Add((IEnumerable<int>)other.unlockChapterNodeIds_);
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
			case 80u:
			case 82u:
				unlockChapterNodeIds_.AddEntriesFrom(ref input, _repeated_unlockChapterNodeIds_codec);
				break;
			case 96u:
			case 98u:
				unlockChapterIds_.AddEntriesFrom(ref input, _repeated_unlockChapterIds_codec);
				break;
			}
		}
	}
}
