using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattleSkillEffectFailNotify)]
public sealed class PhantomBattleSkillEffectFailNotify : IMessage<PhantomBattleSkillEffectFailNotify>, IMessage, IEquatable<PhantomBattleSkillEffectFailNotify>, IDeepCloneable<PhantomBattleSkillEffectFailNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 13;

	private ErrorCode errorCode_;

	public const int CardUidFieldNumber = 8;

	private int cardUid_;

	public const int CardConfigIdFieldNumber = 14;

	private int cardConfigId_;

	public const int EffectTypeFieldNumber = 5;

	private int effectType_;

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
	public int CardUid
	{
		get
		{
			return cardUid_;
		}
		set
		{
			cardUid_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardConfigId
	{
		get
		{
			return cardConfigId_;
		}
		set
		{
			cardConfigId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EffectType
	{
		get
		{
			return effectType_;
		}
		set
		{
			effectType_ = value;
		}
	}

	public static PhantomBattleSkillEffectFailNotify Create()
	{
		return new PhantomBattleSkillEffectFailNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSkillEffectFailNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSkillEffectFailNotify(PhantomBattleSkillEffectFailNotify other)
		: this()
	{
		errorCode_ = other.errorCode_;
		cardUid_ = other.cardUid_;
		cardConfigId_ = other.cardConfigId_;
		effectType_ = other.effectType_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleSkillEffectFailNotify Clone()
	{
		return new PhantomBattleSkillEffectFailNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleSkillEffectFailNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleSkillEffectFailNotify other)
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
		if (CardUid != other.CardUid)
		{
			return false;
		}
		if (CardConfigId != other.CardConfigId)
		{
			return false;
		}
		if (EffectType != other.EffectType)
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
		if (CardUid != 0)
		{
			num ^= CardUid.GetHashCode();
		}
		if (CardConfigId != 0)
		{
			num ^= CardConfigId.GetHashCode();
		}
		if (EffectType != 0)
		{
			num ^= EffectType.GetHashCode();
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
		if (EffectType != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt32(EffectType);
		}
		if (CardUid != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(CardUid);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)104);
			output.WriteEnum((int)ErrorCode);
		}
		if (CardConfigId != 0)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt32(CardConfigId);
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
		if (CardUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardUid);
		}
		if (CardConfigId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardConfigId);
		}
		if (EffectType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectType);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleSkillEffectFailNotify other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.CardUid != 0)
			{
				CardUid = other.CardUid;
			}
			if (other.CardConfigId != 0)
			{
				CardConfigId = other.CardConfigId;
			}
			if (other.EffectType != 0)
			{
				EffectType = other.EffectType;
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
			case 40u:
				EffectType = input.ReadInt32();
				break;
			case 64u:
				CardUid = input.ReadInt32();
				break;
			case 104u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 112u:
				CardConfigId = input.ReadInt32();
				break;
			}
		}
	}
}
