using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimBlueprint")]
[UnrealStructLayout(1456, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1456)]
public class UAnimBlueprint : UBlueprint, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.AnimBlueprint";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TargetSkeleton;

	internal static int __PropertyOffset_bUseMultiThreadedAnimationUpdate;

	internal static int __PropertyOffset_bWarnAboutBlueprintUsage;

	public unsafe USkeleton? TargetSkeleton
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeleton>((void**)(NativePtr + __PropertyOffset_TargetSkeleton));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_TargetSkeleton), value);
		}
	}

	public unsafe bool bUseMultiThreadedAnimationUpdate
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseMultiThreadedAnimationUpdate);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseMultiThreadedAnimationUpdate) = value;
		}
	}

	public unsafe bool bWarnAboutBlueprintUsage
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bWarnAboutBlueprintUsage);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bWarnAboutBlueprintUsage) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAnimBlueprint()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAnimBlueprint(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UAnimBlueprint()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.AnimBlueprint");
	}

	protected UAnimBlueprint(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
