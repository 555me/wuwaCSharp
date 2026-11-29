#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_SkillComp")]
[UnrealStructLayout(2120, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2120)]
public class UKSC_SkillComp : UKSC_CompBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_SkillComp";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_AttrSet_;

	internal static int __PropertyOffset_SkillMap;

	private TMap<UKSC_DA_Skill, UKSC_Skill>? _SkillMap;

	internal static int __PropertyOffset_Skills_;

	private TArray<UKSC_Skill>? _Skills_;

	internal static int __PropertyOffset_ToActiveSkills_;

	private TSet<UKSC_Skill>? _ToActiveSkills_;

	internal static int __PropertyOffset_OnKSCBuffChange;

	private FOnKSCBuffChange? _OnKSCBuffChange;

	internal static int __PropertyOffset_StopCastSkill;

	private TSet<UObject>? _StopCastSkill;

	internal static int __PropertyOffset_InvisibleTagMap;

	private TMap<UObject, FGameplayTagContainer>? _InvisibleTagMap;

	internal static int __PropertyOffset_UnattackableSet;

	private TSet<UObject>? _UnattackableSet;

	internal static int __PropertyOffset_ImmuneBuffMap;

	private TMap<UObject, FGameplayTagContainer>? _ImmuneBuffMap;

	public unsafe UKSC_AttrSet? AttrSet_
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_AttrSet>((void**)(NativePtr + __PropertyOffset_AttrSet_));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AttrSet_), value);
		}
	}

	public TMap<UKSC_DA_Skill, UKSC_Skill> SkillMap
	{
		get
		{
			FastCheckIsValid();
			return _SkillMap ?? (_SkillMap = new TMap<UKSC_DA_Skill, UKSC_Skill>(NativePtr + __PropertyOffset_SkillMap, this));
		}
		set
		{
			SkillMap.CopyAssign(value);
		}
	}

	public TArray<UKSC_Skill> Skills_
	{
		get
		{
			FastCheckIsValid();
			return _Skills_ ?? (_Skills_ = new TArray<UKSC_Skill>(NativePtr + __PropertyOffset_Skills_, this));
		}
		set
		{
			Skills_.CopyAssign(value);
		}
	}

	public TSet<UKSC_Skill> ToActiveSkills_
	{
		get
		{
			FastCheckIsValid();
			return _ToActiveSkills_ ?? (_ToActiveSkills_ = new TSet<UKSC_Skill>(NativePtr + __PropertyOffset_ToActiveSkills_, this));
		}
		set
		{
			ToActiveSkills_.CopyAssign(value);
		}
	}

	public FOnKSCBuffChange OnKSCBuffChange
	{
		get
		{
			FastCheckIsValid();
			return _OnKSCBuffChange ?? (_OnKSCBuffChange = new FOnKSCBuffChange(NativePtr + __PropertyOffset_OnKSCBuffChange, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnKSCBuffChange, value?.NativePtr ?? 0);
		}
	}

	public TSet<UObject> StopCastSkill
	{
		get
		{
			FastCheckIsValid();
			return _StopCastSkill ?? (_StopCastSkill = new TSet<UObject>(NativePtr + __PropertyOffset_StopCastSkill, this));
		}
		set
		{
			StopCastSkill.CopyAssign(value);
		}
	}

	public TMap<UObject, FGameplayTagContainer> InvisibleTagMap
	{
		get
		{
			FastCheckIsValid();
			return _InvisibleTagMap ?? (_InvisibleTagMap = new TMap<UObject, FGameplayTagContainer>(NativePtr + __PropertyOffset_InvisibleTagMap, this));
		}
		set
		{
			InvisibleTagMap.CopyAssign(value);
		}
	}

	public TSet<UObject> UnattackableSet
	{
		get
		{
			FastCheckIsValid();
			return _UnattackableSet ?? (_UnattackableSet = new TSet<UObject>(NativePtr + __PropertyOffset_UnattackableSet, this));
		}
		set
		{
			UnattackableSet.CopyAssign(value);
		}
	}

	public TMap<UObject, FGameplayTagContainer> ImmuneBuffMap
	{
		get
		{
			FastCheckIsValid();
			return _ImmuneBuffMap ?? (_ImmuneBuffMap = new TMap<UObject, FGameplayTagContainer>(NativePtr + __PropertyOffset_ImmuneBuffMap, this));
		}
		set
		{
			ImmuneBuffMap.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_SkillComp()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_SkillComp(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public float GetSkillCollDown()
	{
		return __GetSkillCollDown_Internal(NativePtr);
	}

	public void GetAllBuffs(ref TMap<UKSC_DA_Buff, int>? OutBuffs)
	{
		__GetAllBuffs_Internal(NativePtr, (OutBuffs ?? new TMap<UKSC_DA_Buff, int>()).NativeMapPtr);
	}

	public void Debug_GetAllBuffInfo(ref TArray<string>? OutBuffs)
	{
		__Debug_GetAllBuffInfo_Internal(NativePtr, (OutBuffs ?? new TArray<string>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSkillCollDown_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllBuffs_Internal(nint @this, nint OutBuffs);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Debug_GetAllBuffInfo_Internal(nint @this, nint OutBuffs);

	static UKSC_SkillComp()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_SkillComp");
	}

	protected UKSC_SkillComp(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
