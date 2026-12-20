using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class DiceGameNpcDungeonInfo : IMessage<DiceGameNpcDungeonInfo>, IMessage, IEquatable<DiceGameNpcDungeonInfo>, IDeepCloneable<DiceGameNpcDungeonInfo>, IBufferMessage
{
	private static readonly MessageParser<DiceGameNpcDungeonInfo> _parser = new MessageParser<DiceGameNpcDungeonInfo>((Func<DiceGameNpcDungeonInfo>)(() => new DiceGameNpcDungeonInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int ChallengeTypeFieldNumber = 2;

	private DiceGameChallengeType challengeType_;

	public const int RankLevelFieldNumber = 3;

	private int rankLevel_;

	public const int ChallengeStatusFieldNumber = 4;

	private DiceGameChallengeStatus challengeStatus_;

	public const int RewardPoolFieldNumber = 5;

	private long rewardPool_;

	public const int HasCostFieldNumber = 6;

	private bool hasCost_;

	public const int CostCurrencyFieldNumber = 7;

	private int costCurrency_;

	public const int LoadoutFieldNumber = 8;

	private DiceGameLoadout loadout_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DiceGameNpcDungeonInfo> Parser => _parser;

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
	public DiceGameChallengeType ChallengeType
	{
		get
		{
			return challengeType_;
		}
		set
		{
			challengeType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RankLevel
	{
		get
		{
			return rankLevel_;
		}
		set
		{
			rankLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameChallengeStatus ChallengeStatus
	{
		get
		{
			return challengeStatus_;
		}
		set
		{
			challengeStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long RewardPool
	{
		get
		{
			return rewardPool_;
		}
		set
		{
			rewardPool_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HasCost
	{
		get
		{
			return hasCost_;
		}
		set
		{
			hasCost_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CostCurrency
	{
		get
		{
			return costCurrency_;
		}
		set
		{
			costCurrency_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameLoadout Loadout
	{
		get
		{
			return loadout_;
		}
		set
		{
			loadout_ = value;
		}
	}

	public static DiceGameNpcDungeonInfo Create()
	{
		return new DiceGameNpcDungeonInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameNpcDungeonInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameNpcDungeonInfo(DiceGameNpcDungeonInfo other)
		: this()
	{
		id_ = other.id_;
		challengeType_ = other.challengeType_;
		rankLevel_ = other.rankLevel_;
		challengeStatus_ = other.challengeStatus_;
		rewardPool_ = other.rewardPool_;
		hasCost_ = other.hasCost_;
		costCurrency_ = other.costCurrency_;
		loadout_ = ((other.loadout_ != null) ? other.loadout_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DiceGameNpcDungeonInfo Clone()
	{
		return new DiceGameNpcDungeonInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DiceGameNpcDungeonInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DiceGameNpcDungeonInfo other)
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
		if (ChallengeType != other.ChallengeType)
		{
			return false;
		}
		if (RankLevel != other.RankLevel)
		{
			return false;
		}
		if (ChallengeStatus != other.ChallengeStatus)
		{
			return false;
		}
		if (RewardPool != other.RewardPool)
		{
			return false;
		}
		if (HasCost != other.HasCost)
		{
			return false;
		}
		if (CostCurrency != other.CostCurrency)
		{
			return false;
		}
		if (!object.Equals(Loadout, other.Loadout))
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
		if (ChallengeType != DiceGameChallengeType.DiceGameEasy)
		{
			num ^= ChallengeType.GetHashCode();
		}
		if (RankLevel != 0)
		{
			num ^= RankLevel.GetHashCode();
		}
		if (ChallengeStatus != DiceGameChallengeStatus.DiceGameNoFight)
		{
			num ^= ChallengeStatus.GetHashCode();
		}
		if (RewardPool != 0L)
		{
			num ^= RewardPool.GetHashCode();
		}
		if (HasCost)
		{
			num ^= HasCost.GetHashCode();
		}
		if (CostCurrency != 0)
		{
			num ^= CostCurrency.GetHashCode();
		}
		if (loadout_ != null)
		{
			num ^= Loadout.GetHashCode();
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
		if (ChallengeType != DiceGameChallengeType.DiceGameEasy)
		{
			output.WriteRawTag((byte)16);
			output.WriteEnum((int)ChallengeType);
		}
		if (RankLevel != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(RankLevel);
		}
		if (ChallengeStatus != DiceGameChallengeStatus.DiceGameNoFight)
		{
			output.WriteRawTag((byte)32);
			output.WriteEnum((int)ChallengeStatus);
		}
		if (RewardPool != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(RewardPool);
		}
		if (HasCost)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(HasCost);
		}
		if (CostCurrency != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(CostCurrency);
		}
		if (loadout_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)Loadout);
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
		if (ChallengeType != DiceGameChallengeType.DiceGameEasy)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChallengeType);
		}
		if (RankLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RankLevel);
		}
		if (ChallengeStatus != DiceGameChallengeStatus.DiceGameNoFight)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ChallengeStatus);
		}
		if (RewardPool != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(RewardPool);
		}
		if (HasCost)
		{
			num += 2;
		}
		if (CostCurrency != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CostCurrency);
		}
		if (loadout_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)Loadout);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DiceGameNpcDungeonInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Id != 0)
		{
			Id = other.Id;
		}
		if (other.ChallengeType != DiceGameChallengeType.DiceGameEasy)
		{
			ChallengeType = other.ChallengeType;
		}
		if (other.RankLevel != 0)
		{
			RankLevel = other.RankLevel;
		}
		if (other.ChallengeStatus != DiceGameChallengeStatus.DiceGameNoFight)
		{
			ChallengeStatus = other.ChallengeStatus;
		}
		if (other.RewardPool != 0L)
		{
			RewardPool = other.RewardPool;
		}
		if (other.HasCost)
		{
			HasCost = other.HasCost;
		}
		if (other.CostCurrency != 0)
		{
			CostCurrency = other.CostCurrency;
		}
		if (other.loadout_ != null)
		{
			if (loadout_ == null)
			{
				Loadout = new DiceGameLoadout();
			}
			Loadout.MergeFrom(other.Loadout);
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
				ChallengeType = (DiceGameChallengeType)input.ReadEnum();
				break;
			case 24u:
				RankLevel = input.ReadInt32();
				break;
			case 32u:
				ChallengeStatus = (DiceGameChallengeStatus)input.ReadEnum();
				break;
			case 40u:
				RewardPool = input.ReadInt64();
				break;
			case 48u:
				HasCost = input.ReadBool();
				break;
			case 56u:
				CostCurrency = input.ReadInt32();
				break;
			case 66u:
				if (loadout_ == null)
				{
					Loadout = new DiceGameLoadout();
				}
				input.ReadMessage((IMessage)(object)Loadout);
				break;
			}
		}
	}
}
