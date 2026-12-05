using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RbBlockComponentPb : IMessage<RbBlockComponentPb>, IMessage, IEquatable<RbBlockComponentPb>, IDeepCloneable<RbBlockComponentPb>, IBufferMessage
{
	public enum TypeOneofCase
	{
		None = 0,
		DefaultBlockType = 10,
		VisionBlockType = 11
	}

	private UnknownFieldSet _unknownFields;

	public const int CenterPositionFieldNumber = 1;

	private Vector centerPosition_;

	public const int SizeXFieldNumber = 2;

	private int sizeX_;

	public const int SizeYFieldNumber = 3;

	private int sizeY_;

	public const int SizeZFieldNumber = 4;

	private int sizeZ_;

	public const int ForwardFieldNumber = 5;

	private Vector forward_;

	public const int RightFieldNumber = 6;

	private Vector right_;

	public const int StateFieldNumber = 7;

	private RbBlockPbState state_;

	public const int GamePlayIncIdFieldNumber = 8;

	private int gamePlayIncId_;

	public const int OccupiedCellPositionsFieldNumber = 9;

	private static readonly FieldCodec<RbGridPosition> _repeated_occupiedCellPositions_codec = FieldCodec.ForMessage<RbGridPosition>(74u, RbGridPosition.Parser);

	private readonly RepeatedField<RbGridPosition> occupiedCellPositions_ = new RepeatedField<RbGridPosition>();

	public const int DefaultBlockTypeFieldNumber = 10;

	public const int VisionBlockTypeFieldNumber = 11;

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
	public Vector CenterPosition
	{
		get
		{
			return centerPosition_;
		}
		set
		{
			centerPosition_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SizeX
	{
		get
		{
			return sizeX_;
		}
		set
		{
			sizeX_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SizeY
	{
		get
		{
			return sizeY_;
		}
		set
		{
			sizeY_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SizeZ
	{
		get
		{
			return sizeZ_;
		}
		set
		{
			sizeZ_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Forward
	{
		get
		{
			return forward_;
		}
		set
		{
			forward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Vector Right
	{
		get
		{
			return right_;
		}
		set
		{
			right_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockPbState State
	{
		get
		{
			return state_;
		}
		set
		{
			state_ = value;
		}
	}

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
	public RbDefaultBlockPbType DefaultBlockType
	{
		get
		{
			if (typeCase_ != TypeOneofCase.DefaultBlockType)
			{
				return null;
			}
			return (RbDefaultBlockPbType)type_;
		}
		set
		{
			type_ = value;
			typeCase_ = ((value != null) ? TypeOneofCase.DefaultBlockType : TypeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbVisionBlockPbType VisionBlockType
	{
		get
		{
			if (typeCase_ != TypeOneofCase.VisionBlockType)
			{
				return null;
			}
			return (RbVisionBlockPbType)type_;
		}
		set
		{
			type_ = value;
			typeCase_ = ((value != null) ? TypeOneofCase.VisionBlockType : TypeOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TypeOneofCase TypeCase => typeCase_;

	public static RbBlockComponentPb Create()
	{
		return new RbBlockComponentPb();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockComponentPb()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockComponentPb(RbBlockComponentPb other)
		: this()
	{
		centerPosition_ = ((other.centerPosition_ != null) ? other.centerPosition_.Clone() : null);
		sizeX_ = other.sizeX_;
		sizeY_ = other.sizeY_;
		sizeZ_ = other.sizeZ_;
		forward_ = ((other.forward_ != null) ? other.forward_.Clone() : null);
		right_ = ((other.right_ != null) ? other.right_.Clone() : null);
		state_ = ((other.state_ != null) ? other.state_.Clone() : null);
		gamePlayIncId_ = other.gamePlayIncId_;
		occupiedCellPositions_ = other.occupiedCellPositions_.Clone();
		switch (other.TypeCase)
		{
		case TypeOneofCase.DefaultBlockType:
			DefaultBlockType = other.DefaultBlockType.Clone();
			break;
		case TypeOneofCase.VisionBlockType:
			VisionBlockType = other.VisionBlockType.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RbBlockComponentPb Clone()
	{
		return new RbBlockComponentPb(this);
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
		return Equals(other as RbBlockComponentPb);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RbBlockComponentPb other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(CenterPosition, other.CenterPosition))
		{
			return false;
		}
		if (SizeX != other.SizeX)
		{
			return false;
		}
		if (SizeY != other.SizeY)
		{
			return false;
		}
		if (SizeZ != other.SizeZ)
		{
			return false;
		}
		if (!object.Equals(Forward, other.Forward))
		{
			return false;
		}
		if (!object.Equals(Right, other.Right))
		{
			return false;
		}
		if (!object.Equals(State, other.State))
		{
			return false;
		}
		if (GamePlayIncId != other.GamePlayIncId)
		{
			return false;
		}
		if (!occupiedCellPositions_.Equals(other.occupiedCellPositions_))
		{
			return false;
		}
		if (!object.Equals(DefaultBlockType, other.DefaultBlockType))
		{
			return false;
		}
		if (!object.Equals(VisionBlockType, other.VisionBlockType))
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
		if (centerPosition_ != null)
		{
			num ^= CenterPosition.GetHashCode();
		}
		if (SizeX != 0)
		{
			num ^= SizeX.GetHashCode();
		}
		if (SizeY != 0)
		{
			num ^= SizeY.GetHashCode();
		}
		if (SizeZ != 0)
		{
			num ^= SizeZ.GetHashCode();
		}
		if (forward_ != null)
		{
			num ^= Forward.GetHashCode();
		}
		if (right_ != null)
		{
			num ^= Right.GetHashCode();
		}
		if (state_ != null)
		{
			num ^= State.GetHashCode();
		}
		if (GamePlayIncId != 0)
		{
			num ^= GamePlayIncId.GetHashCode();
		}
		num ^= ((object)occupiedCellPositions_).GetHashCode();
		if (typeCase_ == TypeOneofCase.DefaultBlockType)
		{
			num ^= DefaultBlockType.GetHashCode();
		}
		if (typeCase_ == TypeOneofCase.VisionBlockType)
		{
			num ^= VisionBlockType.GetHashCode();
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
		if (centerPosition_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)CenterPosition);
		}
		if (SizeX != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SizeX);
		}
		if (SizeY != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SizeY);
		}
		if (SizeZ != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(SizeZ);
		}
		if (forward_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Forward);
		}
		if (right_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)Right);
		}
		if (state_ != null)
		{
			output.WriteRawTag((byte)58);
			output.WriteMessage((IMessage)(object)State);
		}
		if (GamePlayIncId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(GamePlayIncId);
		}
		occupiedCellPositions_.WriteTo(ref output, _repeated_occupiedCellPositions_codec);
		if (typeCase_ == TypeOneofCase.DefaultBlockType)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)DefaultBlockType);
		}
		if (typeCase_ == TypeOneofCase.VisionBlockType)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)VisionBlockType);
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
		if (centerPosition_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CenterPosition);
		}
		if (SizeX != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SizeX);
		}
		if (SizeY != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SizeY);
		}
		if (SizeZ != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SizeZ);
		}
		if (forward_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Forward);
		}
		if (right_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Right);
		}
		if (state_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)State);
		}
		if (GamePlayIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GamePlayIncId);
		}
		num += occupiedCellPositions_.CalculateSize(_repeated_occupiedCellPositions_codec);
		if (typeCase_ == TypeOneofCase.DefaultBlockType)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DefaultBlockType);
		}
		if (typeCase_ == TypeOneofCase.VisionBlockType)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)VisionBlockType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RbBlockComponentPb other)
	{
		if (other == null)
		{
			return;
		}
		if (other.centerPosition_ != null)
		{
			if (centerPosition_ == null)
			{
				CenterPosition = new Vector();
			}
			CenterPosition.MergeFrom(other.CenterPosition);
		}
		if (other.SizeX != 0)
		{
			SizeX = other.SizeX;
		}
		if (other.SizeY != 0)
		{
			SizeY = other.SizeY;
		}
		if (other.SizeZ != 0)
		{
			SizeZ = other.SizeZ;
		}
		if (other.forward_ != null)
		{
			if (forward_ == null)
			{
				Forward = new Vector();
			}
			Forward.MergeFrom(other.Forward);
		}
		if (other.right_ != null)
		{
			if (right_ == null)
			{
				Right = new Vector();
			}
			Right.MergeFrom(other.Right);
		}
		if (other.state_ != null)
		{
			if (state_ == null)
			{
				State = new RbBlockPbState();
			}
			State.MergeFrom(other.State);
		}
		if (other.GamePlayIncId != 0)
		{
			GamePlayIncId = other.GamePlayIncId;
		}
		occupiedCellPositions_.Add((IEnumerable<RbGridPosition>)other.occupiedCellPositions_);
		switch (other.TypeCase)
		{
		case TypeOneofCase.DefaultBlockType:
			if (DefaultBlockType == null)
			{
				DefaultBlockType = new RbDefaultBlockPbType();
			}
			DefaultBlockType.MergeFrom(other.DefaultBlockType);
			break;
		case TypeOneofCase.VisionBlockType:
			if (VisionBlockType == null)
			{
				VisionBlockType = new RbVisionBlockPbType();
			}
			VisionBlockType.MergeFrom(other.VisionBlockType);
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
			case 10u:
				if (centerPosition_ == null)
				{
					CenterPosition = new Vector();
				}
				input.ReadMessage((IMessage)(object)CenterPosition);
				break;
			case 16u:
				SizeX = input.ReadInt32();
				break;
			case 24u:
				SizeY = input.ReadInt32();
				break;
			case 32u:
				SizeZ = input.ReadInt32();
				break;
			case 42u:
				if (forward_ == null)
				{
					Forward = new Vector();
				}
				input.ReadMessage((IMessage)(object)Forward);
				break;
			case 50u:
				if (right_ == null)
				{
					Right = new Vector();
				}
				input.ReadMessage((IMessage)(object)Right);
				break;
			case 58u:
				if (state_ == null)
				{
					State = new RbBlockPbState();
				}
				input.ReadMessage((IMessage)(object)State);
				break;
			case 64u:
				GamePlayIncId = input.ReadInt32();
				break;
			case 74u:
				occupiedCellPositions_.AddEntriesFrom(ref input, _repeated_occupiedCellPositions_codec);
				break;
			case 82u:
			{
				RbDefaultBlockPbType rbDefaultBlockPbType = new RbDefaultBlockPbType();
				if (typeCase_ == TypeOneofCase.DefaultBlockType)
				{
					rbDefaultBlockPbType.MergeFrom(DefaultBlockType);
				}
				input.ReadMessage((IMessage)(object)rbDefaultBlockPbType);
				DefaultBlockType = rbDefaultBlockPbType;
				break;
			}
			case 90u:
			{
				RbVisionBlockPbType rbVisionBlockPbType = new RbVisionBlockPbType();
				if (typeCase_ == TypeOneofCase.VisionBlockType)
				{
					rbVisionBlockPbType.MergeFrom(VisionBlockType);
				}
				input.ReadMessage((IMessage)(object)rbVisionBlockPbType);
				VisionBlockType = rbVisionBlockPbType;
				break;
			}
			}
		}
	}
}
