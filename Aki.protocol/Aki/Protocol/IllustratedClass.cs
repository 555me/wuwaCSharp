using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class IllustratedClass : IMessage<IllustratedClass>, IMessage, IEquatable<IllustratedClass>, IDeepCloneable<IllustratedClass>, IBufferMessage
{
	private static readonly MessageParser<IllustratedClass> _parser = new MessageParser<IllustratedClass>((Func<IllustratedClass>)(() => new IllustratedClass()));

	private UnknownFieldSet _unknownFields;

	public const int TypeFieldNumber = 1;

	private IllustratedType type_;

	public const int IllustratedEntryListFieldNumber = 2;

	private static readonly FieldCodec<IllustratedEntry> _repeated_illustratedEntryList_codec = FieldCodec.ForMessage<IllustratedEntry>(18u, IllustratedEntry.Parser);

	private readonly RepeatedField<IllustratedEntry> illustratedEntryList_ = new RepeatedField<IllustratedEntry>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IllustratedClass> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IllustratedType Type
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
	public RepeatedField<IllustratedEntry> IllustratedEntryList => illustratedEntryList_;

	public static IllustratedClass Create()
	{
		return new IllustratedClass();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IllustratedClass()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IllustratedClass(IllustratedClass other)
		: this()
	{
		type_ = other.type_;
		illustratedEntryList_ = other.illustratedEntryList_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IllustratedClass Clone()
	{
		return new IllustratedClass(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as IllustratedClass);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IllustratedClass other)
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
		if (!illustratedEntryList_.Equals(other.illustratedEntryList_))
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
		if (Type != IllustratedType.Monster)
		{
			num ^= Type.GetHashCode();
		}
		num ^= ((object)illustratedEntryList_).GetHashCode();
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
		if (Type != IllustratedType.Monster)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)Type);
		}
		illustratedEntryList_.WriteTo(ref output, _repeated_illustratedEntryList_codec);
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
		if (Type != IllustratedType.Monster)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		num += illustratedEntryList_.CalculateSize(_repeated_illustratedEntryList_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IllustratedClass other)
	{
		if (other != null)
		{
			if (other.Type != IllustratedType.Monster)
			{
				Type = other.Type;
			}
			illustratedEntryList_.Add((IEnumerable<IllustratedEntry>)other.illustratedEntryList_);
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
				Type = (IllustratedType)input.ReadEnum();
				break;
			case 18u:
				illustratedEntryList_.AddEntriesFrom(ref input, _repeated_illustratedEntryList_codec);
				break;
			}
		}
	}
}
