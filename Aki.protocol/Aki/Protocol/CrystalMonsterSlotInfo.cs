using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CrystalMonsterSlotInfo : IMessage<CrystalMonsterSlotInfo>, IMessage, IEquatable<CrystalMonsterSlotInfo>, IDeepCloneable<CrystalMonsterSlotInfo>, IBufferMessage
{
	private static readonly MessageParser<CrystalMonsterSlotInfo> _parser = new MessageParser<CrystalMonsterSlotInfo>((Func<CrystalMonsterSlotInfo>)(() => new CrystalMonsterSlotInfo()));

	private UnknownFieldSet _unknownFields;

	public const int EntityIdsFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_entityIds_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> entityIds_ = new RepeatedField<int>();

	public const int MonsterTypeFieldNumber = 2;

	private int monsterType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CrystalMonsterSlotInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> EntityIds => entityIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MonsterType
	{
		get
		{
			return monsterType_;
		}
		set
		{
			monsterType_ = value;
		}
	}

	public static CrystalMonsterSlotInfo Create()
	{
		return new CrystalMonsterSlotInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrystalMonsterSlotInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrystalMonsterSlotInfo(CrystalMonsterSlotInfo other)
		: this()
	{
		entityIds_ = other.entityIds_.Clone();
		monsterType_ = other.monsterType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CrystalMonsterSlotInfo Clone()
	{
		return new CrystalMonsterSlotInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CrystalMonsterSlotInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CrystalMonsterSlotInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!entityIds_.Equals(other.entityIds_))
		{
			return false;
		}
		if (MonsterType != other.MonsterType)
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
		num ^= ((object)entityIds_).GetHashCode();
		if (MonsterType != 0)
		{
			num ^= MonsterType.GetHashCode();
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
		entityIds_.WriteTo(ref output, _repeated_entityIds_codec);
		if (MonsterType != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(MonsterType);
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
		num += entityIds_.CalculateSize(_repeated_entityIds_codec);
		if (MonsterType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MonsterType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CrystalMonsterSlotInfo other)
	{
		if (other != null)
		{
			entityIds_.Add((IEnumerable<int>)other.entityIds_);
			if (other.MonsterType != 0)
			{
				MonsterType = other.MonsterType;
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
			case 10u:
				entityIds_.AddEntriesFrom(ref input, _repeated_entityIds_codec);
				break;
			case 16u:
				MonsterType = input.ReadInt32();
				break;
			}
		}
	}
}
