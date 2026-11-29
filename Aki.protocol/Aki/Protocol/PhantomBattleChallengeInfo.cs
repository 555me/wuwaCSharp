using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleChallengeInfo : IMessage<PhantomBattleChallengeInfo>, IMessage, IEquatable<PhantomBattleChallengeInfo>, IDeepCloneable<PhantomBattleChallengeInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleChallengeInfo> _parser = new MessageParser<PhantomBattleChallengeInfo>((Func<PhantomBattleChallengeInfo>)(() => new PhantomBattleChallengeInfo()));

	private UnknownFieldSet _unknownFields;

	public const int PhantomBattleChallengeIdFieldNumber = 1;

	private int phantomBattleChallengeId_;

	public const int IsUnlockFieldNumber = 2;

	private bool isUnlock_;

	public const int IsPassRewardedFieldNumber = 3;

	private bool isPassRewarded_;

	public const int LastCardRoleIdFieldNumber = 4;

	private int lastCardRoleId_;

	public const int LastCardGroupIndexFieldNumber = 5;

	private int lastCardGroupIndex_;

	public const int FinishConditionsFieldNumber = 6;

	private static readonly FieldCodec<int> _repeated_finishConditions_codec = FieldCodec.ForInt32(50u);

	private readonly RepeatedField<int> finishConditions_ = new RepeatedField<int>();

	public const int IsUncoverFieldNumber = 7;

	private bool isUncover_;

	public const int IsShowFieldNumber = 8;

	private bool isShow_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleChallengeInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PhantomBattleChallengeId
	{
		get
		{
			return phantomBattleChallengeId_;
		}
		set
		{
			phantomBattleChallengeId_ = value;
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
	public bool IsPassRewarded
	{
		get
		{
			return isPassRewarded_;
		}
		set
		{
			isPassRewarded_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastCardRoleId
	{
		get
		{
			return lastCardRoleId_;
		}
		set
		{
			lastCardRoleId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int LastCardGroupIndex
	{
		get
		{
			return lastCardGroupIndex_;
		}
		set
		{
			lastCardGroupIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> FinishConditions => finishConditions_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsUncover
	{
		get
		{
			return isUncover_;
		}
		set
		{
			isUncover_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsShow
	{
		get
		{
			return isShow_;
		}
		set
		{
			isShow_ = value;
		}
	}

	public static PhantomBattleChallengeInfo Create()
	{
		return new PhantomBattleChallengeInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleChallengeInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleChallengeInfo(PhantomBattleChallengeInfo other)
		: this()
	{
		phantomBattleChallengeId_ = other.phantomBattleChallengeId_;
		isUnlock_ = other.isUnlock_;
		isPassRewarded_ = other.isPassRewarded_;
		lastCardRoleId_ = other.lastCardRoleId_;
		lastCardGroupIndex_ = other.lastCardGroupIndex_;
		finishConditions_ = other.finishConditions_.Clone();
		isUncover_ = other.isUncover_;
		isShow_ = other.isShow_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleChallengeInfo Clone()
	{
		return new PhantomBattleChallengeInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleChallengeInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleChallengeInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (PhantomBattleChallengeId != other.PhantomBattleChallengeId)
		{
			return false;
		}
		if (IsUnlock != other.IsUnlock)
		{
			return false;
		}
		if (IsPassRewarded != other.IsPassRewarded)
		{
			return false;
		}
		if (LastCardRoleId != other.LastCardRoleId)
		{
			return false;
		}
		if (LastCardGroupIndex != other.LastCardGroupIndex)
		{
			return false;
		}
		if (!finishConditions_.Equals(other.finishConditions_))
		{
			return false;
		}
		if (IsUncover != other.IsUncover)
		{
			return false;
		}
		if (IsShow != other.IsShow)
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
		if (PhantomBattleChallengeId != 0)
		{
			num ^= PhantomBattleChallengeId.GetHashCode();
		}
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
		}
		if (IsPassRewarded)
		{
			num ^= IsPassRewarded.GetHashCode();
		}
		if (LastCardRoleId != 0)
		{
			num ^= LastCardRoleId.GetHashCode();
		}
		if (LastCardGroupIndex != 0)
		{
			num ^= LastCardGroupIndex.GetHashCode();
		}
		num ^= ((object)finishConditions_).GetHashCode();
		if (IsUncover)
		{
			num ^= IsUncover.GetHashCode();
		}
		if (IsShow)
		{
			num ^= IsShow.GetHashCode();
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
		if (PhantomBattleChallengeId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(PhantomBattleChallengeId);
		}
		if (IsUnlock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(IsUnlock);
		}
		if (IsPassRewarded)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsPassRewarded);
		}
		if (LastCardRoleId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(LastCardRoleId);
		}
		if (LastCardGroupIndex != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(LastCardGroupIndex);
		}
		finishConditions_.WriteTo(ref output, _repeated_finishConditions_codec);
		if (IsUncover)
		{
			output.WriteRawTag((byte)56);
			output.WriteBool(IsUncover);
		}
		if (IsShow)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(IsShow);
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
		if (PhantomBattleChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PhantomBattleChallengeId);
		}
		if (IsUnlock)
		{
			num += 2;
		}
		if (IsPassRewarded)
		{
			num += 2;
		}
		if (LastCardRoleId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastCardRoleId);
		}
		if (LastCardGroupIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(LastCardGroupIndex);
		}
		num += finishConditions_.CalculateSize(_repeated_finishConditions_codec);
		if (IsUncover)
		{
			num += 2;
		}
		if (IsShow)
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
	public void MergeFrom(PhantomBattleChallengeInfo other)
	{
		if (other != null)
		{
			if (other.PhantomBattleChallengeId != 0)
			{
				PhantomBattleChallengeId = other.PhantomBattleChallengeId;
			}
			if (other.IsUnlock)
			{
				IsUnlock = other.IsUnlock;
			}
			if (other.IsPassRewarded)
			{
				IsPassRewarded = other.IsPassRewarded;
			}
			if (other.LastCardRoleId != 0)
			{
				LastCardRoleId = other.LastCardRoleId;
			}
			if (other.LastCardGroupIndex != 0)
			{
				LastCardGroupIndex = other.LastCardGroupIndex;
			}
			finishConditions_.Add((IEnumerable<int>)other.finishConditions_);
			if (other.IsUncover)
			{
				IsUncover = other.IsUncover;
			}
			if (other.IsShow)
			{
				IsShow = other.IsShow;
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
				PhantomBattleChallengeId = input.ReadInt32();
				break;
			case 16u:
				IsUnlock = input.ReadBool();
				break;
			case 24u:
				IsPassRewarded = input.ReadBool();
				break;
			case 32u:
				LastCardRoleId = input.ReadInt32();
				break;
			case 40u:
				LastCardGroupIndex = input.ReadInt32();
				break;
			case 48u:
			case 50u:
				finishConditions_.AddEntriesFrom(ref input, _repeated_finishConditions_codec);
				break;
			case 56u:
				IsUncover = input.ReadBool();
				break;
			case 64u:
				IsShow = input.ReadBool();
				break;
			}
		}
	}
}
