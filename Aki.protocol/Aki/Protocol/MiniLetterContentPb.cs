using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class MiniLetterContentPb : IMessage<MiniLetterContentPb>, IMessage, IEquatable<MiniLetterContentPb>, IDeepCloneable<MiniLetterContentPb>, IBufferMessage
{
	private static readonly MessageParser<MiniLetterContentPb> _parser = new MessageParser<MiniLetterContentPb>((Func<MiniLetterContentPb>)(() => new MiniLetterContentPb()));

	private UnknownFieldSet _unknownFields;

	public const int LetterIdFieldNumber = 1;

	private int letterId_;

	public const int ContentKeyFieldNumber = 2;

	private static readonly FieldCodec<string> _repeated_contentKey_codec = FieldCodec.ForString(18u);

	private readonly RepeatedField<string> contentKey_ = new RepeatedField<string>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MiniLetterContentPb> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LetterId
	{
		get
		{
			return letterId_;
		}
		set
		{
			letterId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<string> ContentKey => contentKey_;

	public static MiniLetterContentPb Create()
	{
		return new MiniLetterContentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MiniLetterContentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MiniLetterContentPb(MiniLetterContentPb other)
		: this()
	{
		letterId_ = other.letterId_;
		contentKey_ = other.contentKey_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MiniLetterContentPb Clone()
	{
		return new MiniLetterContentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MiniLetterContentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MiniLetterContentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LetterId != other.LetterId)
		{
			return false;
		}
		if (!contentKey_.Equals(other.contentKey_))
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
		if (LetterId != 0)
		{
			num ^= LetterId.GetHashCode();
		}
		num ^= ((object)contentKey_).GetHashCode();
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
		if (LetterId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LetterId);
		}
		contentKey_.WriteTo(ref output, _repeated_contentKey_codec);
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
		if (LetterId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LetterId);
		}
		num += contentKey_.CalculateSize(_repeated_contentKey_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MiniLetterContentPb other)
	{
		if (other != null)
		{
			if (other.LetterId != 0)
			{
				LetterId = other.LetterId;
			}
			contentKey_.Add((IEnumerable<string>)other.contentKey_);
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
				LetterId = input.ReadInt32();
				break;
			case 18u:
				contentKey_.AddEntriesFrom(ref input, _repeated_contentKey_codec);
				break;
			}
		}
	}
}
