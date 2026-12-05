using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoverRogueUpdateReviveTimesNotify)]
public sealed class RoverRogueUpdateReviveTimesNotify : IMessage<RoverRogueUpdateReviveTimesNotify>, IMessage, IEquatable<RoverRogueUpdateReviveTimesNotify>, IDeepCloneable<RoverRogueUpdateReviveTimesNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ReviveTimesFieldNumber = 12;

	private int reviveTimes_;

	public const int ReviveTimesMaxFieldNumber = 14;

	private int reviveTimesMax_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReviveTimes
	{
		get
		{
			return reviveTimes_;
		}
		set
		{
			reviveTimes_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ReviveTimesMax
	{
		get
		{
			return reviveTimesMax_;
		}
		set
		{
			reviveTimesMax_ = value;
		}
	}

	public static RoverRogueUpdateReviveTimesNotify Create()
	{
		return new RoverRogueUpdateReviveTimesNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueUpdateReviveTimesNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueUpdateReviveTimesNotify(RoverRogueUpdateReviveTimesNotify other)
		: this()
	{
		reviveTimes_ = other.reviveTimes_;
		reviveTimesMax_ = other.reviveTimesMax_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoverRogueUpdateReviveTimesNotify Clone()
	{
		return new RoverRogueUpdateReviveTimesNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoverRogueUpdateReviveTimesNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoverRogueUpdateReviveTimesNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ReviveTimes != other.ReviveTimes)
		{
			return false;
		}
		if (ReviveTimesMax != other.ReviveTimesMax)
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
		if (ReviveTimes != 0)
		{
			num ^= ReviveTimes.GetHashCode();
		}
		if (ReviveTimesMax != 0)
		{
			num ^= ReviveTimesMax.GetHashCode();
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
		if (ReviveTimes != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(ReviveTimes);
		}
		if (ReviveTimesMax != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(ReviveTimesMax);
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
		if (ReviveTimes != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReviveTimes);
		}
		if (ReviveTimesMax != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ReviveTimesMax);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoverRogueUpdateReviveTimesNotify other)
	{
		if (other != null)
		{
			if (other.ReviveTimes != 0)
			{
				ReviveTimes = other.ReviveTimes;
			}
			if (other.ReviveTimesMax != 0)
			{
				ReviveTimesMax = other.ReviveTimesMax;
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
			case 96u:
				ReviveTimes = input.ReadInt32();
				break;
			case 112u:
				ReviveTimesMax = input.ReadInt32();
				break;
			}
		}
	}
}
