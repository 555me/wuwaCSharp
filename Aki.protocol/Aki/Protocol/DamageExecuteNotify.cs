using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.DamageExecuteNotify)]
public sealed class DamageExecuteNotify : IMessage<DamageExecuteNotify>, IMessage, IEquatable<DamageExecuteNotify>, IDeepCloneable<DamageExecuteNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DamageIdFieldNumber = 12;

	private long damageId_;

	public const int AttackerEntityIdFieldNumber = 10;

	private long attackerEntityId_;

	public const int TargetEntityIdFieldNumber = 2;

	private long targetEntityId_;

	public const int DamageFieldNumber = 7;

	private int damage_;

	public const int PartIdFieldNumber = 11;

	private int partId_;

	public const int IsCritFieldNumber = 3;

	private bool isCrit_;

	public const int KilledTargetFieldNumber = 14;

	private bool killedTarget_;

	public const int ShieldCoverDamageFieldNumber = 6;

	private int shieldCoverDamage_;

	public const int SkillLevelFieldNumber = 13;

	private int skillLevel_;

	public const int DamageContextFieldNumber = 5;

	private DamageContext damageContext_;

	public const int ImmuneTypeFieldNumber = 15;

	private EDamageImmune immuneType_;

	public const int ElementTypeFieldNumber = 4;

	private int elementType_;

	public const int ChangeLifeFieldNumber = 1;

	private int changeLife_;

	public const int ChangeWeaknessFieldNumber = 9;

	private int changeWeakness_;

	public const int KillerEntityIdFieldNumber = 8;

	private long killerEntityId_;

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
	public int Damage
	{
		get
		{
			return damage_;
		}
		set
		{
			damage_ = value;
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
	public bool IsCrit
	{
		get
		{
			return isCrit_;
		}
		set
		{
			isCrit_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool KilledTarget
	{
		get
		{
			return killedTarget_;
		}
		set
		{
			killedTarget_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ShieldCoverDamage
	{
		get
		{
			return shieldCoverDamage_;
		}
		set
		{
			shieldCoverDamage_ = value;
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
	public EDamageImmune ImmuneType
	{
		get
		{
			return immuneType_;
		}
		set
		{
			immuneType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ElementType
	{
		get
		{
			return elementType_;
		}
		set
		{
			elementType_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChangeLife
	{
		get
		{
			return changeLife_;
		}
		set
		{
			changeLife_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ChangeWeakness
	{
		get
		{
			return changeWeakness_;
		}
		set
		{
			changeWeakness_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long KillerEntityId
	{
		get
		{
			return killerEntityId_;
		}
		set
		{
			killerEntityId_ = value;
		}
	}

	public static DamageExecuteNotify Create()
	{
		return new DamageExecuteNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageExecuteNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageExecuteNotify(DamageExecuteNotify other)
		: this()
	{
		damageId_ = other.damageId_;
		attackerEntityId_ = other.attackerEntityId_;
		targetEntityId_ = other.targetEntityId_;
		damage_ = other.damage_;
		partId_ = other.partId_;
		isCrit_ = other.isCrit_;
		killedTarget_ = other.killedTarget_;
		shieldCoverDamage_ = other.shieldCoverDamage_;
		skillLevel_ = other.skillLevel_;
		damageContext_ = ((other.damageContext_ != null) ? other.damageContext_.Clone() : null);
		immuneType_ = other.immuneType_;
		elementType_ = other.elementType_;
		changeLife_ = other.changeLife_;
		changeWeakness_ = other.changeWeakness_;
		killerEntityId_ = other.killerEntityId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageExecuteNotify Clone()
	{
		return new DamageExecuteNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DamageExecuteNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DamageExecuteNotify other)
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
		if (AttackerEntityId != other.AttackerEntityId)
		{
			return false;
		}
		if (TargetEntityId != other.TargetEntityId)
		{
			return false;
		}
		if (Damage != other.Damage)
		{
			return false;
		}
		if (PartId != other.PartId)
		{
			return false;
		}
		if (IsCrit != other.IsCrit)
		{
			return false;
		}
		if (KilledTarget != other.KilledTarget)
		{
			return false;
		}
		if (ShieldCoverDamage != other.ShieldCoverDamage)
		{
			return false;
		}
		if (SkillLevel != other.SkillLevel)
		{
			return false;
		}
		if (!object.Equals(DamageContext, other.DamageContext))
		{
			return false;
		}
		if (ImmuneType != other.ImmuneType)
		{
			return false;
		}
		if (ElementType != other.ElementType)
		{
			return false;
		}
		if (ChangeLife != other.ChangeLife)
		{
			return false;
		}
		if (ChangeWeakness != other.ChangeWeakness)
		{
			return false;
		}
		if (KillerEntityId != other.KillerEntityId)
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
		if (AttackerEntityId != 0L)
		{
			num ^= AttackerEntityId.GetHashCode();
		}
		if (TargetEntityId != 0L)
		{
			num ^= TargetEntityId.GetHashCode();
		}
		if (Damage != 0)
		{
			num ^= Damage.GetHashCode();
		}
		if (PartId != 0)
		{
			num ^= PartId.GetHashCode();
		}
		if (IsCrit)
		{
			num ^= IsCrit.GetHashCode();
		}
		if (KilledTarget)
		{
			num ^= KilledTarget.GetHashCode();
		}
		if (ShieldCoverDamage != 0)
		{
			num ^= ShieldCoverDamage.GetHashCode();
		}
		if (SkillLevel != 0)
		{
			num ^= SkillLevel.GetHashCode();
		}
		if (damageContext_ != null)
		{
			num ^= DamageContext.GetHashCode();
		}
		if (ImmuneType != EDamageImmune.Default)
		{
			num ^= ImmuneType.GetHashCode();
		}
		if (ElementType != 0)
		{
			num ^= ElementType.GetHashCode();
		}
		if (ChangeLife != 0)
		{
			num ^= ChangeLife.GetHashCode();
		}
		if (ChangeWeakness != 0)
		{
			num ^= ChangeWeakness.GetHashCode();
		}
		if (KillerEntityId != 0L)
		{
			num ^= KillerEntityId.GetHashCode();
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
		if (ChangeLife != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(ChangeLife);
		}
		if (TargetEntityId != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(TargetEntityId);
		}
		if (IsCrit)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsCrit);
		}
		if (ElementType != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteInt32(ElementType);
		}
		if (damageContext_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)DamageContext);
		}
		if (ShieldCoverDamage != 0)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt32(ShieldCoverDamage);
		}
		if (Damage != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(Damage);
		}
		if (KillerEntityId != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt64(KillerEntityId);
		}
		if (ChangeWeakness != 0)
		{
			output.WriteRawTag((byte)72);
			output.WriteInt32(ChangeWeakness);
		}
		if (AttackerEntityId != 0L)
		{
			output.WriteRawTag((byte)80);
			output.WriteInt64(AttackerEntityId);
		}
		if (PartId != 0)
		{
			output.WriteRawTag((byte)88);
			output.WriteInt32(PartId);
		}
		if (DamageId != 0L)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt64(DamageId);
		}
		if (SkillLevel != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(SkillLevel);
		}
		if (KilledTarget)
		{
			output.WriteRawTag((byte)112);
			output.WriteBool(KilledTarget);
		}
		if (ImmuneType != EDamageImmune.Default)
		{
			output.WriteRawTag((byte)120);
			output.WriteEnum((int)ImmuneType);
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
		if (AttackerEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AttackerEntityId);
		}
		if (TargetEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(TargetEntityId);
		}
		if (Damage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Damage);
		}
		if (PartId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PartId);
		}
		if (IsCrit)
		{
			num += 2;
		}
		if (KilledTarget)
		{
			num += 2;
		}
		if (ShieldCoverDamage != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ShieldCoverDamage);
		}
		if (SkillLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillLevel);
		}
		if (damageContext_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DamageContext);
		}
		if (ImmuneType != EDamageImmune.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)ImmuneType);
		}
		if (ElementType != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ElementType);
		}
		if (ChangeLife != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChangeLife);
		}
		if (ChangeWeakness != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ChangeWeakness);
		}
		if (KillerEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KillerEntityId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DamageExecuteNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.DamageId != 0L)
		{
			DamageId = other.DamageId;
		}
		if (other.AttackerEntityId != 0L)
		{
			AttackerEntityId = other.AttackerEntityId;
		}
		if (other.TargetEntityId != 0L)
		{
			TargetEntityId = other.TargetEntityId;
		}
		if (other.Damage != 0)
		{
			Damage = other.Damage;
		}
		if (other.PartId != 0)
		{
			PartId = other.PartId;
		}
		if (other.IsCrit)
		{
			IsCrit = other.IsCrit;
		}
		if (other.KilledTarget)
		{
			KilledTarget = other.KilledTarget;
		}
		if (other.ShieldCoverDamage != 0)
		{
			ShieldCoverDamage = other.ShieldCoverDamage;
		}
		if (other.SkillLevel != 0)
		{
			SkillLevel = other.SkillLevel;
		}
		if (other.damageContext_ != null)
		{
			if (damageContext_ == null)
			{
				DamageContext = new DamageContext();
			}
			DamageContext.MergeFrom(other.DamageContext);
		}
		if (other.ImmuneType != EDamageImmune.Default)
		{
			ImmuneType = other.ImmuneType;
		}
		if (other.ElementType != 0)
		{
			ElementType = other.ElementType;
		}
		if (other.ChangeLife != 0)
		{
			ChangeLife = other.ChangeLife;
		}
		if (other.ChangeWeakness != 0)
		{
			ChangeWeakness = other.ChangeWeakness;
		}
		if (other.KillerEntityId != 0L)
		{
			KillerEntityId = other.KillerEntityId;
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
				ChangeLife = input.ReadInt32();
				break;
			case 16u:
				TargetEntityId = input.ReadInt64();
				break;
			case 24u:
				IsCrit = input.ReadBool();
				break;
			case 32u:
				ElementType = input.ReadInt32();
				break;
			case 42u:
				if (damageContext_ == null)
				{
					DamageContext = new DamageContext();
				}
				input.ReadMessage((IMessage)(object)DamageContext);
				break;
			case 48u:
				ShieldCoverDamage = input.ReadInt32();
				break;
			case 56u:
				Damage = input.ReadInt32();
				break;
			case 64u:
				KillerEntityId = input.ReadInt64();
				break;
			case 72u:
				ChangeWeakness = input.ReadInt32();
				break;
			case 80u:
				AttackerEntityId = input.ReadInt64();
				break;
			case 88u:
				PartId = input.ReadInt32();
				break;
			case 96u:
				DamageId = input.ReadInt64();
				break;
			case 104u:
				SkillLevel = input.ReadInt32();
				break;
			case 112u:
				KilledTarget = input.ReadBool();
				break;
			case 120u:
				ImmuneType = (EDamageImmune)input.ReadEnum();
				break;
			}
		}
	}
}
