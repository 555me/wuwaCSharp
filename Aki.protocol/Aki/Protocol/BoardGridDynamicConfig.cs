using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BoardGridDynamicConfig : IMessage<BoardGridDynamicConfig>, IMessage, IEquatable<BoardGridDynamicConfig>, IDeepCloneable<BoardGridDynamicConfig>, IBufferMessage
{
	private static readonly MessageParser<BoardGridDynamicConfig> _parser = new MessageParser<BoardGridDynamicConfig>((Func<BoardGridDynamicConfig>)(() => new BoardGridDynamicConfig()));

	private UnknownFieldSet _unknownFields;

	public const int RowIndexFieldNumber = 1;

	private int rowIndex_;

	public const int ColumnIndexFieldNumber = 2;

	private int columnIndex_;

	public const int FlagsFieldNumber = 3;

	private long flags_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BoardGridDynamicConfig> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RowIndex
	{
		get
		{
			return rowIndex_;
		}
		set
		{
			rowIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ColumnIndex
	{
		get
		{
			return columnIndex_;
		}
		set
		{
			columnIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Flags
	{
		get
		{
			return flags_;
		}
		set
		{
			flags_ = value;
		}
	}

	public static BoardGridDynamicConfig Create()
	{
		return new BoardGridDynamicConfig();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardGridDynamicConfig()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardGridDynamicConfig(BoardGridDynamicConfig other)
		: this()
	{
		rowIndex_ = other.rowIndex_;
		columnIndex_ = other.columnIndex_;
		flags_ = other.flags_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardGridDynamicConfig Clone()
	{
		return new BoardGridDynamicConfig(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BoardGridDynamicConfig);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BoardGridDynamicConfig other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RowIndex != other.RowIndex)
		{
			return false;
		}
		if (ColumnIndex != other.ColumnIndex)
		{
			return false;
		}
		if (Flags != other.Flags)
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
		if (RowIndex != 0)
		{
			num ^= RowIndex.GetHashCode();
		}
		if (ColumnIndex != 0)
		{
			num ^= ColumnIndex.GetHashCode();
		}
		if (Flags != 0L)
		{
			num ^= Flags.GetHashCode();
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
		if (RowIndex != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteSInt32(RowIndex);
		}
		if (ColumnIndex != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteSInt32(ColumnIndex);
		}
		if (Flags != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteSInt64(Flags);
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
		if (RowIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(RowIndex);
		}
		if (ColumnIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(ColumnIndex);
		}
		if (Flags != 0L)
		{
			num += 1 + CodedOutputStream.ComputeSInt64Size(Flags);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BoardGridDynamicConfig other)
	{
		if (other != null)
		{
			if (other.RowIndex != 0)
			{
				RowIndex = other.RowIndex;
			}
			if (other.ColumnIndex != 0)
			{
				ColumnIndex = other.ColumnIndex;
			}
			if (other.Flags != 0L)
			{
				Flags = other.Flags;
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
				RowIndex = input.ReadSInt32();
				break;
			case 16u:
				ColumnIndex = input.ReadSInt32();
				break;
			case 24u:
				Flags = input.ReadSInt64();
				break;
			}
		}
	}
}
