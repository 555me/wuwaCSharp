using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AbyssInfo : IMessage<AbyssInfo>, IMessage, IEquatable<AbyssInfo>, IDeepCloneable<AbyssInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int RoleListFieldNumber = 1;

	private static readonly FieldCodec<AbyssRoleInfo> _repeated_roleList_codec = FieldCodec.ForMessage<AbyssRoleInfo>(10u, AbyssRoleInfo.Parser);

	private readonly RepeatedField<AbyssRoleInfo> roleList_ = new RepeatedField<AbyssRoleInfo>();

	public const int PluginItemsFieldNumber = 2;

	private static readonly FieldCodec<AbyssPluginItemInfo> _repeated_pluginItems_codec = FieldCodec.ForMessage<AbyssPluginItemInfo>(18u, AbyssPluginItemInfo.Parser);

	private readonly RepeatedField<AbyssPluginItemInfo> pluginItems_ = new RepeatedField<AbyssPluginItemInfo>();

	public const int RewardInfoFieldNumber = 3;

	private static readonly FieldCodec<AbyssRewardInfo> _repeated_rewardInfo_codec = FieldCodec.ForMessage<AbyssRewardInfo>(26u, AbyssRewardInfo.Parser);

	private readonly RepeatedField<AbyssRewardInfo> rewardInfo_ = new RepeatedField<AbyssRewardInfo>();

	public const int UnlockChallengeIdsFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_unlockChallengeIds_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> unlockChallengeIds_ = new RepeatedField<int>();

	public const int LikeCountFieldNumber = 5;

	private int likeCount_;

	public const int ChallengeInfosFieldNumber = 6;

	private static readonly FieldCodec<AbyssChallenge> _repeated_challengeInfos_codec = FieldCodec.ForMessage<AbyssChallenge>(50u, AbyssChallenge.Parser);

	private readonly RepeatedField<AbyssChallenge> challengeInfos_ = new RepeatedField<AbyssChallenge>();

	public const int LimitBeginTimeFieldNumber = 7;

	private long limitBeginTime_;

	public const int LimitEndTimeFieldNumber = 8;

	private long limitEndTime_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AbyssRoleInfo> RoleList => roleList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AbyssPluginItemInfo> PluginItems => pluginItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AbyssRewardInfo> RewardInfo => rewardInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockChallengeIds => unlockChallengeIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LikeCount
	{
		get
		{
			return likeCount_;
		}
		set
		{
			likeCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<AbyssChallenge> ChallengeInfos => challengeInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitBeginTime
	{
		get
		{
			return limitBeginTime_;
		}
		set
		{
			limitBeginTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LimitEndTime
	{
		get
		{
			return limitEndTime_;
		}
		set
		{
			limitEndTime_ = value;
		}
	}

	public static AbyssInfo Create()
	{
		return new AbyssInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssInfo(AbyssInfo other)
		: this()
	{
		roleList_ = other.roleList_.Clone();
		pluginItems_ = other.pluginItems_.Clone();
		rewardInfo_ = other.rewardInfo_.Clone();
		unlockChallengeIds_ = other.unlockChallengeIds_.Clone();
		likeCount_ = other.likeCount_;
		challengeInfos_ = other.challengeInfos_.Clone();
		limitBeginTime_ = other.limitBeginTime_;
		limitEndTime_ = other.limitEndTime_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssInfo Clone()
	{
		return new AbyssInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!roleList_.Equals(other.roleList_))
		{
			return false;
		}
		if (!pluginItems_.Equals(other.pluginItems_))
		{
			return false;
		}
		if (!rewardInfo_.Equals(other.rewardInfo_))
		{
			return false;
		}
		if (!unlockChallengeIds_.Equals(other.unlockChallengeIds_))
		{
			return false;
		}
		if (LikeCount != other.LikeCount)
		{
			return false;
		}
		if (!challengeInfos_.Equals(other.challengeInfos_))
		{
			return false;
		}
		if (LimitBeginTime != other.LimitBeginTime)
		{
			return false;
		}
		if (LimitEndTime != other.LimitEndTime)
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
		num ^= ((object)roleList_).GetHashCode();
		num ^= ((object)pluginItems_).GetHashCode();
		num ^= ((object)rewardInfo_).GetHashCode();
		num ^= ((object)unlockChallengeIds_).GetHashCode();
		if (LikeCount != 0)
		{
			num ^= LikeCount.GetHashCode();
		}
		num ^= ((object)challengeInfos_).GetHashCode();
		if (LimitBeginTime != 0L)
		{
			num ^= LimitBeginTime.GetHashCode();
		}
		if (LimitEndTime != 0L)
		{
			num ^= LimitEndTime.GetHashCode();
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
		roleList_.WriteTo(ref output, _repeated_roleList_codec);
		pluginItems_.WriteTo(ref output, _repeated_pluginItems_codec);
		rewardInfo_.WriteTo(ref output, _repeated_rewardInfo_codec);
		unlockChallengeIds_.WriteTo(ref output, _repeated_unlockChallengeIds_codec);
		if (LikeCount != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(LikeCount);
		}
		challengeInfos_.WriteTo(ref output, _repeated_challengeInfos_codec);
		if (LimitBeginTime != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(LimitBeginTime);
		}
		if (LimitEndTime != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(LimitEndTime);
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
		num += roleList_.CalculateSize(_repeated_roleList_codec);
		num += pluginItems_.CalculateSize(_repeated_pluginItems_codec);
		num += rewardInfo_.CalculateSize(_repeated_rewardInfo_codec);
		num += unlockChallengeIds_.CalculateSize(_repeated_unlockChallengeIds_codec);
		if (LikeCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LikeCount);
		}
		num += challengeInfos_.CalculateSize(_repeated_challengeInfos_codec);
		if (LimitBeginTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitBeginTime);
		}
		if (LimitEndTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LimitEndTime);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AbyssInfo other)
	{
		if (other != null)
		{
			roleList_.Add((IEnumerable<AbyssRoleInfo>)other.roleList_);
			pluginItems_.Add((IEnumerable<AbyssPluginItemInfo>)other.pluginItems_);
			rewardInfo_.Add((IEnumerable<AbyssRewardInfo>)other.rewardInfo_);
			unlockChallengeIds_.Add((IEnumerable<int>)other.unlockChallengeIds_);
			if (other.LikeCount != 0)
			{
				LikeCount = other.LikeCount;
			}
			challengeInfos_.Add((IEnumerable<AbyssChallenge>)other.challengeInfos_);
			if (other.LimitBeginTime != 0L)
			{
				LimitBeginTime = other.LimitBeginTime;
			}
			if (other.LimitEndTime != 0L)
			{
				LimitEndTime = other.LimitEndTime;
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
			case 10u:
				roleList_.AddEntriesFrom(ref input, _repeated_roleList_codec);
				break;
			case 18u:
				pluginItems_.AddEntriesFrom(ref input, _repeated_pluginItems_codec);
				break;
			case 26u:
				rewardInfo_.AddEntriesFrom(ref input, _repeated_rewardInfo_codec);
				break;
			case 32u:
			case 34u:
				unlockChallengeIds_.AddEntriesFrom(ref input, _repeated_unlockChallengeIds_codec);
				break;
			case 40u:
				LikeCount = input.ReadInt32();
				break;
			case 50u:
				challengeInfos_.AddEntriesFrom(ref input, _repeated_challengeInfos_codec);
				break;
			case 56u:
				LimitBeginTime = input.ReadInt64();
				break;
			case 64u:
				LimitEndTime = input.ReadInt64();
				break;
			}
		}
	}
}
