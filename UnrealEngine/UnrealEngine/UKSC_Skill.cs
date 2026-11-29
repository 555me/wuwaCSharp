#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_Skill")]
[UnrealStructLayout(168, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 168)]
public abstract class UKSC_Skill : UKSC_BaseObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_Skill";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DaSkill_;

	internal static int __PropertyOffset_Caster_;

	internal static int __PropertyOffset_Target_;

	internal static int __PropertyOffset_Targets_;

	private TArray<UKSC_SkillComp>? _Targets_;

	internal static int __PropertyOffset_SkillState_;

	public unsafe UKSC_DA_Skill? DaSkill_
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_DA_Skill>((void**)(NativePtr + __PropertyOffset_DaSkill_));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DaSkill_), value);
		}
	}

	public unsafe UKSC_SkillComp? Caster_
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_SkillComp>((void**)(NativePtr + __PropertyOffset_Caster_));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Caster_), value);
		}
	}

	public unsafe UKSC_SkillComp? Target_
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_SkillComp>((void**)(NativePtr + __PropertyOffset_Target_));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Target_), value);
		}
	}

	public TArray<UKSC_SkillComp> Targets_
	{
		get
		{
			FastCheckIsValid();
			return _Targets_ ?? (_Targets_ = new TArray<UKSC_SkillComp>(NativePtr + __PropertyOffset_Targets_, this));
		}
		set
		{
			Targets_.CopyAssign(value);
		}
	}

	public unsafe EKSC_Skill_State SkillState_
	{
		get
		{
			return *(EKSC_Skill_State*)(NativePtr + __PropertyOffset_SkillState_);
		}
		set
		{
			*(EKSC_Skill_State*)(NativePtr + __PropertyOffset_SkillState_) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public float GetSkillCoolDownRemain()
	{
		return __GetSkillCoolDownRemain_Internal(NativePtr);
	}

	public float GetSkillCoolDownMax()
	{
		return __GetSkillCoolDownMax_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSkillCoolDownRemain_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSkillCoolDownMax_Internal(nint @this);

	static UKSC_Skill()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_Skill");
	}

	protected UKSC_Skill()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UKSC_Skill(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
