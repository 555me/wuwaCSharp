using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TimeScheduleTriggerNotify)]
public sealed class TimeScheduleTriggerNotify : IMessage<TimeScheduleTriggerNotify>, IMessage, IEquatable<TimeScheduleTriggerNotify>, IDeepCloneable<TimeScheduleTriggerNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TimeScheduleIdFieldNumber = 10;

	private int timeScheduleId_;

	public const int EntityIdsFieldNumber = 13;

	private static readonly FieldCodec<long> _repeated_entityIds_codec = FieldCodec.ForInt64(106u);

	private readonly RepeatedField<long> entityIds_ = new RepeatedField<long>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TimeScheduleId
	{
		get
		{
			return timeScheduleId_;
		}
		set
		{
			timeScheduleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<long> EntityIds => entityIds_;

	public static TimeScheduleTriggerNotify Create()
	{
		return new TimeScheduleTriggerNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeScheduleTriggerNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeScheduleTriggerNotify(TimeScheduleTriggerNotify other)
		: this()
	{
		timeScheduleId_ = other.timeScheduleId_;
		entityIds_ = other.entityIds_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TimeScheduleTriggerNotify Clone()
	{
		return new TimeScheduleTriggerNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TimeScheduleTriggerNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TimeScheduleTriggerNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TimeScheduleId != other.TimeScheduleId)
		{
			return false;
		}
		if (!entityIds_.Equals(other.entityIds_))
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
		if (TimeScheduleId != 0)
		{
			num ^= TimeScheduleId.GetHashCode();
		}
		num ^= ((object)entityIds_).GetHashCode();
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
		if (TimeScheduleId != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(TimeScheduleId);
		}
		entityIds_.WriteTo(ref output, _repeated_entityIds_codec);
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
		if (TimeScheduleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TimeScheduleId);
		}
		num += entityIds_.CalculateSize(_repeated_entityIds_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TimeScheduleTriggerNotify other)
	{
		if (other != null)
		{
			if (other.TimeScheduleId != 0)
			{
				TimeScheduleId = other.TimeScheduleId;
			}
			entityIds_.Add((IEnumerable<long>)other.entityIds_);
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
			case 80u:
				TimeScheduleId = input.ReadInt32();
				break;
			case 104u:
			case 106u:
				entityIds_.AddEntriesFrom(ref input, _repeated_entityIds_codec);
				break;
			}
		}
	}
}
