using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueWeeklyOption : IMessage<RogueWeeklyOption>, IMessage, IEquatable<RogueWeeklyOption>, IDeepCloneable<RogueWeeklyOption>, IBufferMessage
{
	private static readonly MessageParser<RogueWeeklyOption> _parser = new MessageParser<RogueWeeklyOption>((Func<RogueWeeklyOption>)(() => new RogueWeeklyOption()));

	private UnknownFieldSet _unknownFields;

	public const int RogueWeeklyEntrysFieldNumber = 1;

	private static readonly FieldCodec<RogueWeeklyEntry> _repeated_rogueWeeklyEntrys_codec = FieldCodec.ForMessage<RogueWeeklyEntry>(10u, RogueWeeklyEntry.Parser);

	private readonly RepeatedField<RogueWeeklyEntry> rogueWeeklyEntrys_ = new RepeatedField<RogueWeeklyEntry>();

	public const int TypeFieldNumber = 2;

	private RogueWeeklyEntryType type_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RogueWeeklyOption> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueWeeklyEntry> RogueWeeklyEntrys => rogueWeeklyEntrys_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyEntryType Type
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

	public static RogueWeeklyOption Create()
	{
		return new RogueWeeklyOption();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyOption()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyOption(RogueWeeklyOption other)
		: this()
	{
		rogueWeeklyEntrys_ = other.rogueWeeklyEntrys_.Clone();
		type_ = other.type_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueWeeklyOption Clone()
	{
		return new RogueWeeklyOption(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueWeeklyOption);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueWeeklyOption other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rogueWeeklyEntrys_.Equals(other.rogueWeeklyEntrys_))
		{
			return false;
		}
		if (Type != other.Type)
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
		num ^= ((object)rogueWeeklyEntrys_).GetHashCode();
		if (Type != RogueWeeklyEntryType.Unknow)
		{
			num ^= Type.GetHashCode();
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
		rogueWeeklyEntrys_.WriteTo(ref output, _repeated_rogueWeeklyEntrys_codec);
		if (Type != RogueWeeklyEntryType.Unknow)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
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
		num += rogueWeeklyEntrys_.CalculateSize(_repeated_rogueWeeklyEntrys_codec);
		if (Type != RogueWeeklyEntryType.Unknow)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueWeeklyOption other)
	{
		if (other != null)
		{
			rogueWeeklyEntrys_.Add((IEnumerable<RogueWeeklyEntry>)other.rogueWeeklyEntrys_);
			if (other.Type != RogueWeeklyEntryType.Unknow)
			{
				Type = other.Type;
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
			case 10u:
				rogueWeeklyEntrys_.AddEntriesFrom(ref input, _repeated_rogueWeeklyEntrys_codec);
				break;
			case 16u:
				Type = (RogueWeeklyEntryType)input.ReadEnum();
				break;
			}
		}
	}
}
