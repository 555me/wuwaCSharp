using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CharacterBattleStateInfo : IMessage<CharacterBattleStateInfo>, IMessage, IEquatable<CharacterBattleStateInfo>, IDeepCloneable<CharacterBattleStateInfo>, IBufferMessage
{
	private static readonly MessageParser<CharacterBattleStateInfo> _parser = new MessageParser<CharacterBattleStateInfo>((Func<CharacterBattleStateInfo>)(() => new CharacterBattleStateInfo()));

	private UnknownFieldSet _unknownFields;

	public const int EntityIdFieldNumber = 1;

	private long entityId_;

	public const int InBattleFieldNumber = 2;

	private bool inBattle_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CharacterBattleStateInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EntityId
	{
		get
		{
			return entityId_;
		}
		set
		{
			entityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool InBattle
	{
		get
		{
			return inBattle_;
		}
		set
		{
			inBattle_ = value;
		}
	}

	public static CharacterBattleStateInfo Create()
	{
		return new CharacterBattleStateInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterBattleStateInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterBattleStateInfo(CharacterBattleStateInfo other)
		: this()
	{
		entityId_ = other.entityId_;
		inBattle_ = other.inBattle_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CharacterBattleStateInfo Clone()
	{
		return new CharacterBattleStateInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CharacterBattleStateInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CharacterBattleStateInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EntityId != other.EntityId)
		{
			return false;
		}
		if (InBattle != other.InBattle)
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
		if (EntityId != 0L)
		{
			num ^= EntityId.GetHashCode();
		}
		if (InBattle)
		{
			num ^= InBattle.GetHashCode();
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
		if (EntityId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(EntityId);
		}
		if (InBattle)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(InBattle);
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
		if (EntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EntityId);
		}
		if (InBattle)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CharacterBattleStateInfo other)
	{
		if (other != null)
		{
			if (other.EntityId != 0L)
			{
				EntityId = other.EntityId;
			}
			if (other.InBattle)
			{
				InBattle = other.InBattle;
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
				EntityId = input.ReadInt64();
				break;
			case 16u:
				InBattle = input.ReadBool();
				break;
			}
		}
	}
}
