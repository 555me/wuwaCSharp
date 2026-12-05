using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class TrapDefenseChallengeInfo : IMessage<TrapDefenseChallengeInfo>, IMessage, IEquatable<TrapDefenseChallengeInfo>, IDeepCloneable<TrapDefenseChallengeInfo>, IBufferMessage
{
	private static readonly MessageParser<TrapDefenseChallengeInfo> _parser = new MessageParser<TrapDefenseChallengeInfo>((Func<TrapDefenseChallengeInfo>)(() => new TrapDefenseChallengeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 1;

	private int challengeId_;

	public const int UnlockFieldNumber = 2;

	private bool unlock_;

	public const int TargetFieldNumber = 3;

	private static readonly FieldCodec<int> _repeated_target_codec = FieldCodec.ForInt32(26u);

	private readonly RepeatedField<int> target_ = new RepeatedField<int>();

	public const int PassedFieldNumber = 4;

	private bool passed_;

	public const int RewardedFieldNumber = 5;

	private bool rewarded_;

	public const int UnlockTimeFieldNumber = 6;

	private long unlockTime_;

	public const int LeavedFieldNumber = 7;

	private bool leaved_;

	public const int MaxWaveFieldNumber = 8;

	private int maxWave_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<TrapDefenseChallengeInfo> Parser => _parser;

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
	public bool Unlock
	{
		get
		{
			return unlock_;
		}
		set
		{
			unlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Target => target_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Passed
	{
		get
		{
			return passed_;
		}
		set
		{
			passed_ = value;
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
	public bool Leaved
	{
		get
		{
			return leaved_;
		}
		set
		{
			leaved_ = value;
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

	public static TrapDefenseChallengeInfo Create()
	{
		return new TrapDefenseChallengeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseChallengeInfo(TrapDefenseChallengeInfo other)
		: this()
	{
		challengeId_ = other.challengeId_;
		unlock_ = other.unlock_;
		target_ = other.target_.Clone();
		passed_ = other.passed_;
		rewarded_ = other.rewarded_;
		unlockTime_ = other.unlockTime_;
		leaved_ = other.leaved_;
		maxWave_ = other.maxWave_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TrapDefenseChallengeInfo Clone()
	{
		return new TrapDefenseChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TrapDefenseChallengeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TrapDefenseChallengeInfo other)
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
		if (Unlock != other.Unlock)
		{
			return false;
		}
		if (!target_.Equals(other.target_))
		{
			return false;
		}
		if (Passed != other.Passed)
		{
			return false;
		}
		if (Rewarded != other.Rewarded)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (Leaved != other.Leaved)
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
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (Unlock)
		{
			num ^= Unlock.GetHashCode();
		}
		num ^= ((object)target_).GetHashCode();
		if (Passed)
		{
			num ^= Passed.GetHashCode();
		}
		if (Rewarded)
		{
			num ^= Rewarded.GetHashCode();
		}
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (Leaved)
		{
			num ^= Leaved.GetHashCode();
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
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ChallengeId);
		}
		if (Unlock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Unlock);
		}
		target_.WriteTo(ref output, _repeated_target_codec);
		if (Passed)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(Passed);
		}
		if (Rewarded)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(Rewarded);
		}
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(UnlockTime);
		}
		if (Leaved)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(Leaved);
		}
		if (MaxWave != 0)
		{
			output.WriteRawTag((byte)64);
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
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (Unlock)
		{
			num += 2;
		}
		num += target_.CalculateSize(_repeated_target_codec);
		if (Passed)
		{
			num += 2;
		}
		if (Rewarded)
		{
			num += 2;
		}
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (Leaved)
		{
			num += 2;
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
	public void MergeFrom(TrapDefenseChallengeInfo other)
	{
		if (other != null)
		{
			if (other.ChallengeId != 0)
			{
				ChallengeId = other.ChallengeId;
			}
			if (other.Unlock)
			{
				Unlock = other.Unlock;
			}
			target_.Add((IEnumerable<int>)other.target_);
			if (other.Passed)
			{
				Passed = other.Passed;
			}
			if (other.Rewarded)
			{
				Rewarded = other.Rewarded;
			}
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
			}
			if (other.Leaved)
			{
				Leaved = other.Leaved;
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
				ChallengeId = input.ReadInt32();
				break;
			case 16u:
				Unlock = input.ReadBool();
				break;
			case 24u:
			case 26u:
				target_.AddEntriesFrom(ref input, _repeated_target_codec);
				break;
			case 32u:
				Passed = input.ReadBool();
				break;
			case 40u:
				Rewarded = input.ReadBool();
				break;
			case 48u:
				UnlockTime = input.ReadInt64();
				break;
			case 56u:
				Leaved = input.ReadBool();
				break;
			case 64u:
				MaxWave = input.ReadInt32();
				break;
			}
		}
	}
}
