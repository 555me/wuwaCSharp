using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RiskHarvestInstInfo : IMessage<RiskHarvestInstInfo>, IMessage, IEquatable<RiskHarvestInstInfo>, IDeepCloneable<RiskHarvestInstInfo>, IBufferMessage
{
	private static readonly MessageParser<RiskHarvestInstInfo> _parser = new MessageParser<RiskHarvestInstInfo>((Func<RiskHarvestInstInfo>)(() => new RiskHarvestInstInfo()));

	private UnknownFieldSet _unknownFields;

	public const int IdFieldNumber = 1;

	private int id_;

	public const int UnlockTimeFieldNumber = 2;

	private long unlockTime_;

	public const int IsUnlockFieldNumber = 3;

	private bool isUnlock_;

	public const int ScoreFieldNumber = 4;

	private int score_;

	public const int RewardedFieldNumber = 5;

	private bool rewarded_;

	public const int PassFieldNumber = 6;

	private bool pass_;

	public const int StarRewardInfosFieldNumber = 7;

	private static readonly FieldCodec<RiskHarvestStarRewardInfo> _repeated_starRewardInfos_codec = FieldCodec.ForMessage<RiskHarvestStarRewardInfo>(58u, RiskHarvestStarRewardInfo.Parser);

	private readonly RepeatedField<RiskHarvestStarRewardInfo> starRewardInfos_ = new RepeatedField<RiskHarvestStarRewardInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<RiskHarvestInstInfo> Parser => _parser;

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
	public bool IsUnlock
	{
		get
		{
			return isUnlock_;
		}
		set
		{
			isUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Score
	{
		get
		{
			return score_;
		}
		set
		{
			score_ = value;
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
	public bool Pass
	{
		get
		{
			return pass_;
		}
		set
		{
			pass_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RiskHarvestStarRewardInfo> StarRewardInfos => starRewardInfos_;

	public static RiskHarvestInstInfo Create()
	{
		return new RiskHarvestInstInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestInstInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestInstInfo(RiskHarvestInstInfo other)
		: this()
	{
		id_ = other.id_;
		unlockTime_ = other.unlockTime_;
		isUnlock_ = other.isUnlock_;
		score_ = other.score_;
		rewarded_ = other.rewarded_;
		pass_ = other.pass_;
		starRewardInfos_ = other.starRewardInfos_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RiskHarvestInstInfo Clone()
	{
		return new RiskHarvestInstInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RiskHarvestInstInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RiskHarvestInstInfo other)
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
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (IsUnlock != other.IsUnlock)
		{
			return false;
		}
		if (Score != other.Score)
		{
			return false;
		}
		if (Rewarded != other.Rewarded)
		{
			return false;
		}
		if (Pass != other.Pass)
		{
			return false;
		}
		if (!starRewardInfos_.Equals(other.starRewardInfos_))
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
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
		}
		if (Score != 0)
		{
			num ^= Score.GetHashCode();
		}
		if (Rewarded)
		{
			num ^= Rewarded.GetHashCode();
		}
		if (Pass)
		{
			num ^= Pass.GetHashCode();
		}
		num ^= ((object)starRewardInfos_).GetHashCode();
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
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(UnlockTime);
		}
		if (IsUnlock)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsUnlock);
		}
		if (Score != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(Score);
		}
		if (Rewarded)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(Rewarded);
		}
		if (Pass)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(Pass);
		}
		starRewardInfos_.WriteTo(ref output, _repeated_starRewardInfos_codec);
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
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (IsUnlock)
		{
			num += 2;
		}
		if (Score != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Score);
		}
		if (Rewarded)
		{
			num += 2;
		}
		if (Pass)
		{
			num += 2;
		}
		num += starRewardInfos_.CalculateSize(_repeated_starRewardInfos_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RiskHarvestInstInfo other)
	{
		if (other != null)
		{
			if (other.Id != 0)
			{
				Id = other.Id;
			}
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
			}
			if (other.IsUnlock)
			{
				IsUnlock = other.IsUnlock;
			}
			if (other.Score != 0)
			{
				Score = other.Score;
			}
			if (other.Rewarded)
			{
				Rewarded = other.Rewarded;
			}
			if (other.Pass)
			{
				Pass = other.Pass;
			}
			starRewardInfos_.Add((IEnumerable<RiskHarvestStarRewardInfo>)other.starRewardInfos_);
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
				Id = input.ReadInt32();
				break;
			case 16u:
				UnlockTime = input.ReadInt64();
				break;
			case 24u:
				IsUnlock = input.ReadBool();
				break;
			case 32u:
				Score = input.ReadInt32();
				break;
			case 40u:
				Rewarded = input.ReadBool();
				break;
			case 48u:
				Pass = input.ReadBool();
				break;
			case 58u:
				starRewardInfos_.AddEntriesFrom(ref input, _repeated_starRewardInfos_codec);
				break;
			}
		}
	}
}
