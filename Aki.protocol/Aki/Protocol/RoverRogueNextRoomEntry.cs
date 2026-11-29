using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueNextRoomEntry : IMessage<RoverRogueNextRoomEntry>, IMessage, IEquatable<RoverRogueNextRoomEntry>, IDeepCloneable<RoverRogueNextRoomEntry>, IBufferMessage
{
	private static readonly MessageParser<RoverRogueNextRoomEntry> _parser = new MessageParser<RoverRogueNextRoomEntry>((Func<RoverRogueNextRoomEntry>)(() => new RoverRogueNextRoomEntry()));

	private UnknownFieldSet _unknownFields;

	public const int RoomTypeIdFieldNumber = 1;

	private int roomTypeId_;

	public const int RoomIdFieldNumber = 2;

	private int roomId_;

	public const int EntityIncIdFieldNumber = 3;

	private long entityIncId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoverRogueNextRoomEntry> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public long EntityIncId
	{
		get
		{
			return entityIncId_;
		}
		set
		{
			entityIncId_ = value;
		}
	}

	public static RoverRogueNextRoomEntry Create()
	{
		return new RoverRogueNextRoomEntry();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueNextRoomEntry()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueNextRoomEntry(RoverRogueNextRoomEntry other)
		: this()
	{
		roomTypeId_ = other.roomTypeId_;
		roomId_ = other.roomId_;
		entityIncId_ = other.entityIncId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueNextRoomEntry Clone()
	{
		return new RoverRogueNextRoomEntry(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueNextRoomEntry);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueNextRoomEntry other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RoomTypeId != other.RoomTypeId)
		{
			return false;
		}
		if (RoomId != other.RoomId)
		{
			return false;
		}
		if (EntityIncId != other.EntityIncId)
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
		if (RoomTypeId != 0)
		{
			num ^= RoomTypeId.GetHashCode();
		}
		if (RoomId != 0)
		{
			num ^= RoomId.GetHashCode();
		}
		if (EntityIncId != 0L)
		{
			num ^= EntityIncId.GetHashCode();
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
		if (RoomTypeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RoomTypeId);
		}
		if (RoomId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(RoomId);
		}
		if (EntityIncId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(EntityIncId);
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
		if (RoomTypeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomTypeId);
		}
		if (RoomId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomId);
		}
		if (EntityIncId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityIncId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueNextRoomEntry other)
	{
		if (other != null)
		{
			if (other.RoomTypeId != 0)
			{
				RoomTypeId = other.RoomTypeId;
			}
			if (other.RoomId != 0)
			{
				RoomId = other.RoomId;
			}
			if (other.EntityIncId != 0L)
			{
				EntityIncId = other.EntityIncId;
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
				RoomTypeId = input.ReadInt32();
				break;
			case 16u:
				RoomId = input.ReadInt32();
				break;
			case 24u:
				EntityIncId = input.ReadInt64();
				break;
			}
		}
	}
}
