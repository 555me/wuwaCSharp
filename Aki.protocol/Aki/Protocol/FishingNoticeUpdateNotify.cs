using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.FishingNoticeUpdateNotify)]
public sealed class FishingNoticeUpdateNotify : IMessage<FishingNoticeUpdateNotify>, IMessage, IEquatable<FishingNoticeUpdateNotify>, IDeepCloneable<FishingNoticeUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int NoticeIdsFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_noticeIds_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> noticeIds_ = new RepeatedField<int>();

	public const int CompleteNoticeIdsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_completeNoticeIds_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> completeNoticeIds_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> NoticeIds => noticeIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> CompleteNoticeIds => completeNoticeIds_;

	public static FishingNoticeUpdateNotify Create()
	{
		return new FishingNoticeUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingNoticeUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingNoticeUpdateNotify(FishingNoticeUpdateNotify other)
		: this()
	{
		noticeIds_ = other.noticeIds_.Clone();
		completeNoticeIds_ = other.completeNoticeIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FishingNoticeUpdateNotify Clone()
	{
		return new FishingNoticeUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FishingNoticeUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FishingNoticeUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!noticeIds_.Equals(other.noticeIds_))
		{
			return false;
		}
		if (!completeNoticeIds_.Equals(other.completeNoticeIds_))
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
		num ^= ((object)noticeIds_).GetHashCode();
		num ^= ((object)completeNoticeIds_).GetHashCode();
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
		completeNoticeIds_.WriteTo(ref output, _repeated_completeNoticeIds_codec);
		noticeIds_.WriteTo(ref output, _repeated_noticeIds_codec);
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
		num += noticeIds_.CalculateSize(_repeated_noticeIds_codec);
		num += completeNoticeIds_.CalculateSize(_repeated_completeNoticeIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FishingNoticeUpdateNotify other)
	{
		if (other != null)
		{
			noticeIds_.Add((IEnumerable<int>)other.noticeIds_);
			completeNoticeIds_.Add((IEnumerable<int>)other.completeNoticeIds_);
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
				completeNoticeIds_.AddEntriesFrom(ref input, _repeated_completeNoticeIds_codec);
				break;
			case 72u:
			case 74u:
				noticeIds_.AddEntriesFrom(ref input, _repeated_noticeIds_codec);
				break;
			}
		}
	}
}
