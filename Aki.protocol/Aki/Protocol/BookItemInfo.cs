using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BookItemInfo : IMessage<BookItemInfo>, IMessage, IEquatable<BookItemInfo>, IDeepCloneable<BookItemInfo>, IBufferMessage
{
	private static readonly MessageParser<BookItemInfo> _parser = new MessageParser<BookItemInfo>((Func<BookItemInfo>)(() => new BookItemInfo()));

	private UnknownFieldSet _unknownFields;

	public const int BookItemIdFieldNumber = 1;

	private int bookItemId_;

	public const int BookItemStateFieldNumber = 2;

	private BookItemState bookItemState_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BookItemInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int BookItemId
	{
		get
		{
			return bookItemId_;
		}
		set
		{
			bookItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BookItemState BookItemState
	{
		get
		{
			return bookItemState_;
		}
		set
		{
			bookItemState_ = value;
		}
	}

	public static BookItemInfo Create()
	{
		return new BookItemInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BookItemInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BookItemInfo(BookItemInfo other)
		: this()
	{
		bookItemId_ = other.bookItemId_;
		bookItemState_ = other.bookItemState_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BookItemInfo Clone()
	{
		return new BookItemInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BookItemInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BookItemInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BookItemId != other.BookItemId)
		{
			return false;
		}
		if (BookItemState != other.BookItemState)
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
		if (BookItemId != 0)
		{
			num ^= BookItemId.GetHashCode();
		}
		if (BookItemState != BookItemState.BookItemLock)
		{
			num ^= BookItemState.GetHashCode();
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
		if (BookItemId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(BookItemId);
		}
		if (BookItemState != BookItemState.BookItemLock)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)BookItemState);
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
		if (BookItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(BookItemId);
		}
		if (BookItemState != BookItemState.BookItemLock)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BookItemState);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BookItemInfo other)
	{
		if (other != null)
		{
			if (other.BookItemId != 0)
			{
				BookItemId = other.BookItemId;
			}
			if (other.BookItemState != BookItemState.BookItemLock)
			{
				BookItemState = other.BookItemState;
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
			case 8u:
				BookItemId = input.ReadInt32();
				break;
			case 16u:
				BookItemState = (BookItemState)input.ReadEnum();
				break;
			}
		}
	}
}
