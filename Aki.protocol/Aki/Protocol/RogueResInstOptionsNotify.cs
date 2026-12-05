using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResInstOptionsNotify)]
public sealed class RogueResInstOptionsNotify : IMessage<RogueResInstOptionsNotify>, IMessage, IEquatable<RogueResInstOptionsNotify>, IDeepCloneable<RogueResInstOptionsNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RogueResOptionDictFieldNumber = 10;

	private static readonly Codec<int, RogueResOption> _map_rogueResOptionDict_codec = new Codec<int, RogueResOption>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForMessage<RogueResOption>(18u, RogueResOption.Parser), 82u);

	private readonly MapField<int, RogueResOption> rogueResOptionDict_ = new MapField<int, RogueResOption>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, RogueResOption> RogueResOptionDict => rogueResOptionDict_;

	public static RogueResInstOptionsNotify Create()
	{
		return new RogueResInstOptionsNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResInstOptionsNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResInstOptionsNotify(RogueResInstOptionsNotify other)
		: this()
	{
		rogueResOptionDict_ = other.rogueResOptionDict_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResInstOptionsNotify Clone()
	{
		return new RogueResInstOptionsNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResInstOptionsNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResInstOptionsNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!RogueResOptionDict.Equals(other.RogueResOptionDict))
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
		num ^= ((object)RogueResOptionDict).GetHashCode();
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
		rogueResOptionDict_.WriteTo(ref output, _map_rogueResOptionDict_codec);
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
		num += rogueResOptionDict_.CalculateSize(_map_rogueResOptionDict_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResInstOptionsNotify other)
	{
		if (other != null)
		{
			rogueResOptionDict_.MergeFrom((IDictionary<int, RogueResOption>)other.rogueResOptionDict_);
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
				rogueResOptionDict_.AddEntriesFrom(ref input, _map_rogueResOptionDict_codec);
			}
		}
	}
}
