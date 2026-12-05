using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.PhantomBattlePhantomCardSkillResponse)]
public sealed class PhantomBattlePhantomCardSkillResponse : IMessage<PhantomBattlePhantomCardSkillResponse>, IMessage, IEquatable<PhantomBattlePhantomCardSkillResponse>, IDeepCloneable<PhantomBattlePhantomCardSkillResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ErrorCodeFieldNumber = 10;

	private ErrorCode errorCode_;

	public const int EffectTypeFieldNumber = 4;

	private int effectType_;

	public const int FighterUIdFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_fighterUId_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> fighterUId_ = new RepeatedField<int>();

	public const int NumFieldNumber = 12;

	private int num_;

	public const int CardUIdFieldNumber = 8;

	private int cardUId_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> FighterUId => fighterUId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Num
	{
		get
		{
			return num_;
		}
		set
		{
			num_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardUId
	{
		get
		{
			return cardUId_;
		}
		set
		{
			cardUId_ = value;
		}
	}

	public static PhantomBattlePhantomCardSkillResponse Create()
	{
		return new PhantomBattlePhantomCardSkillResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattlePhantomCardSkillResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattlePhantomCardSkillResponse(PhantomBattlePhantomCardSkillResponse other)
		: this()
	{
		errorCode_ = other.errorCode_;
		effectType_ = other.effectType_;
		fighterUId_ = other.fighterUId_.Clone();
		num_ = other.num_;
		cardUId_ = other.cardUId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattlePhantomCardSkillResponse Clone()
	{
		return new PhantomBattlePhantomCardSkillResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattlePhantomCardSkillResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattlePhantomCardSkillResponse other)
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
		if (EffectType != other.EffectType)
		{
			return false;
		}
		if (!fighterUId_.Equals(other.fighterUId_))
		{
			return false;
		}
		if (Num != other.Num)
		{
			return false;
		}
		if (CardUId != other.CardUId)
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
		if (EffectType != 0)
		{
			num ^= EffectType.GetHashCode();
		}
		num ^= ((object)fighterUId_).GetHashCode();
		if (Num != 0)
		{
			num ^= Num.GetHashCode();
		}
		if (CardUId != 0)
		{
			num ^= CardUId.GetHashCode();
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
			output.WriteRawTag((byte)32);
			output.WriteInt32(EffectType);
		}
		if (CardUId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(CardUId);
		}
		if (ErrorCode != ErrorCode.Success)
		{
			output.WriteRawTag((byte)80);
			output.WriteEnum((int)ErrorCode);
		}
		fighterUId_.WriteTo(ref output, _repeated_fighterUId_codec);
		if (Num != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(Num);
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
		if (EffectType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EffectType);
		}
		num += fighterUId_.CalculateSize(_repeated_fighterUId_codec);
		if (Num != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Num);
		}
		if (CardUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardUId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattlePhantomCardSkillResponse other)
	{
		if (other != null)
		{
			if (other.ErrorCode != ErrorCode.Success)
			{
				ErrorCode = other.ErrorCode;
			}
			if (other.EffectType != 0)
			{
				EffectType = other.EffectType;
			}
			fighterUId_.Add((IEnumerable<int>)other.fighterUId_);
			if (other.Num != 0)
			{
				Num = other.Num;
			}
			if (other.CardUId != 0)
			{
				CardUId = other.CardUId;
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
			case 32u:
				EffectType = input.ReadInt32();
				break;
			case 64u:
				CardUId = input.ReadInt32();
				break;
			case 80u:
				ErrorCode = (ErrorCode)input.ReadEnum();
				break;
			case 88u:
			case 90u:
				fighterUId_.AddEntriesFrom(ref input, _repeated_fighterUId_codec);
				break;
			case 96u:
				Num = input.ReadInt32();
				break;
			}
		}
	}
}
