using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BattleNetEventData : IMessage<BattleNetEventData>, IMessage, IEquatable<BattleNetEventData>, IDeepCloneable<BattleNetEventData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int EventTypeFieldNumber = 1;

	private EBattleNetEventType eventType_;

	public const int TargetEntityIdFieldNumber = 2;

	private long targetEntityId_;

	public const int EventParamsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_eventParams_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> eventParams_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EBattleNetEventType EventType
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TargetEntityId
	{
		get
		{
			return targetEntityId_;
		}
		set
		{
			targetEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> EventParams => eventParams_;

	public static BattleNetEventData Create()
	{
		return new BattleNetEventData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleNetEventData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleNetEventData(BattleNetEventData other)
		: this()
	{
		eventType_ = other.eventType_;
		targetEntityId_ = other.targetEntityId_;
		eventParams_ = other.eventParams_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BattleNetEventData Clone()
	{
		return new BattleNetEventData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BattleNetEventData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BattleNetEventData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (EventType != other.EventType)
		{
			return false;
		}
		if (TargetEntityId != other.TargetEntityId)
		{
			return false;
		}
		if (!eventParams_.Equals(other.eventParams_))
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
		if (EventType != EBattleNetEventType.Ebntnone)
		{
			num ^= EventType.GetHashCode();
		}
		if (TargetEntityId != 0L)
		{
			num ^= TargetEntityId.GetHashCode();
		}
		num ^= ((object)eventParams_).GetHashCode();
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
		if (EventType != EBattleNetEventType.Ebntnone)
		{
			output.WriteRawTag((byte)8);
			output.WriteEnum((int)EventType);
		}
		if (TargetEntityId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(TargetEntityId);
		}
		eventParams_.WriteTo(ref output, _repeated_eventParams_codec);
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
		if (EventType != EBattleNetEventType.Ebntnone)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)EventType);
		}
		if (TargetEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetEntityId);
		}
		num += eventParams_.CalculateSize(_repeated_eventParams_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BattleNetEventData other)
	{
		if (other != null)
		{
			if (other.EventType != EBattleNetEventType.Ebntnone)
			{
				EventType = other.EventType;
			}
			if (other.TargetEntityId != 0L)
			{
				TargetEntityId = other.TargetEntityId;
			}
			eventParams_.Add((IEnumerable<int>)other.eventParams_);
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
				EventType = (EBattleNetEventType)input.ReadEnum();
				break;
			case 16u:
				TargetEntityId = input.ReadInt64();
				break;
			case 24u:
			case 26u:
				eventParams_.AddEntriesFrom(ref input, _repeated_eventParams_codec);
				break;
			}
		}
	}
}
