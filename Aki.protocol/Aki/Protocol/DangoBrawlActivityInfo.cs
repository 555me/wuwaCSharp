using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DangoBrawlActivityInfo : IMessage<DangoBrawlActivityInfo>, IMessage, IEquatable<DangoBrawlActivityInfo>, IDeepCloneable<DangoBrawlActivityInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ConditionTasksFieldNumber = 1;

	private static readonly FieldCodec<ConditionTask> _repeated_conditionTasks_codec = FieldCodec.ForMessage<ConditionTask>(10u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> conditionTasks_ = new RepeatedField<ConditionTask>();

	public const int UnlockedRoleIdsFieldNumber = 2;

	private static readonly FieldCodec<int> _repeated_unlockedRoleIds_codec = FieldCodec.ForInt32(18u);

	private readonly RepeatedField<int> unlockedRoleIds_ = new RepeatedField<int>();

	public const int UnlockedItemIdsFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unlockedItemIds_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unlockedItemIds_ = new RepeatedField<int>();

	public const int ChallengeInfosFieldNumber = 4;

	private static readonly FieldCodec<DangoBrawlChallengeInfo> _repeated_challengeInfos_codec = FieldCodec.ForMessage<DangoBrawlChallengeInfo>(34u, DangoBrawlChallengeInfo.Parser);

	private readonly RepeatedField<DangoBrawlChallengeInfo> challengeInfos_ = new RepeatedField<DangoBrawlChallengeInfo>();

	public const int SaveMatchBriefFieldNumber = 5;

	private DangoBrawlSaveMatchBrief saveMatchBrief_;

	public const int RewardScoreIdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_rewardScoreIds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> rewardScoreIds_ = new RepeatedField<int>();

	public const int LimitCoinCostFieldNumber = 7;

	private int limitCoinCost_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> ConditionTasks => conditionTasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockedRoleIds => unlockedRoleIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockedItemIds => unlockedItemIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DangoBrawlChallengeInfo> ChallengeInfos => challengeInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlSaveMatchBrief SaveMatchBrief
	{
		get
		{
			return saveMatchBrief_;
		}
		set
		{
			saveMatchBrief_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> RewardScoreIds => rewardScoreIds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LimitCoinCost
	{
		get
		{
			return limitCoinCost_;
		}
		set
		{
			limitCoinCost_ = value;
		}
	}

	public static DangoBrawlActivityInfo Create()
	{
		return new DangoBrawlActivityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlActivityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlActivityInfo(DangoBrawlActivityInfo other)
		: this()
	{
		conditionTasks_ = other.conditionTasks_.Clone();
		unlockedRoleIds_ = other.unlockedRoleIds_.Clone();
		unlockedItemIds_ = other.unlockedItemIds_.Clone();
		challengeInfos_ = other.challengeInfos_.Clone();
		saveMatchBrief_ = ((other.saveMatchBrief_ != null) ? other.saveMatchBrief_.Clone() : null);
		rewardScoreIds_ = other.rewardScoreIds_.Clone();
		limitCoinCost_ = other.limitCoinCost_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DangoBrawlActivityInfo Clone()
	{
		return new DangoBrawlActivityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DangoBrawlActivityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DangoBrawlActivityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!conditionTasks_.Equals(other.conditionTasks_))
		{
			return false;
		}
		if (!unlockedRoleIds_.Equals(other.unlockedRoleIds_))
		{
			return false;
		}
		if (!unlockedItemIds_.Equals(other.unlockedItemIds_))
		{
			return false;
		}
		if (!challengeInfos_.Equals(other.challengeInfos_))
		{
			return false;
		}
		if (!object.Equals(SaveMatchBrief, other.SaveMatchBrief))
		{
			return false;
		}
		if (!rewardScoreIds_.Equals(other.rewardScoreIds_))
		{
			return false;
		}
		if (LimitCoinCost != other.LimitCoinCost)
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
		num ^= ((object)conditionTasks_).GetHashCode();
		num ^= ((object)unlockedRoleIds_).GetHashCode();
		num ^= ((object)unlockedItemIds_).GetHashCode();
		num ^= ((object)challengeInfos_).GetHashCode();
		if (saveMatchBrief_ != null)
		{
			num ^= SaveMatchBrief.GetHashCode();
		}
		num ^= ((object)rewardScoreIds_).GetHashCode();
		if (LimitCoinCost != 0)
		{
			num ^= LimitCoinCost.GetHashCode();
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
		conditionTasks_.WriteTo(ref output, _repeated_conditionTasks_codec);
		unlockedRoleIds_.WriteTo(ref output, _repeated_unlockedRoleIds_codec);
		unlockedItemIds_.WriteTo(ref output, _repeated_unlockedItemIds_codec);
		challengeInfos_.WriteTo(ref output, _repeated_challengeInfos_codec);
		if (saveMatchBrief_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)SaveMatchBrief);
		}
		rewardScoreIds_.WriteTo(ref output, _repeated_rewardScoreIds_codec);
		if (LimitCoinCost != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(LimitCoinCost);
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
		num += conditionTasks_.CalculateSize(_repeated_conditionTasks_codec);
		num += unlockedRoleIds_.CalculateSize(_repeated_unlockedRoleIds_codec);
		num += unlockedItemIds_.CalculateSize(_repeated_unlockedItemIds_codec);
		num += challengeInfos_.CalculateSize(_repeated_challengeInfos_codec);
		if (saveMatchBrief_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SaveMatchBrief);
		}
		num += rewardScoreIds_.CalculateSize(_repeated_rewardScoreIds_codec);
		if (LimitCoinCost != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LimitCoinCost);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DangoBrawlActivityInfo other)
	{
		if (other == null)
		{
			return;
		}
		conditionTasks_.Add((IEnumerable<ConditionTask>)other.conditionTasks_);
		unlockedRoleIds_.Add((IEnumerable<int>)other.unlockedRoleIds_);
		unlockedItemIds_.Add((IEnumerable<int>)other.unlockedItemIds_);
		challengeInfos_.Add((IEnumerable<DangoBrawlChallengeInfo>)other.challengeInfos_);
		if (other.saveMatchBrief_ != null)
		{
			if (saveMatchBrief_ == null)
			{
				SaveMatchBrief = new DangoBrawlSaveMatchBrief();
			}
			SaveMatchBrief.MergeFrom(other.SaveMatchBrief);
		}
		rewardScoreIds_.Add((IEnumerable<int>)other.rewardScoreIds_);
		if (other.LimitCoinCost != 0)
		{
			LimitCoinCost = other.LimitCoinCost;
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
			case 10u:
				conditionTasks_.AddEntriesFrom(ref input, _repeated_conditionTasks_codec);
				break;
			case 16u:
			case 18u:
				unlockedRoleIds_.AddEntriesFrom(ref input, _repeated_unlockedRoleIds_codec);
				break;
			case 24u:
			case 26u:
				unlockedItemIds_.AddEntriesFrom(ref input, _repeated_unlockedItemIds_codec);
				break;
			case 34u:
				challengeInfos_.AddEntriesFrom(ref input, _repeated_challengeInfos_codec);
				break;
			case 42u:
				if (saveMatchBrief_ == null)
				{
					SaveMatchBrief = new DangoBrawlSaveMatchBrief();
				}
				input.ReadMessage((IMessage)(object)SaveMatchBrief);
				break;
			case 48u:
			case 50u:
				rewardScoreIds_.AddEntriesFrom(ref input, _repeated_rewardScoreIds_codec);
				break;
			case 56u:
				LimitCoinCost = input.ReadInt32();
				break;
			}
		}
	}
}
