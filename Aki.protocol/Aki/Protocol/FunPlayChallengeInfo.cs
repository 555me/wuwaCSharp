using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FunPlayChallengeInfo : IMessage<FunPlayChallengeInfo>, IMessage, IEquatable<FunPlayChallengeInfo>, IDeepCloneable<FunPlayChallengeInfo>, IBufferMessage
{
	private static readonly MessageParser<FunPlayChallengeInfo> _parser = new MessageParser<FunPlayChallengeInfo>((Func<FunPlayChallengeInfo>)(() => new FunPlayChallengeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 1;

	private int challengeId_;

	public const int UnlockTimeFieldNumber = 2;

	private long unlockTime_;

	public const int RewardStatusFieldNumber = 3;

	private FunPlayChallengeRewardStatus rewardStatus_;

	public const int SharpCommentIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_sharpCommentIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> sharpCommentIds_ = new RepeatedField<int>();

	public const int FinishTimeFieldNumber = 5;

	private long finishTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FunPlayChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChallengeId
	{
		get
		{
			return challengeId_;
		}
		set
		{
			challengeId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long UnlockTime
	{
		get
		{
			return unlockTime_;
		}
		set
		{
			unlockTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FunPlayChallengeRewardStatus RewardStatus
	{
		get
		{
			return rewardStatus_;
		}
		set
		{
			rewardStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SharpCommentIds => sharpCommentIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long FinishTime
	{
		get
		{
			return finishTime_;
		}
		set
		{
			finishTime_ = value;
		}
	}

	public static FunPlayChallengeInfo Create()
	{
		return new FunPlayChallengeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FunPlayChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FunPlayChallengeInfo(FunPlayChallengeInfo other)
		: this()
	{
		challengeId_ = other.challengeId_;
		unlockTime_ = other.unlockTime_;
		rewardStatus_ = other.rewardStatus_;
		sharpCommentIds_ = other.sharpCommentIds_.Clone();
		finishTime_ = other.finishTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FunPlayChallengeInfo Clone()
	{
		return new FunPlayChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FunPlayChallengeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FunPlayChallengeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (RewardStatus != other.RewardStatus)
		{
			return false;
		}
		if (!sharpCommentIds_.Equals(other.sharpCommentIds_))
		{
			return false;
		}
		if (FinishTime != other.FinishTime)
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
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (RewardStatus != FunPlayChallengeRewardStatus.FunPlayCanNoReward)
		{
			num ^= RewardStatus.GetHashCode();
		}
		num ^= ((object)sharpCommentIds_).GetHashCode();
		if (FinishTime != 0L)
		{
			num ^= FinishTime.GetHashCode();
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
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ChallengeId);
		}
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(UnlockTime);
		}
		if (RewardStatus != FunPlayChallengeRewardStatus.FunPlayCanNoReward)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)RewardStatus);
		}
		sharpCommentIds_.WriteTo(ref output, _repeated_sharpCommentIds_codec);
		if (FinishTime != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(FinishTime);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (RewardStatus != FunPlayChallengeRewardStatus.FunPlayCanNoReward)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)RewardStatus);
		}
		num += sharpCommentIds_.CalculateSize(_repeated_sharpCommentIds_codec);
		if (FinishTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(FinishTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FunPlayChallengeInfo other)
	{
		if (other != null)
		{
			if (other.ChallengeId != 0)
			{
				ChallengeId = other.ChallengeId;
			}
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
			}
			if (other.RewardStatus != FunPlayChallengeRewardStatus.FunPlayCanNoReward)
			{
				RewardStatus = other.RewardStatus;
			}
			sharpCommentIds_.Add((IEnumerable<int>)other.sharpCommentIds_);
			if (other.FinishTime != 0L)
			{
				FinishTime = other.FinishTime;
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
				ChallengeId = input.ReadInt32();
				break;
			case 16u:
				UnlockTime = input.ReadInt64();
				break;
			case 24u:
				RewardStatus = (FunPlayChallengeRewardStatus)input.ReadEnum();
				break;
			case 32u:
			case 34u:
				sharpCommentIds_.AddEntriesFrom(ref input, _repeated_sharpCommentIds_codec);
				break;
			case 40u:
				FinishTime = input.ReadInt64();
				break;
			}
		}
	}
}
