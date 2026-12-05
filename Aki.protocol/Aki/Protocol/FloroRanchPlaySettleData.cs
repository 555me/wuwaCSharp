using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class FloroRanchPlaySettleData : IMessage<FloroRanchPlaySettleData>, IMessage, IEquatable<FloroRanchPlaySettleData>, IDeepCloneable<FloroRanchPlaySettleData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TechNumFieldNumber = 1;

	private int techNum_;

	public const int AllowedTechUpFieldNumber = 2;

	private bool allowedTechUp_;

	public const int TotalDaysFieldNumber = 3;

	private int totalDays_;

	public const int IsNewMaxDaysFieldNumber = 4;

	private bool isNewMaxDays_;

	public const int TotalCoinFieldNumber = 5;

	private long totalCoin_;

	public const int IsNewMaxCoinFieldNumber = 6;

	private bool isNewMaxCoin_;

	public const int MaxDayCoinFieldNumber = 7;

	private long maxDayCoin_;

	public const int ChampionConfigIdFieldNumber = 8;

	private int championConfigId_;

	public const int ChampionTotalCoinNumFieldNumber = 9;

	private long championTotalCoinNum_;

	public const int WinFieldNumber = 10;

	private bool win_;

	public const int IsUnlimitedFieldNumber = 11;

	private bool isUnlimited_;

	public const int EnableUnlimitedModeFieldNumber = 12;

	private bool enableUnlimitedMode_;

	public const int RewardFieldNumber = 13;

	private static readonly FieldCodec<FloroRanchSubInsSettleReward> _repeated_reward_codec = FieldCodec.ForMessage<FloroRanchSubInsSettleReward>(106u, FloroRanchSubInsSettleReward.Parser);

	private readonly RepeatedField<FloroRanchSubInsSettleReward> reward_ = new RepeatedField<FloroRanchSubInsSettleReward>();

	public const int ForceSettleTextKeyFieldNumber = 14;

	private string forceSettleTextKey_ = "";

	public const int CurWeeklyScoreNumFieldNumber = 15;

	private int curWeeklyScoreNum_;

	public const int RewardWeeklyScoreNumFieldNumber = 16;

	private int rewardWeeklyScoreNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TechNum
	{
		get
		{
			return techNum_;
		}
		set
		{
			techNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AllowedTechUp
	{
		get
		{
			return allowedTechUp_;
		}
		set
		{
			allowedTechUp_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TotalDays
	{
		get
		{
			return totalDays_;
		}
		set
		{
			totalDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNewMaxDays
	{
		get
		{
			return isNewMaxDays_;
		}
		set
		{
			isNewMaxDays_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TotalCoin
	{
		get
		{
			return totalCoin_;
		}
		set
		{
			totalCoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsNewMaxCoin
	{
		get
		{
			return isNewMaxCoin_;
		}
		set
		{
			isNewMaxCoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long MaxDayCoin
	{
		get
		{
			return maxDayCoin_;
		}
		set
		{
			maxDayCoin_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChampionConfigId
	{
		get
		{
			return championConfigId_;
		}
		set
		{
			championConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ChampionTotalCoinNum
	{
		get
		{
			return championTotalCoinNum_;
		}
		set
		{
			championTotalCoinNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Win
	{
		get
		{
			return win_;
		}
		set
		{
			win_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUnlimited
	{
		get
		{
			return isUnlimited_;
		}
		set
		{
			isUnlimited_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool EnableUnlimitedMode
	{
		get
		{
			return enableUnlimitedMode_;
		}
		set
		{
			enableUnlimitedMode_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<FloroRanchSubInsSettleReward> Reward => reward_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ForceSettleTextKey
	{
		get
		{
			return forceSettleTextKey_;
		}
		set
		{
			forceSettleTextKey_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurWeeklyScoreNum
	{
		get
		{
			return curWeeklyScoreNum_;
		}
		set
		{
			curWeeklyScoreNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardWeeklyScoreNum
	{
		get
		{
			return rewardWeeklyScoreNum_;
		}
		set
		{
			rewardWeeklyScoreNum_ = value;
		}
	}

	public static FloroRanchPlaySettleData Create()
	{
		return new FloroRanchPlaySettleData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlaySettleData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlaySettleData(FloroRanchPlaySettleData other)
		: this()
	{
		techNum_ = other.techNum_;
		allowedTechUp_ = other.allowedTechUp_;
		totalDays_ = other.totalDays_;
		isNewMaxDays_ = other.isNewMaxDays_;
		totalCoin_ = other.totalCoin_;
		isNewMaxCoin_ = other.isNewMaxCoin_;
		maxDayCoin_ = other.maxDayCoin_;
		championConfigId_ = other.championConfigId_;
		championTotalCoinNum_ = other.championTotalCoinNum_;
		win_ = other.win_;
		isUnlimited_ = other.isUnlimited_;
		enableUnlimitedMode_ = other.enableUnlimitedMode_;
		reward_ = other.reward_.Clone();
		forceSettleTextKey_ = other.forceSettleTextKey_;
		curWeeklyScoreNum_ = other.curWeeklyScoreNum_;
		rewardWeeklyScoreNum_ = other.rewardWeeklyScoreNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FloroRanchPlaySettleData Clone()
	{
		return new FloroRanchPlaySettleData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as FloroRanchPlaySettleData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FloroRanchPlaySettleData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (TechNum != other.TechNum)
		{
			return false;
		}
		if (AllowedTechUp != other.AllowedTechUp)
		{
			return false;
		}
		if (TotalDays != other.TotalDays)
		{
			return false;
		}
		if (IsNewMaxDays != other.IsNewMaxDays)
		{
			return false;
		}
		if (TotalCoin != other.TotalCoin)
		{
			return false;
		}
		if (IsNewMaxCoin != other.IsNewMaxCoin)
		{
			return false;
		}
		if (MaxDayCoin != other.MaxDayCoin)
		{
			return false;
		}
		if (ChampionConfigId != other.ChampionConfigId)
		{
			return false;
		}
		if (ChampionTotalCoinNum != other.ChampionTotalCoinNum)
		{
			return false;
		}
		if (Win != other.Win)
		{
			return false;
		}
		if (IsUnlimited != other.IsUnlimited)
		{
			return false;
		}
		if (EnableUnlimitedMode != other.EnableUnlimitedMode)
		{
			return false;
		}
		if (!reward_.Equals(other.reward_))
		{
			return false;
		}
		if (ForceSettleTextKey != other.ForceSettleTextKey)
		{
			return false;
		}
		if (CurWeeklyScoreNum != other.CurWeeklyScoreNum)
		{
			return false;
		}
		if (RewardWeeklyScoreNum != other.RewardWeeklyScoreNum)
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
		if (TechNum != 0)
		{
			num ^= TechNum.GetHashCode();
		}
		if (AllowedTechUp)
		{
			num ^= AllowedTechUp.GetHashCode();
		}
		if (TotalDays != 0)
		{
			num ^= TotalDays.GetHashCode();
		}
		if (IsNewMaxDays)
		{
			num ^= IsNewMaxDays.GetHashCode();
		}
		if (TotalCoin != 0L)
		{
			num ^= TotalCoin.GetHashCode();
		}
		if (IsNewMaxCoin)
		{
			num ^= IsNewMaxCoin.GetHashCode();
		}
		if (MaxDayCoin != 0L)
		{
			num ^= MaxDayCoin.GetHashCode();
		}
		if (ChampionConfigId != 0)
		{
			num ^= ChampionConfigId.GetHashCode();
		}
		if (ChampionTotalCoinNum != 0L)
		{
			num ^= ChampionTotalCoinNum.GetHashCode();
		}
		if (Win)
		{
			num ^= Win.GetHashCode();
		}
		if (IsUnlimited)
		{
			num ^= IsUnlimited.GetHashCode();
		}
		if (EnableUnlimitedMode)
		{
			num ^= EnableUnlimitedMode.GetHashCode();
		}
		num ^= ((object)reward_).GetHashCode();
		if (ForceSettleTextKey.Length != 0)
		{
			num ^= ForceSettleTextKey.GetHashCode();
		}
		if (CurWeeklyScoreNum != 0)
		{
			num ^= CurWeeklyScoreNum.GetHashCode();
		}
		if (RewardWeeklyScoreNum != 0)
		{
			num ^= RewardWeeklyScoreNum.GetHashCode();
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
		if (TechNum != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(TechNum);
		}
		if (AllowedTechUp)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(AllowedTechUp);
		}
		if (TotalDays != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TotalDays);
		}
		if (IsNewMaxDays)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(IsNewMaxDays);
		}
		if (TotalCoin != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(TotalCoin);
		}
		if (IsNewMaxCoin)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsNewMaxCoin);
		}
		if (MaxDayCoin != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(MaxDayCoin);
		}
		if (ChampionConfigId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(ChampionConfigId);
		}
		if (ChampionTotalCoinNum != 0L)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt64(ChampionTotalCoinNum);
		}
		if (Win)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(Win);
		}
		if (IsUnlimited)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(IsUnlimited);
		}
		if (EnableUnlimitedMode)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(EnableUnlimitedMode);
		}
		reward_.WriteTo(ref output, _repeated_reward_codec);
		if (ForceSettleTextKey.Length != 0)
		{
			output.WriteRawTag((byte)114);
			output.WriteString(ForceSettleTextKey);
		}
		if (CurWeeklyScoreNum != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(CurWeeklyScoreNum);
		}
		if (RewardWeeklyScoreNum != 0)
		{
			output.WriteRawTag((byte)128, (byte)1);
			output.WriteInt32(RewardWeeklyScoreNum);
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
		if (TechNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TechNum);
		}
		if (AllowedTechUp)
		{
			num += 2;
		}
		if (TotalDays != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TotalDays);
		}
		if (IsNewMaxDays)
		{
			num += 2;
		}
		if (TotalCoin != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TotalCoin);
		}
		if (IsNewMaxCoin)
		{
			num += 2;
		}
		if (MaxDayCoin != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(MaxDayCoin);
		}
		if (ChampionConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChampionConfigId);
		}
		if (ChampionTotalCoinNum != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ChampionTotalCoinNum);
		}
		if (Win)
		{
			num += 2;
		}
		if (IsUnlimited)
		{
			num += 2;
		}
		if (EnableUnlimitedMode)
		{
			num += 2;
		}
		num += reward_.CalculateSize(_repeated_reward_codec);
		if (ForceSettleTextKey.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ForceSettleTextKey);
		}
		if (CurWeeklyScoreNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurWeeklyScoreNum);
		}
		if (RewardWeeklyScoreNum != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(RewardWeeklyScoreNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FloroRanchPlaySettleData other)
	{
		if (other != null)
		{
			if (other.TechNum != 0)
			{
				TechNum = other.TechNum;
			}
			if (other.AllowedTechUp)
			{
				AllowedTechUp = other.AllowedTechUp;
			}
			if (other.TotalDays != 0)
			{
				TotalDays = other.TotalDays;
			}
			if (other.IsNewMaxDays)
			{
				IsNewMaxDays = other.IsNewMaxDays;
			}
			if (other.TotalCoin != 0L)
			{
				TotalCoin = other.TotalCoin;
			}
			if (other.IsNewMaxCoin)
			{
				IsNewMaxCoin = other.IsNewMaxCoin;
			}
			if (other.MaxDayCoin != 0L)
			{
				MaxDayCoin = other.MaxDayCoin;
			}
			if (other.ChampionConfigId != 0)
			{
				ChampionConfigId = other.ChampionConfigId;
			}
			if (other.ChampionTotalCoinNum != 0L)
			{
				ChampionTotalCoinNum = other.ChampionTotalCoinNum;
			}
			if (other.Win)
			{
				Win = other.Win;
			}
			if (other.IsUnlimited)
			{
				IsUnlimited = other.IsUnlimited;
			}
			if (other.EnableUnlimitedMode)
			{
				EnableUnlimitedMode = other.EnableUnlimitedMode;
			}
			reward_.Add((IEnumerable<FloroRanchSubInsSettleReward>)other.reward_);
			if (other.ForceSettleTextKey.Length != 0)
			{
				ForceSettleTextKey = other.ForceSettleTextKey;
			}
			if (other.CurWeeklyScoreNum != 0)
			{
				CurWeeklyScoreNum = other.CurWeeklyScoreNum;
			}
			if (other.RewardWeeklyScoreNum != 0)
			{
				RewardWeeklyScoreNum = other.RewardWeeklyScoreNum;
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
				TechNum = input.ReadInt32();
				break;
			case 16u:
				AllowedTechUp = input.ReadBool();
				break;
			case 24u:
				TotalDays = input.ReadInt32();
				break;
			case 32u:
				IsNewMaxDays = input.ReadBool();
				break;
			case 40u:
				TotalCoin = input.ReadInt64();
				break;
			case 48u:
				IsNewMaxCoin = input.ReadBool();
				break;
			case 56u:
				MaxDayCoin = input.ReadInt64();
				break;
			case 64u:
				ChampionConfigId = input.ReadInt32();
				break;
			case 72u:
				ChampionTotalCoinNum = input.ReadInt64();
				break;
			case 80u:
				Win = input.ReadBool();
				break;
			case 88u:
				IsUnlimited = input.ReadBool();
				break;
			case 96u:
				EnableUnlimitedMode = input.ReadBool();
				break;
			case 106u:
				reward_.AddEntriesFrom(ref input, _repeated_reward_codec);
				break;
			case 114u:
				ForceSettleTextKey = input.ReadString();
				break;
			case 120u:
				CurWeeklyScoreNum = input.ReadInt32();
				break;
			case 128u:
				RewardWeeklyScoreNum = input.ReadInt32();
				break;
			}
		}
	}
}
