#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroSimpleCombat.KSC_DamageHandler_WF")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 72)]
public class UKSC_DamageHandler_WF : UKSC_DamageHandler, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroSimpleCombat.KSC_DamageHandler_WF";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Shape2DWorld;

	internal static int __PropertyOffset_TempSkillComps;

	private TArray<UKSC_SkillComp>? _TempSkillComps;

	public unsafe UKSC_Shape2D_World? Shape2DWorld
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKSC_Shape2D_World>((void**)(NativePtr + __PropertyOffset_Shape2DWorld));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Shape2DWorld), value);
		}
	}

	public TArray<UKSC_SkillComp> TempSkillComps
	{
		get
		{
			FastCheckIsValid();
			return _TempSkillComps ?? (_TempSkillComps = new TArray<UKSC_SkillComp>(NativePtr + __PropertyOffset_TempSkillComps, this));
		}
		set
		{
			TempSkillComps.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKSC_DamageHandler_WF()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKSC_DamageHandler_WF(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKSC_DamageHandler_WF()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroSimpleCombat.KSC_DamageHandler_WF");
	}

	protected UKSC_DamageHandler_WF(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
