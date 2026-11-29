using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class LifePointChallengeData : IMessage<LifePointChallengeData>, IMessage, IEquatable<LifePointChallengeData>, IDeepCloneable<LifePointChallengeData>, IBufferMessage
{
	private static readonly MessageParser<LifePointChallengeData> _parser = new MessageParser<LifePointChallengeData>((Func<LifePointChallengeData>)(() => new LifePointChallengeData()));

	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 1;

	private int challengeId_;

	public const int RewardedFieldNumber = 2;

	private bool rewarded_;

	public const int OpenTimeFieldNumber = 3;

	private long openTime_;

	public const int RewardIdFieldNumber = 4;

	private int rewardId_;

	public const int EntityConfigIdFieldNumber = 5;

	private int entityConfigId_;

	public const int PreChallengedFieldNumber = 6;

	private bool preChallenged_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LifePointChallengeData> Parser => _parser;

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
	public long OpenTime
	{
		get
		{
			return openTime_;
		}
		set
		{
			openTime_ = value;
		}
	}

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
	public int EntityConfigId
	{
		get
		{
			return entityConfigId_;
		}
		set
		{
			entityConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool PreChallenged
	{
		get
		{
			return preChallenged_;
		}
		set
		{
			preChallenged_ = value;
		}
	}

	public static LifePointChallengeData Create()
	{
		return new LifePointChallengeData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LifePointChallengeData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LifePointChallengeData(LifePointChallengeData other)
		: this()
	{
		challengeId_ = other.challengeId_;
		rewarded_ = other.rewarded_;
		openTime_ = other.openTime_;
		rewardId_ = other.rewardId_;
		entityConfigId_ = other.entityConfigId_;
		preChallenged_ = other.preChallenged_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LifePointChallengeData Clone()
	{
		return new LifePointChallengeData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as LifePointChallengeData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LifePointChallengeData other)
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
		if (Rewarded != other.Rewarded)
		{
			return false;
		}
		if (OpenTime != other.OpenTime)
		{
			return false;
		}
		if (RewardId != other.RewardId)
		{
			return false;
		}
		if (EntityConfigId != other.EntityConfigId)
		{
			return false;
		}
		if (PreChallenged != other.PreChallenged)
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
		if (Rewarded)
		{
			num ^= Rewarded.GetHashCode();
		}
		if (OpenTime != 0L)
		{
			num ^= OpenTime.GetHashCode();
		}
		if (RewardId != 0)
		{
			num ^= RewardId.GetHashCode();
		}
		if (EntityConfigId != 0)
		{
			num ^= EntityConfigId.GetHashCode();
		}
		if (PreChallenged)
		{
			num ^= PreChallenged.GetHashCode();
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
		if (Rewarded)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Rewarded);
		}
		if (OpenTime != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(OpenTime);
		}
		if (RewardId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(RewardId);
		}
		if (EntityConfigId != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(EntityConfigId);
		}
		if (PreChallenged)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(PreChallenged);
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
		if (Rewarded)
		{
			num += 2;
		}
		if (OpenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OpenTime);
		}
		if (RewardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardId);
		}
		if (EntityConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EntityConfigId);
		}
		if (PreChallenged)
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
	public void MergeFrom(LifePointChallengeData other)
	{
		if (other != null)
		{
			if (other.ChallengeId != 0)
			{
				ChallengeId = other.ChallengeId;
			}
			if (other.Rewarded)
			{
				Rewarded = other.Rewarded;
			}
			if (other.OpenTime != 0L)
			{
				OpenTime = other.OpenTime;
			}
			if (other.RewardId != 0)
			{
				RewardId = other.RewardId;
			}
			if (other.EntityConfigId != 0)
			{
				EntityConfigId = other.EntityConfigId;
			}
			if (other.PreChallenged)
			{
				PreChallenged = other.PreChallenged;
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
				Rewarded = input.ReadBool();
				break;
			case 24u:
				OpenTime = input.ReadInt64();
				break;
			case 32u:
				RewardId = input.ReadInt32();
				break;
			case 40u:
				EntityConfigId = input.ReadInt32();
				break;
			case 48u:
				PreChallenged = input.ReadBool();
				break;
			}
		}
	}
}
