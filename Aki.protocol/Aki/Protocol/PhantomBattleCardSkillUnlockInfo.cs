using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleCardSkillUnlockInfo : IMessage<PhantomBattleCardSkillUnlockInfo>, IMessage, IEquatable<PhantomBattleCardSkillUnlockInfo>, IDeepCloneable<PhantomBattleCardSkillUnlockInfo>, IBufferMessage
{
	private static readonly MessageParser<PhantomBattleCardSkillUnlockInfo> _parser = new MessageParser<PhantomBattleCardSkillUnlockInfo>((Func<PhantomBattleCardSkillUnlockInfo>)(() => new PhantomBattleCardSkillUnlockInfo()));

	private UnknownFieldSet _unknownFields;

	public const int CardIdFieldNumber = 1;

	private int cardId_;

	public const int UnlockFieldNumber = 2;

	private bool unlock_;

	public const int TargetNumFieldNumber = 3;

	private int targetNum_;

	public const int CurNumFieldNumber = 4;

	private int curNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PhantomBattleCardSkillUnlockInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardId
	{
		get
		{
			return cardId_;
		}
		set
		{
			cardId_ = value;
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

	public static PhantomBattleCardSkillUnlockInfo Create()
	{
		return new PhantomBattleCardSkillUnlockInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardSkillUnlockInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardSkillUnlockInfo(PhantomBattleCardSkillUnlockInfo other)
		: this()
	{
		cardId_ = other.cardId_;
		unlock_ = other.unlock_;
		targetNum_ = other.targetNum_;
		curNum_ = other.curNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardSkillUnlockInfo Clone()
	{
		return new PhantomBattleCardSkillUnlockInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCardSkillUnlockInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCardSkillUnlockInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CardId != other.CardId)
		{
			return false;
		}
		if (Unlock != other.Unlock)
		{
			return false;
		}
		if (TargetNum != other.TargetNum)
		{
			return false;
		}
		if (CurNum != other.CurNum)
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
		if (CardId != 0)
		{
			num ^= CardId.GetHashCode();
		}
		if (Unlock)
		{
			num ^= Unlock.GetHashCode();
		}
		if (TargetNum != 0)
		{
			num ^= TargetNum.GetHashCode();
		}
		if (CurNum != 0)
		{
			num ^= CurNum.GetHashCode();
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
		if (CardId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CardId);
		}
		if (Unlock)
		{
			output.WriteRawTag((byte)16);
			output.WriteBool(Unlock);
		}
		if (TargetNum != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(TargetNum);
		}
		if (CurNum != 0)
		{
			output.WriteRawTag((byte)32);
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
		if (CardId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardId);
		}
		if (Unlock)
		{
			num += 2;
		}
		if (TargetNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(TargetNum);
		}
		if (CurNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleCardSkillUnlockInfo other)
	{
		if (other != null)
		{
			if (other.CardId != 0)
			{
				CardId = other.CardId;
			}
			if (other.Unlock)
			{
				Unlock = other.Unlock;
			}
			if (other.TargetNum != 0)
			{
				TargetNum = other.TargetNum;
			}
			if (other.CurNum != 0)
			{
				CurNum = other.CurNum;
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
				CardId = input.ReadInt32();
				break;
			case 16u:
				Unlock = input.ReadBool();
				break;
			case 24u:
				TargetNum = input.ReadInt32();
				break;
			case 32u:
				CurNum = input.ReadInt32();
				break;
			}
		}
	}
}
