using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.BoardCanMovePlacementNotify)]
public sealed class BoardCanMovePlacementNotify : IMessage<BoardCanMovePlacementNotify>, IMessage, IEquatable<BoardCanMovePlacementNotify>, IDeepCloneable<BoardCanMovePlacementNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BoardEntityIdFieldNumber = 15;

	private long boardEntityId_;

	public const int CanMoveFieldNumber = 13;

	private bool canMove_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BoardEntityId
	{
		get
		{
			return boardEntityId_;
		}
		set
		{
			boardEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanMove
	{
		get
		{
			return canMove_;
		}
		set
		{
			canMove_ = value;
		}
	}

	public static BoardCanMovePlacementNotify Create()
	{
		return new BoardCanMovePlacementNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardCanMovePlacementNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardCanMovePlacementNotify(BoardCanMovePlacementNotify other)
		: this()
	{
		boardEntityId_ = other.boardEntityId_;
		canMove_ = other.canMove_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardCanMovePlacementNotify Clone()
	{
		return new BoardCanMovePlacementNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BoardCanMovePlacementNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BoardCanMovePlacementNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BoardEntityId != other.BoardEntityId)
		{
			return false;
		}
		if (CanMove != other.CanMove)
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
		if (BoardEntityId != 0L)
		{
			num ^= BoardEntityId.GetHashCode();
		}
		if (CanMove)
		{
			num ^= CanMove.GetHashCode();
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
		if (CanMove)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(CanMove);
		}
		if (BoardEntityId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(BoardEntityId);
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
		if (BoardEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BoardEntityId);
		}
		if (CanMove)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BoardCanMovePlacementNotify other)
	{
		if (other != null)
		{
			if (other.BoardEntityId != 0L)
			{
				BoardEntityId = other.BoardEntityId;
			}
			if (other.CanMove)
			{
				CanMove = other.CanMove;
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
			case 104u:
				CanMove = input.ReadBool();
				break;
			case 120u:
				BoardEntityId = input.ReadInt64();
				break;
			}
		}
	}
}
