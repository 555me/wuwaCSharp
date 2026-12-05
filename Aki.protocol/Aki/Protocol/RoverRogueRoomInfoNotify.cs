using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoverRogueRoomInfoNotify)]
public sealed class RoverRogueRoomInfoNotify : IMessage<RoverRogueRoomInfoNotify>, IMessage, IEquatable<RoverRogueRoomInfoNotify>, IDeepCloneable<RoverRogueRoomInfoNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurLayerFieldNumber = 15;

	private int curLayer_;

	public const int MaxLayerFieldNumber = 8;

	private int maxLayer_;

	public const int RoomTypeIdFieldNumber = 13;

	private int roomTypeId_;

	public const int RoomIdFieldNumber = 6;

	private int roomId_;

	public const int NextRoomEntriesFieldNumber = 7;

	private static readonly FieldCodec<RoverRogueNextRoomEntry> _repeated_nextRoomEntries_codec = FieldCodec.ForMessage<RoverRogueNextRoomEntry>(58u, RoverRogueNextRoomEntry.Parser);

	private readonly RepeatedField<RoverRogueNextRoomEntry> nextRoomEntries_ = new RepeatedField<RoverRogueNextRoomEntry>();

	public const int ShopEntityIncIdFieldNumber = 4;

	private int shopEntityIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurLayer
	{
		get
		{
			return curLayer_;
		}
		set
		{
			curLayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxLayer
	{
		get
		{
			return maxLayer_;
		}
		set
		{
			maxLayer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoomTypeId
	{
		get
		{
			return roomTypeId_;
		}
		set
		{
			roomTypeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoomId
	{
		get
		{
			return roomId_;
		}
		set
		{
			roomId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RoverRogueNextRoomEntry> NextRoomEntries => nextRoomEntries_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShopEntityIncId
	{
		get
		{
			return shopEntityIncId_;
		}
		set
		{
			shopEntityIncId_ = value;
		}
	}

	public static RoverRogueRoomInfoNotify Create()
	{
		return new RoverRogueRoomInfoNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueRoomInfoNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueRoomInfoNotify(RoverRogueRoomInfoNotify other)
		: this()
	{
		curLayer_ = other.curLayer_;
		maxLayer_ = other.maxLayer_;
		roomTypeId_ = other.roomTypeId_;
		roomId_ = other.roomId_;
		nextRoomEntries_ = other.nextRoomEntries_.Clone();
		shopEntityIncId_ = other.shopEntityIncId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueRoomInfoNotify Clone()
	{
		return new RoverRogueRoomInfoNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueRoomInfoNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueRoomInfoNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CurLayer != other.CurLayer)
		{
			return false;
		}
		if (MaxLayer != other.MaxLayer)
		{
			return false;
		}
		if (RoomTypeId != other.RoomTypeId)
		{
			return false;
		}
		if (RoomId != other.RoomId)
		{
			return false;
		}
		if (!nextRoomEntries_.Equals(other.nextRoomEntries_))
		{
			return false;
		}
		if (ShopEntityIncId != other.ShopEntityIncId)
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
		if (CurLayer != 0)
		{
			num ^= CurLayer.GetHashCode();
		}
		if (MaxLayer != 0)
		{
			num ^= MaxLayer.GetHashCode();
		}
		if (RoomTypeId != 0)
		{
			num ^= RoomTypeId.GetHashCode();
		}
		if (RoomId != 0)
		{
			num ^= RoomId.GetHashCode();
		}
		num ^= ((object)nextRoomEntries_).GetHashCode();
		if (ShopEntityIncId != 0)
		{
			num ^= ShopEntityIncId.GetHashCode();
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
		if (ShopEntityIncId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ShopEntityIncId);
		}
		if (RoomId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(RoomId);
		}
		nextRoomEntries_.WriteTo(ref output, _repeated_nextRoomEntries_codec);
		if (MaxLayer != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(MaxLayer);
		}
		if (RoomTypeId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(RoomTypeId);
		}
		if (CurLayer != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(CurLayer);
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
		if (CurLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurLayer);
		}
		if (MaxLayer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxLayer);
		}
		if (RoomTypeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomTypeId);
		}
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomId);
		}
		num += nextRoomEntries_.CalculateSize(_repeated_nextRoomEntries_codec);
		if (ShopEntityIncId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShopEntityIncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueRoomInfoNotify other)
	{
		if (other != null)
		{
			if (other.CurLayer != 0)
			{
				CurLayer = other.CurLayer;
			}
			if (other.MaxLayer != 0)
			{
				MaxLayer = other.MaxLayer;
			}
			if (other.RoomTypeId != 0)
			{
				RoomTypeId = other.RoomTypeId;
			}
			if (other.RoomId != 0)
			{
				RoomId = other.RoomId;
			}
			nextRoomEntries_.Add((IEnumerable<RoverRogueNextRoomEntry>)other.nextRoomEntries_);
			if (other.ShopEntityIncId != 0)
			{
				ShopEntityIncId = other.ShopEntityIncId;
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
			case 32u:
				ShopEntityIncId = input.ReadInt32();
				break;
			case 48u:
				RoomId = input.ReadInt32();
				break;
			case 58u:
				nextRoomEntries_.AddEntriesFrom(ref input, _repeated_nextRoomEntries_codec);
				break;
			case 64u:
				MaxLayer = input.ReadInt32();
				break;
			case 104u:
				RoomTypeId = input.ReadInt32();
				break;
			case 120u:
				CurLayer = input.ReadInt32();
				break;
			}
		}
	}
}
