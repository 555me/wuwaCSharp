using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class OneTimePointRewardActivityData : IMessage<OneTimePointRewardActivityData>, IMessage, IEquatable<OneTimePointRewardActivityData>, IDeepCloneable<OneTimePointRewardActivityData>, IBufferMessage
{
	private static readonly MessageParser<OneTimePointRewardActivityData> _parser = new MessageParser<OneTimePointRewardActivityData>((Func<OneTimePointRewardActivityData>)(() => new OneTimePointRewardActivityData()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int RewardTimeFieldNumber = 2;

	private long rewardTime_;

	public const int RewardedFieldNumber = 3;

	private bool rewarded_;

	public const int CanGetRewardFieldNumber = 4;

	private bool canGetReward_;

	public const int TaskFieldNumber = 5;

	private ConditionTask task_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OneTimePointRewardActivityData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RewardTime
	{
		get
		{
			return rewardTime_;
		}
		set
		{
			rewardTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Rewarded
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
	public bool CanGetReward
	{
		get
		{
			return canGetReward_;
		}
		set
		{
			canGetReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConditionTask Task
	{
		get
		{
			return task_;
		}
		set
		{
			task_ = value;
		}
	}

	public static OneTimePointRewardActivityData Create()
	{
		return new OneTimePointRewardActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneTimePointRewardActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneTimePointRewardActivityData(OneTimePointRewardActivityData other)
		: this()
	{
		id_ = other.id_;
		rewardTime_ = other.rewardTime_;
		rewarded_ = other.rewarded_;
		canGetReward_ = other.canGetReward_;
		task_ = ((other.task_ != null) ? other.task_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OneTimePointRewardActivityData Clone()
	{
		return new OneTimePointRewardActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as OneTimePointRewardActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(OneTimePointRewardActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Id != other.Id)
		{
			return false;
		}
		if (RewardTime != other.RewardTime)
		{
			return false;
		}
		if (Rewarded != other.Rewarded)
		{
			return false;
		}
		if (CanGetReward != other.CanGetReward)
		{
			return false;
		}
		if (!object.Equals(Task, other.Task))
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
		if (Id != 0)
		{
			num ^= Id.GetHashCode();
		}
		if (RewardTime != 0L)
		{
			num ^= RewardTime.GetHashCode();
		}
		if (Rewarded)
		{
			num ^= Rewarded.GetHashCode();
		}
		if (CanGetReward)
		{
			num ^= CanGetReward.GetHashCode();
		}
		if (task_ != null)
		{
			num ^= Task.GetHashCode();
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
		if (Id != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(Id);
		}
		if (RewardTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(RewardTime);
		}
		if (Rewarded)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(Rewarded);
		}
		if (CanGetReward)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(CanGetReward);
		}
		if (task_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)Task);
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
		if (Id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Id);
		}
		if (RewardTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RewardTime);
		}
		if (Rewarded)
		{
			num += 2;
		}
		if (CanGetReward)
		{
			num += 2;
		}
		if (task_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Task);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OneTimePointRewardActivityData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.RewardTime != 0L)
		{
			RewardTime = other.RewardTime;
		}
		if (other.Rewarded)
		{
			Rewarded = other.Rewarded;
		}
		if (other.CanGetReward)
		{
			CanGetReward = other.CanGetReward;
		}
		if (other.task_ != null)
		{
			if (task_ == null)
			{
				Task = new ConditionTask();
			}
			Task.MergeFrom(other.Task);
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
			case 8u:
				Id = input.ReadInt32();
				break;
			case 16u:
				RewardTime = input.ReadInt64();
				break;
			case 24u:
				Rewarded = input.ReadBool();
				break;
			case 32u:
				CanGetReward = input.ReadBool();
				break;
			case 42u:
				if (task_ == null)
				{
					Task = new ConditionTask();
				}
				input.ReadMessage((IMessage)(object)Task);
				break;
			}
		}
	}
}
