using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NpcPhantomBattleCardDurableSkillInfo : IMessage<NpcPhantomBattleCardDurableSkillInfo>, IMessage, IEquatable<NpcPhantomBattleCardDurableSkillInfo>, IDeepCloneable<NpcPhantomBattleCardDurableSkillInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CardUIdFieldNumber = 1;

	private int cardUId_;

	public const int CardConfIdFieldNumber = 2;

	private int cardConfId_;

	public const int SkillIdFieldNumber = 3;

	private int skillId_;

	public const int SelectFighterUIdFieldNumber = 4;

	private static readonly FieldCodec<int> _repeated_selectFighterUId_codec = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> selectFighterUId_ = new RepeatedField<int>();

	public const int PhantomBattleEffectResultInfoFieldNumber = 5;

	private PhantomBattleEffectResultInfo phantomBattleEffectResultInfo_;

	public const int CurCardLibraryNumFieldNumber = 6;

	private int curCardLibraryNum_;

	public const int HandCardNumFieldNumber = 7;

	private int handCardNum_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CardConfId
	{
		get
		{
			return cardConfId_;
		}
		set
		{
			cardConfId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillId
	{
		get
		{
			return skillId_;
		}
		set
		{
			skillId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> SelectFighterUId => selectFighterUId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleEffectResultInfo PhantomBattleEffectResultInfo
	{
		get
		{
			return phantomBattleEffectResultInfo_;
		}
		set
		{
			phantomBattleEffectResultInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CurCardLibraryNum
	{
		get
		{
			return curCardLibraryNum_;
		}
		set
		{
			curCardLibraryNum_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HandCardNum
	{
		get
		{
			return handCardNum_;
		}
		set
		{
			handCardNum_ = value;
		}
	}

	public static NpcPhantomBattleCardDurableSkillInfo Create()
	{
		return new NpcPhantomBattleCardDurableSkillInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleCardDurableSkillInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleCardDurableSkillInfo(NpcPhantomBattleCardDurableSkillInfo other)
		: this()
	{
		cardUId_ = other.cardUId_;
		cardConfId_ = other.cardConfId_;
		skillId_ = other.skillId_;
		selectFighterUId_ = other.selectFighterUId_.Clone();
		phantomBattleEffectResultInfo_ = ((other.phantomBattleEffectResultInfo_ != null) ? other.phantomBattleEffectResultInfo_.Clone() : null);
		curCardLibraryNum_ = other.curCardLibraryNum_;
		handCardNum_ = other.handCardNum_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NpcPhantomBattleCardDurableSkillInfo Clone()
	{
		return new NpcPhantomBattleCardDurableSkillInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NpcPhantomBattleCardDurableSkillInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NpcPhantomBattleCardDurableSkillInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CardUId != other.CardUId)
		{
			return false;
		}
		if (CardConfId != other.CardConfId)
		{
			return false;
		}
		if (SkillId != other.SkillId)
		{
			return false;
		}
		if (!selectFighterUId_.Equals(other.selectFighterUId_))
		{
			return false;
		}
		if (!object.Equals(PhantomBattleEffectResultInfo, other.PhantomBattleEffectResultInfo))
		{
			return false;
		}
		if (CurCardLibraryNum != other.CurCardLibraryNum)
		{
			return false;
		}
		if (HandCardNum != other.HandCardNum)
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
		if (CardUId != 0)
		{
			num ^= CardUId.GetHashCode();
		}
		if (CardConfId != 0)
		{
			num ^= CardConfId.GetHashCode();
		}
		if (SkillId != 0)
		{
			num ^= SkillId.GetHashCode();
		}
		num ^= ((object)selectFighterUId_).GetHashCode();
		if (phantomBattleEffectResultInfo_ != null)
		{
			num ^= PhantomBattleEffectResultInfo.GetHashCode();
		}
		if (CurCardLibraryNum != 0)
		{
			num ^= CurCardLibraryNum.GetHashCode();
		}
		if (HandCardNum != 0)
		{
			num ^= HandCardNum.GetHashCode();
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
		if (CardUId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CardUId);
		}
		if (CardConfId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CardConfId);
		}
		if (SkillId != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(SkillId);
		}
		selectFighterUId_.WriteTo(ref output, _repeated_selectFighterUId_codec);
		if (phantomBattleEffectResultInfo_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)PhantomBattleEffectResultInfo);
		}
		if (CurCardLibraryNum != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(CurCardLibraryNum);
		}
		if (HandCardNum != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(HandCardNum);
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
		if (CardUId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardUId);
		}
		if (CardConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardConfId);
		}
		if (SkillId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillId);
		}
		num += selectFighterUId_.CalculateSize(_repeated_selectFighterUId_codec);
		if (phantomBattleEffectResultInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PhantomBattleEffectResultInfo);
		}
		if (CurCardLibraryNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CurCardLibraryNum);
		}
		if (HandCardNum != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HandCardNum);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NpcPhantomBattleCardDurableSkillInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.CardUId != 0)
		{
			CardUId = other.CardUId;
		}
		if (other.CardConfId != 0)
		{
			CardConfId = other.CardConfId;
		}
		if (other.SkillId != 0)
		{
			SkillId = other.SkillId;
		}
		selectFighterUId_.Add((IEnumerable<int>)other.selectFighterUId_);
		if (other.phantomBattleEffectResultInfo_ != null)
		{
			if (phantomBattleEffectResultInfo_ == null)
			{
				PhantomBattleEffectResultInfo = new PhantomBattleEffectResultInfo();
			}
			PhantomBattleEffectResultInfo.MergeFrom(other.PhantomBattleEffectResultInfo);
		}
		if (other.CurCardLibraryNum != 0)
		{
			CurCardLibraryNum = other.CurCardLibraryNum;
		}
		if (other.HandCardNum != 0)
		{
			HandCardNum = other.HandCardNum;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
				CardUId = input.ReadInt32();
				break;
			case 16u:
				CardConfId = input.ReadInt32();
				break;
			case 24u:
				SkillId = input.ReadInt32();
				break;
			case 32u:
			case 34u:
				selectFighterUId_.AddEntriesFrom(ref input, _repeated_selectFighterUId_codec);
				break;
			case 42u:
				if (phantomBattleEffectResultInfo_ == null)
				{
					PhantomBattleEffectResultInfo = new PhantomBattleEffectResultInfo();
				}
				input.ReadMessage((IMessage)(object)PhantomBattleEffectResultInfo);
				break;
			case 48u:
				CurCardLibraryNum = input.ReadInt32();
				break;
			case 56u:
				HandCardNum = input.ReadInt32();
				break;
			}
		}
	}
}
