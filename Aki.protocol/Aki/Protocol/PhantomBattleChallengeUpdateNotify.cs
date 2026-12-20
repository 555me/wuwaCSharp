using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleChallengeUpdateNotify)]
public sealed class PhantomBattleChallengeUpdateNotify : IMessage<PhantomBattleChallengeUpdateNotify>, IMessage, IEquatable<PhantomBattleChallengeUpdateNotify>, IDeepCloneable<PhantomBattleChallengeUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 6;

	private ErrorCode errorCode_;

	public const int ChallengeIdFieldNumber = 13;

	private int challengeId_;

	public const int FirstWinFieldNumber = 4;

	private bool firstWin_;

	public const int UnlockFieldNumber = 11;

	private bool unlock_;

	public const int IsUncoverFieldNumber = 1;

	private bool isUncover_;

	public const int IsShowFieldNumber = 10;

	private bool isShow_;

	public const int IsPassRewardedFieldNumber = 14;

	private bool isPassRewarded_;

	public const int ChallengeInfoFieldNumber = 9;

	private static readonly FieldCodec<PhantomBattleChallengeInfo> _repeated_challengeInfo_codec = FieldCodec.ForMessage<PhantomBattleChallengeInfo>(74u, PhantomBattleChallengeInfo.Parser);

	private readonly RepeatedField<PhantomBattleChallengeInfo> challengeInfo_ = new RepeatedField<PhantomBattleChallengeInfo>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ErrorCode ErrorCode
	{
		get
		{
			return errorCode_;
		}
		set
		{
			errorCode_ = value;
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
	public bool FirstWin
	{
		get
		{
			return firstWin_;
		}
		set
		{
			firstWin_ = value;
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
	public RepeatedField<PhantomBattleChallengeInfo> ChallengeInfo => challengeInfo_;

	public static PhantomBattleChallengeUpdateNotify Create()
	{
		return new PhantomBattleChallengeUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleChallengeUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleChallengeUpdateNotify(PhantomBattleChallengeUpdateNotify other)
		: this()
	{
		errorCode_ = other.errorCode_;
		challengeId_ = other.challengeId_;
		firstWin_ = other.firstWin_;
		unlock_ = other.unlock_;
		isUncover_ = other.isUncover_;
		isShow_ = other.isShow_;
		isPassRewarded_ = other.isPassRewarded_;
		challengeInfo_ = other.challengeInfo_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleChallengeUpdateNotify Clone()
	{
		return new PhantomBattleChallengeUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleChallengeUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleChallengeUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ErrorCode != other.ErrorCode)
		{
			return false;
		}
		if (ChallengeId != other.ChallengeId)
		{
			return false;
		}
		if (FirstWin != other.FirstWin)
		{
			return false;
		}
		if (Unlock != other.Unlock)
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
		if (IsPassRewarded != other.IsPassRewarded)
		{
			return false;
		}
		if (!challengeInfo_.Equals(other.challengeInfo_))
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
		if (ErrorCode != ErrorCode.Success)
		{
			num ^= ErrorCode.GetHashCode();
		}
		if (ChallengeId != 0)
		{
			num ^= ChallengeId.GetHashCode();
		}
		if (FirstWin)
		{
			num ^= FirstWin.GetHashCode();
		}
		if (Unlock)
		{
			num ^= Unlock.GetHashCode();
		}
		if (IsUncover)
		{
			num ^= IsUncover.GetHashCode();
		}
		if (IsShow)
		{
			num ^= IsShow.GetHashCode();
		}
		if (IsPassRewarded)
		{
			num ^= IsPassRewarded.GetHashCode();
		}
		num ^= ((object)challengeInfo_).GetHashCode();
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
		if (IsUncover)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsUncover);
		}
		if (FirstWin)
		{
			output.WriteRawTag((byte)32);
			output.WriteBool(FirstWin);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)ErrorCode);
		}
		challengeInfo_.WriteTo(ref output, _repeated_challengeInfo_codec);
		if (IsShow)
		{
			output.WriteRawTag((byte)80);
			output.WriteBool(IsShow);
		}
		if (Unlock)
		{
			output.WriteRawTag((byte)88);
			output.WriteBool(Unlock);
		}
		if (ChallengeId != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(ChallengeId);
		}
		if (IsPassRewarded)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(IsPassRewarded);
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
		if (ErrorCode != ErrorCode.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ErrorCode);
		}
		if (ChallengeId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChallengeId);
		}
		if (FirstWin)
		{
			num += 2;
		}
		if (Unlock)
		{
			num += 2;
		}
		if (IsUncover)
		{
			num += 2;
		}
		if (IsShow)
		{
			num += 2;
		}
		if (IsPassRewarded)
		{
			num += 2;
		}
		num += challengeInfo_.CalculateSize(_repeated_challengeInfo_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleChallengeUpdateNotify other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.ChallengeId != 0)
			{
				ChallengeId = other.ChallengeId;
			}
			if (other.FirstWin)
			{
				FirstWin = other.FirstWin;
			}
			if (other.Unlock)
			{
				Unlock = other.Unlock;
			}
			if (other.IsUncover)
			{
				IsUncover = other.IsUncover;
			}
			if (other.IsShow)
			{
				IsShow = other.IsShow;
			}
			if (other.IsPassRewarded)
			{
				IsPassRewarded = other.IsPassRewarded;
			}
			challengeInfo_.Add((IEnumerable<PhantomBattleChallengeInfo>)other.challengeInfo_);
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
				IsUncover = input.ReadBool();
				break;
			case 32u:
				FirstWin = input.ReadBool();
				break;
			case 48u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 74u:
				challengeInfo_.AddEntriesFrom(ref input, _repeated_challengeInfo_codec);
				break;
			case 80u:
				IsShow = input.ReadBool();
				break;
			case 88u:
				Unlock = input.ReadBool();
				break;
			case 104u:
				ChallengeId = input.ReadInt32();
				break;
			case 112u:
				IsPassRewarded = input.ReadBool();
				break;
			}
		}
	}
}
