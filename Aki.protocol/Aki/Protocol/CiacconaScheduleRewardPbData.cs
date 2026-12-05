using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class CiacconaScheduleRewardPbData : IMessage<CiacconaScheduleRewardPbData>, IMessage, IEquatable<CiacconaScheduleRewardPbData>, IDeepCloneable<CiacconaScheduleRewardPbData>, IBufferMessage
{
	private static readonly MessageParser<CiacconaScheduleRewardPbData> _parser = new MessageParser<CiacconaScheduleRewardPbData>((Func<CiacconaScheduleRewardPbData>)(() => new CiacconaScheduleRewardPbData()));

	private UnknownFieldSet _unknownFields;

	public const int RewardIdFieldNumber = 1;

	private int rewardId_;

	public const int CanRewardFieldNumber = 2;

	private bool canReward_;

	public const int TakeRewardFieldNumber = 3;

	private bool takeReward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<CiacconaScheduleRewardPbData> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardId
	{
		get
		{
			return rewardId_;
		}
		set
		{
			rewardId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanReward
	{
		get
		{
			return canReward_;
		}
		set
		{
			canReward_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool TakeReward
	{
		get
		{
			return takeReward_;
		}
		set
		{
			takeReward_ = value;
		}
	}

	public static CiacconaScheduleRewardPbData Create()
	{
		return new CiacconaScheduleRewardPbData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaScheduleRewardPbData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaScheduleRewardPbData(CiacconaScheduleRewardPbData other)
		: this()
	{
		rewardId_ = other.rewardId_;
		canReward_ = other.canReward_;
		takeReward_ = other.takeReward_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CiacconaScheduleRewardPbData Clone()
	{
		return new CiacconaScheduleRewardPbData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as CiacconaScheduleRewardPbData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CiacconaScheduleRewardPbData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (RewardId != other.RewardId)
		{
			return false;
		}
		if (CanReward != other.CanReward)
		{
			return false;
		}
		if (TakeReward != other.TakeReward)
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
		if (RewardId != 0)
		{
			num ^= RewardId.GetHashCode();
		}
		if (CanReward)
		{
			num ^= CanReward.GetHashCode();
		}
		if (TakeReward)
		{
			num ^= TakeReward.GetHashCode();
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
		if (RewardId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(RewardId);
		}
		if (CanReward)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(CanReward);
		}
		if (TakeReward)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(TakeReward);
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
		if (RewardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardId);
		}
		if (CanReward)
		{
			num += 2;
		}
		if (TakeReward)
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
	public void MergeFrom(CiacconaScheduleRewardPbData other)
	{
		if (other != null)
		{
			if (other.RewardId != 0)
			{
				RewardId = other.RewardId;
			}
			if (other.CanReward)
			{
				CanReward = other.CanReward;
			}
			if (other.TakeReward)
			{
				TakeReward = other.TakeReward;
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
				RewardId = input.ReadInt32();
				break;
			case 16u:
				CanReward = input.ReadBool();
				break;
			case 24u:
				TakeReward = input.ReadBool();
				break;
			}
		}
	}
}
