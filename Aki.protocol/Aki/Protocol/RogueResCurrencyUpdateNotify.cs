using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResCurrencyUpdateNotify)]
public sealed class RogueResCurrencyUpdateNotify : IMessage<RogueResCurrencyUpdateNotify>, IMessage, IEquatable<RogueResCurrencyUpdateNotify>, IDeepCloneable<RogueResCurrencyUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CurrencyUpdateDictFieldNumber = 12;

	private static readonly Codec<int, int> _map_currencyUpdateDict_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 98u);

	private readonly MapField<int, int> currencyUpdateDict_ = new MapField<int, int>();

	public const int EventTypeFieldNumber = 4;

	private int eventType_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> CurrencyUpdateDict => currencyUpdateDict_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EventType
	{
		get
		{
			return eventType_;
		}
		set
		{
			eventType_ = value;
		}
	}

	public static RogueResCurrencyUpdateNotify Create()
	{
		return new RogueResCurrencyUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResCurrencyUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResCurrencyUpdateNotify(RogueResCurrencyUpdateNotify other)
		: this()
	{
		currencyUpdateDict_ = other.currencyUpdateDict_.Clone();
		eventType_ = other.eventType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResCurrencyUpdateNotify Clone()
	{
		return new RogueResCurrencyUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResCurrencyUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResCurrencyUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!CurrencyUpdateDict.Equals(other.CurrencyUpdateDict))
		{
			return false;
		}
		if (EventType != other.EventType)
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
		num ^= ((object)CurrencyUpdateDict).GetHashCode();
		if (EventType != 0)
		{
			num ^= EventType.GetHashCode();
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
		if (EventType != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(EventType);
		}
		currencyUpdateDict_.WriteTo(ref output, _map_currencyUpdateDict_codec);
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
		num += currencyUpdateDict_.CalculateSize(_map_currencyUpdateDict_codec);
		if (EventType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResCurrencyUpdateNotify other)
	{
		if (other != null)
		{
			currencyUpdateDict_.MergeFrom((IDictionary<int, int>)other.currencyUpdateDict_);
			if (other.EventType != 0)
			{
				EventType = other.EventType;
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
			case 32u:
				EventType = input.ReadInt32();
				break;
			case 98u:
				currencyUpdateDict_.AddEntriesFrom(ref input, _map_currencyUpdateDict_codec);
				break;
			}
		}
	}
}
