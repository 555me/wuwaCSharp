using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloroRanchStageStart : IMessage<FloroRanchStageStart>, IMessage, IEquatable<FloroRanchStageStart>, IDeepCloneable<FloroRanchStageStart>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetFieldNumber = 1;

	private long target_;

	public const int DayCountFieldNumber = 2;

	private int dayCount_;

	public const int RewardFieldNumber = 3;

	private long reward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Target
	{
		get
		{
			return target_;
		}
		set
		{
			target_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DayCount
	{
		get
		{
			return dayCount_;
		}
		set
		{
			dayCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long Reward
	{
		get
		{
			return reward_;
		}
		set
		{
			reward_ = value;
		}
	}

	public static FloroRanchStageStart Create()
	{
		return new FloroRanchStageStart();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchStageStart()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchStageStart(FloroRanchStageStart other)
		: this()
	{
		target_ = other.target_;
		dayCount_ = other.dayCount_;
		reward_ = other.reward_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchStageStart Clone()
	{
		return new FloroRanchStageStart(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchStageStart);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchStageStart other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Target != other.Target)
		{
			return false;
		}
		if (DayCount != other.DayCount)
		{
			return false;
		}
		if (Reward != other.Reward)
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
		if (Target != 0L)
		{
			num ^= Target.GetHashCode();
		}
		if (DayCount != 0)
		{
			num ^= DayCount.GetHashCode();
		}
		if (Reward != 0L)
		{
			num ^= Reward.GetHashCode();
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
		if (Target != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(Target);
		}
		if (DayCount != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(DayCount);
		}
		if (Reward != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(Reward);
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
		if (Target != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Target);
		}
		if (DayCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DayCount);
		}
		if (Reward != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(Reward);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchStageStart other)
	{
		if (other != null)
		{
			if (other.Target != 0L)
			{
				Target = other.Target;
			}
			if (other.DayCount != 0)
			{
				DayCount = other.DayCount;
			}
			if (other.Reward != 0L)
			{
				Reward = other.Reward;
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
				Target = input.ReadInt64();
				break;
			case 16u:
				DayCount = input.ReadInt32();
				break;
			case 24u:
				Reward = input.ReadInt64();
				break;
			}
		}
	}
}
