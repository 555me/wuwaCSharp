using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ConsumptiveTaskReward : IMessage<ConsumptiveTaskReward>, IMessage, IEquatable<ConsumptiveTaskReward>, IDeepCloneable<ConsumptiveTaskReward>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RewardedFieldNumber = 1;

	private int rewarded_;

	public const int WaitRewardFieldNumber = 2;

	private int waitReward_;

	public const int MaxRewardFieldNumber = 3;

	private int maxReward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Rewarded
	{
		get
		{
			return rewarded_;
		}
		set
		{
			rewarded_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int WaitReward
	{
		get
		{
			return waitReward_;
		}
		set
		{
			waitReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxReward
	{
		get
		{
			return maxReward_;
		}
		set
		{
			maxReward_ = value;
		}
	}

	public static ConsumptiveTaskReward Create()
	{
		return new ConsumptiveTaskReward();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveTaskReward()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveTaskReward(ConsumptiveTaskReward other)
		: this()
	{
		rewarded_ = other.rewarded_;
		waitReward_ = other.waitReward_;
		maxReward_ = other.maxReward_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConsumptiveTaskReward Clone()
	{
		return new ConsumptiveTaskReward(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConsumptiveTaskReward);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConsumptiveTaskReward other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Rewarded != other.Rewarded)
		{
			return false;
		}
		if (WaitReward != other.WaitReward)
		{
			return false;
		}
		if (MaxReward != other.MaxReward)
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
		if (Rewarded != 0)
		{
			num ^= Rewarded.GetHashCode();
		}
		if (WaitReward != 0)
		{
			num ^= WaitReward.GetHashCode();
		}
		if (MaxReward != 0)
		{
			num ^= MaxReward.GetHashCode();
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
		if (Rewarded != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Rewarded);
		}
		if (WaitReward != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(WaitReward);
		}
		if (MaxReward != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(MaxReward);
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
		if (Rewarded != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Rewarded);
		}
		if (WaitReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(WaitReward);
		}
		if (MaxReward != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxReward);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConsumptiveTaskReward other)
	{
		if (other != null)
		{
			if (other.Rewarded != 0)
			{
				Rewarded = other.Rewarded;
			}
			if (other.WaitReward != 0)
			{
				WaitReward = other.WaitReward;
			}
			if (other.MaxReward != 0)
			{
				MaxReward = other.MaxReward;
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
				Rewarded = input.ReadInt32();
				break;
			case 16u:
				WaitReward = input.ReadInt32();
				break;
			case 24u:
				MaxReward = input.ReadInt32();
				break;
			}
		}
	}
}
