#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_DA_Skill")]
[UnrealStructLayout(400, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 400)]
public abstract class UKSC_DA_Skill : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_DA_Skill";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RuntimeClass;

	internal static int __PropertyOffset_TargetNum;

	internal static int __PropertyOffset_CheckTarget;

	internal static int __PropertyOffset_CheckTargetVisible;

	internal static int __PropertyOffset_GenerateStateEvent;

	internal static int __PropertyOffset_IsAutoCast;

	internal static int __PropertyOffset_UseAttrCD;

	internal static int __PropertyOffset_CoolDown;

	internal static int __PropertyOffset_CostMP;

	internal static int __PropertyOffset_PreDelay;

	internal static int __PropertyOffset_PreCastDelay;

	internal static int __PropertyOffset_PostDelay;

	internal static int __PropertyOffset_SkillCompSleep;

	internal static int __PropertyOffset_CastRange;

	internal static int __PropertyOffset_UseCustomCost;

	internal static int __PropertyOffset_CustomCostType;

	internal static int __PropertyOffset_CustomCostValue;

	internal static int __PropertyOffset_Damage;

	private FKSCDamage? _Damage;

	internal static int __PropertyOffset_DamageID;

	internal static int __PropertyOffset_DamageMaterial;

	internal static int __PropertyOffset_AddBuff;

	internal static int __PropertyOffset_AddBuffs;

	private TArray<UKSC_DA_Buff>? _AddBuffs;

	internal static int __PropertyOffset_KuroSkillFX;

	internal static int __PropertyOffset_KuroSkillFX_Offset;

	internal static int __PropertyOffset_KuroSkillFX_BindingTarget;

	internal static int __PropertyOffset_KuroCastFX;

	internal static int __PropertyOffset_KuroCastFX_Offset;

	internal static int __PropertyOffset_KuroCastFX_BindingTarget;

	internal static int __PropertyOffset_KuroHitFX_MaxNum;

	internal static int __PropertyOffset_KuroHitFX;

	internal static int __PropertyOffset_KuroHitFX_Offset;

	public unsafe TSubclassOf<UKSC_Skill> RuntimeClass
	{
		get
		{
			return *(TSubclassOf<UKSC_Skill>*)(NativePtr + __PropertyOffset_RuntimeClass);
		}
		set
		{
			*(TSubclassOf<UKSC_Skill>*)(NativePtr + __PropertyOffset_RuntimeClass) = value;
		}
	}

	public unsafe int TargetNum
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_TargetNum);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_TargetNum) = value;
		}
	}

	public unsafe bool CheckTarget
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_CheckTarget);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_CheckTarget) = value;
		}
	}

	public unsafe bool CheckTargetVisible
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_CheckTargetVisible);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_CheckTargetVisible) = value;
		}
	}

	public unsafe bool GenerateStateEvent
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_GenerateStateEvent);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_GenerateStateEvent) = value;
		}
	}

	public unsafe bool IsAutoCast
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsAutoCast);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsAutoCast) = value;
		}
	}

	public unsafe bool UseAttrCD
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseAttrCD);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseAttrCD) = value;
		}
	}

	public unsafe float CoolDown
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CoolDown);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CoolDown) = value;
		}
	}

	public unsafe float CostMP
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CostMP);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CostMP) = value;
		}
	}

	public unsafe float PreDelay
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PreDelay);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PreDelay) = value;
		}
	}

	public unsafe float PreCastDelay
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PreCastDelay);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PreCastDelay) = value;
		}
	}

	public unsafe float PostDelay
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PostDelay);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PostDelay) = value;
		}
	}

	public unsafe float SkillCompSleep
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SkillCompSleep);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SkillCompSleep) = value;
		}
	}

	public unsafe float CastRange
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CastRange);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CastRange) = value;
		}
	}

	public unsafe bool UseCustomCost
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseCustomCost);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseCustomCost) = value;
		}
	}

	public unsafe EKSC_AttrType CustomCostType
	{
		get
		{
			return *(EKSC_AttrType*)(NativePtr + __PropertyOffset_CustomCostType);
		}
		set
		{
			*(EKSC_AttrType*)(NativePtr + __PropertyOffset_CustomCostType) = value;
		}
	}

	public unsafe float CustomCostValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CustomCostValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CustomCostValue) = value;
		}
	}

	public FKSCDamage Damage
	{
		get
		{
			FastCheckIsValid();
			return _Damage ?? (_Damage = new FKSCDamage(NativePtr + __PropertyOffset_Damage, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FKSCDamage.StaticStruct(), NativePtr + __PropertyOffset_Damage, value.NativePtr);
		}
	}

	public unsafe int DamageID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DamageID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DamageID) = value;
		}
	}

	public unsafe bool DamageMaterial
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_DamageMaterial);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_DamageMaterial) = value;
		}
	}

	public unsafe UKSC_DA_Buff? AddBuff
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_DA_Buff>((void**)(NativePtr + __PropertyOffset_AddBuff));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AddBuff), value);
		}
	}

	public TArray<UKSC_DA_Buff> AddBuffs
	{
		get
		{
			FastCheckIsValid();
			return _AddBuffs ?? (_AddBuffs = new TArray<UKSC_DA_Buff>(NativePtr + __PropertyOffset_AddBuffs, this));
		}
		set
		{
			AddBuffs.CopyAssign(value);
		}
	}

	public unsafe UEffectModelBase? KuroSkillFX
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(NativePtr + __PropertyOffset_KuroSkillFX));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KuroSkillFX), value);
		}
	}

	public unsafe FTransform KuroSkillFX_Offset
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_KuroSkillFX_Offset);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_KuroSkillFX_Offset) = value;
		}
	}

	public unsafe bool KuroSkillFX_BindingTarget
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_KuroSkillFX_BindingTarget);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_KuroSkillFX_BindingTarget) = value;
		}
	}

	public unsafe UEffectModelBase? KuroCastFX
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(NativePtr + __PropertyOffset_KuroCastFX));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KuroCastFX), value);
		}
	}

	public unsafe FTransform KuroCastFX_Offset
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_KuroCastFX_Offset);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_KuroCastFX_Offset) = value;
		}
	}

	public unsafe bool KuroCastFX_BindingTarget
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_KuroCastFX_BindingTarget);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_KuroCastFX_BindingTarget) = value;
		}
	}

	public unsafe int KuroHitFX_MaxNum
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_KuroHitFX_MaxNum);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_KuroHitFX_MaxNum) = value;
		}
	}

	public unsafe UEffectModelBase? KuroHitFX
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UEffectModelBase>((void**)(NativePtr + __PropertyOffset_KuroHitFX));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_KuroHitFX), value);
		}
	}

	public unsafe FTransform KuroHitFX_Offset
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_KuroHitFX_Offset);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_KuroHitFX_Offset) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UKSC_DA_Skill()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_DA_Skill");
	}

	protected UKSC_DA_Skill()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UKSC_DA_Skill(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
