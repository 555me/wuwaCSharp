using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RogueResEvent : IMessage<RogueResEvent>, IMessage, IEquatable<RogueResEvent>, IDeepCloneable<RogueResEvent>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConfigIdFieldNumber = 1;

	private int configId_;

	public const int CurOptionFieldNumber = 2;

	private int curOption_;

	public const int EventOptionsFieldNumber = 3;

	private static readonly FieldCodec<EventOption> _repeated_eventOptions_codec = FieldCodec.ForMessage<EventOption>(26u, EventOption.Parser);

	private readonly RepeatedField<EventOption> eventOptions_ = new RepeatedField<EventOption>();

	public const int SelectOptionsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_selectOptions_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> selectOptions_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ConfigId
	{
		get
		{
			return configId_;
		}
		set
		{
			configId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurOption
	{
		get
		{
			return curOption_;
		}
		set
		{
			curOption_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<EventOption> EventOptions => eventOptions_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SelectOptions => selectOptions_;

	public static RogueResEvent Create()
	{
		return new RogueResEvent();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResEvent()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResEvent(RogueResEvent other)
		: this()
	{
		configId_ = other.configId_;
		curOption_ = other.curOption_;
		eventOptions_ = other.eventOptions_.Clone();
		selectOptions_ = other.selectOptions_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResEvent Clone()
	{
		return new RogueResEvent(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResEvent);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResEvent other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ConfigId != other.ConfigId)
		{
			return false;
		}
		if (CurOption != other.CurOption)
		{
			return false;
		}
		if (!eventOptions_.Equals(other.eventOptions_))
		{
			return false;
		}
		if (!selectOptions_.Equals(other.selectOptions_))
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
		if (ConfigId != 0)
		{
			num ^= ConfigId.GetHashCode();
		}
		if (CurOption != 0)
		{
			num ^= CurOption.GetHashCode();
		}
		num ^= ((object)eventOptions_).GetHashCode();
		num ^= ((object)selectOptions_).GetHashCode();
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
		if (ConfigId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ConfigId);
		}
		if (CurOption != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CurOption);
		}
		eventOptions_.WriteTo(ref output, _repeated_eventOptions_codec);
		selectOptions_.WriteTo(ref output, _repeated_selectOptions_codec);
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
		if (ConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ConfigId);
		}
		if (CurOption != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurOption);
		}
		num += eventOptions_.CalculateSize(_repeated_eventOptions_codec);
		num += selectOptions_.CalculateSize(_repeated_selectOptions_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResEvent other)
	{
		if (other != null)
		{
			if (other.ConfigId != 0)
			{
				ConfigId = other.ConfigId;
			}
			if (other.CurOption != 0)
			{
				CurOption = other.CurOption;
			}
			eventOptions_.Add((IEnumerable<EventOption>)other.eventOptions_);
			selectOptions_.Add((IEnumerable<int>)other.selectOptions_);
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
				ConfigId = input.ReadInt32();
				break;
			case 16u:
				CurOption = input.ReadInt32();
				break;
			case 26u:
				eventOptions_.AddEntriesFrom(ref input, _repeated_eventOptions_codec);
				break;
			case 32u:
			case 34u:
				selectOptions_.AddEntriesFrom(ref input, _repeated_selectOptions_codec);
				break;
			}
		}
	}
}
