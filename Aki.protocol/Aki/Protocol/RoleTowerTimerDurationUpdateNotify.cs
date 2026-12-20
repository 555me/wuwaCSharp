using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleTowerTimerDurationUpdateNotify)]
public sealed class RoleTowerTimerDurationUpdateNotify : IMessage<RoleTowerTimerDurationUpdateNotify>, IMessage, IEquatable<RoleTowerTimerDurationUpdateNotify>, IDeepCloneable<RoleTowerTimerDurationUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DurationUpdatesFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_durationUpdates_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> durationUpdates_ = new RepeatedField<int>();

	public const int TimeDataFieldNumber = 5;

	private RoleTowerTimerData timeData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> DurationUpdates => durationUpdates_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTimerData TimeData
	{
		get
		{
			return timeData_;
		}
		set
		{
			timeData_ = value;
		}
	}

	public static RoleTowerTimerDurationUpdateNotify Create()
	{
		return new RoleTowerTimerDurationUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTimerDurationUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTimerDurationUpdateNotify(RoleTowerTimerDurationUpdateNotify other)
		: this()
	{
		durationUpdates_ = other.durationUpdates_.Clone();
		timeData_ = ((other.timeData_ != null) ? other.timeData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTimerDurationUpdateNotify Clone()
	{
		return new RoleTowerTimerDurationUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerTimerDurationUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerTimerDurationUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!durationUpdates_.Equals(other.durationUpdates_))
		{
			return false;
		}
		if (!object.Equals(TimeData, other.TimeData))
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
		num ^= ((object)durationUpdates_).GetHashCode();
		if (timeData_ != null)
		{
			num ^= TimeData.GetHashCode();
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
		durationUpdates_.WriteTo(ref output, _repeated_durationUpdates_codec);
		if (timeData_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)TimeData);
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
		num += durationUpdates_.CalculateSize(_repeated_durationUpdates_codec);
		if (timeData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TimeData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerTimerDurationUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		durationUpdates_.Add((IEnumerable<int>)other.durationUpdates_);
		if (other.timeData_ != null)
		{
			if (timeData_ == null)
			{
				TimeData = new RoleTowerTimerData();
			}
			TimeData.MergeFrom(other.TimeData);
		}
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
			case 24u:
			case 26u:
				durationUpdates_.AddEntriesFrom(ref input, _repeated_durationUpdates_codec);
				break;
			case 42u:
				if (timeData_ == null)
				{
					TimeData = new RoleTowerTimerData();
				}
				input.ReadMessage((IMessage)(object)TimeData);
				break;
			}
		}
	}
}
