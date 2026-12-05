using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoguelikeChooseData : IMessage<RoguelikeChooseData>, IMessage, IEquatable<RoguelikeChooseData>, IDeepCloneable<RoguelikeChooseData>, IBufferMessage
{
	private static readonly MessageParser<RoguelikeChooseData> _parser = new MessageParser<RoguelikeChooseData>((Func<RoguelikeChooseData>)(() => new RoguelikeChooseData()));

	private UnknownFieldSet _unknownFields;

	public const int IndexFieldNumber = 1;

	private int index_;

	public const int TypeFieldNumber = 2;

	private RoguelikeGainDataType type_;

	public const int MaxTimeFieldNumber = 3;

	private int maxTime_;

	public const int UseTimeFieldNumber = 4;

	private int useTime_;

	public const int EventIdFieldNumber = 5;

	private int eventId_;

	public const int RogueGainEntryListFieldNumber = 6;

	private static readonly FieldCodec<RogueGainEntry> _repeated_rogueGainEntryList_codec = FieldCodec.ForMessage<RogueGainEntry>(50u, RogueGainEntry.Parser);

	private readonly RepeatedField<RogueGainEntry> rogueGainEntryList_ = new RepeatedField<RogueGainEntry>();

	public const int LayerFieldNumber = 7;

	private int layer_;

	public const int IsSelectFieldNumber = 8;

	private bool isSelect_;

	public const int NumItemsFieldNumber = 9;

	private static readonly FieldCodec<NumItem> _repeated_numItems_codec = FieldCodec.ForMessage<NumItem>(74u, NumItem.Parser);

	private readonly RepeatedField<NumItem> numItems_ = new RepeatedField<NumItem>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RoguelikeChooseData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public RoguelikeGainDataType Type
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
	public int MaxTime
	{
		get
		{
			return maxTime_;
		}
		set
		{
			maxTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UseTime
	{
		get
		{
			return useTime_;
		}
		set
		{
			useTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EventId
	{
		get
		{
			return eventId_;
		}
		set
		{
			eventId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RogueGainEntry> RogueGainEntryList => rogueGainEntryList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Layer
	{
		get
		{
			return layer_;
		}
		set
		{
			layer_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsSelect
	{
		get
		{
			return isSelect_;
		}
		set
		{
			isSelect_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NumItem> NumItems => numItems_;

	public static RoguelikeChooseData Create()
	{
		return new RoguelikeChooseData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeChooseData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeChooseData(RoguelikeChooseData other)
		: this()
	{
		index_ = other.index_;
		type_ = other.type_;
		maxTime_ = other.maxTime_;
		useTime_ = other.useTime_;
		eventId_ = other.eventId_;
		rogueGainEntryList_ = other.rogueGainEntryList_.Clone();
		layer_ = other.layer_;
		isSelect_ = other.isSelect_;
		numItems_ = other.numItems_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeChooseData Clone()
	{
		return new RoguelikeChooseData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoguelikeChooseData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoguelikeChooseData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Index != other.Index)
		{
			return false;
		}
		if (Type != other.Type)
		{
			return false;
		}
		if (MaxTime != other.MaxTime)
		{
			return false;
		}
		if (UseTime != other.UseTime)
		{
			return false;
		}
		if (EventId != other.EventId)
		{
			return false;
		}
		if (!rogueGainEntryList_.Equals(other.rogueGainEntryList_))
		{
			return false;
		}
		if (Layer != other.Layer)
		{
			return false;
		}
		if (IsSelect != other.IsSelect)
		{
			return false;
		}
		if (!numItems_.Equals(other.numItems_))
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
		if (Index != 0)
		{
			num ^= Index.GetHashCode();
		}
		if (Type != RoguelikeGainDataType.Unkonw)
		{
			num ^= Type.GetHashCode();
		}
		if (MaxTime != 0)
		{
			num ^= MaxTime.GetHashCode();
		}
		if (UseTime != 0)
		{
			num ^= UseTime.GetHashCode();
		}
		if (EventId != 0)
		{
			num ^= EventId.GetHashCode();
		}
		num ^= ((object)rogueGainEntryList_).GetHashCode();
		if (Layer != 0)
		{
			num ^= Layer.GetHashCode();
		}
		if (IsSelect)
		{
			num ^= IsSelect.GetHashCode();
		}
		num ^= ((object)numItems_).GetHashCode();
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
		if (Index != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Index);
		}
		if (Type != RoguelikeGainDataType.Unkonw)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)Type);
		}
		if (MaxTime != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MaxTime);
		}
		if (UseTime != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(UseTime);
		}
		if (EventId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(EventId);
		}
		rogueGainEntryList_.WriteTo(ref output, _repeated_rogueGainEntryList_codec);
		if (Layer != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(Layer);
		}
		if (IsSelect)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsSelect);
		}
		numItems_.WriteTo(ref output, _repeated_numItems_codec);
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
		if (Index != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Index);
		}
		if (Type != RoguelikeGainDataType.Unkonw)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)Type);
		}
		if (MaxTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxTime);
		}
		if (UseTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UseTime);
		}
		if (EventId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventId);
		}
		num += rogueGainEntryList_.CalculateSize(_repeated_rogueGainEntryList_codec);
		if (Layer != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Layer);
		}
		if (IsSelect)
		{
			num += 2;
		}
		num += numItems_.CalculateSize(_repeated_numItems_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoguelikeChooseData other)
	{
		if (other != null)
		{
			if (other.Index != 0)
			{
				Index = other.Index;
			}
			if (other.Type != RoguelikeGainDataType.Unkonw)
			{
				Type = other.Type;
			}
			if (other.MaxTime != 0)
			{
				MaxTime = other.MaxTime;
			}
			if (other.UseTime != 0)
			{
				UseTime = other.UseTime;
			}
			if (other.EventId != 0)
			{
				EventId = other.EventId;
			}
			rogueGainEntryList_.Add((IEnumerable<RogueGainEntry>)other.rogueGainEntryList_);
			if (other.Layer != 0)
			{
				Layer = other.Layer;
			}
			if (other.IsSelect)
			{
				IsSelect = other.IsSelect;
			}
			numItems_.Add((IEnumerable<NumItem>)other.numItems_);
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
				Index = input.ReadInt32();
				break;
			case 16u:
				Type = (RoguelikeGainDataType)input.ReadEnum();
				break;
			case 24u:
				MaxTime = input.ReadInt32();
				break;
			case 32u:
				UseTime = input.ReadInt32();
				break;
			case 40u:
				EventId = input.ReadInt32();
				break;
			case 50u:
				rogueGainEntryList_.AddEntriesFrom(ref input, _repeated_rogueGainEntryList_codec);
				break;
			case 56u:
				Layer = input.ReadInt32();
				break;
			case 64u:
				IsSelect = input.ReadBool();
				break;
			case 74u:
				numItems_.AddEntriesFrom(ref input, _repeated_numItems_codec);
				break;
			}
		}
	}
}
