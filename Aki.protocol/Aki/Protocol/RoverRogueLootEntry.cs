using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoverRogueLootEntry : IMessage<RoverRogueLootEntry>, IMessage, IEquatable<RoverRogueLootEntry>, IDeepCloneable<RoverRogueLootEntry>, IBufferMessage
{
	private static readonly MessageParser<RoverRogueLootEntry> _parser = new MessageParser<RoverRogueLootEntry>((Func<RoverRogueLootEntry>)(() => new RoverRogueLootEntry()));

	private UnknownFieldSet _unknownFields;

	public const int LootIdFieldNumber = 1;

	private int lootId_;

	public const int LevelFieldNumber = 2;

	private int level_;

	public const int RoomPassedCountFieldNumber = 3;

	private int roomPassedCount_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoverRogueLootEntry> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LootId
	{
		get
		{
			return lootId_;
		}
		set
		{
			lootId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Level
	{
		get
		{
			return level_;
		}
		set
		{
			level_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RoomPassedCount
	{
		get
		{
			return roomPassedCount_;
		}
		set
		{
			roomPassedCount_ = value;
		}
	}

	public static RoverRogueLootEntry Create()
	{
		return new RoverRogueLootEntry();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueLootEntry()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueLootEntry(RoverRogueLootEntry other)
		: this()
	{
		lootId_ = other.lootId_;
		level_ = other.level_;
		roomPassedCount_ = other.roomPassedCount_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueLootEntry Clone()
	{
		return new RoverRogueLootEntry(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueLootEntry);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueLootEntry other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LootId != other.LootId)
		{
			return false;
		}
		if (Level != other.Level)
		{
			return false;
		}
		if (RoomPassedCount != other.RoomPassedCount)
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
		if (LootId != 0)
		{
			num ^= LootId.GetHashCode();
		}
		if (Level != 0)
		{
			num ^= Level.GetHashCode();
		}
		if (RoomPassedCount != 0)
		{
			num ^= RoomPassedCount.GetHashCode();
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
		if (LootId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(LootId);
		}
		if (Level != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(Level);
		}
		if (RoomPassedCount != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RoomPassedCount);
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
		if (LootId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LootId);
		}
		if (Level != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Level);
		}
		if (RoomPassedCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RoomPassedCount);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueLootEntry other)
	{
		if (other != null)
		{
			if (other.LootId != 0)
			{
				LootId = other.LootId;
			}
			if (other.Level != 0)
			{
				Level = other.Level;
			}
			if (other.RoomPassedCount != 0)
			{
				RoomPassedCount = other.RoomPassedCount;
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
				LootId = input.ReadInt32();
				break;
			case 16u:
				Level = input.ReadInt32();
				break;
			case 24u:
				RoomPassedCount = input.ReadInt32();
				break;
			}
		}
	}
}
