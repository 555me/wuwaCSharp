using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RbFloorComponentPb : IMessage<RbFloorComponentPb>, IMessage, IEquatable<RbFloorComponentPb>, IDeepCloneable<RbFloorComponentPb>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GamePlayIncIdFieldNumber = 1;

	private int gamePlayIncId_;

	public const int TypeFieldNumber = 2;

	private int type_;

	public const int OccupiedCellPositionsFieldNumber = 3;

	private static readonly FieldCodec<RbGridPosition> _repeated_occupiedCellPositions_codec = FieldCodec.ForMessage<RbGridPosition>(26u, RbGridPosition.Parser);

	private readonly RepeatedField<RbGridPosition> occupiedCellPositions_ = new RepeatedField<RbGridPosition>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int GamePlayIncId
	{
		get
		{
			return gamePlayIncId_;
		}
		set
		{
			gamePlayIncId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RbGridPosition> OccupiedCellPositions => occupiedCellPositions_;

	public static RbFloorComponentPb Create()
	{
		return new RbFloorComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbFloorComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbFloorComponentPb(RbFloorComponentPb other)
		: this()
	{
		gamePlayIncId_ = other.gamePlayIncId_;
		type_ = other.type_;
		occupiedCellPositions_ = other.occupiedCellPositions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbFloorComponentPb Clone()
	{
		return new RbFloorComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RbFloorComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RbFloorComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GamePlayIncId != other.GamePlayIncId)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (!occupiedCellPositions_.Equals(other.occupiedCellPositions_))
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
		if (GamePlayIncId != 0)
		{
			num ^= GamePlayIncId.GetHashCode();
		}
		if (Type != 0)
		{
			num ^= Type.GetHashCode();
		}
		num ^= ((object)occupiedCellPositions_).GetHashCode();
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
		if (GamePlayIncId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(GamePlayIncId);
		}
		if (Type != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Type);
		}
		occupiedCellPositions_.WriteTo(ref output, _repeated_occupiedCellPositions_codec);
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
		if (GamePlayIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GamePlayIncId);
		}
		if (Type != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Type);
		}
		num += occupiedCellPositions_.CalculateSize(_repeated_occupiedCellPositions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RbFloorComponentPb other)
	{
		if (other != null)
		{
			if (other.GamePlayIncId != 0)
			{
				GamePlayIncId = other.GamePlayIncId;
			}
			if (other.Type != 0)
			{
				Type = other.Type;
			}
			occupiedCellPositions_.Add((IEnumerable<RbGridPosition>)other.occupiedCellPositions_);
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
				GamePlayIncId = input.ReadInt32();
				break;
			case 16u:
				Type = input.ReadInt32();
				break;
			case 26u:
				occupiedCellPositions_.AddEntriesFrom(ref input, _repeated_occupiedCellPositions_codec);
				break;
			}
		}
	}
}
