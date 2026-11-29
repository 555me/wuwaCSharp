using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefenseResultInfo : IMessage<TrapDefenseResultInfo>, IMessage, IEquatable<TrapDefenseResultInfo>, IDeepCloneable<TrapDefenseResultInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TargetFieldNumber = 1;

	private static readonly FieldCodec<int> _repeated_target_codec = FieldCodec.ForInt32(10u);

	private readonly RepeatedField<int> target_ = new RepeatedField<int>();

	public const int SuccessFieldNumber = 2;

	private bool success_;

	public const int UnlockBuildingFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_unlockBuilding_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> unlockBuilding_ = new RepeatedField<int>();

	public const int UnlockAuxiliaryFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_unlockAuxiliary_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> unlockAuxiliary_ = new RepeatedField<int>();

	public const int RewardItemsFieldNumber = 5;

	private static readonly FieldCodec<RewardItem> _repeated_rewardItems_codec = FieldCodec.ForMessage<RewardItem>(42u, RewardItem.Parser);

	private readonly RepeatedField<RewardItem> rewardItems_ = new RepeatedField<RewardItem>();

	public const int UnlockBdsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_unlockBds_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> unlockBds_ = new RepeatedField<int>();

	public const int RewardLevelUpPointFieldNumber = 8;

	private int rewardLevelUpPoint_;

	public const int QuitFieldNumber = 7;

	private bool quit_;

	public const int PreTargetFieldNumber = 9;

	private static readonly FieldCodec<int> _repeated_preTarget_codec = FieldCodec.ForInt32(74u);

	private readonly RepeatedField<int> preTarget_ = new RepeatedField<int>();

	public const int FinalTargetFieldNumber = 10;

	private static readonly FieldCodec<int> _repeated_finalTarget_codec = FieldCodec.ForInt32(82u);

	private readonly RepeatedField<int> finalTarget_ = new RepeatedField<int>();

	public const int WaveFieldNumber = 11;

	private int wave_;

	public const int HealthFieldNumber = 12;

	private int health_;

	public const int ChallengeIdFieldNumber = 13;

	private int challengeId_;

	public const int MaxWaveFieldNumber = 14;

	private int maxWave_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Target => target_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Success
	{
		get
		{
			return success_;
		}
		set
		{
			success_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockBuilding => unlockBuilding_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockAuxiliary => unlockAuxiliary_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<RewardItem> RewardItems => rewardItems_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> UnlockBds => unlockBds_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RewardLevelUpPoint
	{
		get
		{
			return rewardLevelUpPoint_;
		}
		set
		{
			rewardLevelUpPoint_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Quit
	{
		get
		{
			return quit_;
		}
		set
		{
			quit_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> PreTarget => preTarget_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> FinalTarget => finalTarget_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Wave
	{
		get
		{
			return wave_;
		}
		set
		{
			wave_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Health
	{
		get
		{
			return health_;
		}
		set
		{
			health_ = value;
		}
	}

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
	public int MaxWave
	{
		get
		{
			return maxWave_;
		}
		set
		{
			maxWave_ = value;
		}
	}

	public static TrapDefenseResultInfo Create()
	{
		return new TrapDefenseResultInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseResultInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseResultInfo(TrapDefenseResultInfo other)
		: this()
	{
		target_ = other.target_.Clone();
		success_ = other.success_;
		unlockBuilding_ = other.unlockBuilding_.Clone();
		unlockAuxiliary_ = other.unlockAuxiliary_.Clone();
		rewardItems_ = other.rewardItems_.Clone();
		unlockBds_ = other.unlockBds_.Clone();
		rewardLevelUpPoint_ = other.rewardLevelUpPoint_;
		quit_ = other.quit_;
		preTarget_ = other.preTarget_.Clone();
		finalTarget_ = other.finalTarget_.Clone();
		wave_ = other.wave_;
		health_ = other.health_;
		challengeId_ = other.challengeId_;
		maxWave_ = other.maxWave_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseResultInfo Clone()
	{
		return new TrapDefenseResultInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseResultInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseResultInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!target_.Equals(other.target_))
		{
			return false;
		}
		if (Success != other.Success)
		{
			return false;
		}
		if (!unlockBuilding_.Equals(other.unlockBuilding_))
		{
			return false;
		}
		if (!unlockAuxiliary_.Equals(other.unlockAuxiliary_))
		{
			return false;
		}
		if (!rewardItems_.Equals(other.rewardItems_))
		{
			return false;
		}
		if (!unlockBds_.Equals(other.unlockBds_))
		{
			return false;
		}
		if (RewardLevelUpPoint != other.RewardLevelUpPoint)
		{
			return false;
		}
		if (Quit != other.Quit)
		{
			return false;
		}
		if (!preTarget_.Equals(other.preTarget_))
		{
			return false;
		}
		if (!finalTarget_.Equals(other.finalTarget_))
		{
			return false;
		}
		if (Wave != other.Wave)
		{
			return false;
		}
		if (Health != other.Health)
		{
			return false;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (MaxWave != other.MaxWave)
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
		num ^= ((object)target_).GetHashCode();
		if (Success)
		{
			num ^= Success.GetHashCode();
		}
		num ^= ((object)unlockBuilding_).GetHashCode();
		num ^= ((object)unlockAuxiliary_).GetHashCode();
		num ^= ((object)rewardItems_).GetHashCode();
		num ^= ((object)unlockBds_).GetHashCode();
		if (RewardLevelUpPoint != 0)
		{
			num ^= RewardLevelUpPoint.GetHashCode();
		}
		if (Quit)
		{
			num ^= Quit.GetHashCode();
		}
		num ^= ((object)preTarget_).GetHashCode();
		num ^= ((object)finalTarget_).GetHashCode();
		if (Wave != 0)
		{
			num ^= Wave.GetHashCode();
		}
		if (Health != 0)
		{
			num ^= Health.GetHashCode();
		}
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (MaxWave != 0)
		{
			num ^= MaxWave.GetHashCode();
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
		target_.WriteTo(ref output, _repeated_target_codec);
		if (Success)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Success);
		}
		unlockBuilding_.WriteTo(ref output, _repeated_unlockBuilding_codec);
		unlockAuxiliary_.WriteTo(ref output, _repeated_unlockAuxiliary_codec);
		rewardItems_.WriteTo(ref output, _repeated_rewardItems_codec);
		unlockBds_.WriteTo(ref output, _repeated_unlockBds_codec);
		if (Quit)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(Quit);
		}
		if (RewardLevelUpPoint != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(RewardLevelUpPoint);
		}
		preTarget_.WriteTo(ref output, _repeated_preTarget_codec);
		finalTarget_.WriteTo(ref output, _repeated_finalTarget_codec);
		if (Wave != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(Wave);
		}
		if (Health != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(Health);
		}
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(ChallengeId);
		}
		if (MaxWave != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(MaxWave);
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
		num += target_.CalculateSize(_repeated_target_codec);
		if (Success)
		{
			num += 2;
		}
		num += unlockBuilding_.CalculateSize(_repeated_unlockBuilding_codec);
		num += unlockAuxiliary_.CalculateSize(_repeated_unlockAuxiliary_codec);
		num += rewardItems_.CalculateSize(_repeated_rewardItems_codec);
		num += unlockBds_.CalculateSize(_repeated_unlockBds_codec);
		if (RewardLevelUpPoint != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RewardLevelUpPoint);
		}
		if (Quit)
		{
			num += 2;
		}
		num += preTarget_.CalculateSize(_repeated_preTarget_codec);
		num += finalTarget_.CalculateSize(_repeated_finalTarget_codec);
		if (Wave != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Wave);
		}
		if (Health != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Health);
		}
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (MaxWave != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxWave);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TrapDefenseResultInfo other)
	{
		if (other != null)
		{
			target_.Add((IEnumerable<int>)other.target_);
			if (other.Success)
			{
				Success = other.Success;
			}
			unlockBuilding_.Add((IEnumerable<int>)other.unlockBuilding_);
			unlockAuxiliary_.Add((IEnumerable<int>)other.unlockAuxiliary_);
			rewardItems_.Add((IEnumerable<RewardItem>)other.rewardItems_);
			unlockBds_.Add((IEnumerable<int>)other.unlockBds_);
			if (other.RewardLevelUpPoint != 0)
			{
				RewardLevelUpPoint = other.RewardLevelUpPoint;
			}
			if (other.Quit)
			{
				Quit = other.Quit;
			}
			preTarget_.Add((IEnumerable<int>)other.preTarget_);
			finalTarget_.Add((IEnumerable<int>)other.finalTarget_);
			if (other.Wave != 0)
			{
				Wave = other.Wave;
			}
			if (other.Health != 0)
			{
				Health = other.Health;
			}
			if (other.ChallengeId != 0)
			{
				ChallengeId = other.ChallengeId;
			}
			if (other.MaxWave != 0)
			{
				MaxWave = other.MaxWave;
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
			case 10u:
				target_.AddEntriesFrom(ref input, _repeated_target_codec);
				break;
			case 16u:
				Success = input.ReadBool();
				break;
			case 24u:
			case 26u:
				unlockBuilding_.AddEntriesFrom(ref input, _repeated_unlockBuilding_codec);
				break;
			case 32u:
			case 34u:
				unlockAuxiliary_.AddEntriesFrom(ref input, _repeated_unlockAuxiliary_codec);
				break;
			case 42u:
				rewardItems_.AddEntriesFrom(ref input, _repeated_rewardItems_codec);
				break;
			case 48u:
			case 50u:
				unlockBds_.AddEntriesFrom(ref input, _repeated_unlockBds_codec);
				break;
			case 56u:
				Quit = input.ReadBool();
				break;
			case 64u:
				RewardLevelUpPoint = input.ReadInt32();
				break;
			case 72u:
			case 74u:
				preTarget_.AddEntriesFrom(ref input, _repeated_preTarget_codec);
				break;
			case 80u:
			case 82u:
				finalTarget_.AddEntriesFrom(ref input, _repeated_finalTarget_codec);
				break;
			case 88u:
				Wave = input.ReadInt32();
				break;
			case 96u:
				Health = input.ReadInt32();
				break;
			case 104u:
				ChallengeId = input.ReadInt32();
				break;
			case 112u:
				MaxWave = input.ReadInt32();
				break;
			}
		}
	}
}
