using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.HonamiStoryPollutionUpdateNotify)]
public sealed class HonamiStoryPollutionUpdateNotify : IMessage<HonamiStoryPollutionUpdateNotify>, IMessage, IEquatable<HonamiStoryPollutionUpdateNotify>, IDeepCloneable<HonamiStoryPollutionUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PollutionLevelFieldNumber = 14;

	private int pollutionLevel_;

	public const int PollutionStartTimeFieldNumber = 6;

	private long pollutionStartTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PollutionLevel
	{
		get
		{
			return pollutionLevel_;
		}
		set
		{
			pollutionLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long PollutionStartTime
	{
		get
		{
			return pollutionStartTime_;
		}
		set
		{
			pollutionStartTime_ = value;
		}
	}

	public static HonamiStoryPollutionUpdateNotify Create()
	{
		return new HonamiStoryPollutionUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryPollutionUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryPollutionUpdateNotify(HonamiStoryPollutionUpdateNotify other)
		: this()
	{
		pollutionLevel_ = other.pollutionLevel_;
		pollutionStartTime_ = other.pollutionStartTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryPollutionUpdateNotify Clone()
	{
		return new HonamiStoryPollutionUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryPollutionUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryPollutionUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PollutionLevel != other.PollutionLevel)
		{
			return false;
		}
		if (PollutionStartTime != other.PollutionStartTime)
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
		if (PollutionLevel != 0)
		{
			num ^= PollutionLevel.GetHashCode();
		}
		if (PollutionStartTime != 0L)
		{
			num ^= PollutionStartTime.GetHashCode();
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
		if (PollutionStartTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(PollutionStartTime);
		}
		if (PollutionLevel != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(PollutionLevel);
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
		if (PollutionLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PollutionLevel);
		}
		if (PollutionStartTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(PollutionStartTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryPollutionUpdateNotify other)
	{
		if (other != null)
		{
			if (other.PollutionLevel != 0)
			{
				PollutionLevel = other.PollutionLevel;
			}
			if (other.PollutionStartTime != 0L)
			{
				PollutionStartTime = other.PollutionStartTime;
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
			case 48u:
				PollutionStartTime = input.ReadInt64();
				break;
			case 112u:
				PollutionLevel = input.ReadInt32();
				break;
			}
		}
	}
}
