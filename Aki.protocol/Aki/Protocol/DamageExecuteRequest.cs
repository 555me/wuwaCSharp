using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DamageExecuteRequest)]
public sealed class DamageExecuteRequest : IMessage<DamageExecuteRequest>, IMessage, IEquatable<DamageExecuteRequest>, IDeepCloneable<DamageExecuteRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DamageIdFieldNumber = 11;

	private long damageId_;

	public const int SkillLevelFieldNumber = 10;

	private int skillLevel_;

	public const int AttackerEntityIdFieldNumber = 3;

	private long attackerEntityId_;

	public const int TargetEntityIdFieldNumber = 5;

	private long targetEntityId_;

	public const int IsAddEnergyFieldNumber = 12;

	private bool isAddEnergy_;

	public const int IsCounterAttackFieldNumber = 9;

	private bool isCounterAttack_;

	public const int ForceCriticalFieldNumber = 13;

	private bool forceCritical_;

	public const int IsBlockedFieldNumber = 6;

	private bool isBlocked_;

	public const int PartIdFieldNumber = 4;

	private int partId_;

	public const int CounterSkillMessageIdFieldNumber = 2;

	private long counterSkillMessageId_;

	public const int DamageContextFieldNumber = 8;

	private DamageContext damageContext_;

	public const int RandomSeedFieldNumber = 7;

	private int randomSeed_;

	public const int IsBreakWeaknessFieldNumber = 1;

	private bool isBreakWeakness_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DamageId
	{
		get
		{
			return damageId_;
		}
		set
		{
			damageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int SkillLevel
	{
		get
		{
			return skillLevel_;
		}
		set
		{
			skillLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AttackerEntityId
	{
		get
		{
			return attackerEntityId_;
		}
		set
		{
			attackerEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long TargetEntityId
	{
		get
		{
			return targetEntityId_;
		}
		set
		{
			targetEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsAddEnergy
	{
		get
		{
			return isAddEnergy_;
		}
		set
		{
			isAddEnergy_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsCounterAttack
	{
		get
		{
			return isCounterAttack_;
		}
		set
		{
			isCounterAttack_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ForceCritical
	{
		get
		{
			return forceCritical_;
		}
		set
		{
			forceCritical_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsBlocked
	{
		get
		{
			return isBlocked_;
		}
		set
		{
			isBlocked_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PartId
	{
		get
		{
			return partId_;
		}
		set
		{
			partId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long CounterSkillMessageId
	{
		get
		{
			return counterSkillMessageId_;
		}
		set
		{
			counterSkillMessageId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageContext DamageContext
	{
		get
		{
			return damageContext_;
		}
		set
		{
			damageContext_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int RandomSeed
	{
		get
		{
			return randomSeed_;
		}
		set
		{
			randomSeed_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsBreakWeakness
	{
		get
		{
			return isBreakWeakness_;
		}
		set
		{
			isBreakWeakness_ = value;
		}
	}

	public static DamageExecuteRequest Create()
	{
		return new DamageExecuteRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageExecuteRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageExecuteRequest(DamageExecuteRequest other)
		: this()
	{
		damageId_ = other.damageId_;
		skillLevel_ = other.skillLevel_;
		attackerEntityId_ = other.attackerEntityId_;
		targetEntityId_ = other.targetEntityId_;
		isAddEnergy_ = other.isAddEnergy_;
		isCounterAttack_ = other.isCounterAttack_;
		forceCritical_ = other.forceCritical_;
		isBlocked_ = other.isBlocked_;
		partId_ = other.partId_;
		counterSkillMessageId_ = other.counterSkillMessageId_;
		damageContext_ = ((other.damageContext_ != null) ? other.damageContext_.Clone() : null);
		randomSeed_ = other.randomSeed_;
		isBreakWeakness_ = other.isBreakWeakness_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageExecuteRequest Clone()
	{
		return new DamageExecuteRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DamageExecuteRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DamageExecuteRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (DamageId != other.DamageId)
		{
			return false;
		}
		if (SkillLevel != other.SkillLevel)
		{
			return false;
		}
		if (AttackerEntityId != other.AttackerEntityId)
		{
			return false;
		}
		if (TargetEntityId != other.TargetEntityId)
		{
			return false;
		}
		if (IsAddEnergy != other.IsAddEnergy)
		{
			return false;
		}
		if (IsCounterAttack != other.IsCounterAttack)
		{
			return false;
		}
		if (ForceCritical != other.ForceCritical)
		{
			return false;
		}
		if (IsBlocked != other.IsBlocked)
		{
			return false;
		}
		if (PartId != other.PartId)
		{
			return false;
		}
		if (CounterSkillMessageId != other.CounterSkillMessageId)
		{
			return false;
		}
		if (!object.Equals(DamageContext, other.DamageContext))
		{
			return false;
		}
		if (RandomSeed != other.RandomSeed)
		{
			return false;
		}
		if (IsBreakWeakness != other.IsBreakWeakness)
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
		if (DamageId != 0L)
		{
			num ^= DamageId.GetHashCode();
		}
		if (SkillLevel != 0)
		{
			num ^= SkillLevel.GetHashCode();
		}
		if (AttackerEntityId != 0L)
		{
			num ^= AttackerEntityId.GetHashCode();
		}
		if (TargetEntityId != 0L)
		{
			num ^= TargetEntityId.GetHashCode();
		}
		if (IsAddEnergy)
		{
			num ^= IsAddEnergy.GetHashCode();
		}
		if (IsCounterAttack)
		{
			num ^= IsCounterAttack.GetHashCode();
		}
		if (ForceCritical)
		{
			num ^= ForceCritical.GetHashCode();
		}
		if (IsBlocked)
		{
			num ^= IsBlocked.GetHashCode();
		}
		if (PartId != 0)
		{
			num ^= PartId.GetHashCode();
		}
		if (CounterSkillMessageId != 0L)
		{
			num ^= CounterSkillMessageId.GetHashCode();
		}
		if (damageContext_ != null)
		{
			num ^= DamageContext.GetHashCode();
		}
		if (RandomSeed != 0)
		{
			num ^= RandomSeed.GetHashCode();
		}
		if (IsBreakWeakness)
		{
			num ^= IsBreakWeakness.GetHashCode();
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
		if (IsBreakWeakness)
		{
			output.WriteRawTag((byte)8);
			output.WriteBool(IsBreakWeakness);
		}
		if (CounterSkillMessageId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(CounterSkillMessageId);
		}
		if (AttackerEntityId != 0L)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt64(AttackerEntityId);
		}
		if (PartId != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(PartId);
		}
		if (TargetEntityId != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(TargetEntityId);
		}
		if (IsBlocked)
		{
			output.WriteRawTag((byte)48);
			output.WriteBool(IsBlocked);
		}
		if (RandomSeed != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(RandomSeed);
		}
		if (damageContext_ != null)
		{
			output.WriteRawTag((byte)66);
			output.WriteMessage((IMessage)(object)DamageContext);
		}
		if (IsCounterAttack)
		{
			output.WriteRawTag((byte)72);
			output.WriteBool(IsCounterAttack);
		}
		if (SkillLevel != 0)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt32(SkillLevel);
		}
		if (DamageId != 0L)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt64(DamageId);
		}
		if (IsAddEnergy)
		{
			output.WriteRawTag((byte)96);
			output.WriteBool(IsAddEnergy);
		}
		if (ForceCritical)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(ForceCritical);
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
		if (DamageId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DamageId);
		}
		if (SkillLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillLevel);
		}
		if (AttackerEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AttackerEntityId);
		}
		if (TargetEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetEntityId);
		}
		if (IsAddEnergy)
		{
			num += 2;
		}
		if (IsCounterAttack)
		{
			num += 2;
		}
		if (ForceCritical)
		{
			num += 2;
		}
		if (IsBlocked)
		{
			num += 2;
		}
		if (PartId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PartId);
		}
		if (CounterSkillMessageId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(CounterSkillMessageId);
		}
		if (damageContext_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DamageContext);
		}
		if (RandomSeed != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(RandomSeed);
		}
		if (IsBreakWeakness)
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
	public void MergeFrom(DamageExecuteRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.DamageId != 0L)
		{
			DamageId = other.DamageId;
		}
		if (other.SkillLevel != 0)
		{
			SkillLevel = other.SkillLevel;
		}
		if (other.AttackerEntityId != 0L)
		{
			AttackerEntityId = other.AttackerEntityId;
		}
		if (other.TargetEntityId != 0L)
		{
			TargetEntityId = other.TargetEntityId;
		}
		if (other.IsAddEnergy)
		{
			IsAddEnergy = other.IsAddEnergy;
		}
		if (other.IsCounterAttack)
		{
			IsCounterAttack = other.IsCounterAttack;
		}
		if (other.ForceCritical)
		{
			ForceCritical = other.ForceCritical;
		}
		if (other.IsBlocked)
		{
			IsBlocked = other.IsBlocked;
		}
		if (other.PartId != 0)
		{
			PartId = other.PartId;
		}
		if (other.CounterSkillMessageId != 0L)
		{
			CounterSkillMessageId = other.CounterSkillMessageId;
		}
		if (other.damageContext_ != null)
		{
			if (damageContext_ == null)
			{
				DamageContext = new DamageContext();
			}
			DamageContext.MergeFrom(other.DamageContext);
		}
		if (other.RandomSeed != 0)
		{
			RandomSeed = other.RandomSeed;
		}
		if (other.IsBreakWeakness)
		{
			IsBreakWeakness = other.IsBreakWeakness;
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
				IsBreakWeakness = input.ReadBool();
				break;
			case 16u:
				CounterSkillMessageId = input.ReadInt64();
				break;
			case 24u:
				AttackerEntityId = input.ReadInt64();
				break;
			case 32u:
				PartId = input.ReadInt32();
				break;
			case 40u:
				TargetEntityId = input.ReadInt64();
				break;
			case 48u:
				IsBlocked = input.ReadBool();
				break;
			case 56u:
				RandomSeed = input.ReadInt32();
				break;
			case 66u:
				if (damageContext_ == null)
				{
					DamageContext = new DamageContext();
				}
				input.ReadMessage((IMessage)(object)DamageContext);
				break;
			case 72u:
				IsCounterAttack = input.ReadBool();
				break;
			case 80u:
				SkillLevel = input.ReadInt32();
				break;
			case 88u:
				DamageId = input.ReadInt64();
				break;
			case 96u:
				IsAddEnergy = input.ReadBool();
				break;
			case 104u:
				ForceCritical = input.ReadBool();
				break;
			}
		}
	}
}
