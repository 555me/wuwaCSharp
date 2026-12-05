using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RecallInfoNotify)]
public sealed class RecallInfoNotify : IMessage<RecallInfoNotify>, IMessage, IEquatable<RecallInfoNotify>, IDeepCloneable<RecallInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RecallInfosFieldNumber = 11;

	private static readonly FieldCodec<RecallInfo> _repeated_recallInfos_codec = FieldCodec.ForMessage<RecallInfo>(90u, RecallInfo.Parser);

	private readonly RepeatedField<RecallInfo> recallInfos_ = new RepeatedField<RecallInfo>();

	public const int RecallIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_recallIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> recallIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RecallInfo> RecallInfos => recallInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RecallIds => recallIds_;

	public static RecallInfoNotify Create()
	{
		return new RecallInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallInfoNotify(RecallInfoNotify other)
		: this()
	{
		recallInfos_ = other.recallInfos_.Clone();
		recallIds_ = other.recallIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RecallInfoNotify Clone()
	{
		return new RecallInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RecallInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RecallInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!recallInfos_.Equals(other.recallInfos_))
		{
			return false;
		}
		if (!recallIds_.Equals(other.recallIds_))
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
		num ^= ((object)recallInfos_).GetHashCode();
		num ^= ((object)recallIds_).GetHashCode();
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
		recallIds_.WriteTo(ref output, _repeated_recallIds_codec);
		recallInfos_.WriteTo(ref output, _repeated_recallInfos_codec);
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
		num += recallInfos_.CalculateSize(_repeated_recallInfos_codec);
		num += recallIds_.CalculateSize(_repeated_recallIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RecallInfoNotify other)
	{
		if (other != null)
		{
			recallInfos_.Add((IEnumerable<RecallInfo>)other.recallInfos_);
			recallIds_.Add((IEnumerable<int>)other.recallIds_);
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
			case 58u:
				recallIds_.AddEntriesFrom(ref input, _repeated_recallIds_codec);
				break;
			case 90u:
				recallInfos_.AddEntriesFrom(ref input, _repeated_recallInfos_codec);
				break;
			}
		}
	}
}
