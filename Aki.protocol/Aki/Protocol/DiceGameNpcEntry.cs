using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameNpcEntry : IMessage<DiceGameNpcEntry>, IMessage, IEquatable<DiceGameNpcEntry>, IDeepCloneable<DiceGameNpcEntry>, IBufferMessage
{
	private static readonly MessageParser<DiceGameNpcEntry> _parser = new MessageParser<DiceGameNpcEntry>((Func<DiceGameNpcEntry>)(() => new DiceGameNpcEntry()));

	private UnknownFieldSet _unknownFields;

	public const int NpcIdFieldNumber = 1;

	private int npcId_;

	public const int DungeonInfoFieldNumber = 2;

	private static readonly FieldCodec<DiceGameNpcDungeonInfo> _repeated_dungeonInfo_codec = FieldCodec.ForMessage<DiceGameNpcDungeonInfo>(18u, DiceGameNpcDungeonInfo.Parser);

	private readonly RepeatedField<DiceGameNpcDungeonInfo> dungeonInfo_ = new RepeatedField<DiceGameNpcDungeonInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DiceGameNpcEntry> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int NpcId
	{
		get
		{
			return npcId_;
		}
		set
		{
			npcId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameNpcDungeonInfo> DungeonInfo => dungeonInfo_;

	public static DiceGameNpcEntry Create()
	{
		return new DiceGameNpcEntry();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameNpcEntry()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameNpcEntry(DiceGameNpcEntry other)
		: this()
	{
		npcId_ = other.npcId_;
		dungeonInfo_ = other.dungeonInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameNpcEntry Clone()
	{
		return new DiceGameNpcEntry(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameNpcEntry);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameNpcEntry other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (NpcId != other.NpcId)
		{
			return false;
		}
		if (!dungeonInfo_.Equals(other.dungeonInfo_))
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
		if (NpcId != 0)
		{
			num ^= NpcId.GetHashCode();
		}
		num ^= ((object)dungeonInfo_).GetHashCode();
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
		if (NpcId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(NpcId);
		}
		dungeonInfo_.WriteTo(ref output, _repeated_dungeonInfo_codec);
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
		if (NpcId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(NpcId);
		}
		num += dungeonInfo_.CalculateSize(_repeated_dungeonInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameNpcEntry other)
	{
		if (other != null)
		{
			if (other.NpcId != 0)
			{
				NpcId = other.NpcId;
			}
			dungeonInfo_.Add((IEnumerable<DiceGameNpcDungeonInfo>)other.dungeonInfo_);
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
				NpcId = input.ReadInt32();
				break;
			case 18u:
				dungeonInfo_.AddEntriesFrom(ref input, _repeated_dungeonInfo_codec);
				break;
			}
		}
	}
}
