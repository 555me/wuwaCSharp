using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol.Debug;

public sealed class DamageCalculationDetails : IMessage<DamageCalculationDetails>, IMessage, IEquatable<DamageCalculationDetails>, IDeepCloneable<DamageCalculationDetails>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int ABaseAttackValueFieldNumber = 1;

	private long aBaseAttackValue_;

	public const int VEffectiveDefenseFieldNumber = 2;

	private float vEffectiveDefense_;

	public const int ADamageFactorFieldNumber = 3;

	private float aDamageFactor_;

	public const int ADamageBonusRateFieldNumber = 4;

	private float aDamageBonusRate_;

	public const int ACritChanceFieldNumber = 5;

	private long aCritChance_;

	public const int AWeaknessMasteryCoefficientFieldNumber = 6;

	private float aWeaknessMasteryCoefficient_;

	public const int VMonsterTypeRateFieldNumber = 7;

	private float vMonsterTypeRate_;

	public const int ARateFieldNumber = 8;

	private float aRate_;

	public const int VDefFactorFieldNumber = 9;

	private float vDefFactor_;

	public const int VResistanceFactorFieldNumber = 10;

	private float vResistanceFactor_;

	public const int VbDamageReduceFieldNumber = 11;

	private float vbDamageReduce_;

	public const int VbElementReduceFieldNumber = 12;

	private float vbElementReduce_;

	public const int AEnergyChangeFieldNumber = 13;

	private long aEnergyChange_;

	public const int WeaknessLvValueFieldNumber = 14;

	private float weaknessLvValue_;

	public const int VWeaknessBuffStackFieldNumber = 15;

	private int vWeaknessBuffStack_;

	public const int HitDamageBonusRateFieldNumber = 16;

	private float hitDamageBonusRate_;

	public const int WeakDamageBonusRateFieldNumber = 17;

	private float weakDamageBonusRate_;

	public const int ExceptedDamageValueFieldNumber = 18;

	private float exceptedDamageValue_;

	public const int DarkTideAttackValueFieldNumber = 19;

	private float darkTideAttackValue_;

	public const int ADamageBonusRate2FieldNumber = 20;

	private float aDamageBonusRate2_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ABaseAttackValue
	{
		get
		{
			return aBaseAttackValue_;
		}
		set
		{
			aBaseAttackValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float VEffectiveDefense
	{
		get
		{
			return vEffectiveDefense_;
		}
		set
		{
			vEffectiveDefense_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ADamageFactor
	{
		get
		{
			return aDamageFactor_;
		}
		set
		{
			aDamageFactor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ADamageBonusRate
	{
		get
		{
			return aDamageBonusRate_;
		}
		set
		{
			aDamageBonusRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long ACritChance
	{
		get
		{
			return aCritChance_;
		}
		set
		{
			aCritChance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float AWeaknessMasteryCoefficient
	{
		get
		{
			return aWeaknessMasteryCoefficient_;
		}
		set
		{
			aWeaknessMasteryCoefficient_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float VMonsterTypeRate
	{
		get
		{
			return vMonsterTypeRate_;
		}
		set
		{
			vMonsterTypeRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ARate
	{
		get
		{
			return aRate_;
		}
		set
		{
			aRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float VDefFactor
	{
		get
		{
			return vDefFactor_;
		}
		set
		{
			vDefFactor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float VResistanceFactor
	{
		get
		{
			return vResistanceFactor_;
		}
		set
		{
			vResistanceFactor_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float VbDamageReduce
	{
		get
		{
			return vbDamageReduce_;
		}
		set
		{
			vbDamageReduce_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float VbElementReduce
	{
		get
		{
			return vbElementReduce_;
		}
		set
		{
			vbElementReduce_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long AEnergyChange
	{
		get
		{
			return aEnergyChange_;
		}
		set
		{
			aEnergyChange_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float WeaknessLvValue
	{
		get
		{
			return weaknessLvValue_;
		}
		set
		{
			weaknessLvValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int VWeaknessBuffStack
	{
		get
		{
			return vWeaknessBuffStack_;
		}
		set
		{
			vWeaknessBuffStack_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float HitDamageBonusRate
	{
		get
		{
			return hitDamageBonusRate_;
		}
		set
		{
			hitDamageBonusRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float WeakDamageBonusRate
	{
		get
		{
			return weakDamageBonusRate_;
		}
		set
		{
			weakDamageBonusRate_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ExceptedDamageValue
	{
		get
		{
			return exceptedDamageValue_;
		}
		set
		{
			exceptedDamageValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float DarkTideAttackValue
	{
		get
		{
			return darkTideAttackValue_;
		}
		set
		{
			darkTideAttackValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float ADamageBonusRate2
	{
		get
		{
			return aDamageBonusRate2_;
		}
		set
		{
			aDamageBonusRate2_ = value;
		}
	}

	public static DamageCalculationDetails Create()
	{
		return new DamageCalculationDetails();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageCalculationDetails()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageCalculationDetails(DamageCalculationDetails other)
		: this()
	{
		aBaseAttackValue_ = other.aBaseAttackValue_;
		vEffectiveDefense_ = other.vEffectiveDefense_;
		aDamageFactor_ = other.aDamageFactor_;
		aDamageBonusRate_ = other.aDamageBonusRate_;
		aCritChance_ = other.aCritChance_;
		aWeaknessMasteryCoefficient_ = other.aWeaknessMasteryCoefficient_;
		vMonsterTypeRate_ = other.vMonsterTypeRate_;
		aRate_ = other.aRate_;
		vDefFactor_ = other.vDefFactor_;
		vResistanceFactor_ = other.vResistanceFactor_;
		vbDamageReduce_ = other.vbDamageReduce_;
		vbElementReduce_ = other.vbElementReduce_;
		aEnergyChange_ = other.aEnergyChange_;
		weaknessLvValue_ = other.weaknessLvValue_;
		vWeaknessBuffStack_ = other.vWeaknessBuffStack_;
		hitDamageBonusRate_ = other.hitDamageBonusRate_;
		weakDamageBonusRate_ = other.weakDamageBonusRate_;
		exceptedDamageValue_ = other.exceptedDamageValue_;
		darkTideAttackValue_ = other.darkTideAttackValue_;
		aDamageBonusRate2_ = other.aDamageBonusRate2_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DamageCalculationDetails Clone()
	{
		return new DamageCalculationDetails(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as DamageCalculationDetails);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DamageCalculationDetails other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (ABaseAttackValue != other.ABaseAttackValue)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(VEffectiveDefense, other.VEffectiveDefense))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ADamageFactor, other.ADamageFactor))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ADamageBonusRate, other.ADamageBonusRate))
		{
			return false;
		}
		if (ACritChance != other.ACritChance)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AWeaknessMasteryCoefficient, other.AWeaknessMasteryCoefficient))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(VMonsterTypeRate, other.VMonsterTypeRate))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ARate, other.ARate))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(VDefFactor, other.VDefFactor))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(VResistanceFactor, other.VResistanceFactor))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(VbDamageReduce, other.VbDamageReduce))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(VbElementReduce, other.VbElementReduce))
		{
			return false;
		}
		if (AEnergyChange != other.AEnergyChange)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(WeaknessLvValue, other.WeaknessLvValue))
		{
			return false;
		}
		if (VWeaknessBuffStack != other.VWeaknessBuffStack)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(HitDamageBonusRate, other.HitDamageBonusRate))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(WeakDamageBonusRate, other.WeakDamageBonusRate))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ExceptedDamageValue, other.ExceptedDamageValue))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DarkTideAttackValue, other.DarkTideAttackValue))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(ADamageBonusRate2, other.ADamageBonusRate2))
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
		if (ABaseAttackValue != 0L)
		{
			num ^= ABaseAttackValue.GetHashCode();
		}
		if (VEffectiveDefense != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(VEffectiveDefense);
		}
		if (ADamageFactor != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ADamageFactor);
		}
		if (ADamageBonusRate != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ADamageBonusRate);
		}
		if (ACritChance != 0L)
		{
			num ^= ACritChance.GetHashCode();
		}
		if (AWeaknessMasteryCoefficient != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AWeaknessMasteryCoefficient);
		}
		if (VMonsterTypeRate != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(VMonsterTypeRate);
		}
		if (ARate != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ARate);
		}
		if (VDefFactor != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(VDefFactor);
		}
		if (VResistanceFactor != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(VResistanceFactor);
		}
		if (VbDamageReduce != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(VbDamageReduce);
		}
		if (VbElementReduce != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(VbElementReduce);
		}
		if (AEnergyChange != 0L)
		{
			num ^= AEnergyChange.GetHashCode();
		}
		if (WeaknessLvValue != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(WeaknessLvValue);
		}
		if (VWeaknessBuffStack != 0)
		{
			num ^= VWeaknessBuffStack.GetHashCode();
		}
		if (HitDamageBonusRate != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(HitDamageBonusRate);
		}
		if (WeakDamageBonusRate != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(WeakDamageBonusRate);
		}
		if (ExceptedDamageValue != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ExceptedDamageValue);
		}
		if (DarkTideAttackValue != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DarkTideAttackValue);
		}
		if (ADamageBonusRate2 != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(ADamageBonusRate2);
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
		if (ABaseAttackValue != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(ABaseAttackValue);
		}
		if (VEffectiveDefense != 0f)
		{
			output.WriteRawTag((byte)21);
			output.WriteFloat(VEffectiveDefense);
		}
		if (ADamageFactor != 0f)
		{
			output.WriteRawTag((byte)29);
			output.WriteFloat(ADamageFactor);
		}
		if (ADamageBonusRate != 0f)
		{
			output.WriteRawTag((byte)37);
			output.WriteFloat(ADamageBonusRate);
		}
		if (ACritChance != 0L)
		{
			output.WriteRawTag((byte)40);
			output.WriteInt64(ACritChance);
		}
		if (AWeaknessMasteryCoefficient != 0f)
		{
			output.WriteRawTag((byte)53);
			output.WriteFloat(AWeaknessMasteryCoefficient);
		}
		if (VMonsterTypeRate != 0f)
		{
			output.WriteRawTag((byte)61);
			output.WriteFloat(VMonsterTypeRate);
		}
		if (ARate != 0f)
		{
			output.WriteRawTag((byte)69);
			output.WriteFloat(ARate);
		}
		if (VDefFactor != 0f)
		{
			output.WriteRawTag((byte)77);
			output.WriteFloat(VDefFactor);
		}
		if (VResistanceFactor != 0f)
		{
			output.WriteRawTag((byte)85);
			output.WriteFloat(VResistanceFactor);
		}
		if (VbDamageReduce != 0f)
		{
			output.WriteRawTag((byte)93);
			output.WriteFloat(VbDamageReduce);
		}
		if (VbElementReduce != 0f)
		{
			output.WriteRawTag((byte)101);
			output.WriteFloat(VbElementReduce);
		}
		if (AEnergyChange != 0L)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt64(AEnergyChange);
		}
		if (WeaknessLvValue != 0f)
		{
			output.WriteRawTag((byte)117);
			output.WriteFloat(WeaknessLvValue);
		}
		if (VWeaknessBuffStack != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(VWeaknessBuffStack);
		}
		if (HitDamageBonusRate != 0f)
		{
			output.WriteRawTag((byte)133, (byte)1);
			output.WriteFloat(HitDamageBonusRate);
		}
		if (WeakDamageBonusRate != 0f)
		{
			output.WriteRawTag((byte)141, (byte)1);
			output.WriteFloat(WeakDamageBonusRate);
		}
		if (ExceptedDamageValue != 0f)
		{
			output.WriteRawTag((byte)149, (byte)1);
			output.WriteFloat(ExceptedDamageValue);
		}
		if (DarkTideAttackValue != 0f)
		{
			output.WriteRawTag((byte)157, (byte)1);
			output.WriteFloat(DarkTideAttackValue);
		}
		if (ADamageBonusRate2 != 0f)
		{
			output.WriteRawTag((byte)165, (byte)1);
			output.WriteFloat(ADamageBonusRate2);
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
		if (ABaseAttackValue != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ABaseAttackValue);
		}
		if (VEffectiveDefense != 0f)
		{
			num += 5;
		}
		if (ADamageFactor != 0f)
		{
			num += 5;
		}
		if (ADamageBonusRate != 0f)
		{
			num += 5;
		}
		if (ACritChance != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(ACritChance);
		}
		if (AWeaknessMasteryCoefficient != 0f)
		{
			num += 5;
		}
		if (VMonsterTypeRate != 0f)
		{
			num += 5;
		}
		if (ARate != 0f)
		{
			num += 5;
		}
		if (VDefFactor != 0f)
		{
			num += 5;
		}
		if (VResistanceFactor != 0f)
		{
			num += 5;
		}
		if (VbDamageReduce != 0f)
		{
			num += 5;
		}
		if (VbElementReduce != 0f)
		{
			num += 5;
		}
		if (AEnergyChange != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(AEnergyChange);
		}
		if (WeaknessLvValue != 0f)
		{
			num += 5;
		}
		if (VWeaknessBuffStack != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(VWeaknessBuffStack);
		}
		if (HitDamageBonusRate != 0f)
		{
			num += 6;
		}
		if (WeakDamageBonusRate != 0f)
		{
			num += 6;
		}
		if (ExceptedDamageValue != 0f)
		{
			num += 6;
		}
		if (DarkTideAttackValue != 0f)
		{
			num += 6;
		}
		if (ADamageBonusRate2 != 0f)
		{
			num += 6;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DamageCalculationDetails other)
	{
		if (other != null)
		{
			if (other.ABaseAttackValue != 0L)
			{
				ABaseAttackValue = other.ABaseAttackValue;
			}
			if (other.VEffectiveDefense != 0f)
			{
				VEffectiveDefense = other.VEffectiveDefense;
			}
			if (other.ADamageFactor != 0f)
			{
				ADamageFactor = other.ADamageFactor;
			}
			if (other.ADamageBonusRate != 0f)
			{
				ADamageBonusRate = other.ADamageBonusRate;
			}
			if (other.ACritChance != 0L)
			{
				ACritChance = other.ACritChance;
			}
			if (other.AWeaknessMasteryCoefficient != 0f)
			{
				AWeaknessMasteryCoefficient = other.AWeaknessMasteryCoefficient;
			}
			if (other.VMonsterTypeRate != 0f)
			{
				VMonsterTypeRate = other.VMonsterTypeRate;
			}
			if (other.ARate != 0f)
			{
				ARate = other.ARate;
			}
			if (other.VDefFactor != 0f)
			{
				VDefFactor = other.VDefFactor;
			}
			if (other.VResistanceFactor != 0f)
			{
				VResistanceFactor = other.VResistanceFactor;
			}
			if (other.VbDamageReduce != 0f)
			{
				VbDamageReduce = other.VbDamageReduce;
			}
			if (other.VbElementReduce != 0f)
			{
				VbElementReduce = other.VbElementReduce;
			}
			if (other.AEnergyChange != 0L)
			{
				AEnergyChange = other.AEnergyChange;
			}
			if (other.WeaknessLvValue != 0f)
			{
				WeaknessLvValue = other.WeaknessLvValue;
			}
			if (other.VWeaknessBuffStack != 0)
			{
				VWeaknessBuffStack = other.VWeaknessBuffStack;
			}
			if (other.HitDamageBonusRate != 0f)
			{
				HitDamageBonusRate = other.HitDamageBonusRate;
			}
			if (other.WeakDamageBonusRate != 0f)
			{
				WeakDamageBonusRate = other.WeakDamageBonusRate;
			}
			if (other.ExceptedDamageValue != 0f)
			{
				ExceptedDamageValue = other.ExceptedDamageValue;
			}
			if (other.DarkTideAttackValue != 0f)
			{
				DarkTideAttackValue = other.DarkTideAttackValue;
			}
			if (other.ADamageBonusRate2 != 0f)
			{
				ADamageBonusRate2 = other.ADamageBonusRate2;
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
				ABaseAttackValue = input.ReadInt64();
				break;
			case 21u:
				VEffectiveDefense = input.ReadFloat();
				break;
			case 29u:
				ADamageFactor = input.ReadFloat();
				break;
			case 37u:
				ADamageBonusRate = input.ReadFloat();
				break;
			case 40u:
				ACritChance = input.ReadInt64();
				break;
			case 53u:
				AWeaknessMasteryCoefficient = input.ReadFloat();
				break;
			case 61u:
				VMonsterTypeRate = input.ReadFloat();
				break;
			case 69u:
				ARate = input.ReadFloat();
				break;
			case 77u:
				VDefFactor = input.ReadFloat();
				break;
			case 85u:
				VResistanceFactor = input.ReadFloat();
				break;
			case 93u:
				VbDamageReduce = input.ReadFloat();
				break;
			case 101u:
				VbElementReduce = input.ReadFloat();
				break;
			case 104u:
				AEnergyChange = input.ReadInt64();
				break;
			case 117u:
				WeaknessLvValue = input.ReadFloat();
				break;
			case 120u:
				VWeaknessBuffStack = input.ReadInt32();
				break;
			case 133u:
				HitDamageBonusRate = input.ReadFloat();
				break;
			case 141u:
				WeakDamageBonusRate = input.ReadFloat();
				break;
			case 149u:
				ExceptedDamageValue = input.ReadFloat();
				break;
			case 157u:
				DarkTideAttackValue = input.ReadFloat();
				break;
			case 165u:
				ADamageBonusRate2 = input.ReadFloat();
				break;
			}
		}
	}
}
