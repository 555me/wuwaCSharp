using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BoardPb : IMessage<BoardPb>, IMessage, IEquatable<BoardPb>, IDeepCloneable<BoardPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OccupiedGridListFieldNumber = 1;

	private static readonly FieldCodec<OccupiedBoardGridInfo> _repeated_occupiedGridList_codec = FieldCodec.ForMessage<OccupiedBoardGridInfo>(10u, OccupiedBoardGridInfo.Parser);

	private readonly RepeatedField<OccupiedBoardGridInfo> occupiedGridList_ = new RepeatedField<OccupiedBoardGridInfo>();

	public const int DynamicGridConfigsFieldNumber = 2;

	private static readonly FieldCodec<BoardGridDynamicConfig> _repeated_dynamicGridConfigs_codec = FieldCodec.ForMessage<BoardGridDynamicConfig>(18u, BoardGridDynamicConfig.Parser);

	private readonly RepeatedField<BoardGridDynamicConfig> dynamicGridConfigs_ = new RepeatedField<BoardGridDynamicConfig>();

	public const int CanMoveFieldNumber = 3;

	private bool canMove_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OccupiedBoardGridInfo> OccupiedGridList => occupiedGridList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BoardGridDynamicConfig> DynamicGridConfigs => dynamicGridConfigs_;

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

	public static BoardPb Create()
	{
		return new BoardPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardPb(BoardPb other)
		: this()
	{
		occupiedGridList_ = other.occupiedGridList_.Clone();
		dynamicGridConfigs_ = other.dynamicGridConfigs_.Clone();
		canMove_ = other.canMove_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardPb Clone()
	{
		return new BoardPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BoardPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BoardPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!occupiedGridList_.Equals(other.occupiedGridList_))
		{
			return false;
		}
		if (!dynamicGridConfigs_.Equals(other.dynamicGridConfigs_))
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
		num ^= ((object)occupiedGridList_).GetHashCode();
		num ^= ((object)dynamicGridConfigs_).GetHashCode();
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
		occupiedGridList_.WriteTo(ref output, _repeated_occupiedGridList_codec);
		dynamicGridConfigs_.WriteTo(ref output, _repeated_dynamicGridConfigs_codec);
		if (CanMove)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(CanMove);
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
		num += occupiedGridList_.CalculateSize(_repeated_occupiedGridList_codec);
		num += dynamicGridConfigs_.CalculateSize(_repeated_dynamicGridConfigs_codec);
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
	public void MergeFrom(BoardPb other)
	{
		if (other != null)
		{
			occupiedGridList_.Add((IEnumerable<OccupiedBoardGridInfo>)other.occupiedGridList_);
			dynamicGridConfigs_.Add((IEnumerable<BoardGridDynamicConfig>)other.dynamicGridConfigs_);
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
			case 10u:
				occupiedGridList_.AddEntriesFrom(ref input, _repeated_occupiedGridList_codec);
				break;
			case 18u:
				dynamicGridConfigs_.AddEntriesFrom(ref input, _repeated_dynamicGridConfigs_codec);
				break;
			case 24u:
				CanMove = input.ReadBool();
				break;
			}
		}
	}
}
