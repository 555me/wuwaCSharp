using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoguelikeEventGainNotify)]
public sealed class RoguelikeEventGainNotify : IMessage<RoguelikeEventGainNotify>, IMessage, IEquatable<RoguelikeEventGainNotify>, IDeepCloneable<RoguelikeEventGainNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RogueGainEntryListFieldNumber = 2;

	private static readonly FieldCodec<RogueGainEntry> _repeated_rogueGainEntryList_codec = FieldCodec.ForMessage<RogueGainEntry>(18u, RogueGainEntry.Parser);

	private readonly RepeatedField<RogueGainEntry> rogueGainEntryList_ = new RepeatedField<RogueGainEntry>();

	public const int RogueGainEntryList2FieldNumber = 13;

	private static readonly FieldCodec<RogueGainEntry> _repeated_rogueGainEntryList2_codec = FieldCodec.ForMessage<RogueGainEntry>(106u, RogueGainEntry.Parser);

	private readonly RepeatedField<RogueGainEntry> rogueGainEntryList2_ = new RepeatedField<RogueGainEntry>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueGainEntry> RogueGainEntryList => rogueGainEntryList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueGainEntry> RogueGainEntryList2 => rogueGainEntryList2_;

	public static RoguelikeEventGainNotify Create()
	{
		return new RoguelikeEventGainNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeEventGainNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeEventGainNotify(RoguelikeEventGainNotify other)
		: this()
	{
		rogueGainEntryList_ = other.rogueGainEntryList_.Clone();
		rogueGainEntryList2_ = other.rogueGainEntryList2_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeEventGainNotify Clone()
	{
		return new RoguelikeEventGainNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoguelikeEventGainNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoguelikeEventGainNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!rogueGainEntryList_.Equals(other.rogueGainEntryList_))
		{
			return false;
		}
		if (!rogueGainEntryList2_.Equals(other.rogueGainEntryList2_))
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
		num ^= ((object)rogueGainEntryList_).GetHashCode();
		num ^= ((object)rogueGainEntryList2_).GetHashCode();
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
		rogueGainEntryList_.WriteTo(ref output, _repeated_rogueGainEntryList_codec);
		rogueGainEntryList2_.WriteTo(ref output, _repeated_rogueGainEntryList2_codec);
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
		num += rogueGainEntryList_.CalculateSize(_repeated_rogueGainEntryList_codec);
		num += rogueGainEntryList2_.CalculateSize(_repeated_rogueGainEntryList2_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoguelikeEventGainNotify other)
	{
		if (other != null)
		{
			rogueGainEntryList_.Add((IEnumerable<RogueGainEntry>)other.rogueGainEntryList_);
			rogueGainEntryList2_.Add((IEnumerable<RogueGainEntry>)other.rogueGainEntryList2_);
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
			case 18u:
				rogueGainEntryList_.AddEntriesFrom(ref input, _repeated_rogueGainEntryList_codec);
				break;
			case 106u:
				rogueGainEntryList2_.AddEntriesFrom(ref input, _repeated_rogueGainEntryList2_codec);
				break;
			}
		}
	}
}
