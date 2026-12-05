using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PlaceItemOnBoardNotify)]
public sealed class PlaceItemOnBoardNotify : IMessage<PlaceItemOnBoardNotify>, IMessage, IEquatable<PlaceItemOnBoardNotify>, IDeepCloneable<PlaceItemOnBoardNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetBoardEntityIdFieldNumber = 6;

	private long targetBoardEntityId_;

	public const int PlacementEntityIdFieldNumber = 14;

	private long placementEntityId_;

	public const int ToPlaceFieldNumber = 15;

	private int toPlace_;

	public const int PosOnBoardFieldNumber = 5;

	private BoardGridPositionInfo posOnBoard_;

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

	public static PlaceItemOnBoardNotify Create()
	{
		return new PlaceItemOnBoardNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlaceItemOnBoardNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlaceItemOnBoardNotify(PlaceItemOnBoardNotify other)
		: this()
	{
		targetBoardEntityId_ = other.targetBoardEntityId_;
		placementEntityId_ = other.placementEntityId_;
		toPlace_ = other.toPlace_;
		posOnBoard_ = ((other.posOnBoard_ != null) ? other.posOnBoard_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PlaceItemOnBoardNotify Clone()
	{
		return new PlaceItemOnBoardNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PlaceItemOnBoardNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PlaceItemOnBoardNotify other)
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
		if (posOnBoard_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)PosOnBoard);
		}
		if (TargetBoardEntityId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(TargetBoardEntityId);
		}
		if (PlacementEntityId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(PlacementEntityId);
		}
		if (ToPlace != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(ToPlace);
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
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PlaceItemOnBoardNotify other)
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
			case 42u:
				if (posOnBoard_ == null)
				{
					PosOnBoard = new BoardGridPositionInfo();
				}
				input.ReadMessage((IMessage)(object)PosOnBoard);
				break;
			case 48u:
				TargetBoardEntityId = input.ReadInt64();
				break;
			case 112u:
				PlacementEntityId = input.ReadInt64();
				break;
			case 120u:
				ToPlace = input.ReadInt32();
				break;
			}
		}
	}
}
