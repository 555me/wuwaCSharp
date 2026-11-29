using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BoardGridPositionInfo : IMessage<BoardGridPositionInfo>, IMessage, IEquatable<BoardGridPositionInfo>, IDeepCloneable<BoardGridPositionInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RowFieldNumber = 1;

	private int row_;

	public const int ColumnFieldNumber = 2;

	private int column_;

	public const int RotAngleFieldNumber = 3;

	private int rotAngle_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Row
	{
		get
		{
			return row_;
		}
		set
		{
			row_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Column
	{
		get
		{
			return column_;
		}
		set
		{
			column_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RotAngle
	{
		get
		{
			return rotAngle_;
		}
		set
		{
			rotAngle_ = value;
		}
	}

	public static BoardGridPositionInfo Create()
	{
		return new BoardGridPositionInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardGridPositionInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardGridPositionInfo(BoardGridPositionInfo other)
		: this()
	{
		row_ = other.row_;
		column_ = other.column_;
		rotAngle_ = other.rotAngle_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardGridPositionInfo Clone()
	{
		return new BoardGridPositionInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BoardGridPositionInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BoardGridPositionInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Row != other.Row)
		{
			return false;
		}
		if (Column != other.Column)
		{
			return false;
		}
		if (RotAngle != other.RotAngle)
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
		if (Row != 0)
		{
			num ^= Row.GetHashCode();
		}
		if (Column != 0)
		{
			num ^= Column.GetHashCode();
		}
		if (RotAngle != 0)
		{
			num ^= RotAngle.GetHashCode();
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
		if (Row != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Row);
		}
		if (Column != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Column);
		}
		if (RotAngle != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RotAngle);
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
		if (Row != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Row);
		}
		if (Column != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Column);
		}
		if (RotAngle != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RotAngle);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BoardGridPositionInfo other)
	{
		if (other != null)
		{
			if (other.Row != 0)
			{
				Row = other.Row;
			}
			if (other.Column != 0)
			{
				Column = other.Column;
			}
			if (other.RotAngle != 0)
			{
				RotAngle = other.RotAngle;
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
				Row = input.ReadInt32();
				break;
			case 16u:
				Column = input.ReadInt32();
				break;
			case 24u:
				RotAngle = input.ReadInt32();
				break;
			}
		}
	}
}
