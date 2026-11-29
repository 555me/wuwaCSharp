using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RbItemComponentPb : IMessage<RbItemComponentPb>, IMessage, IEquatable<RbItemComponentPb>, IDeepCloneable<RbItemComponentPb>, IBufferMessage
{
	public enum TypeOneofCase
	{
		None = 0,
		BreakableObstacleType = 3,
		RbLaserEmitterType = 4
	}

	private UnknownFieldSet _unknownFields;

	public const int GamePlayIncIdFieldNumber = 1;

	private int gamePlayIncId_;

	public const int OccupiedCellPositionsFieldNumber = 2;

	private static readonly FieldCodec<RbGridPosition> _repeated_occupiedCellPositions_codec = FieldCodec.ForMessage<RbGridPosition>(18u, RbGridPosition.Parser);

	private readonly RepeatedField<RbGridPosition> occupiedCellPositions_ = new RepeatedField<RbGridPosition>();

	public const int BreakableObstacleTypeFieldNumber = 3;

	public const int RbLaserEmitterTypeFieldNumber = 4;

	private object type_;

	private TypeOneofCase typeCase_;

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
	public RepeatedField<RbGridPosition> OccupiedCellPositions => occupiedCellPositions_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBreakableObstaclePbType BreakableObstacleType
	{
		get
		{
			if (typeCase_ != TypeOneofCase.BreakableObstacleType)
			{
				return null;
			}
			return (RbBreakableObstaclePbType)type_;
		}
		set
		{
			type_ = value;
			typeCase_ = ((value != null) ? TypeOneofCase.BreakableObstacleType : TypeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbLaserEmitterPbType RbLaserEmitterType
	{
		get
		{
			if (typeCase_ != TypeOneofCase.RbLaserEmitterType)
			{
				return null;
			}
			return (RbLaserEmitterPbType)type_;
		}
		set
		{
			type_ = value;
			typeCase_ = ((value != null) ? TypeOneofCase.RbLaserEmitterType : TypeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TypeOneofCase TypeCase => typeCase_;

	public static RbItemComponentPb Create()
	{
		return new RbItemComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbItemComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbItemComponentPb(RbItemComponentPb other)
		: this()
	{
		gamePlayIncId_ = other.gamePlayIncId_;
		occupiedCellPositions_ = other.occupiedCellPositions_.Clone();
		switch (other.TypeCase)
		{
		case TypeOneofCase.BreakableObstacleType:
			BreakableObstacleType = other.BreakableObstacleType.Clone();
			break;
		case TypeOneofCase.RbLaserEmitterType:
			RbLaserEmitterType = other.RbLaserEmitterType.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbItemComponentPb Clone()
	{
		return new RbItemComponentPb(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearType()
	{
		typeCase_ = TypeOneofCase.None;
		type_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RbItemComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RbItemComponentPb other)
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
		if (!occupiedCellPositions_.Equals(other.occupiedCellPositions_))
		{
			return false;
		}
		if (!object.Equals(BreakableObstacleType, other.BreakableObstacleType))
		{
			return false;
		}
		if (!object.Equals(RbLaserEmitterType, other.RbLaserEmitterType))
		{
			return false;
		}
		if (TypeCase != other.TypeCase)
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
		num ^= ((object)occupiedCellPositions_).GetHashCode();
		if (typeCase_ == TypeOneofCase.BreakableObstacleType)
		{
			num ^= BreakableObstacleType.GetHashCode();
		}
		if (typeCase_ == TypeOneofCase.RbLaserEmitterType)
		{
			num ^= RbLaserEmitterType.GetHashCode();
		}
		num ^= (int)typeCase_;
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
		occupiedCellPositions_.WriteTo(ref output, _repeated_occupiedCellPositions_codec);
		if (typeCase_ == TypeOneofCase.BreakableObstacleType)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)BreakableObstacleType);
		}
		if (typeCase_ == TypeOneofCase.RbLaserEmitterType)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)RbLaserEmitterType);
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
		if (GamePlayIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GamePlayIncId);
		}
		num += occupiedCellPositions_.CalculateSize(_repeated_occupiedCellPositions_codec);
		if (typeCase_ == TypeOneofCase.BreakableObstacleType)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BreakableObstacleType);
		}
		if (typeCase_ == TypeOneofCase.RbLaserEmitterType)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RbLaserEmitterType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RbItemComponentPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.GamePlayIncId != 0)
		{
			GamePlayIncId = other.GamePlayIncId;
		}
		occupiedCellPositions_.Add((IEnumerable<RbGridPosition>)other.occupiedCellPositions_);
		switch (other.TypeCase)
		{
		case TypeOneofCase.BreakableObstacleType:
			if (BreakableObstacleType == null)
			{
				BreakableObstacleType = new RbBreakableObstaclePbType();
			}
			BreakableObstacleType.MergeFrom(other.BreakableObstacleType);
			break;
		case TypeOneofCase.RbLaserEmitterType:
			if (RbLaserEmitterType == null)
			{
				RbLaserEmitterType = new RbLaserEmitterPbType();
			}
			RbLaserEmitterType.MergeFrom(other.RbLaserEmitterType);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 18u:
				occupiedCellPositions_.AddEntriesFrom(ref input, _repeated_occupiedCellPositions_codec);
				break;
			case 26u:
			{
				RbBreakableObstaclePbType rbBreakableObstaclePbType = new RbBreakableObstaclePbType();
				if (typeCase_ == TypeOneofCase.BreakableObstacleType)
				{
					rbBreakableObstaclePbType.MergeFrom(BreakableObstacleType);
				}
				input.ReadMessage((IMessage)(object)rbBreakableObstaclePbType);
				BreakableObstacleType = rbBreakableObstaclePbType;
				break;
			}
			case 34u:
			{
				RbLaserEmitterPbType rbLaserEmitterPbType = new RbLaserEmitterPbType();
				if (typeCase_ == TypeOneofCase.RbLaserEmitterType)
				{
					rbLaserEmitterPbType.MergeFrom(RbLaserEmitterType);
				}
				input.ReadMessage((IMessage)(object)rbLaserEmitterPbType);
				RbLaserEmitterType = rbLaserEmitterPbType;
				break;
			}
			}
		}
	}
}
