#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGAS.BaseAttributeSet")]
[UnrealStructLayout(3584, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3584)]
public class UBaseAttributeSet : UAttributeSet, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGAS.BaseAttributeSet";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Lv;

	private FGameplayAttributeData? _Lv;

	internal static int __PropertyOffset_LifeMax;

	private FGameplayAttributeData? _LifeMax;

	internal static int __PropertyOffset_Life;

	private FGameplayAttributeData? _Life;

	internal static int __PropertyOffset_Sheild;

	private FGameplayAttributeData? _Sheild;

	internal static int __PropertyOffset_SheildDamageChange;

	private FGameplayAttributeData? _SheildDamageChange;

	internal static int __PropertyOffset_SheildDamageReduce;

	private FGameplayAttributeData? _SheildDamageReduce;

	internal static int __PropertyOffset_Atk;

	private FGameplayAttributeData? _Atk;

	internal static int __PropertyOffset_Crit;

	private FGameplayAttributeData? _Crit;

	internal static int __PropertyOffset_CritDamage;

	private FGameplayAttributeData? _CritDamage;

	internal static int __PropertyOffset_Def;

	private FGameplayAttributeData? _Def;

	internal static int __PropertyOffset_EnergyEfficiency;

	private FGameplayAttributeData? _EnergyEfficiency;

	internal static int __PropertyOffset_CDReduse;

	private FGameplayAttributeData? _CDReduse;

	internal static int __PropertyOffset_ReactionEfficiency;

	private FGameplayAttributeData? _ReactionEfficiency;

	internal static int __PropertyOffset_DamageChangeNormalSkill;

	private FGameplayAttributeData? _DamageChangeNormalSkill;

	internal static int __PropertyOffset_DamageChange;

	private FGameplayAttributeData? _DamageChange;

	internal static int __PropertyOffset_DamageReduce;

	private FGameplayAttributeData? _DamageReduce;

	internal static int __PropertyOffset_DamageChangeAuto;

	private FGameplayAttributeData? _DamageChangeAuto;

	internal static int __PropertyOffset_DamageChangeCast;

	private FGameplayAttributeData? _DamageChangeCast;

	internal static int __PropertyOffset_DamageChangeUltra;

	private FGameplayAttributeData? _DamageChangeUltra;

	internal static int __PropertyOffset_DamageChangeQTE;

	private FGameplayAttributeData? _DamageChangeQTE;

	internal static int __PropertyOffset_DamageChangePhys;

	private FGameplayAttributeData? _DamageChangePhys;

	internal static int __PropertyOffset_DamageChangeElement1;

	private FGameplayAttributeData? _DamageChangeElement1;

	internal static int __PropertyOffset_DamageChangeElement2;

	private FGameplayAttributeData? _DamageChangeElement2;

	internal static int __PropertyOffset_DamageChangeElement3;

	private FGameplayAttributeData? _DamageChangeElement3;

	internal static int __PropertyOffset_DamageChangeElement4;

	private FGameplayAttributeData? _DamageChangeElement4;

	internal static int __PropertyOffset_DamageChangeElement5;

	private FGameplayAttributeData? _DamageChangeElement5;

	internal static int __PropertyOffset_DamageChangeElement6;

	private FGameplayAttributeData? _DamageChangeElement6;

	internal static int __PropertyOffset_DamageResistancePhys;

	private FGameplayAttributeData? _DamageResistancePhys;

	internal static int __PropertyOffset_DamageResistanceElement1;

	private FGameplayAttributeData? _DamageResistanceElement1;

	internal static int __PropertyOffset_DamageResistanceElement2;

	private FGameplayAttributeData? _DamageResistanceElement2;

	internal static int __PropertyOffset_DamageResistanceElement3;

	private FGameplayAttributeData? _DamageResistanceElement3;

	internal static int __PropertyOffset_DamageResistanceElement4;

	private FGameplayAttributeData? _DamageResistanceElement4;

	internal static int __PropertyOffset_DamageResistanceElement5;

	private FGameplayAttributeData? _DamageResistanceElement5;

	internal static int __PropertyOffset_DamageResistanceElement6;

	private FGameplayAttributeData? _DamageResistanceElement6;

	internal static int __PropertyOffset_HealChange;

	private FGameplayAttributeData? _HealChange;

	internal static int __PropertyOffset_HealedChange;

	private FGameplayAttributeData? _HealedChange;

	internal static int __PropertyOffset_DamageReducePhys;

	private FGameplayAttributeData? _DamageReducePhys;

	internal static int __PropertyOffset_DamageReduceElement1;

	private FGameplayAttributeData? _DamageReduceElement1;

	internal static int __PropertyOffset_DamageReduceElement2;

	private FGameplayAttributeData? _DamageReduceElement2;

	internal static int __PropertyOffset_DamageReduceElement3;

	private FGameplayAttributeData? _DamageReduceElement3;

	internal static int __PropertyOffset_DamageReduceElement4;

	private FGameplayAttributeData? _DamageReduceElement4;

	internal static int __PropertyOffset_DamageReduceElement5;

	private FGameplayAttributeData? _DamageReduceElement5;

	internal static int __PropertyOffset_DamageReduceElement6;

	private FGameplayAttributeData? _DamageReduceElement6;

	internal static int __PropertyOffset_ReactionChange1;

	private FGameplayAttributeData? _ReactionChange1;

	internal static int __PropertyOffset_ReactionChange2;

	private FGameplayAttributeData? _ReactionChange2;

	internal static int __PropertyOffset_ReactionChange3;

	private FGameplayAttributeData? _ReactionChange3;

	internal static int __PropertyOffset_ReactionChange4;

	private FGameplayAttributeData? _ReactionChange4;

	internal static int __PropertyOffset_ReactionChange5;

	private FGameplayAttributeData? _ReactionChange5;

	internal static int __PropertyOffset_ReactionChange6;

	private FGameplayAttributeData? _ReactionChange6;

	internal static int __PropertyOffset_ReactionChange7;

	private FGameplayAttributeData? _ReactionChange7;

	internal static int __PropertyOffset_ReactionChange8;

	private FGameplayAttributeData? _ReactionChange8;

	internal static int __PropertyOffset_ReactionChange9;

	private FGameplayAttributeData? _ReactionChange9;

	internal static int __PropertyOffset_ReactionChange10;

	private FGameplayAttributeData? _ReactionChange10;

	internal static int __PropertyOffset_ReactionChange11;

	private FGameplayAttributeData? _ReactionChange11;

	internal static int __PropertyOffset_ReactionChange12;

	private FGameplayAttributeData? _ReactionChange12;

	internal static int __PropertyOffset_ReactionChange13;

	private FGameplayAttributeData? _ReactionChange13;

	internal static int __PropertyOffset_ReactionChange14;

	private FGameplayAttributeData? _ReactionChange14;

	internal static int __PropertyOffset_ReactionChange15;

	private FGameplayAttributeData? _ReactionChange15;

	internal static int __PropertyOffset_EnergyMax;

	private FGameplayAttributeData? _EnergyMax;

	internal static int __PropertyOffset_Energy;

	private FGameplayAttributeData? _Energy;

	internal static int __PropertyOffset_SpecialEnergy1Max;

	private FGameplayAttributeData? _SpecialEnergy1Max;

	internal static int __PropertyOffset_SpecialEnergy1;

	private FGameplayAttributeData? _SpecialEnergy1;

	internal static int __PropertyOffset_SpecialEnergy2Max;

	private FGameplayAttributeData? _SpecialEnergy2Max;

	internal static int __PropertyOffset_SpecialEnergy2;

	private FGameplayAttributeData? _SpecialEnergy2;

	internal static int __PropertyOffset_SpecialEnergy3Max;

	private FGameplayAttributeData? _SpecialEnergy3Max;

	internal static int __PropertyOffset_SpecialEnergy3;

	private FGameplayAttributeData? _SpecialEnergy3;

	internal static int __PropertyOffset_SpecialEnergy4Max;

	private FGameplayAttributeData? _SpecialEnergy4Max;

	internal static int __PropertyOffset_SpecialEnergy4;

	private FGameplayAttributeData? _SpecialEnergy4;

	internal static int __PropertyOffset_StrengthMax;

	private FGameplayAttributeData? _StrengthMax;

	internal static int __PropertyOffset_Strength;

	private FGameplayAttributeData? _Strength;

	internal static int __PropertyOffset_StrengthRecover;

	private FGameplayAttributeData? _StrengthRecover;

	internal static int __PropertyOffset_StrengthPunishTime;

	private FGameplayAttributeData? _StrengthPunishTime;

	internal static int __PropertyOffset_StrengthRun;

	private FGameplayAttributeData? _StrengthRun;

	internal static int __PropertyOffset_StrengthSwim;

	private FGameplayAttributeData? _StrengthSwim;

	internal static int __PropertyOffset_StrengthFastSwim;

	private FGameplayAttributeData? _StrengthFastSwim;

	internal static int __PropertyOffset_StrengthClimb;

	private FGameplayAttributeData? _StrengthClimb;

	internal static int __PropertyOffset_StrengthFastClimb;

	private FGameplayAttributeData? _StrengthFastClimb;

	internal static int __PropertyOffset_HardnessMax;

	private FGameplayAttributeData? _HardnessMax;

	internal static int __PropertyOffset_Hardness;

	private FGameplayAttributeData? _Hardness;

	internal static int __PropertyOffset_HardnessRecover;

	private FGameplayAttributeData? _HardnessRecover;

	internal static int __PropertyOffset_HardnessPunishTime;

	private FGameplayAttributeData? _HardnessPunishTime;

	internal static int __PropertyOffset_HardnessChange;

	private FGameplayAttributeData? _HardnessChange;

	internal static int __PropertyOffset_HardnessReduce;

	private FGameplayAttributeData? _HardnessReduce;

	internal static int __PropertyOffset_ToughMax;

	private FGameplayAttributeData? _ToughMax;

	internal static int __PropertyOffset_Tough;

	private FGameplayAttributeData? _Tough;

	internal static int __PropertyOffset_ToughRecover;

	private FGameplayAttributeData? _ToughRecover;

	internal static int __PropertyOffset_ToughChange;

	private FGameplayAttributeData? _ToughChange;

	internal static int __PropertyOffset_ToughReduce;

	private FGameplayAttributeData? _ToughReduce;

	internal static int __PropertyOffset_ElementPower1;

	private FGameplayAttributeData? _ElementPower1;

	internal static int __PropertyOffset_ElementPower2;

	private FGameplayAttributeData? _ElementPower2;

	internal static int __PropertyOffset_ElementPower3;

	private FGameplayAttributeData? _ElementPower3;

	internal static int __PropertyOffset_ElementPower4;

	private FGameplayAttributeData? _ElementPower4;

	internal static int __PropertyOffset_ElementPower5;

	private FGameplayAttributeData? _ElementPower5;

	internal static int __PropertyOffset_ElementPower6;

	private FGameplayAttributeData? _ElementPower6;

	internal static int __PropertyOffset_SpecialDamageChange;

	private FGameplayAttributeData? _SpecialDamageChange;

	internal static int __PropertyOffset_StrengthFastClimbCost;

	private FGameplayAttributeData? _StrengthFastClimbCost;

	internal static int __PropertyOffset_ElementPropertyType;

	private FGameplayAttributeData? _ElementPropertyType;

	internal static int __PropertyOffset_WeakTime;

	private FGameplayAttributeData? _WeakTime;

	internal static int __PropertyOffset_IgnoreDefRate;

	private FGameplayAttributeData? _IgnoreDefRate;

	internal static int __PropertyOffset_IgnoreDamageResistancePhys;

	private FGameplayAttributeData? _IgnoreDamageResistancePhys;

	internal static int __PropertyOffset_IgnoreDamageResistanceElement1;

	private FGameplayAttributeData? _IgnoreDamageResistanceElement1;

	internal static int __PropertyOffset_IgnoreDamageResistanceElement2;

	private FGameplayAttributeData? _IgnoreDamageResistanceElement2;

	internal static int __PropertyOffset_IgnoreDamageResistanceElement3;

	private FGameplayAttributeData? _IgnoreDamageResistanceElement3;

	internal static int __PropertyOffset_IgnoreDamageResistanceElement4;

	private FGameplayAttributeData? _IgnoreDamageResistanceElement4;

	internal static int __PropertyOffset_IgnoreDamageResistanceElement5;

	private FGameplayAttributeData? _IgnoreDamageResistanceElement5;

	internal static int __PropertyOffset_IgnoreDamageResistanceElement6;

	private FGameplayAttributeData? _IgnoreDamageResistanceElement6;

	internal static int __PropertyOffset_SkillToughRatio;

	private FGameplayAttributeData? _SkillToughRatio;

	internal static int __PropertyOffset_StrengthClimbJump;

	private FGameplayAttributeData? _StrengthClimbJump;

	internal static int __PropertyOffset_StrengthGliding;

	private FGameplayAttributeData? _StrengthGliding;

	internal static int __PropertyOffset_Mass;

	private FGameplayAttributeData? _Mass;

	internal static int __PropertyOffset_BrakingFrictionFactor;

	private FGameplayAttributeData? _BrakingFrictionFactor;

	internal static int __PropertyOffset_GravityScale;

	private FGameplayAttributeData? _GravityScale;

	internal static int __PropertyOffset_SpeedRatio;

	private FGameplayAttributeData? _SpeedRatio;

	internal static int __PropertyOffset_DamageChangePhantom;

	private FGameplayAttributeData? _DamageChangePhantom;

	internal static int __PropertyOffset_AutoAttackSpeed;

	private FGameplayAttributeData? _AutoAttackSpeed;

	internal static int __PropertyOffset_CastAttackSpeed;

	private FGameplayAttributeData? _CastAttackSpeed;

	internal static int __PropertyOffset_StatusBuildUp1Max;

	private FGameplayAttributeData? _StatusBuildUp1Max;

	internal static int __PropertyOffset_StatusBuildUp1;

	private FGameplayAttributeData? _StatusBuildUp1;

	internal static int __PropertyOffset_StatusBuildUp2Max;

	private FGameplayAttributeData? _StatusBuildUp2Max;

	internal static int __PropertyOffset_StatusBuildUp2;

	private FGameplayAttributeData? _StatusBuildUp2;

	internal static int __PropertyOffset_StatusBuildUp3Max;

	private FGameplayAttributeData? _StatusBuildUp3Max;

	internal static int __PropertyOffset_StatusBuildUp3;

	private FGameplayAttributeData? _StatusBuildUp3;

	internal static int __PropertyOffset_StatusBuildUp4Max;

	private FGameplayAttributeData? _StatusBuildUp4Max;

	internal static int __PropertyOffset_StatusBuildUp4;

	private FGameplayAttributeData? _StatusBuildUp4;

	internal static int __PropertyOffset_StatusBuildUp5Max;

	private FGameplayAttributeData? _StatusBuildUp5Max;

	internal static int __PropertyOffset_StatusBuildUp5;

	private FGameplayAttributeData? _StatusBuildUp5;

	internal static int __PropertyOffset_RageMax;

	private FGameplayAttributeData? _RageMax;

	internal static int __PropertyOffset_Rage;

	private FGameplayAttributeData? _Rage;

	internal static int __PropertyOffset_RageRecover;

	private FGameplayAttributeData? _RageRecover;

	internal static int __PropertyOffset_RagePunishTime;

	private FGameplayAttributeData? _RagePunishTime;

	internal static int __PropertyOffset_RageChange;

	private FGameplayAttributeData? _RageChange;

	internal static int __PropertyOffset_RageReduce;

	private FGameplayAttributeData? _RageReduce;

	internal static int __PropertyOffset_ToughRecoverDelayTime;

	private FGameplayAttributeData? _ToughRecoverDelayTime;

	internal static int __PropertyOffset_Jump;

	private FGameplayAttributeData? _Jump;

	internal static int __PropertyOffset_ParalysisTimeMax;

	private FGameplayAttributeData? _ParalysisTimeMax;

	internal static int __PropertyOffset_ParalysisTime;

	private FGameplayAttributeData? _ParalysisTime;

	internal static int __PropertyOffset_ParalysisTimeRecover;

	private FGameplayAttributeData? _ParalysisTimeRecover;

	internal static int __PropertyOffset_WeaknessBuildUp;

	private FGameplayAttributeData? _WeaknessBuildUp;

	internal static int __PropertyOffset_WeaknessBuildUpMax;

	private FGameplayAttributeData? _WeaknessBuildUpMax;

	internal static int __PropertyOffset_WeaknessTotalBonus;

	private FGameplayAttributeData? _WeaknessTotalBonus;

	internal static int __PropertyOffset_WeaknessTotalResist;

	private FGameplayAttributeData? _WeaknessTotalResist;

	internal static int __PropertyOffset_ServerSpecialEnergy1Max;

	private FGameplayAttributeData? _ServerSpecialEnergy1Max;

	internal static int __PropertyOffset_ServerSpecialEnergy1;

	private FGameplayAttributeData? _ServerSpecialEnergy1;

	public FGameplayAttributeData Lv
	{
		get
		{
			FastCheckIsValid();
			return _Lv ?? (_Lv = new FGameplayAttributeData(NativePtr + __PropertyOffset_Lv, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_Lv, value.NativePtr);
		}
	}

	public FGameplayAttributeData LifeMax
	{
		get
		{
			FastCheckIsValid();
			return _LifeMax ?? (_LifeMax = new FGameplayAttributeData(NativePtr + __PropertyOffset_LifeMax, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_LifeMax, value.NativePtr);
		}
	}

	public FGameplayAttributeData Life
	{
		get
		{
			FastCheckIsValid();
			return _Life ?? (_Life = new FGameplayAttributeData(NativePtr + __PropertyOffset_Life, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_Life, value.NativePtr);
		}
	}

	public FGameplayAttributeData Sheild
	{
		get
		{
			FastCheckIsValid();
			return _Sheild ?? (_Sheild = new FGameplayAttributeData(NativePtr + __PropertyOffset_Sheild, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_Sheild, value.NativePtr);
		}
	}

	public FGameplayAttributeData SheildDamageChange
	{
		get
		{
			FastCheckIsValid();
			return _SheildDamageChange ?? (_SheildDamageChange = new FGameplayAttributeData(NativePtr + __PropertyOffset_SheildDamageChange, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_SheildDamageChange, value.NativePtr);
		}
	}

	public FGameplayAttributeData SheildDamageReduce
	{
		get
		{
			FastCheckIsValid();
			return _SheildDamageReduce ?? (_SheildDamageReduce = new FGameplayAttributeData(NativePtr + __PropertyOffset_SheildDamageReduce, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_SheildDamageReduce, value.NativePtr);
		}
	}

	public FGameplayAttributeData Atk
	{
		get
		{
			FastCheckIsValid();
			return _Atk ?? (_Atk = new FGameplayAttributeData(NativePtr + __PropertyOffset_Atk, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_Atk, value.NativePtr);
		}
	}

	public FGameplayAttributeData Crit
	{
		get
		{
			FastCheckIsValid();
			return _Crit ?? (_Crit = new FGameplayAttributeData(NativePtr + __PropertyOffset_Crit, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_Crit, value.NativePtr);
		}
	}

	public FGameplayAttributeData CritDamage
	{
		get
		{
			FastCheckIsValid();
			return _CritDamage ?? (_CritDamage = new FGameplayAttributeData(NativePtr + __PropertyOffset_CritDamage, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_CritDamage, value.NativePtr);
		}
	}

	public FGameplayAttributeData Def
	{
		get
		{
			FastCheckIsValid();
			return _Def ?? (_Def = new FGameplayAttributeData(NativePtr + __PropertyOffset_Def, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_Def, value.NativePtr);
		}
	}

	public FGameplayAttributeData EnergyEfficiency
	{
		get
		{
			FastCheckIsValid();
			return _EnergyEfficiency ?? (_EnergyEfficiency = new FGameplayAttributeData(NativePtr + __PropertyOffset_EnergyEfficiency, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_EnergyEfficiency, value.NativePtr);
		}
	}

	public FGameplayAttributeData CDReduse
	{
		get
		{
			FastCheckIsValid();
			return _CDReduse ?? (_CDReduse = new FGameplayAttributeData(NativePtr + __PropertyOffset_CDReduse, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_CDReduse, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionEfficiency
	{
		get
		{
			FastCheckIsValid();
			return _ReactionEfficiency ?? (_ReactionEfficiency = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionEfficiency, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionEfficiency, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageChangeNormalSkill
	{
		get
		{
			FastCheckIsValid();
			return _DamageChangeNormalSkill ?? (_DamageChangeNormalSkill = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageChangeNormalSkill, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageChangeNormalSkill, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageChange
	{
		get
		{
			FastCheckIsValid();
			return _DamageChange ?? (_DamageChange = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageChange, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageChange, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageReduce
	{
		get
		{
			FastCheckIsValid();
			return _DamageReduce ?? (_DamageReduce = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageReduce, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageReduce, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageChangeAuto
	{
		get
		{
			FastCheckIsValid();
			return _DamageChangeAuto ?? (_DamageChangeAuto = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageChangeAuto, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageChangeAuto, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageChangeCast
	{
		get
		{
			FastCheckIsValid();
			return _DamageChangeCast ?? (_DamageChangeCast = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageChangeCast, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageChangeCast, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageChangeUltra
	{
		get
		{
			FastCheckIsValid();
			return _DamageChangeUltra ?? (_DamageChangeUltra = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageChangeUltra, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageChangeUltra, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageChangeQTE
	{
		get
		{
			FastCheckIsValid();
			return _DamageChangeQTE ?? (_DamageChangeQTE = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageChangeQTE, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageChangeQTE, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageChangePhys
	{
		get
		{
			FastCheckIsValid();
			return _DamageChangePhys ?? (_DamageChangePhys = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageChangePhys, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageChangePhys, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageChangeElement1
	{
		get
		{
			FastCheckIsValid();
			return _DamageChangeElement1 ?? (_DamageChangeElement1 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageChangeElement1, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageChangeElement1, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageChangeElement2
	{
		get
		{
			FastCheckIsValid();
			return _DamageChangeElement2 ?? (_DamageChangeElement2 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageChangeElement2, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageChangeElement2, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageChangeElement3
	{
		get
		{
			FastCheckIsValid();
			return _DamageChangeElement3 ?? (_DamageChangeElement3 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageChangeElement3, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageChangeElement3, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageChangeElement4
	{
		get
		{
			FastCheckIsValid();
			return _DamageChangeElement4 ?? (_DamageChangeElement4 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageChangeElement4, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageChangeElement4, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageChangeElement5
	{
		get
		{
			FastCheckIsValid();
			return _DamageChangeElement5 ?? (_DamageChangeElement5 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageChangeElement5, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageChangeElement5, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageChangeElement6
	{
		get
		{
			FastCheckIsValid();
			return _DamageChangeElement6 ?? (_DamageChangeElement6 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageChangeElement6, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageChangeElement6, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageResistancePhys
	{
		get
		{
			FastCheckIsValid();
			return _DamageResistancePhys ?? (_DamageResistancePhys = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageResistancePhys, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageResistancePhys, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageResistanceElement1
	{
		get
		{
			FastCheckIsValid();
			return _DamageResistanceElement1 ?? (_DamageResistanceElement1 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageResistanceElement1, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageResistanceElement1, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageResistanceElement2
	{
		get
		{
			FastCheckIsValid();
			return _DamageResistanceElement2 ?? (_DamageResistanceElement2 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageResistanceElement2, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageResistanceElement2, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageResistanceElement3
	{
		get
		{
			FastCheckIsValid();
			return _DamageResistanceElement3 ?? (_DamageResistanceElement3 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageResistanceElement3, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageResistanceElement3, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageResistanceElement4
	{
		get
		{
			FastCheckIsValid();
			return _DamageResistanceElement4 ?? (_DamageResistanceElement4 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageResistanceElement4, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageResistanceElement4, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageResistanceElement5
	{
		get
		{
			FastCheckIsValid();
			return _DamageResistanceElement5 ?? (_DamageResistanceElement5 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageResistanceElement5, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageResistanceElement5, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageResistanceElement6
	{
		get
		{
			FastCheckIsValid();
			return _DamageResistanceElement6 ?? (_DamageResistanceElement6 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageResistanceElement6, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageResistanceElement6, value.NativePtr);
		}
	}

	public FGameplayAttributeData HealChange
	{
		get
		{
			FastCheckIsValid();
			return _HealChange ?? (_HealChange = new FGameplayAttributeData(NativePtr + __PropertyOffset_HealChange, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_HealChange, value.NativePtr);
		}
	}

	public FGameplayAttributeData HealedChange
	{
		get
		{
			FastCheckIsValid();
			return _HealedChange ?? (_HealedChange = new FGameplayAttributeData(NativePtr + __PropertyOffset_HealedChange, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_HealedChange, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageReducePhys
	{
		get
		{
			FastCheckIsValid();
			return _DamageReducePhys ?? (_DamageReducePhys = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageReducePhys, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageReducePhys, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageReduceElement1
	{
		get
		{
			FastCheckIsValid();
			return _DamageReduceElement1 ?? (_DamageReduceElement1 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageReduceElement1, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageReduceElement1, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageReduceElement2
	{
		get
		{
			FastCheckIsValid();
			return _DamageReduceElement2 ?? (_DamageReduceElement2 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageReduceElement2, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageReduceElement2, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageReduceElement3
	{
		get
		{
			FastCheckIsValid();
			return _DamageReduceElement3 ?? (_DamageReduceElement3 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageReduceElement3, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageReduceElement3, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageReduceElement4
	{
		get
		{
			FastCheckIsValid();
			return _DamageReduceElement4 ?? (_DamageReduceElement4 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageReduceElement4, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageReduceElement4, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageReduceElement5
	{
		get
		{
			FastCheckIsValid();
			return _DamageReduceElement5 ?? (_DamageReduceElement5 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageReduceElement5, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageReduceElement5, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageReduceElement6
	{
		get
		{
			FastCheckIsValid();
			return _DamageReduceElement6 ?? (_DamageReduceElement6 = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageReduceElement6, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageReduceElement6, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionChange1
	{
		get
		{
			FastCheckIsValid();
			return _ReactionChange1 ?? (_ReactionChange1 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionChange1, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionChange1, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionChange2
	{
		get
		{
			FastCheckIsValid();
			return _ReactionChange2 ?? (_ReactionChange2 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionChange2, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionChange2, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionChange3
	{
		get
		{
			FastCheckIsValid();
			return _ReactionChange3 ?? (_ReactionChange3 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionChange3, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionChange3, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionChange4
	{
		get
		{
			FastCheckIsValid();
			return _ReactionChange4 ?? (_ReactionChange4 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionChange4, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionChange4, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionChange5
	{
		get
		{
			FastCheckIsValid();
			return _ReactionChange5 ?? (_ReactionChange5 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionChange5, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionChange5, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionChange6
	{
		get
		{
			FastCheckIsValid();
			return _ReactionChange6 ?? (_ReactionChange6 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionChange6, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionChange6, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionChange7
	{
		get
		{
			FastCheckIsValid();
			return _ReactionChange7 ?? (_ReactionChange7 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionChange7, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionChange7, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionChange8
	{
		get
		{
			FastCheckIsValid();
			return _ReactionChange8 ?? (_ReactionChange8 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionChange8, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionChange8, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionChange9
	{
		get
		{
			FastCheckIsValid();
			return _ReactionChange9 ?? (_ReactionChange9 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionChange9, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionChange9, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionChange10
	{
		get
		{
			FastCheckIsValid();
			return _ReactionChange10 ?? (_ReactionChange10 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionChange10, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionChange10, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionChange11
	{
		get
		{
			FastCheckIsValid();
			return _ReactionChange11 ?? (_ReactionChange11 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionChange11, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionChange11, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionChange12
	{
		get
		{
			FastCheckIsValid();
			return _ReactionChange12 ?? (_ReactionChange12 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionChange12, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionChange12, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionChange13
	{
		get
		{
			FastCheckIsValid();
			return _ReactionChange13 ?? (_ReactionChange13 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionChange13, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionChange13, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionChange14
	{
		get
		{
			FastCheckIsValid();
			return _ReactionChange14 ?? (_ReactionChange14 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionChange14, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionChange14, value.NativePtr);
		}
	}

	public FGameplayAttributeData ReactionChange15
	{
		get
		{
			FastCheckIsValid();
			return _ReactionChange15 ?? (_ReactionChange15 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ReactionChange15, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ReactionChange15, value.NativePtr);
		}
	}

	public FGameplayAttributeData EnergyMax
	{
		get
		{
			FastCheckIsValid();
			return _EnergyMax ?? (_EnergyMax = new FGameplayAttributeData(NativePtr + __PropertyOffset_EnergyMax, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_EnergyMax, value.NativePtr);
		}
	}

	public FGameplayAttributeData Energy
	{
		get
		{
			FastCheckIsValid();
			return _Energy ?? (_Energy = new FGameplayAttributeData(NativePtr + __PropertyOffset_Energy, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_Energy, value.NativePtr);
		}
	}

	public FGameplayAttributeData SpecialEnergy1Max
	{
		get
		{
			FastCheckIsValid();
			return _SpecialEnergy1Max ?? (_SpecialEnergy1Max = new FGameplayAttributeData(NativePtr + __PropertyOffset_SpecialEnergy1Max, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_SpecialEnergy1Max, value.NativePtr);
		}
	}

	public FGameplayAttributeData SpecialEnergy1
	{
		get
		{
			FastCheckIsValid();
			return _SpecialEnergy1 ?? (_SpecialEnergy1 = new FGameplayAttributeData(NativePtr + __PropertyOffset_SpecialEnergy1, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_SpecialEnergy1, value.NativePtr);
		}
	}

	public FGameplayAttributeData SpecialEnergy2Max
	{
		get
		{
			FastCheckIsValid();
			return _SpecialEnergy2Max ?? (_SpecialEnergy2Max = new FGameplayAttributeData(NativePtr + __PropertyOffset_SpecialEnergy2Max, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_SpecialEnergy2Max, value.NativePtr);
		}
	}

	public FGameplayAttributeData SpecialEnergy2
	{
		get
		{
			FastCheckIsValid();
			return _SpecialEnergy2 ?? (_SpecialEnergy2 = new FGameplayAttributeData(NativePtr + __PropertyOffset_SpecialEnergy2, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_SpecialEnergy2, value.NativePtr);
		}
	}

	public FGameplayAttributeData SpecialEnergy3Max
	{
		get
		{
			FastCheckIsValid();
			return _SpecialEnergy3Max ?? (_SpecialEnergy3Max = new FGameplayAttributeData(NativePtr + __PropertyOffset_SpecialEnergy3Max, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_SpecialEnergy3Max, value.NativePtr);
		}
	}

	public FGameplayAttributeData SpecialEnergy3
	{
		get
		{
			FastCheckIsValid();
			return _SpecialEnergy3 ?? (_SpecialEnergy3 = new FGameplayAttributeData(NativePtr + __PropertyOffset_SpecialEnergy3, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_SpecialEnergy3, value.NativePtr);
		}
	}

	public FGameplayAttributeData SpecialEnergy4Max
	{
		get
		{
			FastCheckIsValid();
			return _SpecialEnergy4Max ?? (_SpecialEnergy4Max = new FGameplayAttributeData(NativePtr + __PropertyOffset_SpecialEnergy4Max, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_SpecialEnergy4Max, value.NativePtr);
		}
	}

	public FGameplayAttributeData SpecialEnergy4
	{
		get
		{
			FastCheckIsValid();
			return _SpecialEnergy4 ?? (_SpecialEnergy4 = new FGameplayAttributeData(NativePtr + __PropertyOffset_SpecialEnergy4, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_SpecialEnergy4, value.NativePtr);
		}
	}

	public FGameplayAttributeData StrengthMax
	{
		get
		{
			FastCheckIsValid();
			return _StrengthMax ?? (_StrengthMax = new FGameplayAttributeData(NativePtr + __PropertyOffset_StrengthMax, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StrengthMax, value.NativePtr);
		}
	}

	public FGameplayAttributeData Strength
	{
		get
		{
			FastCheckIsValid();
			return _Strength ?? (_Strength = new FGameplayAttributeData(NativePtr + __PropertyOffset_Strength, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_Strength, value.NativePtr);
		}
	}

	public FGameplayAttributeData StrengthRecover
	{
		get
		{
			FastCheckIsValid();
			return _StrengthRecover ?? (_StrengthRecover = new FGameplayAttributeData(NativePtr + __PropertyOffset_StrengthRecover, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StrengthRecover, value.NativePtr);
		}
	}

	public FGameplayAttributeData StrengthPunishTime
	{
		get
		{
			FastCheckIsValid();
			return _StrengthPunishTime ?? (_StrengthPunishTime = new FGameplayAttributeData(NativePtr + __PropertyOffset_StrengthPunishTime, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StrengthPunishTime, value.NativePtr);
		}
	}

	public FGameplayAttributeData StrengthRun
	{
		get
		{
			FastCheckIsValid();
			return _StrengthRun ?? (_StrengthRun = new FGameplayAttributeData(NativePtr + __PropertyOffset_StrengthRun, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StrengthRun, value.NativePtr);
		}
	}

	public FGameplayAttributeData StrengthSwim
	{
		get
		{
			FastCheckIsValid();
			return _StrengthSwim ?? (_StrengthSwim = new FGameplayAttributeData(NativePtr + __PropertyOffset_StrengthSwim, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StrengthSwim, value.NativePtr);
		}
	}

	public FGameplayAttributeData StrengthFastSwim
	{
		get
		{
			FastCheckIsValid();
			return _StrengthFastSwim ?? (_StrengthFastSwim = new FGameplayAttributeData(NativePtr + __PropertyOffset_StrengthFastSwim, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StrengthFastSwim, value.NativePtr);
		}
	}

	public FGameplayAttributeData StrengthClimb
	{
		get
		{
			FastCheckIsValid();
			return _StrengthClimb ?? (_StrengthClimb = new FGameplayAttributeData(NativePtr + __PropertyOffset_StrengthClimb, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StrengthClimb, value.NativePtr);
		}
	}

	public FGameplayAttributeData StrengthFastClimb
	{
		get
		{
			FastCheckIsValid();
			return _StrengthFastClimb ?? (_StrengthFastClimb = new FGameplayAttributeData(NativePtr + __PropertyOffset_StrengthFastClimb, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StrengthFastClimb, value.NativePtr);
		}
	}

	public FGameplayAttributeData HardnessMax
	{
		get
		{
			FastCheckIsValid();
			return _HardnessMax ?? (_HardnessMax = new FGameplayAttributeData(NativePtr + __PropertyOffset_HardnessMax, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_HardnessMax, value.NativePtr);
		}
	}

	public FGameplayAttributeData Hardness
	{
		get
		{
			FastCheckIsValid();
			return _Hardness ?? (_Hardness = new FGameplayAttributeData(NativePtr + __PropertyOffset_Hardness, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_Hardness, value.NativePtr);
		}
	}

	public FGameplayAttributeData HardnessRecover
	{
		get
		{
			FastCheckIsValid();
			return _HardnessRecover ?? (_HardnessRecover = new FGameplayAttributeData(NativePtr + __PropertyOffset_HardnessRecover, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_HardnessRecover, value.NativePtr);
		}
	}

	public FGameplayAttributeData HardnessPunishTime
	{
		get
		{
			FastCheckIsValid();
			return _HardnessPunishTime ?? (_HardnessPunishTime = new FGameplayAttributeData(NativePtr + __PropertyOffset_HardnessPunishTime, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_HardnessPunishTime, value.NativePtr);
		}
	}

	public FGameplayAttributeData HardnessChange
	{
		get
		{
			FastCheckIsValid();
			return _HardnessChange ?? (_HardnessChange = new FGameplayAttributeData(NativePtr + __PropertyOffset_HardnessChange, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_HardnessChange, value.NativePtr);
		}
	}

	public FGameplayAttributeData HardnessReduce
	{
		get
		{
			FastCheckIsValid();
			return _HardnessReduce ?? (_HardnessReduce = new FGameplayAttributeData(NativePtr + __PropertyOffset_HardnessReduce, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_HardnessReduce, value.NativePtr);
		}
	}

	public FGameplayAttributeData ToughMax
	{
		get
		{
			FastCheckIsValid();
			return _ToughMax ?? (_ToughMax = new FGameplayAttributeData(NativePtr + __PropertyOffset_ToughMax, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ToughMax, value.NativePtr);
		}
	}

	public FGameplayAttributeData Tough
	{
		get
		{
			FastCheckIsValid();
			return _Tough ?? (_Tough = new FGameplayAttributeData(NativePtr + __PropertyOffset_Tough, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_Tough, value.NativePtr);
		}
	}

	public FGameplayAttributeData ToughRecover
	{
		get
		{
			FastCheckIsValid();
			return _ToughRecover ?? (_ToughRecover = new FGameplayAttributeData(NativePtr + __PropertyOffset_ToughRecover, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ToughRecover, value.NativePtr);
		}
	}

	public FGameplayAttributeData ToughChange
	{
		get
		{
			FastCheckIsValid();
			return _ToughChange ?? (_ToughChange = new FGameplayAttributeData(NativePtr + __PropertyOffset_ToughChange, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ToughChange, value.NativePtr);
		}
	}

	public FGameplayAttributeData ToughReduce
	{
		get
		{
			FastCheckIsValid();
			return _ToughReduce ?? (_ToughReduce = new FGameplayAttributeData(NativePtr + __PropertyOffset_ToughReduce, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ToughReduce, value.NativePtr);
		}
	}

	public FGameplayAttributeData ElementPower1
	{
		get
		{
			FastCheckIsValid();
			return _ElementPower1 ?? (_ElementPower1 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ElementPower1, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ElementPower1, value.NativePtr);
		}
	}

	public FGameplayAttributeData ElementPower2
	{
		get
		{
			FastCheckIsValid();
			return _ElementPower2 ?? (_ElementPower2 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ElementPower2, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ElementPower2, value.NativePtr);
		}
	}

	public FGameplayAttributeData ElementPower3
	{
		get
		{
			FastCheckIsValid();
			return _ElementPower3 ?? (_ElementPower3 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ElementPower3, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ElementPower3, value.NativePtr);
		}
	}

	public FGameplayAttributeData ElementPower4
	{
		get
		{
			FastCheckIsValid();
			return _ElementPower4 ?? (_ElementPower4 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ElementPower4, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ElementPower4, value.NativePtr);
		}
	}

	public FGameplayAttributeData ElementPower5
	{
		get
		{
			FastCheckIsValid();
			return _ElementPower5 ?? (_ElementPower5 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ElementPower5, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ElementPower5, value.NativePtr);
		}
	}

	public FGameplayAttributeData ElementPower6
	{
		get
		{
			FastCheckIsValid();
			return _ElementPower6 ?? (_ElementPower6 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ElementPower6, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ElementPower6, value.NativePtr);
		}
	}

	public FGameplayAttributeData SpecialDamageChange
	{
		get
		{
			FastCheckIsValid();
			return _SpecialDamageChange ?? (_SpecialDamageChange = new FGameplayAttributeData(NativePtr + __PropertyOffset_SpecialDamageChange, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_SpecialDamageChange, value.NativePtr);
		}
	}

	public FGameplayAttributeData StrengthFastClimbCost
	{
		get
		{
			FastCheckIsValid();
			return _StrengthFastClimbCost ?? (_StrengthFastClimbCost = new FGameplayAttributeData(NativePtr + __PropertyOffset_StrengthFastClimbCost, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StrengthFastClimbCost, value.NativePtr);
		}
	}

	public FGameplayAttributeData ElementPropertyType
	{
		get
		{
			FastCheckIsValid();
			return _ElementPropertyType ?? (_ElementPropertyType = new FGameplayAttributeData(NativePtr + __PropertyOffset_ElementPropertyType, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ElementPropertyType, value.NativePtr);
		}
	}

	public FGameplayAttributeData WeakTime
	{
		get
		{
			FastCheckIsValid();
			return _WeakTime ?? (_WeakTime = new FGameplayAttributeData(NativePtr + __PropertyOffset_WeakTime, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_WeakTime, value.NativePtr);
		}
	}

	public FGameplayAttributeData IgnoreDefRate
	{
		get
		{
			FastCheckIsValid();
			return _IgnoreDefRate ?? (_IgnoreDefRate = new FGameplayAttributeData(NativePtr + __PropertyOffset_IgnoreDefRate, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_IgnoreDefRate, value.NativePtr);
		}
	}

	public FGameplayAttributeData IgnoreDamageResistancePhys
	{
		get
		{
			FastCheckIsValid();
			return _IgnoreDamageResistancePhys ?? (_IgnoreDamageResistancePhys = new FGameplayAttributeData(NativePtr + __PropertyOffset_IgnoreDamageResistancePhys, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_IgnoreDamageResistancePhys, value.NativePtr);
		}
	}

	public FGameplayAttributeData IgnoreDamageResistanceElement1
	{
		get
		{
			FastCheckIsValid();
			return _IgnoreDamageResistanceElement1 ?? (_IgnoreDamageResistanceElement1 = new FGameplayAttributeData(NativePtr + __PropertyOffset_IgnoreDamageResistanceElement1, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_IgnoreDamageResistanceElement1, value.NativePtr);
		}
	}

	public FGameplayAttributeData IgnoreDamageResistanceElement2
	{
		get
		{
			FastCheckIsValid();
			return _IgnoreDamageResistanceElement2 ?? (_IgnoreDamageResistanceElement2 = new FGameplayAttributeData(NativePtr + __PropertyOffset_IgnoreDamageResistanceElement2, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_IgnoreDamageResistanceElement2, value.NativePtr);
		}
	}

	public FGameplayAttributeData IgnoreDamageResistanceElement3
	{
		get
		{
			FastCheckIsValid();
			return _IgnoreDamageResistanceElement3 ?? (_IgnoreDamageResistanceElement3 = new FGameplayAttributeData(NativePtr + __PropertyOffset_IgnoreDamageResistanceElement3, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_IgnoreDamageResistanceElement3, value.NativePtr);
		}
	}

	public FGameplayAttributeData IgnoreDamageResistanceElement4
	{
		get
		{
			FastCheckIsValid();
			return _IgnoreDamageResistanceElement4 ?? (_IgnoreDamageResistanceElement4 = new FGameplayAttributeData(NativePtr + __PropertyOffset_IgnoreDamageResistanceElement4, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_IgnoreDamageResistanceElement4, value.NativePtr);
		}
	}

	public FGameplayAttributeData IgnoreDamageResistanceElement5
	{
		get
		{
			FastCheckIsValid();
			return _IgnoreDamageResistanceElement5 ?? (_IgnoreDamageResistanceElement5 = new FGameplayAttributeData(NativePtr + __PropertyOffset_IgnoreDamageResistanceElement5, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_IgnoreDamageResistanceElement5, value.NativePtr);
		}
	}

	public FGameplayAttributeData IgnoreDamageResistanceElement6
	{
		get
		{
			FastCheckIsValid();
			return _IgnoreDamageResistanceElement6 ?? (_IgnoreDamageResistanceElement6 = new FGameplayAttributeData(NativePtr + __PropertyOffset_IgnoreDamageResistanceElement6, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_IgnoreDamageResistanceElement6, value.NativePtr);
		}
	}

	public FGameplayAttributeData SkillToughRatio
	{
		get
		{
			FastCheckIsValid();
			return _SkillToughRatio ?? (_SkillToughRatio = new FGameplayAttributeData(NativePtr + __PropertyOffset_SkillToughRatio, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_SkillToughRatio, value.NativePtr);
		}
	}

	public FGameplayAttributeData StrengthClimbJump
	{
		get
		{
			FastCheckIsValid();
			return _StrengthClimbJump ?? (_StrengthClimbJump = new FGameplayAttributeData(NativePtr + __PropertyOffset_StrengthClimbJump, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StrengthClimbJump, value.NativePtr);
		}
	}

	public FGameplayAttributeData StrengthGliding
	{
		get
		{
			FastCheckIsValid();
			return _StrengthGliding ?? (_StrengthGliding = new FGameplayAttributeData(NativePtr + __PropertyOffset_StrengthGliding, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StrengthGliding, value.NativePtr);
		}
	}

	public FGameplayAttributeData Mass
	{
		get
		{
			FastCheckIsValid();
			return _Mass ?? (_Mass = new FGameplayAttributeData(NativePtr + __PropertyOffset_Mass, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_Mass, value.NativePtr);
		}
	}

	public FGameplayAttributeData BrakingFrictionFactor
	{
		get
		{
			FastCheckIsValid();
			return _BrakingFrictionFactor ?? (_BrakingFrictionFactor = new FGameplayAttributeData(NativePtr + __PropertyOffset_BrakingFrictionFactor, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_BrakingFrictionFactor, value.NativePtr);
		}
	}

	public FGameplayAttributeData GravityScale
	{
		get
		{
			FastCheckIsValid();
			return _GravityScale ?? (_GravityScale = new FGameplayAttributeData(NativePtr + __PropertyOffset_GravityScale, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_GravityScale, value.NativePtr);
		}
	}

	public FGameplayAttributeData SpeedRatio
	{
		get
		{
			FastCheckIsValid();
			return _SpeedRatio ?? (_SpeedRatio = new FGameplayAttributeData(NativePtr + __PropertyOffset_SpeedRatio, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_SpeedRatio, value.NativePtr);
		}
	}

	public FGameplayAttributeData DamageChangePhantom
	{
		get
		{
			FastCheckIsValid();
			return _DamageChangePhantom ?? (_DamageChangePhantom = new FGameplayAttributeData(NativePtr + __PropertyOffset_DamageChangePhantom, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_DamageChangePhantom, value.NativePtr);
		}
	}

	public FGameplayAttributeData AutoAttackSpeed
	{
		get
		{
			FastCheckIsValid();
			return _AutoAttackSpeed ?? (_AutoAttackSpeed = new FGameplayAttributeData(NativePtr + __PropertyOffset_AutoAttackSpeed, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_AutoAttackSpeed, value.NativePtr);
		}
	}

	public FGameplayAttributeData CastAttackSpeed
	{
		get
		{
			FastCheckIsValid();
			return _CastAttackSpeed ?? (_CastAttackSpeed = new FGameplayAttributeData(NativePtr + __PropertyOffset_CastAttackSpeed, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_CastAttackSpeed, value.NativePtr);
		}
	}

	public FGameplayAttributeData StatusBuildUp1Max
	{
		get
		{
			FastCheckIsValid();
			return _StatusBuildUp1Max ?? (_StatusBuildUp1Max = new FGameplayAttributeData(NativePtr + __PropertyOffset_StatusBuildUp1Max, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StatusBuildUp1Max, value.NativePtr);
		}
	}

	public FGameplayAttributeData StatusBuildUp1
	{
		get
		{
			FastCheckIsValid();
			return _StatusBuildUp1 ?? (_StatusBuildUp1 = new FGameplayAttributeData(NativePtr + __PropertyOffset_StatusBuildUp1, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StatusBuildUp1, value.NativePtr);
		}
	}

	public FGameplayAttributeData StatusBuildUp2Max
	{
		get
		{
			FastCheckIsValid();
			return _StatusBuildUp2Max ?? (_StatusBuildUp2Max = new FGameplayAttributeData(NativePtr + __PropertyOffset_StatusBuildUp2Max, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StatusBuildUp2Max, value.NativePtr);
		}
	}

	public FGameplayAttributeData StatusBuildUp2
	{
		get
		{
			FastCheckIsValid();
			return _StatusBuildUp2 ?? (_StatusBuildUp2 = new FGameplayAttributeData(NativePtr + __PropertyOffset_StatusBuildUp2, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StatusBuildUp2, value.NativePtr);
		}
	}

	public FGameplayAttributeData StatusBuildUp3Max
	{
		get
		{
			FastCheckIsValid();
			return _StatusBuildUp3Max ?? (_StatusBuildUp3Max = new FGameplayAttributeData(NativePtr + __PropertyOffset_StatusBuildUp3Max, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StatusBuildUp3Max, value.NativePtr);
		}
	}

	public FGameplayAttributeData StatusBuildUp3
	{
		get
		{
			FastCheckIsValid();
			return _StatusBuildUp3 ?? (_StatusBuildUp3 = new FGameplayAttributeData(NativePtr + __PropertyOffset_StatusBuildUp3, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StatusBuildUp3, value.NativePtr);
		}
	}

	public FGameplayAttributeData StatusBuildUp4Max
	{
		get
		{
			FastCheckIsValid();
			return _StatusBuildUp4Max ?? (_StatusBuildUp4Max = new FGameplayAttributeData(NativePtr + __PropertyOffset_StatusBuildUp4Max, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StatusBuildUp4Max, value.NativePtr);
		}
	}

	public FGameplayAttributeData StatusBuildUp4
	{
		get
		{
			FastCheckIsValid();
			return _StatusBuildUp4 ?? (_StatusBuildUp4 = new FGameplayAttributeData(NativePtr + __PropertyOffset_StatusBuildUp4, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StatusBuildUp4, value.NativePtr);
		}
	}

	public FGameplayAttributeData StatusBuildUp5Max
	{
		get
		{
			FastCheckIsValid();
			return _StatusBuildUp5Max ?? (_StatusBuildUp5Max = new FGameplayAttributeData(NativePtr + __PropertyOffset_StatusBuildUp5Max, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StatusBuildUp5Max, value.NativePtr);
		}
	}

	public FGameplayAttributeData StatusBuildUp5
	{
		get
		{
			FastCheckIsValid();
			return _StatusBuildUp5 ?? (_StatusBuildUp5 = new FGameplayAttributeData(NativePtr + __PropertyOffset_StatusBuildUp5, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_StatusBuildUp5, value.NativePtr);
		}
	}

	public FGameplayAttributeData RageMax
	{
		get
		{
			FastCheckIsValid();
			return _RageMax ?? (_RageMax = new FGameplayAttributeData(NativePtr + __PropertyOffset_RageMax, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_RageMax, value.NativePtr);
		}
	}

	public FGameplayAttributeData Rage
	{
		get
		{
			FastCheckIsValid();
			return _Rage ?? (_Rage = new FGameplayAttributeData(NativePtr + __PropertyOffset_Rage, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_Rage, value.NativePtr);
		}
	}

	public FGameplayAttributeData RageRecover
	{
		get
		{
			FastCheckIsValid();
			return _RageRecover ?? (_RageRecover = new FGameplayAttributeData(NativePtr + __PropertyOffset_RageRecover, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_RageRecover, value.NativePtr);
		}
	}

	public FGameplayAttributeData RagePunishTime
	{
		get
		{
			FastCheckIsValid();
			return _RagePunishTime ?? (_RagePunishTime = new FGameplayAttributeData(NativePtr + __PropertyOffset_RagePunishTime, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_RagePunishTime, value.NativePtr);
		}
	}

	public FGameplayAttributeData RageChange
	{
		get
		{
			FastCheckIsValid();
			return _RageChange ?? (_RageChange = new FGameplayAttributeData(NativePtr + __PropertyOffset_RageChange, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_RageChange, value.NativePtr);
		}
	}

	public FGameplayAttributeData RageReduce
	{
		get
		{
			FastCheckIsValid();
			return _RageReduce ?? (_RageReduce = new FGameplayAttributeData(NativePtr + __PropertyOffset_RageReduce, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_RageReduce, value.NativePtr);
		}
	}

	public FGameplayAttributeData ToughRecoverDelayTime
	{
		get
		{
			FastCheckIsValid();
			return _ToughRecoverDelayTime ?? (_ToughRecoverDelayTime = new FGameplayAttributeData(NativePtr + __PropertyOffset_ToughRecoverDelayTime, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ToughRecoverDelayTime, value.NativePtr);
		}
	}

	public FGameplayAttributeData Jump
	{
		get
		{
			FastCheckIsValid();
			return _Jump ?? (_Jump = new FGameplayAttributeData(NativePtr + __PropertyOffset_Jump, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_Jump, value.NativePtr);
		}
	}

	public FGameplayAttributeData ParalysisTimeMax
	{
		get
		{
			FastCheckIsValid();
			return _ParalysisTimeMax ?? (_ParalysisTimeMax = new FGameplayAttributeData(NativePtr + __PropertyOffset_ParalysisTimeMax, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ParalysisTimeMax, value.NativePtr);
		}
	}

	public FGameplayAttributeData ParalysisTime
	{
		get
		{
			FastCheckIsValid();
			return _ParalysisTime ?? (_ParalysisTime = new FGameplayAttributeData(NativePtr + __PropertyOffset_ParalysisTime, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ParalysisTime, value.NativePtr);
		}
	}

	public FGameplayAttributeData ParalysisTimeRecover
	{
		get
		{
			FastCheckIsValid();
			return _ParalysisTimeRecover ?? (_ParalysisTimeRecover = new FGameplayAttributeData(NativePtr + __PropertyOffset_ParalysisTimeRecover, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ParalysisTimeRecover, value.NativePtr);
		}
	}

	public FGameplayAttributeData WeaknessBuildUp
	{
		get
		{
			FastCheckIsValid();
			return _WeaknessBuildUp ?? (_WeaknessBuildUp = new FGameplayAttributeData(NativePtr + __PropertyOffset_WeaknessBuildUp, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_WeaknessBuildUp, value.NativePtr);
		}
	}

	public FGameplayAttributeData WeaknessBuildUpMax
	{
		get
		{
			FastCheckIsValid();
			return _WeaknessBuildUpMax ?? (_WeaknessBuildUpMax = new FGameplayAttributeData(NativePtr + __PropertyOffset_WeaknessBuildUpMax, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_WeaknessBuildUpMax, value.NativePtr);
		}
	}

	public FGameplayAttributeData WeaknessTotalBonus
	{
		get
		{
			FastCheckIsValid();
			return _WeaknessTotalBonus ?? (_WeaknessTotalBonus = new FGameplayAttributeData(NativePtr + __PropertyOffset_WeaknessTotalBonus, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_WeaknessTotalBonus, value.NativePtr);
		}
	}

	public FGameplayAttributeData WeaknessTotalResist
	{
		get
		{
			FastCheckIsValid();
			return _WeaknessTotalResist ?? (_WeaknessTotalResist = new FGameplayAttributeData(NativePtr + __PropertyOffset_WeaknessTotalResist, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_WeaknessTotalResist, value.NativePtr);
		}
	}

	public FGameplayAttributeData ServerSpecialEnergy1Max
	{
		get
		{
			FastCheckIsValid();
			return _ServerSpecialEnergy1Max ?? (_ServerSpecialEnergy1Max = new FGameplayAttributeData(NativePtr + __PropertyOffset_ServerSpecialEnergy1Max, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ServerSpecialEnergy1Max, value.NativePtr);
		}
	}

	public FGameplayAttributeData ServerSpecialEnergy1
	{
		get
		{
			FastCheckIsValid();
			return _ServerSpecialEnergy1 ?? (_ServerSpecialEnergy1 = new FGameplayAttributeData(NativePtr + __PropertyOffset_ServerSpecialEnergy1, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FGameplayAttributeData.StaticStruct(), NativePtr + __PropertyOffset_ServerSpecialEnergy1, value.NativePtr);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBaseAttributeSet()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBaseAttributeSet(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetReduceMax(float InReduceMax);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetElementPowerMax(float InElementPowerMax);

	public void SetAttributeValue(int AttributeType, float BaseValue, float CurrentValue)
	{
		__SetAttributeValue_Internal(NativePtr, AttributeType, BaseValue, CurrentValue);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetAttackSpeedMax(float InMaxSpeed);

	public bool GetAttributeData(int AttributeType, ref FGameplayAttributeData? AttributeData)
	{
		return __GetAttributeData_Internal(NativePtr, AttributeType, (AttributeData ?? new FGameplayAttributeData()).NativePtr);
	}

	public float GetAttributeCurrentValueById(int AttributeType)
	{
		return __GetAttributeCurrentValueById_Internal(NativePtr, AttributeType);
	}

	public float GetAttributeBaseValueById(int AttributeType)
	{
		return __GetAttributeBaseValueById_Internal(NativePtr, AttributeType);
	}

	public bool CopyAllAttribute(UBaseAttributeSet? AttributeSet)
	{
		return __CopyAllAttribute_Internal(NativePtr, AttributeSet?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAttributeValue_Internal(nint @this, int AttributeType, float BaseValue, float CurrentValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetAttributeData_Internal(nint @this, int AttributeType, nint AttributeData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAttributeCurrentValueById_Internal(nint @this, int AttributeType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAttributeBaseValueById_Internal(nint @this, int AttributeType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CopyAllAttribute_Internal(nint @this, nint AttributeSet);

	static UBaseAttributeSet()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.BaseAttributeSet");
	}

	protected UBaseAttributeSet(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
