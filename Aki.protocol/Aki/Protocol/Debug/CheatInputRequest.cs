using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Debug;

[NetMessage(EMessageId.CheatInputRequest)]
public sealed class CheatInputRequest : IMessage<CheatInputRequest>, IMessage, IEquatable<CheatInputRequest>, IDeepCloneable<CheatInputRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 5;

	private ECheatInput type_;

	public const int AoeDestroyEnemyRangeFieldNumber = 13;

	private int aoeDestroyEnemyRange_;

	public const int EntityListFieldNumber = 14;

	private static readonly FieldCodec<long> _repeated_entityList_codec = FieldCodec.ForInt64(114u);

	private readonly RepeatedField<long> entityList_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ECheatInput Type
	{
		get
		{
			return type_;
		}
		set
		{
			type_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int AoeDestroyEnemyRange
	{
		get
		{
			return aoeDestroyEnemyRange_;
		}
		set
		{
			aoeDestroyEnemyRange_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> EntityList => entityList_;

	public static CheatInputRequest Create()
	{
		return new CheatInputRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CheatInputRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CheatInputRequest(CheatInputRequest other)
		: this()
	{
		type_ = other.type_;
		aoeDestroyEnemyRange_ = other.aoeDestroyEnemyRange_;
		entityList_ = other.entityList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CheatInputRequest Clone()
	{
		return new CheatInputRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CheatInputRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CheatInputRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (AoeDestroyEnemyRange != other.AoeDestroyEnemyRange)
		{
			return false;
		}
		if (!entityList_.Equals(other.entityList_))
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
		if (Type != ECheatInput.Default)
		{
			num ^= Type.GetHashCode();
		}
		if (AoeDestroyEnemyRange != 0)
		{
			num ^= AoeDestroyEnemyRange.GetHashCode();
		}
		num ^= ((object)entityList_).GetHashCode();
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
		if (Type != ECheatInput.Default)
		{
			output.WriteRawTag((byte)40);
			output.WriteEnum((int)Type);
		}
		if (AoeDestroyEnemyRange != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(AoeDestroyEnemyRange);
		}
		entityList_.WriteTo(ref output, _repeated_entityList_codec);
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
		if (Type != ECheatInput.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (AoeDestroyEnemyRange != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(AoeDestroyEnemyRange);
		}
		num += entityList_.CalculateSize(_repeated_entityList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CheatInputRequest other)
	{
		if (other != null)
		{
			if (other.Type != ECheatInput.Default)
			{
				Type = other.Type;
			}
			if (other.AoeDestroyEnemyRange != 0)
			{
				AoeDestroyEnemyRange = other.AoeDestroyEnemyRange;
			}
			entityList_.Add((IEnumerable<long>)other.entityList_);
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
			case 40u:
				Type = (ECheatInput)input.ReadEnum();
				break;
			case 104u:
				AoeDestroyEnemyRange = input.ReadInt32();
				break;
			case 112u:
			case 114u:
				entityList_.AddEntriesFrom(ref input, _repeated_entityList_codec);
				break;
			}
		}
	}
}
