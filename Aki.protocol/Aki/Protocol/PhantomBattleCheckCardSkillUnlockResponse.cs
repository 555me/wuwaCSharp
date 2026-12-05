using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleCheckCardSkillUnlockResponse)]
public sealed class PhantomBattleCheckCardSkillUnlockResponse : IMessage<PhantomBattleCheckCardSkillUnlockResponse>, IMessage, IEquatable<PhantomBattleCheckCardSkillUnlockResponse>, IDeepCloneable<PhantomBattleCheckCardSkillUnlockResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 13;

	private ErrorCode errorCode_;

	public const int CardConfigFieldNumber = 8;

	private static readonly FieldCodec<int> _repeated_cardConfig_codec = FieldCodec.ForInt32(66u);

	private readonly RepeatedField<int> cardConfig_ = new RepeatedField<int>();

	public const int IsUnlockFieldNumber = 6;

	private bool isUnlock_;

	public const int CurNumFieldNumber = 15;

	private int curNum_;

	public const int TargetNumFieldNumber = 2;

	private int targetNum_;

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
	public RepeatedField<int> CardConfig => cardConfig_;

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
	public int CurNum
	{
		get
		{
			return curNum_;
		}
		set
		{
			curNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int TargetNum
	{
		get
		{
			return targetNum_;
		}
		set
		{
			targetNum_ = value;
		}
	}

	public static PhantomBattleCheckCardSkillUnlockResponse Create()
	{
		return new PhantomBattleCheckCardSkillUnlockResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCheckCardSkillUnlockResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCheckCardSkillUnlockResponse(PhantomBattleCheckCardSkillUnlockResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		cardConfig_ = other.cardConfig_.Clone();
		isUnlock_ = other.isUnlock_;
		curNum_ = other.curNum_;
		targetNum_ = other.targetNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCheckCardSkillUnlockResponse Clone()
	{
		return new PhantomBattleCheckCardSkillUnlockResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCheckCardSkillUnlockResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCheckCardSkillUnlockResponse other)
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
		if (!cardConfig_.Equals(other.cardConfig_))
		{
			return false;
		}
		if (IsUnlock != other.IsUnlock)
		{
			return false;
		}
		if (CurNum != other.CurNum)
		{
			return false;
		}
		if (TargetNum != other.TargetNum)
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
		num ^= ((object)cardConfig_).GetHashCode();
		if (IsUnlock)
		{
			num ^= IsUnlock.GetHashCode();
		}
		if (CurNum != 0)
		{
			num ^= CurNum.GetHashCode();
		}
		if (TargetNum != 0)
		{
			num ^= TargetNum.GetHashCode();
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
		if (TargetNum != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(TargetNum);
		}
		if (IsUnlock)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsUnlock);
		}
		cardConfig_.WriteTo(ref output, _repeated_cardConfig_codec);
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)ErrorCode);
		}
		if (CurNum != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(CurNum);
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
		num += cardConfig_.CalculateSize(_repeated_cardConfig_codec);
		if (IsUnlock)
		{
			num += 2;
		}
		if (CurNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurNum);
		}
		if (TargetNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleCheckCardSkillUnlockResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			cardConfig_.Add((IEnumerable<int>)other.cardConfig_);
			if (other.IsUnlock)
			{
				IsUnlock = other.IsUnlock;
			}
			if (other.CurNum != 0)
			{
				CurNum = other.CurNum;
			}
			if (other.TargetNum != 0)
			{
				TargetNum = other.TargetNum;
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
			case 16u:
				TargetNum = input.ReadInt32();
				break;
			case 48u:
				IsUnlock = input.ReadBool();
				break;
			case 64u:
			case 66u:
				cardConfig_.AddEntriesFrom(ref input, _repeated_cardConfig_codec);
				break;
			case 104u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 120u:
				CurNum = input.ReadInt32();
				break;
			}
		}
	}
}
