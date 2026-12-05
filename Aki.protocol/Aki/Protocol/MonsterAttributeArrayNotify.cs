using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MonsterAttributeArrayNotify)]
public sealed class MonsterAttributeArrayNotify : IMessage<MonsterAttributeArrayNotify>, IMessage, IEquatable<MonsterAttributeArrayNotify>, IDeepCloneable<MonsterAttributeArrayNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MonstersFieldNumber = 10;

	private static readonly FieldCodec<MonsterAttributeNotify> _repeated_monsters_codec = FieldCodec.ForMessage<MonsterAttributeNotify>(82u, MonsterAttributeNotify.Parser);

	private readonly RepeatedField<MonsterAttributeNotify> monsters_ = new RepeatedField<MonsterAttributeNotify>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<MonsterAttributeNotify> Monsters => monsters_;

	public static MonsterAttributeArrayNotify Create()
	{
		return new MonsterAttributeArrayNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterAttributeArrayNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterAttributeArrayNotify(MonsterAttributeArrayNotify other)
		: this()
	{
		monsters_ = other.monsters_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MonsterAttributeArrayNotify Clone()
	{
		return new MonsterAttributeArrayNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MonsterAttributeArrayNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MonsterAttributeArrayNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!monsters_.Equals(other.monsters_))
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
		num ^= ((object)monsters_).GetHashCode();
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
		monsters_.WriteTo(ref output, _repeated_monsters_codec);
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
		num += monsters_.CalculateSize(_repeated_monsters_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MonsterAttributeArrayNotify other)
	{
		if (other != null)
		{
			monsters_.Add((IEnumerable<MonsterAttributeNotify>)other.monsters_);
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
			if (num != 82)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
			}
			else
			{
				monsters_.AddEntriesFrom(ref input, _repeated_monsters_codec);
			}
		}
	}
}
