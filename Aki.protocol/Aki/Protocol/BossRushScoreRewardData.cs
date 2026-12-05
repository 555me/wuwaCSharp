using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class BossRushScoreRewardData : IMessage<BossRushScoreRewardData>, IMessage, IEquatable<BossRushScoreRewardData>, IDeepCloneable<BossRushScoreRewardData>, IBufferMessage
{
	private static readonly MessageParser<BossRushScoreRewardData> _parser = new MessageParser<BossRushScoreRewardData>((Func<BossRushScoreRewardData>)(() => new BossRushScoreRewardData()));

	private UnknownFieldSet _unknownFields;

	public const int RewardIdFieldNumber = 1;

	private int rewardId_;

	public const int RewardClaimStatusFieldNumber = 2;

	private BossRushRewardClaimStatus rewardClaimStatus_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BossRushScoreRewardData> Parser => _parser;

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
	public BossRushRewardClaimStatus RewardClaimStatus
	{
		get
		{
			return rewardClaimStatus_;
		}
		set
		{
			rewardClaimStatus_ = value;
		}
	}

	public static BossRushScoreRewardData Create()
	{
		return new BossRushScoreRewardData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushScoreRewardData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushScoreRewardData(BossRushScoreRewardData other)
		: this()
	{
		rewardId_ = other.rewardId_;
		rewardClaimStatus_ = other.rewardClaimStatus_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BossRushScoreRewardData Clone()
	{
		return new BossRushScoreRewardData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as BossRushScoreRewardData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BossRushScoreRewardData other)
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
		if (RewardClaimStatus != other.RewardClaimStatus)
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
		if (RewardClaimStatus != BossRushRewardClaimStatus.Incomplete)
		{
			num ^= RewardClaimStatus.GetHashCode();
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
		if (RewardClaimStatus != BossRushRewardClaimStatus.Incomplete)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)RewardClaimStatus);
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
		if (RewardClaimStatus != BossRushRewardClaimStatus.Incomplete)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RewardClaimStatus);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BossRushScoreRewardData other)
	{
		if (other != null)
		{
			if (other.RewardId != 0)
			{
				RewardId = other.RewardId;
			}
			if (other.RewardClaimStatus != BossRushRewardClaimStatus.Incomplete)
			{
				RewardClaimStatus = other.RewardClaimStatus;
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
				RewardClaimStatus = (BossRushRewardClaimStatus)input.ReadEnum();
				break;
			}
		}
	}
}
