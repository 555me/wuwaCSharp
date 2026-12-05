using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoguelikeGainDataUpdateNotify)]
public sealed class RoguelikeGainDataUpdateNotify : IMessage<RoguelikeGainDataUpdateNotify>, IMessage, IEquatable<RoguelikeGainDataUpdateNotify>, IDeepCloneable<RoguelikeGainDataUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int GainDataUpdateTypeFieldNumber = 11;

	private GainDataUpdateType gainDataUpdateType_;

	public const int IndexFieldNumber = 10;

	private int index_;

	public const int RogueGainEntryFieldNumber = 1;

	private RogueGainEntry rogueGainEntry_;

	public const int ElementDictFieldNumber = 5;

	private static readonly Codec<int, int> _map_elementDict_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 42u);

	private readonly MapField<int, int> elementDict_ = new MapField<int, int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GainDataUpdateType GainDataUpdateType
	{
		get
		{
			return gainDataUpdateType_;
		}
		set
		{
			gainDataUpdateType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Index
	{
		get
		{
			return index_;
		}
		set
		{
			index_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueGainEntry RogueGainEntry
	{
		get
		{
			return rogueGainEntry_;
		}
		set
		{
			rogueGainEntry_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> ElementDict => elementDict_;

	public static RoguelikeGainDataUpdateNotify Create()
	{
		return new RoguelikeGainDataUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeGainDataUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeGainDataUpdateNotify(RoguelikeGainDataUpdateNotify other)
		: this()
	{
		gainDataUpdateType_ = other.gainDataUpdateType_;
		index_ = other.index_;
		rogueGainEntry_ = ((other.rogueGainEntry_ != null) ? other.rogueGainEntry_.Clone() : null);
		elementDict_ = other.elementDict_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeGainDataUpdateNotify Clone()
	{
		return new RoguelikeGainDataUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoguelikeGainDataUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoguelikeGainDataUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (GainDataUpdateType != other.GainDataUpdateType)
		{
			return false;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (!object.Equals(RogueGainEntry, other.RogueGainEntry))
		{
			return false;
		}
		if (!ElementDict.Equals(other.ElementDict))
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
		if (GainDataUpdateType != GainDataUpdateType.GainDataAdd)
		{
			num ^= GainDataUpdateType.GetHashCode();
		}
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (rogueGainEntry_ != null)
		{
			num ^= RogueGainEntry.GetHashCode();
		}
		num ^= ((object)ElementDict).GetHashCode();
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
		if (rogueGainEntry_ != null)
		{
			output.WriteRawTag((byte)10);
			output.WriteMessage((IMessage)(object)RogueGainEntry);
		}
		elementDict_.WriteTo(ref output, _map_elementDict_codec);
		if (Index != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(Index);
		}
		if (GainDataUpdateType != GainDataUpdateType.GainDataAdd)
		{
			output.WriteRawTag((byte)88);
			output.WriteEnum((int)GainDataUpdateType);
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
		if (GainDataUpdateType != GainDataUpdateType.GainDataAdd)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)GainDataUpdateType);
		}
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (rogueGainEntry_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueGainEntry);
		}
		num += elementDict_.CalculateSize(_map_elementDict_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoguelikeGainDataUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.GainDataUpdateType != GainDataUpdateType.GainDataAdd)
		{
			GainDataUpdateType = other.GainDataUpdateType;
		}
		if (other.Index != 0)
		{
			Index = other.Index;
		}
		if (other.rogueGainEntry_ != null)
		{
			if (rogueGainEntry_ == null)
			{
				RogueGainEntry = new RogueGainEntry();
			}
			RogueGainEntry.MergeFrom(other.RogueGainEntry);
		}
		elementDict_.MergeFrom((IDictionary<int, int>)other.elementDict_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				if (rogueGainEntry_ == null)
				{
					RogueGainEntry = new RogueGainEntry();
				}
				input.ReadMessage((IMessage)(object)RogueGainEntry);
				break;
			case 42u:
				elementDict_.AddEntriesFrom(ref input, _map_elementDict_codec);
				break;
			case 80u:
				Index = input.ReadInt32();
				break;
			case 88u:
				GainDataUpdateType = (GainDataUpdateType)input.ReadEnum();
				break;
			}
		}
	}
}
