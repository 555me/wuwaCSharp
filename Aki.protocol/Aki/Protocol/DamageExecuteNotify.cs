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

	public const int DamageIdFieldNumber = 235;

	private long damageId_;

	public const int AttackerEntityIdFieldNumber = 17;

	private long attackerEntityId_;

	public const int TargetEntityIdFieldNumber = 39;

	private long targetEntityId_;

	public const int DamageFieldNumber = 176;

	private int damage_;

	public const int PartIdFieldNumber = 46;

	private int partId_;

	public const int IsCritFieldNumber = 246;

	private bool isCrit_;

	public const int KilledTargetFieldNumber = 250;

	private bool killedTarget_;

	public const int ShieldCoverDamageFieldNumber = 93;

	private int shieldCoverDamage_;

	public const int SkillLevelFieldNumber = 2;

	private int skillLevel_;

	public const int DamageContextFieldNumber = 202;

	private DamageContext damageContext_;

	public const int ImmuneTypeFieldNumber = 110;

	private EDamageImmune immuneType_;

	public const int ElementTypeFieldNumber = 86;

	private int elementType_;

	public const int ChangeLifeFieldNumber = 195;

	private int changeLife_;

	public const int ChangeWeaknessFieldNumber = 158;

	private int changeWeakness_;

	public const int KillerEntityIdFieldNumber = 14;

	private long killerEntityId_;

	public const int ElementDamageFieldNumber = 227;

	private int elementDamage_;

	public const int ElementDamageAtkIdFieldNumber = 99;

	private EAttributeType elementDamageAtkId_;

	public const int DamageAtkIdFieldNumber = 43;

	private EAttributeType damageAtkId_;

	public const int IsExecuteKillAmplifyFieldNumber = 150;

	private bool isExecuteKillAmplify_;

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ElementDamage
	{
		get
		{
			return elementDamage_;
		}
		set
		{
			elementDamage_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EAttributeType ElementDamageAtkId
	{
		get
		{
			return elementDamageAtkId_;
		}
		set
		{
			elementDamageAtkId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EAttributeType DamageAtkId
	{
		get
		{
			return damageAtkId_;
		}
		set
		{
			damageAtkId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsExecuteKillAmplify
	{
		get
		{
			return isExecuteKillAmplify_;
		}
		set
		{
			isExecuteKillAmplify_ = value;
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
		elementDamage_ = other.elementDamage_;
		elementDamageAtkId_ = other.elementDamageAtkId_;
		damageAtkId_ = other.damageAtkId_;
		isExecuteKillAmplify_ = other.isExecuteKillAmplify_;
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
		if (ElementDamage != other.ElementDamage)
		{
			return false;
		}
		if (ElementDamageAtkId != other.ElementDamageAtkId)
		{
			return false;
		}
		if (DamageAtkId != other.DamageAtkId)
		{
			return false;
		}
		if (IsExecuteKillAmplify != other.IsExecuteKillAmplify)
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
		if (ElementDamage != 0)
		{
			num ^= ElementDamage.GetHashCode();
		}
		if (ElementDamageAtkId != EAttributeType.None)
		{
			num ^= ElementDamageAtkId.GetHashCode();
		}
		if (DamageAtkId != EAttributeType.None)
		{
			num ^= DamageAtkId.GetHashCode();
		}
		if (IsExecuteKillAmplify)
		{
			num ^= IsExecuteKillAmplify.GetHashCode();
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
		if (SkillLevel != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(SkillLevel);
		}
		if (KillerEntityId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(KillerEntityId);
		}
		if (AttackerEntityId != 0L)
		{
			output.WriteRawTag((byte)136, (byte)1);
			output.WriteInt64(AttackerEntityId);
		}
		if (TargetEntityId != 0L)
		{
			output.WriteRawTag((byte)184, (byte)2);
			output.WriteInt64(TargetEntityId);
		}
		if (DamageAtkId != EAttributeType.None)
		{
			output.WriteRawTag((byte)216, (byte)2);
			output.WriteEnum((int)DamageAtkId);
		}
		if (PartId != 0)
		{
			output.WriteRawTag((byte)240, (byte)2);
			output.WriteInt32(PartId);
		}
		if (ElementType != 0)
		{
			output.WriteRawTag((byte)176, (byte)5);
			output.WriteInt32(ElementType);
		}
		if (ShieldCoverDamage != 0)
		{
			output.WriteRawTag((byte)232, (byte)5);
			output.WriteInt32(ShieldCoverDamage);
		}
		if (ElementDamageAtkId != EAttributeType.None)
		{
			output.WriteRawTag((byte)152, (byte)6);
			output.WriteEnum((int)ElementDamageAtkId);
		}
		if (ImmuneType != EDamageImmune.Default)
		{
			output.WriteRawTag((byte)240, (byte)6);
			output.WriteEnum((int)ImmuneType);
		}
		if (IsExecuteKillAmplify)
		{
			output.WriteRawTag((byte)176, (byte)9);
			output.WriteBool(IsExecuteKillAmplify);
		}
		if (ChangeWeakness != 0)
		{
			output.WriteRawTag((byte)240, (byte)9);
			output.WriteInt32(ChangeWeakness);
		}
		if (Damage != 0)
		{
			output.WriteRawTag((byte)128, (byte)11);
			output.WriteInt32(Damage);
		}
		if (ChangeLife != 0)
		{
			output.WriteRawTag((byte)152, (byte)12);
			output.WriteInt32(ChangeLife);
		}
		if (damageContext_ != null)
		{
			output.WriteRawTag((byte)210, (byte)12);
			output.WriteMessage((IMessage)(object)DamageContext);
		}
		if (ElementDamage != 0)
		{
			output.WriteRawTag((byte)152, (byte)14);
			output.WriteInt32(ElementDamage);
		}
		if (DamageId != 0L)
		{
			output.WriteRawTag((byte)216, (byte)14);
			output.WriteInt64(DamageId);
		}
		if (IsCrit)
		{
			output.WriteRawTag((byte)176, (byte)15);
			output.WriteBool(IsCrit);
		}
		if (KilledTarget)
		{
			output.WriteRawTag((byte)208, (byte)15);
			output.WriteBool(KilledTarget);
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
			num += 2 + CodedOutputStream.ComputeInt64Size(DamageId);
		}
		if (AttackerEntityId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(AttackerEntityId);
		}
		if (TargetEntityId != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(TargetEntityId);
		}
		if (Damage != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(Damage);
		}
		if (PartId != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(PartId);
		}
		if (IsCrit)
		{
			num += 3;
		}
		if (KilledTarget)
		{
			num += 3;
		}
		if (ShieldCoverDamage != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ShieldCoverDamage);
		}
		if (SkillLevel != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(SkillLevel);
		}
		if (damageContext_ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize((IMessage)(object)DamageContext);
		}
		if (ImmuneType != EDamageImmune.Default)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)ImmuneType);
		}
		if (ElementType != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementType);
		}
		if (ChangeLife != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ChangeLife);
		}
		if (ChangeWeakness != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ChangeWeakness);
		}
		if (KillerEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KillerEntityId);
		}
		if (ElementDamage != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ElementDamage);
		}
		if (ElementDamageAtkId != EAttributeType.None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)ElementDamageAtkId);
		}
		if (DamageAtkId != EAttributeType.None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)DamageAtkId);
		}
		if (IsExecuteKillAmplify)
		{
			num += 3;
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
		if (other.ElementDamage != 0)
		{
			ElementDamage = other.ElementDamage;
		}
		if (other.ElementDamageAtkId != EAttributeType.None)
		{
			ElementDamageAtkId = other.ElementDamageAtkId;
		}
		if (other.DamageAtkId != EAttributeType.None)
		{
			DamageAtkId = other.DamageAtkId;
		}
		if (other.IsExecuteKillAmplify)
		{
			IsExecuteKillAmplify = other.IsExecuteKillAmplify;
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
			case 16u:
				SkillLevel = input.ReadInt32();
				break;
			case 112u:
				KillerEntityId = input.ReadInt64();
				break;
			case 136u:
				AttackerEntityId = input.ReadInt64();
				break;
			case 312u:
				TargetEntityId = input.ReadInt64();
				break;
			case 344u:
				DamageAtkId = (EAttributeType)input.ReadEnum();
				break;
			case 368u:
				PartId = input.ReadInt32();
				break;
			case 688u:
				ElementType = input.ReadInt32();
				break;
			case 744u:
				ShieldCoverDamage = input.ReadInt32();
				break;
			case 792u:
				ElementDamageAtkId = (EAttributeType)input.ReadEnum();
				break;
			case 880u:
				ImmuneType = (EDamageImmune)input.ReadEnum();
				break;
			case 1200u:
				IsExecuteKillAmplify = input.ReadBool();
				break;
			case 1264u:
				ChangeWeakness = input.ReadInt32();
				break;
			case 1408u:
				Damage = input.ReadInt32();
				break;
			case 1560u:
				ChangeLife = input.ReadInt32();
				break;
			case 1618u:
				if (damageContext_ == null)
				{
					DamageContext = new DamageContext();
				}
				input.ReadMessage((IMessage)(object)DamageContext);
				break;
			case 1816u:
				ElementDamage = input.ReadInt32();
				break;
			case 1880u:
				DamageId = input.ReadInt64();
				break;
			case 1968u:
				IsCrit = input.ReadBool();
				break;
			case 2000u:
				KilledTarget = input.ReadBool();
				break;
			}
		}
	}
}
