using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class AbyssChallenge : IMessage<AbyssChallenge>, IMessage, IEquatable<AbyssChallenge>, IDeepCloneable<AbyssChallenge>, IBufferMessage
{
	private static readonly MessageParser<AbyssChallenge> _parser = new MessageParser<AbyssChallenge>((Func<AbyssChallenge>)(() => new AbyssChallenge()));

	private UnknownFieldSet _unknownFields;

	public const int ChallengeIdFieldNumber = 1;

	private int challengeId_;

	public const int UnlockFieldNumber = 2;

	private bool unlock_;

	public const int CanChallengeFieldNumber = 3;

	private bool canChallenge_;

	public const int UnlockTimeFieldNumber = 4;

	private long unlockTime_;

	public const int IsConditionUnlockFieldNumber = 5;

	private bool isConditionUnlock_;

	public const int MaxProgressFieldNumber = 6;

	private int maxProgress_;

	public const int MinPassTimeFieldNumber = 7;

	private int minPassTime_;

	public const int PassedFieldNumber = 8;

	private bool passed_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<AbyssChallenge> Parser => _parser;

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
	public bool CanChallenge
	{
		get
		{
			return canChallenge_;
		}
		set
		{
			canChallenge_ = value;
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
	public bool IsConditionUnlock
	{
		get
		{
			return isConditionUnlock_;
		}
		set
		{
			isConditionUnlock_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxProgress
	{
		get
		{
			return maxProgress_;
		}
		set
		{
			maxProgress_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MinPassTime
	{
		get
		{
			return minPassTime_;
		}
		set
		{
			minPassTime_ = value;
		}
	}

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

	public static AbyssChallenge Create()
	{
		return new AbyssChallenge();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallenge()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallenge(AbyssChallenge other)
		: this()
	{
		challengeId_ = other.challengeId_;
		unlock_ = other.unlock_;
		canChallenge_ = other.canChallenge_;
		unlockTime_ = other.unlockTime_;
		isConditionUnlock_ = other.isConditionUnlock_;
		maxProgress_ = other.maxProgress_;
		minPassTime_ = other.minPassTime_;
		passed_ = other.passed_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AbyssChallenge Clone()
	{
		return new AbyssChallenge(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as AbyssChallenge);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AbyssChallenge other)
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
		if (CanChallenge != other.CanChallenge)
		{
			return false;
		}
		if (UnlockTime != other.UnlockTime)
		{
			return false;
		}
		if (IsConditionUnlock != other.IsConditionUnlock)
		{
			return false;
		}
		if (MaxProgress != other.MaxProgress)
		{
			return false;
		}
		if (MinPassTime != other.MinPassTime)
		{
			return false;
		}
		if (Passed != other.Passed)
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
		if (CanChallenge)
		{
			num ^= CanChallenge.GetHashCode();
		}
		if (UnlockTime != 0L)
		{
			num ^= UnlockTime.GetHashCode();
		}
		if (IsConditionUnlock)
		{
			num ^= IsConditionUnlock.GetHashCode();
		}
		if (MaxProgress != 0)
		{
			num ^= MaxProgress.GetHashCode();
		}
		if (MinPassTime != 0)
		{
			num ^= MinPassTime.GetHashCode();
		}
		if (Passed)
		{
			num ^= Passed.GetHashCode();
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
		if (CanChallenge)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(CanChallenge);
		}
		if (UnlockTime != 0L)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt64(UnlockTime);
		}
		if (IsConditionUnlock)
		{
			output.WriteRawTag((byte)40);
			output.WriteBool(IsConditionUnlock);
		}
		if (MaxProgress != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(MaxProgress);
		}
		if (MinPassTime != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(MinPassTime);
		}
		if (Passed)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(Passed);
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
		if (CanChallenge)
		{
			num += 2;
		}
		if (UnlockTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(UnlockTime);
		}
		if (IsConditionUnlock)
		{
			num += 2;
		}
		if (MaxProgress != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxProgress);
		}
		if (MinPassTime != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MinPassTime);
		}
		if (Passed)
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
	public void MergeFrom(AbyssChallenge other)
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
			if (other.CanChallenge)
			{
				CanChallenge = other.CanChallenge;
			}
			if (other.UnlockTime != 0L)
			{
				UnlockTime = other.UnlockTime;
			}
			if (other.IsConditionUnlock)
			{
				IsConditionUnlock = other.IsConditionUnlock;
			}
			if (other.MaxProgress != 0)
			{
				MaxProgress = other.MaxProgress;
			}
			if (other.MinPassTime != 0)
			{
				MinPassTime = other.MinPassTime;
			}
			if (other.Passed)
			{
				Passed = other.Passed;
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
				CanChallenge = input.ReadBool();
				break;
			case 32u:
				UnlockTime = input.ReadInt64();
				break;
			case 40u:
				IsConditionUnlock = input.ReadBool();
				break;
			case 48u:
				MaxProgress = input.ReadInt32();
				break;
			case 56u:
				MinPassTime = input.ReadInt32();
				break;
			case 64u:
				Passed = input.ReadBool();
				break;
			}
		}
	}
}
