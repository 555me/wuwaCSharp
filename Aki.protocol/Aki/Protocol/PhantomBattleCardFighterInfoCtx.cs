using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class PhantomBattleCardFighterInfoCtx : IMessage<PhantomBattleCardFighterInfoCtx>, IMessage, IEquatable<PhantomBattleCardFighterInfoCtx>, IDeepCloneable<PhantomBattleCardFighterInfoCtx>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int CardUidFieldNumber = 1;

	private int cardUid_;

	public const int CardConfIdFieldNumber = 2;

	private int cardConfId_;

	public const int GamerIndexFieldNumber = 3;

	private int gamerIndex_;

	public const int SlotIndexFieldNumber = 4;

	private int slotIndex_;

	public const int AttrsFieldNumber = 5;

	private static readonly Codec<int, int> _map_attrs_codec = new Codec<int, int>(FieldCodec.ForInt32(8u, 0), FieldCodec.ForInt32(16u, 0), 42u);

	private readonly MapField<int, int> attrs_ = new MapField<int, int>();

	public const int EvolveCountFieldNumber = 6;

	private int evolveCount_;

	public const int FactorsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_factors_codec = FieldCodec.ForInt32(58u);

	private readonly RepeatedField<int> factors_ = new RepeatedField<int>();

	public const int CanUnlimitedEvolveFieldNumber = 8;

	private bool canUnlimitedEvolve_;

	public const int IsCopyFieldNumber = 9;

	private bool isCopy_;

	public const int SkillUnlockInfoFieldNumber = 10;

	private PhantomBattleCardSkillUnlockInfo skillUnlockInfo_;

	public const int LockFactorsFieldNumber = 11;

	private static readonly FieldCodec<int> _repeated_lockFactors_codec = FieldCodec.ForInt32(90u);

	private readonly RepeatedField<int> lockFactors_ = new RepeatedField<int>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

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
	public int GamerIndex
	{
		get
		{
			return gamerIndex_;
		}
		set
		{
			gamerIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SlotIndex
	{
		get
		{
			return slotIndex_;
		}
		set
		{
			slotIndex_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<int, int> Attrs => attrs_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int EvolveCount
	{
		get
		{
			return evolveCount_;
		}
		set
		{
			evolveCount_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> Factors => factors_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool CanUnlimitedEvolve
	{
		get
		{
			return canUnlimitedEvolve_;
		}
		set
		{
			canUnlimitedEvolve_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsCopy
	{
		get
		{
			return isCopy_;
		}
		set
		{
			isCopy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardSkillUnlockInfo SkillUnlockInfo
	{
		get
		{
			return skillUnlockInfo_;
		}
		set
		{
			skillUnlockInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<int> LockFactors => lockFactors_;

	public static PhantomBattleCardFighterInfoCtx Create()
	{
		return new PhantomBattleCardFighterInfoCtx();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardFighterInfoCtx()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardFighterInfoCtx(PhantomBattleCardFighterInfoCtx other)
		: this()
	{
		cardUid_ = other.cardUid_;
		cardConfId_ = other.cardConfId_;
		gamerIndex_ = other.gamerIndex_;
		slotIndex_ = other.slotIndex_;
		attrs_ = other.attrs_.Clone();
		evolveCount_ = other.evolveCount_;
		factors_ = other.factors_.Clone();
		canUnlimitedEvolve_ = other.canUnlimitedEvolve_;
		isCopy_ = other.isCopy_;
		skillUnlockInfo_ = ((other.skillUnlockInfo_ != null) ? other.skillUnlockInfo_.Clone() : null);
		lockFactors_ = other.lockFactors_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PhantomBattleCardFighterInfoCtx Clone()
	{
		return new PhantomBattleCardFighterInfoCtx(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as PhantomBattleCardFighterInfoCtx);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PhantomBattleCardFighterInfoCtx other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (CardUid != other.CardUid)
		{
			return false;
		}
		if (CardConfId != other.CardConfId)
		{
			return false;
		}
		if (GamerIndex != other.GamerIndex)
		{
			return false;
		}
		if (SlotIndex != other.SlotIndex)
		{
			return false;
		}
		if (!Attrs.Equals(other.Attrs))
		{
			return false;
		}
		if (EvolveCount != other.EvolveCount)
		{
			return false;
		}
		if (!factors_.Equals(other.factors_))
		{
			return false;
		}
		if (CanUnlimitedEvolve != other.CanUnlimitedEvolve)
		{
			return false;
		}
		if (IsCopy != other.IsCopy)
		{
			return false;
		}
		if (!object.Equals(SkillUnlockInfo, other.SkillUnlockInfo))
		{
			return false;
		}
		if (!lockFactors_.Equals(other.lockFactors_))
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
		if (CardUid != 0)
		{
			num ^= CardUid.GetHashCode();
		}
		if (CardConfId != 0)
		{
			num ^= CardConfId.GetHashCode();
		}
		if (GamerIndex != 0)
		{
			num ^= GamerIndex.GetHashCode();
		}
		if (SlotIndex != 0)
		{
			num ^= SlotIndex.GetHashCode();
		}
		num ^= ((object)Attrs).GetHashCode();
		if (EvolveCount != 0)
		{
			num ^= EvolveCount.GetHashCode();
		}
		num ^= ((object)factors_).GetHashCode();
		if (CanUnlimitedEvolve)
		{
			num ^= CanUnlimitedEvolve.GetHashCode();
		}
		if (IsCopy)
		{
			num ^= IsCopy.GetHashCode();
		}
		if (skillUnlockInfo_ != null)
		{
			num ^= SkillUnlockInfo.GetHashCode();
		}
		num ^= ((object)lockFactors_).GetHashCode();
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
		if (CardUid != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(CardUid);
		}
		if (CardConfId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(CardConfId);
		}
		if (GamerIndex != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(GamerIndex);
		}
		if (SlotIndex != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(SlotIndex);
		}
		attrs_.WriteTo(ref output, _map_attrs_codec);
		if (EvolveCount != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(EvolveCount);
		}
		factors_.WriteTo(ref output, _repeated_factors_codec);
		if (CanUnlimitedEvolve)
		{
			output.WriteRawTag((byte)64);
			output.WriteBool(CanUnlimitedEvolve);
		}
		if (IsCopy)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsCopy);
		}
		if (skillUnlockInfo_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)SkillUnlockInfo);
		}
		lockFactors_.WriteTo(ref output, _repeated_lockFactors_codec);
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
		if (CardUid != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardUid);
		}
		if (CardConfId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(CardConfId);
		}
		if (GamerIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(GamerIndex);
		}
		if (SlotIndex != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SlotIndex);
		}
		num += attrs_.CalculateSize(_map_attrs_codec);
		if (EvolveCount != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(EvolveCount);
		}
		num += factors_.CalculateSize(_repeated_factors_codec);
		if (CanUnlimitedEvolve)
		{
			num += 2;
		}
		if (IsCopy)
		{
			num += 2;
		}
		if (skillUnlockInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SkillUnlockInfo);
		}
		num += lockFactors_.CalculateSize(_repeated_lockFactors_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PhantomBattleCardFighterInfoCtx other)
	{
		if (other == null)
		{
			return;
		}
		if (other.CardUid != 0)
		{
			CardUid = other.CardUid;
		}
		if (other.CardConfId != 0)
		{
			CardConfId = other.CardConfId;
		}
		if (other.GamerIndex != 0)
		{
			GamerIndex = other.GamerIndex;
		}
		if (other.SlotIndex != 0)
		{
			SlotIndex = other.SlotIndex;
		}
		attrs_.MergeFrom((IDictionary<int, int>)other.attrs_);
		if (other.EvolveCount != 0)
		{
			EvolveCount = other.EvolveCount;
		}
		factors_.Add((IEnumerable<int>)other.factors_);
		if (other.CanUnlimitedEvolve)
		{
			CanUnlimitedEvolve = other.CanUnlimitedEvolve;
		}
		if (other.IsCopy)
		{
			IsCopy = other.IsCopy;
		}
		if (other.skillUnlockInfo_ != null)
		{
			if (skillUnlockInfo_ == null)
			{
				SkillUnlockInfo = new PhantomBattleCardSkillUnlockInfo();
			}
			SkillUnlockInfo.MergeFrom(other.SkillUnlockInfo);
		}
		lockFactors_.Add((IEnumerable<int>)other.lockFactors_);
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
				CardUid = input.ReadInt32();
				break;
			case 16u:
				CardConfId = input.ReadInt32();
				break;
			case 24u:
				GamerIndex = input.ReadInt32();
				break;
			case 32u:
				SlotIndex = input.ReadInt32();
				break;
			case 42u:
				attrs_.AddEntriesFrom(ref input, _map_attrs_codec);
				break;
			case 48u:
				EvolveCount = input.ReadInt32();
				break;
			case 56u:
			case 58u:
				factors_.AddEntriesFrom(ref input, _repeated_factors_codec);
				break;
			case 64u:
				CanUnlimitedEvolve = input.ReadBool();
				break;
			case 72u:
				IsCopy = input.ReadBool();
				break;
			case 82u:
				if (skillUnlockInfo_ == null)
				{
					SkillUnlockInfo = new PhantomBattleCardSkillUnlockInfo();
				}
				input.ReadMessage((IMessage)(object)SkillUnlockInfo);
				break;
			case 88u:
			case 90u:
				lockFactors_.AddEntriesFrom(ref input, _repeated_lockFactors_codec);
				break;
			}
		}
	}
}
