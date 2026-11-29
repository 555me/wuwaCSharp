using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RogueResMoodRangeUpdateNotify)]
public sealed class RogueResMoodRangeUpdateNotify : IMessage<RogueResMoodRangeUpdateNotify>, IMessage, IEquatable<RogueResMoodRangeUpdateNotify>, IDeepCloneable<RogueResMoodRangeUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MaxMoodFieldNumber = 13;

	private int maxMood_;

	public const int MinMoodFieldNumber = 6;

	private int minMood_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxMood
	{
		get
		{
			return maxMood_;
		}
		set
		{
			maxMood_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinMood
	{
		get
		{
			return minMood_;
		}
		set
		{
			minMood_ = value;
		}
	}

	public static RogueResMoodRangeUpdateNotify Create()
	{
		return new RogueResMoodRangeUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResMoodRangeUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResMoodRangeUpdateNotify(RogueResMoodRangeUpdateNotify other)
		: this()
	{
		maxMood_ = other.maxMood_;
		minMood_ = other.minMood_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueResMoodRangeUpdateNotify Clone()
	{
		return new RogueResMoodRangeUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RogueResMoodRangeUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RogueResMoodRangeUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (MaxMood != other.MaxMood)
		{
			return false;
		}
		if (MinMood != other.MinMood)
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
		if (MaxMood != 0)
		{
			num ^= MaxMood.GetHashCode();
		}
		if (MinMood != 0)
		{
			num ^= MinMood.GetHashCode();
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
		if (MinMood != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(MinMood);
		}
		if (MaxMood != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(MaxMood);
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
		if (MaxMood != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxMood);
		}
		if (MinMood != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinMood);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RogueResMoodRangeUpdateNotify other)
	{
		if (other != null)
		{
			if (other.MaxMood != 0)
			{
				MaxMood = other.MaxMood;
			}
			if (other.MinMood != 0)
			{
				MinMood = other.MinMood;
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
				MinMood = input.ReadInt32();
				break;
			case 104u:
				MaxMood = input.ReadInt32();
				break;
			}
		}
	}
}
