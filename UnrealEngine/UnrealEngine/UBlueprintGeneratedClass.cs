#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.BlueprintGeneratedClass")]
[UnrealStructLayout(1512, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1512)]
public class UBlueprintGeneratedClass : UClass, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.BlueprintGeneratedClass";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NumReplicatedProperties;

	internal static int __PropertyOffset_bHasNativizedParent;

	internal static byte __PropertyMask_bHasNativizedParent;

	internal static int __PropertyOffset_bHasCookedComponentInstancingData;

	internal static byte __PropertyMask_bHasCookedComponentInstancingData;

	internal static int __PropertyOffset_ComponentTemplates;

	private TArray<UActorComponent>? _ComponentTemplates;

	internal static int __PropertyOffset_UberGraphFramePointerProperty_DEPRECATED;

	internal static int __PropertyOffset_UberGraphFunction;

	public unsafe int NumReplicatedProperties
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_NumReplicatedProperties);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_NumReplicatedProperties) = value;
		}
	}

	public unsafe bool bHasNativizedParent
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasNativizedParent) & __PropertyMask_bHasNativizedParent) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasNativizedParent) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasNativizedParent) & ~__PropertyMask_bHasNativizedParent) | (value ? __PropertyMask_bHasNativizedParent : 0));
		}
	}

	public unsafe bool bHasCookedComponentInstancingData
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasCookedComponentInstancingData) & __PropertyMask_bHasCookedComponentInstancingData) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasCookedComponentInstancingData) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasCookedComponentInstancingData) & ~__PropertyMask_bHasCookedComponentInstancingData) | (value ? __PropertyMask_bHasCookedComponentInstancingData : 0));
		}
	}

	public TArray<UActorComponent> ComponentTemplates
	{
		get
		{
			FastCheckIsValid();
			return _ComponentTemplates ?? (_ComponentTemplates = new TArray<UActorComponent>(NativePtr + __PropertyOffset_ComponentTemplates, this));
		}
		set
		{
			ComponentTemplates.CopyAssign(value);
		}
	}

	public unsafe UStructProperty? UberGraphFramePointerProperty_DEPRECATED
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStructProperty>((void**)(NativePtr + __PropertyOffset_UberGraphFramePointerProperty_DEPRECATED));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_UberGraphFramePointerProperty_DEPRECATED), value);
		}
	}

	public unsafe UFunction? UberGraphFunction
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UFunction>((void**)(NativePtr + __PropertyOffset_UberGraphFunction));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_UberGraphFunction), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBlueprintGeneratedClass()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBlueprintGeneratedClass(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UBlueprintGeneratedClass()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.BlueprintGeneratedClass");
	}

	protected UBlueprintGeneratedClass(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
