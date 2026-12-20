using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameActivityData : IMessage<DiceGameActivityData>, IMessage, IEquatable<DiceGameActivityData>, IDeepCloneable<DiceGameActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ActivityIdFieldNumber = 1;

	private int activityId_;

	public const int RankInfoFieldNumber = 2;

	private DiceGameRankInfo rankInfo_;

	public const int BpInfoFieldNumber = 3;

	private ActivityBpInfo bpInfo_;

	public const int DiceListFieldNumber = 4;

	private static readonly FieldCodec<DiceGameDiceInfo> _repeated_diceList_codec = FieldCodec.ForMessage<DiceGameDiceInfo>(34u, DiceGameDiceInfo.Parser);

	private readonly RepeatedField<DiceGameDiceInfo> diceList_ = new RepeatedField<DiceGameDiceInfo>();

	public const int BadgeListFieldNumber = 5;

	private static readonly FieldCodec<DiceGameBadgeInfo> _repeated_badgeList_codec = FieldCodec.ForMessage<DiceGameBadgeInfo>(42u, DiceGameBadgeInfo.Parser);

	private readonly RepeatedField<DiceGameBadgeInfo> badgeList_ = new RepeatedField<DiceGameBadgeInfo>();

	public const int CoreBadgesFieldNumber = 6;

	private static readonly FieldCodec<DiceGameCoreBadgeInfo> _repeated_coreBadges_codec = FieldCodec.ForMessage<DiceGameCoreBadgeInfo>(50u, DiceGameCoreBadgeInfo.Parser);

	private readonly RepeatedField<DiceGameCoreBadgeInfo> coreBadges_ = new RepeatedField<DiceGameCoreBadgeInfo>();

	public const int UnlockDiceConfigFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_unlockDiceConfig_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> unlockDiceConfig_ = new RepeatedField<int>();

	public const int UnlockBadgeConfigFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_unlockBadgeConfig_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> unlockBadgeConfig_ = new RepeatedField<int>();

	public const int UnlockCoreBadgeConfigFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_unlockCoreBadgeConfig_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> unlockCoreBadgeConfig_ = new RepeatedField<int>();

	public const int UnlockWeatherFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_unlockWeather_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> unlockWeather_ = new RepeatedField<int>();

	public const int LoadoutsFieldNumber = 11;

	private static readonly FieldCodec<DiceGameLoadout> _repeated_loadouts_codec = FieldCodec.ForMessage<DiceGameLoadout>(90u, DiceGameLoadout.Parser);

	private readonly RepeatedField<DiceGameLoadout> loadouts_ = new RepeatedField<DiceGameLoadout>();

	public const int CurLoadoutIndexFieldNumber = 12;

	private int curLoadoutIndex_;

	public const int NpcListFieldNumber = 13;

	private static readonly FieldCodec<DiceGameNpcEntry> _repeated_npcList_codec = FieldCodec.ForMessage<DiceGameNpcEntry>(106u, DiceGameNpcEntry.Parser);

	private readonly RepeatedField<DiceGameNpcEntry> npcList_ = new RepeatedField<DiceGameNpcEntry>();

	public const int TasksFieldNumber = 14;

	private static readonly FieldCodec<ConditionTask> _repeated_tasks_codec = FieldCodec.ForMessage<ConditionTask>(114u, ConditionTask.Parser);

	private readonly RepeatedField<ConditionTask> tasks_ = new RepeatedField<ConditionTask>();

	public const int UnfinishedMatchInsIdFieldNumber = 15;

	private int unfinishedMatchInsId_;

	public const int LossFundsFieldNumber = 16;

	private int lossFunds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ActivityId
	{
		get
		{
			return activityId_;
		}
		set
		{
			activityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameRankInfo RankInfo
	{
		get
		{
			return rankInfo_;
		}
		set
		{
			rankInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ActivityBpInfo BpInfo
	{
		get
		{
			return bpInfo_;
		}
		set
		{
			bpInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameDiceInfo> DiceList => diceList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameBadgeInfo> BadgeList => badgeList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameCoreBadgeInfo> CoreBadges => coreBadges_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockDiceConfig => unlockDiceConfig_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockBadgeConfig => unlockBadgeConfig_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockCoreBadgeConfig => unlockCoreBadgeConfig_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockWeather => unlockWeather_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameLoadout> Loadouts => loadouts_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurLoadoutIndex
	{
		get
		{
			return curLoadoutIndex_;
		}
		set
		{
			curLoadoutIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DiceGameNpcEntry> NpcList => npcList_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConditionTask> Tasks => tasks_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int UnfinishedMatchInsId
	{
		get
		{
			return unfinishedMatchInsId_;
		}
		set
		{
			unfinishedMatchInsId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LossFunds
	{
		get
		{
			return lossFunds_;
		}
		set
		{
			lossFunds_ = value;
		}
	}

	public static DiceGameActivityData Create()
	{
		return new DiceGameActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameActivityData(DiceGameActivityData other)
		: this()
	{
		activityId_ = other.activityId_;
		rankInfo_ = ((other.rankInfo_ != null) ? other.rankInfo_.Clone() : null);
		bpInfo_ = ((other.bpInfo_ != null) ? other.bpInfo_.Clone() : null);
		diceList_ = other.diceList_.Clone();
		badgeList_ = other.badgeList_.Clone();
		coreBadges_ = other.coreBadges_.Clone();
		unlockDiceConfig_ = other.unlockDiceConfig_.Clone();
		unlockBadgeConfig_ = other.unlockBadgeConfig_.Clone();
		unlockCoreBadgeConfig_ = other.unlockCoreBadgeConfig_.Clone();
		unlockWeather_ = other.unlockWeather_.Clone();
		loadouts_ = other.loadouts_.Clone();
		curLoadoutIndex_ = other.curLoadoutIndex_;
		npcList_ = other.npcList_.Clone();
		tasks_ = other.tasks_.Clone();
		unfinishedMatchInsId_ = other.unfinishedMatchInsId_;
		lossFunds_ = other.lossFunds_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameActivityData Clone()
	{
		return new DiceGameActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ActivityId != other.ActivityId)
		{
			return false;
		}
		if (!object.Equals(RankInfo, other.RankInfo))
		{
			return false;
		}
		if (!object.Equals(BpInfo, other.BpInfo))
		{
			return false;
		}
		if (!diceList_.Equals(other.diceList_))
		{
			return false;
		}
		if (!badgeList_.Equals(other.badgeList_))
		{
			return false;
		}
		if (!coreBadges_.Equals(other.coreBadges_))
		{
			return false;
		}
		if (!unlockDiceConfig_.Equals(other.unlockDiceConfig_))
		{
			return false;
		}
		if (!unlockBadgeConfig_.Equals(other.unlockBadgeConfig_))
		{
			return false;
		}
		if (!unlockCoreBadgeConfig_.Equals(other.unlockCoreBadgeConfig_))
		{
			return false;
		}
		if (!unlockWeather_.Equals(other.unlockWeather_))
		{
			return false;
		}
		if (!loadouts_.Equals(other.loadouts_))
		{
			return false;
		}
		if (CurLoadoutIndex != other.CurLoadoutIndex)
		{
			return false;
		}
		if (!npcList_.Equals(other.npcList_))
		{
			return false;
		}
		if (!tasks_.Equals(other.tasks_))
		{
			return false;
		}
		if (UnfinishedMatchInsId != other.UnfinishedMatchInsId)
		{
			return false;
		}
		if (LossFunds != other.LossFunds)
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
		if (ActivityId != 0)
		{
			num ^= ActivityId.GetHashCode();
		}
		if (rankInfo_ != null)
		{
			num ^= RankInfo.GetHashCode();
		}
		if (bpInfo_ != null)
		{
			num ^= BpInfo.GetHashCode();
		}
		num ^= ((object)diceList_).GetHashCode();
		num ^= ((object)badgeList_).GetHashCode();
		num ^= ((object)coreBadges_).GetHashCode();
		num ^= ((object)unlockDiceConfig_).GetHashCode();
		num ^= ((object)unlockBadgeConfig_).GetHashCode();
		num ^= ((object)unlockCoreBadgeConfig_).GetHashCode();
		num ^= ((object)unlockWeather_).GetHashCode();
		num ^= ((object)loadouts_).GetHashCode();
		if (CurLoadoutIndex != 0)
		{
			num ^= CurLoadoutIndex.GetHashCode();
		}
		num ^= ((object)npcList_).GetHashCode();
		num ^= ((object)tasks_).GetHashCode();
		if (UnfinishedMatchInsId != 0)
		{
			num ^= UnfinishedMatchInsId.GetHashCode();
		}
		if (LossFunds != 0)
		{
			num ^= LossFunds.GetHashCode();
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
		if (ActivityId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ActivityId);
		}
		if (rankInfo_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)RankInfo);
		}
		if (bpInfo_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)BpInfo);
		}
		diceList_.WriteTo(ref output, _repeated_diceList_codec);
		badgeList_.WriteTo(ref output, _repeated_badgeList_codec);
		coreBadges_.WriteTo(ref output, _repeated_coreBadges_codec);
		unlockDiceConfig_.WriteTo(ref output, _repeated_unlockDiceConfig_codec);
		unlockBadgeConfig_.WriteTo(ref output, _repeated_unlockBadgeConfig_codec);
		unlockCoreBadgeConfig_.WriteTo(ref output, _repeated_unlockCoreBadgeConfig_codec);
		unlockWeather_.WriteTo(ref output, _repeated_unlockWeather_codec);
		loadouts_.WriteTo(ref output, _repeated_loadouts_codec);
		if (CurLoadoutIndex != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(CurLoadoutIndex);
		}
		npcList_.WriteTo(ref output, _repeated_npcList_codec);
		tasks_.WriteTo(ref output, _repeated_tasks_codec);
		if (UnfinishedMatchInsId != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(UnfinishedMatchInsId);
		}
		if (LossFunds != 0)
		{
			output.WriteRawTag((byte)128, (byte)1);
			output.WriteInt32(LossFunds);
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
		if (ActivityId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ActivityId);
		}
		if (rankInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RankInfo);
		}
		if (bpInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)BpInfo);
		}
		num += diceList_.CalculateSize(_repeated_diceList_codec);
		num += badgeList_.CalculateSize(_repeated_badgeList_codec);
		num += coreBadges_.CalculateSize(_repeated_coreBadges_codec);
		num += unlockDiceConfig_.CalculateSize(_repeated_unlockDiceConfig_codec);
		num += unlockBadgeConfig_.CalculateSize(_repeated_unlockBadgeConfig_codec);
		num += unlockCoreBadgeConfig_.CalculateSize(_repeated_unlockCoreBadgeConfig_codec);
		num += unlockWeather_.CalculateSize(_repeated_unlockWeather_codec);
		num += loadouts_.CalculateSize(_repeated_loadouts_codec);
		if (CurLoadoutIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurLoadoutIndex);
		}
		num += npcList_.CalculateSize(_repeated_npcList_codec);
		num += tasks_.CalculateSize(_repeated_tasks_codec);
		if (UnfinishedMatchInsId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(UnfinishedMatchInsId);
		}
		if (LossFunds != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(LossFunds);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameActivityData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.ActivityId != 0)
		{
			ActivityId = other.ActivityId;
		}
		if (other.rankInfo_ != null)
		{
			if (rankInfo_ == null)
			{
				RankInfo = new DiceGameRankInfo();
			}
			RankInfo.MergeFrom(other.RankInfo);
		}
		if (other.bpInfo_ != null)
		{
			if (bpInfo_ == null)
			{
				BpInfo = new ActivityBpInfo();
			}
			BpInfo.MergeFrom(other.BpInfo);
		}
		diceList_.Add((IEnumerable<DiceGameDiceInfo>)other.diceList_);
		badgeList_.Add((IEnumerable<DiceGameBadgeInfo>)other.badgeList_);
		coreBadges_.Add((IEnumerable<DiceGameCoreBadgeInfo>)other.coreBadges_);
		unlockDiceConfig_.Add((IEnumerable<int>)other.unlockDiceConfig_);
		unlockBadgeConfig_.Add((IEnumerable<int>)other.unlockBadgeConfig_);
		unlockCoreBadgeConfig_.Add((IEnumerable<int>)other.unlockCoreBadgeConfig_);
		unlockWeather_.Add((IEnumerable<int>)other.unlockWeather_);
		loadouts_.Add((IEnumerable<DiceGameLoadout>)other.loadouts_);
		if (other.CurLoadoutIndex != 0)
		{
			CurLoadoutIndex = other.CurLoadoutIndex;
		}
		npcList_.Add((IEnumerable<DiceGameNpcEntry>)other.npcList_);
		tasks_.Add((IEnumerable<ConditionTask>)other.tasks_);
		if (other.UnfinishedMatchInsId != 0)
		{
			UnfinishedMatchInsId = other.UnfinishedMatchInsId;
		}
		if (other.LossFunds != 0)
		{
			LossFunds = other.LossFunds;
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
				ActivityId = input.ReadInt32();
				break;
			case 18u:
				if (rankInfo_ == null)
				{
					RankInfo = new DiceGameRankInfo();
				}
				input.ReadMessage((IMessage)(object)RankInfo);
				break;
			case 26u:
				if (bpInfo_ == null)
				{
					BpInfo = new ActivityBpInfo();
				}
				input.ReadMessage((IMessage)(object)BpInfo);
				break;
			case 34u:
				diceList_.AddEntriesFrom(ref input, _repeated_diceList_codec);
				break;
			case 42u:
				badgeList_.AddEntriesFrom(ref input, _repeated_badgeList_codec);
				break;
			case 50u:
				coreBadges_.AddEntriesFrom(ref input, _repeated_coreBadges_codec);
				break;
			case 56u:
			case 58u:
				unlockDiceConfig_.AddEntriesFrom(ref input, _repeated_unlockDiceConfig_codec);
				break;
			case 64u:
			case 66u:
				unlockBadgeConfig_.AddEntriesFrom(ref input, _repeated_unlockBadgeConfig_codec);
				break;
			case 72u:
			case 74u:
				unlockCoreBadgeConfig_.AddEntriesFrom(ref input, _repeated_unlockCoreBadgeConfig_codec);
				break;
			case 80u:
			case 82u:
				unlockWeather_.AddEntriesFrom(ref input, _repeated_unlockWeather_codec);
				break;
			case 90u:
				loadouts_.AddEntriesFrom(ref input, _repeated_loadouts_codec);
				break;
			case 96u:
				CurLoadoutIndex = input.ReadInt32();
				break;
			case 106u:
				npcList_.AddEntriesFrom(ref input, _repeated_npcList_codec);
				break;
			case 114u:
				tasks_.AddEntriesFrom(ref input, _repeated_tasks_codec);
				break;
			case 120u:
				UnfinishedMatchInsId = input.ReadInt32();
				break;
			case 128u:
				LossFunds = input.ReadInt32();
				break;
			}
		}
	}
}
