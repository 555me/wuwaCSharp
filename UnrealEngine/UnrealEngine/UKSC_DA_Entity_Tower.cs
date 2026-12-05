#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_DA_Entity_Tower")]
[UnrealStructLayout(480, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 480)]
public class UKSC_DA_Entity_Tower : UKSC_DA_Entity, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_DA_Entity_Tower";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SkillStateMap;

	private TMap<EKSC_Skill_State, FName>? _SkillStateMap;

	public TMap<EKSC_Skill_State, FName> SkillStateMap
	{
		get
		{
			FastCheckIsValid();
			return _SkillStateMap ?? (_SkillStateMap = new TMap<EKSC_Skill_State, FName>(NativePtr + __PropertyOffset_SkillStateMap, this));
		}
		set
		{
			SkillStateMap.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_DA_Entity_Tower()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_DA_Entity_Tower(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKSC_DA_Entity_Tower()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_DA_Entity_Tower");
	}

	protected UKSC_DA_Entity_Tower(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
