using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RenjuDataPb : IMessage<RenjuDataPb>, IMessage, IEquatable<RenjuDataPb>, IDeepCloneable<RenjuDataPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MoveCountFieldNumber = 1;

	private int moveCount_;

	public const int LastMoveEntityConfigIdFieldNumber = 2;

	private int lastMoveEntityConfigId_;

	public const int WinnerFieldNumber = 3;

	private int winner_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MoveCount
	{
		get
		{
			return moveCount_;
		}
		set
		{
			moveCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastMoveEntityConfigId
	{
		get
		{
			return lastMoveEntityConfigId_;
		}
		set
		{
			lastMoveEntityConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Winner
	{
		get
		{
			return winner_;
		}
		set
		{
			winner_ = value;
		}
	}

	public static RenjuDataPb Create()
	{
		return new RenjuDataPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenjuDataPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenjuDataPb(RenjuDataPb other)
		: this()
	{
		moveCount_ = other.moveCount_;
		lastMoveEntityConfigId_ = other.lastMoveEntityConfigId_;
		winner_ = other.winner_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RenjuDataPb Clone()
	{
		return new RenjuDataPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RenjuDataPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RenjuDataPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MoveCount != other.MoveCount)
		{
			return false;
		}
		if (LastMoveEntityConfigId != other.LastMoveEntityConfigId)
		{
			return false;
		}
		if (Winner != other.Winner)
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
		if (MoveCount != 0)
		{
			num ^= MoveCount.GetHashCode();
		}
		if (LastMoveEntityConfigId != 0)
		{
			num ^= LastMoveEntityConfigId.GetHashCode();
		}
		if (Winner != 0)
		{
			num ^= Winner.GetHashCode();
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
		if (MoveCount != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(MoveCount);
		}
		if (LastMoveEntityConfigId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(LastMoveEntityConfigId);
		}
		if (Winner != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(Winner);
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
		if (MoveCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoveCount);
		}
		if (LastMoveEntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastMoveEntityConfigId);
		}
		if (Winner != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Winner);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RenjuDataPb other)
	{
		if (other != null)
		{
			if (other.MoveCount != 0)
			{
				MoveCount = other.MoveCount;
			}
			if (other.LastMoveEntityConfigId != 0)
			{
				LastMoveEntityConfigId = other.LastMoveEntityConfigId;
			}
			if (other.Winner != 0)
			{
				Winner = other.Winner;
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
				MoveCount = input.ReadInt32();
				break;
			case 16u:
				LastMoveEntityConfigId = input.ReadInt32();
				break;
			case 24u:
				Winner = input.ReadInt32();
				break;
			}
		}
	}
}
