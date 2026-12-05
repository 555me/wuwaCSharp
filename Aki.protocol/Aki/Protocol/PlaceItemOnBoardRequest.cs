using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlaceItemOnBoardRequest)]
public sealed class PlaceItemOnBoardRequest : IMessage<PlaceItemOnBoardRequest>, IMessage, IEquatable<PlaceItemOnBoardRequest>, IDeepCloneable<PlaceItemOnBoardRequest>, IBufferMessage
{
	public enum PositionAndRotateSetOneofCase
	{
		None = 0,
		PosRot = 10
	}

	private UnknownFieldSet _unknownFields;

	public const int TargetBoardEntityIdFieldNumber = 1;

	private long targetBoardEntityId_;

	public const int PlacementEntityIdFieldNumber = 15;

	private long placementEntityId_;

	public const int ToPlaceFieldNumber = 12;

	private int toPlace_;

	public const int PosOnBoardFieldNumber = 13;

	private BoardGridPositionInfo posOnBoard_;

	public const int PosRotFieldNumber = 10;

	private object positionAndRotateSet_;

	private PositionAndRotateSetOneofCase positionAndRotateSetCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TargetBoardEntityId
	{
		get
		{
			return targetBoardEntityId_;
		}
		set
		{
			targetBoardEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PlacementEntityId
	{
		get
		{
			return placementEntityId_;
		}
		set
		{
			placementEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ToPlace
	{
		get
		{
			return toPlace_;
		}
		set
		{
			toPlace_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BoardGridPositionInfo PosOnBoard
	{
		get
		{
			return posOnBoard_;
		}
		set
		{
			posOnBoard_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PositionAndRotate PosRot
	{
		get
		{
			if (positionAndRotateSetCase_ != PositionAndRotateSetOneofCase.PosRot)
			{
				return null;
			}
			return (PositionAndRotate)positionAndRotateSet_;
		}
		set
		{
			positionAndRotateSet_ = value;
			positionAndRotateSetCase_ = ((value != null) ? PositionAndRotateSetOneofCase.PosRot : PositionAndRotateSetOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PositionAndRotateSetOneofCase PositionAndRotateSetCase => positionAndRotateSetCase_;

	public static PlaceItemOnBoardRequest Create()
	{
		return new PlaceItemOnBoardRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlaceItemOnBoardRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlaceItemOnBoardRequest(PlaceItemOnBoardRequest other)
		: this()
	{
		targetBoardEntityId_ = other.targetBoardEntityId_;
		placementEntityId_ = other.placementEntityId_;
		toPlace_ = other.toPlace_;
		posOnBoard_ = ((other.posOnBoard_ != null) ? other.posOnBoard_.Clone() : null);
		if (other.PositionAndRotateSetCase == PositionAndRotateSetOneofCase.PosRot)
		{
			PosRot = other.PosRot.Clone();
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlaceItemOnBoardRequest Clone()
	{
		return new PlaceItemOnBoardRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearPositionAndRotateSet()
	{
		positionAndRotateSetCase_ = PositionAndRotateSetOneofCase.None;
		positionAndRotateSet_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlaceItemOnBoardRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlaceItemOnBoardRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TargetBoardEntityId != other.TargetBoardEntityId)
		{
			return false;
		}
		if (PlacementEntityId != other.PlacementEntityId)
		{
			return false;
		}
		if (ToPlace != other.ToPlace)
		{
			return false;
		}
		if (!object.Equals(PosOnBoard, other.PosOnBoard))
		{
			return false;
		}
		if (!object.Equals(PosRot, other.PosRot))
		{
			return false;
		}
		if (PositionAndRotateSetCase != other.PositionAndRotateSetCase)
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
		if (TargetBoardEntityId != 0L)
		{
			num ^= TargetBoardEntityId.GetHashCode();
		}
		if (PlacementEntityId != 0L)
		{
			num ^= PlacementEntityId.GetHashCode();
		}
		if (ToPlace != 0)
		{
			num ^= ToPlace.GetHashCode();
		}
		if (posOnBoard_ != null)
		{
			num ^= PosOnBoard.GetHashCode();
		}
		if (positionAndRotateSetCase_ == PositionAndRotateSetOneofCase.PosRot)
		{
			num ^= PosRot.GetHashCode();
		}
		num ^= (int)positionAndRotateSetCase_;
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
		if (TargetBoardEntityId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(TargetBoardEntityId);
		}
		if (positionAndRotateSetCase_ == PositionAndRotateSetOneofCase.PosRot)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)PosRot);
		}
		if (ToPlace != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ToPlace);
		}
		if (posOnBoard_ != null)
		{
			output.WriteRawTag((byte)106);
			output.WriteMessage((IMessage)(object)PosOnBoard);
		}
		if (PlacementEntityId != 0L)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt64(PlacementEntityId);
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
		if (TargetBoardEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetBoardEntityId);
		}
		if (PlacementEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PlacementEntityId);
		}
		if (ToPlace != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ToPlace);
		}
		if (posOnBoard_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PosOnBoard);
		}
		if (positionAndRotateSetCase_ == PositionAndRotateSetOneofCase.PosRot)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PosRot);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlaceItemOnBoardRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.TargetBoardEntityId != 0L)
		{
			TargetBoardEntityId = other.TargetBoardEntityId;
		}
		if (other.PlacementEntityId != 0L)
		{
			PlacementEntityId = other.PlacementEntityId;
		}
		if (other.ToPlace != 0)
		{
			ToPlace = other.ToPlace;
		}
		if (other.posOnBoard_ != null)
		{
			if (posOnBoard_ == null)
			{
				PosOnBoard = new BoardGridPositionInfo();
			}
			PosOnBoard.MergeFrom(other.PosOnBoard);
		}
		if (other.PositionAndRotateSetCase == PositionAndRotateSetOneofCase.PosRot)
		{
			if (PosRot == null)
			{
				PosRot = new PositionAndRotate();
			}
			PosRot.MergeFrom(other.PosRot);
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
				TargetBoardEntityId = input.ReadInt64();
				break;
			case 82u:
			{
				PositionAndRotate positionAndRotate = new PositionAndRotate();
				if (positionAndRotateSetCase_ == PositionAndRotateSetOneofCase.PosRot)
				{
					positionAndRotate.MergeFrom(PosRot);
				}
				input.ReadMessage((IMessage)(object)positionAndRotate);
				PosRot = positionAndRotate;
				break;
			}
			case 96u:
				ToPlace = input.ReadInt32();
				break;
			case 106u:
				if (posOnBoard_ == null)
				{
					PosOnBoard = new BoardGridPositionInfo();
				}
				input.ReadMessage((IMessage)(object)PosOnBoard);
				break;
			case 120u:
				PlacementEntityId = input.ReadInt64();
				break;
			}
		}
	}
}
