using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResMoodUpdateNotify)]
public sealed class RogueResMoodUpdateNotify : IMessage<RogueResMoodUpdateNotify>, IMessage, IEquatable<RogueResMoodUpdateNotify>, IDeepCloneable<RogueResMoodUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MoodFieldNumber = 4;

	private int mood_;

	public const int MoodRuleIdFieldNumber = 6;

	private int moodRuleId_;

	public const int EventTypeFieldNumber = 13;

	private int eventType_;

	public const int IgnorePerformanceFieldNumber = 1;

	private bool ignorePerformance_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Mood
	{
		get
		{
			return mood_;
		}
		set
		{
			mood_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MoodRuleId
	{
		get
		{
			return moodRuleId_;
		}
		set
		{
			moodRuleId_ = value;
		}
	}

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IgnorePerformance
	{
		get
		{
			return ignorePerformance_;
		}
		set
		{
			ignorePerformance_ = value;
		}
	}

	public static RogueResMoodUpdateNotify Create()
	{
		return new RogueResMoodUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResMoodUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResMoodUpdateNotify(RogueResMoodUpdateNotify other)
		: this()
	{
		mood_ = other.mood_;
		moodRuleId_ = other.moodRuleId_;
		eventType_ = other.eventType_;
		ignorePerformance_ = other.ignorePerformance_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResMoodUpdateNotify Clone()
	{
		return new RogueResMoodUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResMoodUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResMoodUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Mood != other.Mood)
		{
			return false;
		}
		if (MoodRuleId != other.MoodRuleId)
		{
			return false;
		}
		if (EventType != other.EventType)
		{
			return false;
		}
		if (IgnorePerformance != other.IgnorePerformance)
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
		if (Mood != 0)
		{
			num ^= Mood.GetHashCode();
		}
		if (MoodRuleId != 0)
		{
			num ^= MoodRuleId.GetHashCode();
		}
		if (EventType != 0)
		{
			num ^= EventType.GetHashCode();
		}
		if (IgnorePerformance)
		{
			num ^= IgnorePerformance.GetHashCode();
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
		if (IgnorePerformance)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IgnorePerformance);
		}
		if (Mood != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Mood);
		}
		if (MoodRuleId != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(MoodRuleId);
		}
		if (EventType != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(EventType);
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
		if (Mood != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Mood);
		}
		if (MoodRuleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MoodRuleId);
		}
		if (EventType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EventType);
		}
		if (IgnorePerformance)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResMoodUpdateNotify other)
	{
		if (other != null)
		{
			if (other.Mood != 0)
			{
				Mood = other.Mood;
			}
			if (other.MoodRuleId != 0)
			{
				MoodRuleId = other.MoodRuleId;
			}
			if (other.EventType != 0)
			{
				EventType = other.EventType;
			}
			if (other.IgnorePerformance)
			{
				IgnorePerformance = other.IgnorePerformance;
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
			case 8u:
				IgnorePerformance = input.ReadBool();
				break;
			case 32u:
				Mood = input.ReadInt32();
				break;
			case 48u:
				MoodRuleId = input.ReadInt32();
				break;
			case 104u:
				EventType = input.ReadInt32();
				break;
			}
		}
	}
}
