using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OneBrochureInfo : IMessage<OneBrochureInfo>, IMessage, IEquatable<OneBrochureInfo>, IDeepCloneable<OneBrochureInfo>, IBufferMessage
{
	private static readonly MessageParser<OneBrochureInfo> _parser = new MessageParser<OneBrochureInfo>((Func<OneBrochureInfo>)(() => new OneBrochureInfo()));

	private UnknownFieldSet _unknownFields;

	public const int BrochureIdFieldNumber = 1;

	private int brochureId_;

	public const int BookItemInfosFieldNumber = 2;

	private static readonly FieldCodec<BookItemInfo> _repeated_bookItemInfos_codec = FieldCodec.ForMessage<BookItemInfo>(18u, BookItemInfo.Parser);

	private readonly RepeatedField<BookItemInfo> bookItemInfos_ = new RepeatedField<BookItemInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OneBrochureInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BrochureId
	{
		get
		{
			return brochureId_;
		}
		set
		{
			brochureId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BookItemInfo> BookItemInfos => bookItemInfos_;

	public static OneBrochureInfo Create()
	{
		return new OneBrochureInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneBrochureInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneBrochureInfo(OneBrochureInfo other)
		: this()
	{
		brochureId_ = other.brochureId_;
		bookItemInfos_ = other.bookItemInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneBrochureInfo Clone()
	{
		return new OneBrochureInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OneBrochureInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OneBrochureInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BrochureId != other.BrochureId)
		{
			return false;
		}
		if (!bookItemInfos_.Equals(other.bookItemInfos_))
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
		if (BrochureId != 0)
		{
			num ^= BrochureId.GetHashCode();
		}
		num ^= ((object)bookItemInfos_).GetHashCode();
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
		if (BrochureId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BrochureId);
		}
		bookItemInfos_.WriteTo(ref output, _repeated_bookItemInfos_codec);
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
		if (BrochureId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BrochureId);
		}
		num += bookItemInfos_.CalculateSize(_repeated_bookItemInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OneBrochureInfo other)
	{
		if (other != null)
		{
			if (other.BrochureId != 0)
			{
				BrochureId = other.BrochureId;
			}
			bookItemInfos_.Add((IEnumerable<BookItemInfo>)other.bookItemInfos_);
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
				BrochureId = input.ReadInt32();
				break;
			case 18u:
				bookItemInfos_.AddEntriesFrom(ref input, _repeated_bookItemInfos_codec);
				break;
			}
		}
	}
}
