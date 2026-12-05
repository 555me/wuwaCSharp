using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.CommitBoardSuccessNotify)]
public sealed class CommitBoardSuccessNotify : IMessage<CommitBoardSuccessNotify>, IMessage, IEquatable<CommitBoardSuccessNotify>, IDeepCloneable<CommitBoardSuccessNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BoardEntityIdFieldNumber = 8;

	private long boardEntityId_;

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

	public static CommitBoardSuccessNotify Create()
	{
		return new CommitBoardSuccessNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CommitBoardSuccessNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CommitBoardSuccessNotify(CommitBoardSuccessNotify other)
		: this()
	{
		boardEntityId_ = other.boardEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CommitBoardSuccessNotify Clone()
	{
		return new CommitBoardSuccessNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CommitBoardSuccessNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CommitBoardSuccessNotify other)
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
		if (BoardEntityId != 0L)
		{
			output.WriteRawTag((byte)64);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CommitBoardSuccessNotify other)
	{
		if (other != null)
		{
			if (other.BoardEntityId != 0L)
			{
				BoardEntityId = other.BoardEntityId;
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
			if (num != 64)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				BoardEntityId = input.ReadInt64();
			}
		}
	}
}
