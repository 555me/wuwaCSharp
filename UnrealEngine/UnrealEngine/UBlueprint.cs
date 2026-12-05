#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Blueprint")]
[UnrealStructLayout(1240, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1240)]
public class UBlueprint : UBlueprintCore, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.Blueprint";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ParentClass;

	internal static int __PropertyOffset_bRecompileOnLoad;

	internal static byte __PropertyMask_bRecompileOnLoad;

	internal static int __PropertyOffset_bHasBeenRegenerated;

	internal static byte __PropertyMask_bHasBeenRegenerated;

	internal static int __PropertyOffset_bIsRegeneratingOnLoad;

	internal static byte __PropertyMask_bIsRegeneratingOnLoad;

	internal static int __PropertyOffset_BlueprintSystemVersion;

	internal static int __PropertyOffset_ComponentTemplates;

	private TArray<UActorComponent>? _ComponentTemplates;

	public unsafe UClassStackOnlyPtr ParentClass
	{
		get
		{
			return *(UClassStackOnlyPtr*)(NativePtr + __PropertyOffset_ParentClass);
		}
		set
		{
			*(UClassStackOnlyPtr*)(NativePtr + __PropertyOffset_ParentClass) = value;
		}
	}

	public unsafe bool bRecompileOnLoad
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRecompileOnLoad) & __PropertyMask_bRecompileOnLoad) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRecompileOnLoad) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRecompileOnLoad) & ~__PropertyMask_bRecompileOnLoad) | (value ? __PropertyMask_bRecompileOnLoad : 0));
		}
	}

	public unsafe bool bHasBeenRegenerated
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHasBeenRegenerated) & __PropertyMask_bHasBeenRegenerated) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHasBeenRegenerated) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHasBeenRegenerated) & ~__PropertyMask_bHasBeenRegenerated) | (value ? __PropertyMask_bHasBeenRegenerated : 0));
		}
	}

	public unsafe bool bIsRegeneratingOnLoad
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsRegeneratingOnLoad) & __PropertyMask_bIsRegeneratingOnLoad) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsRegeneratingOnLoad) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsRegeneratingOnLoad) & ~__PropertyMask_bIsRegeneratingOnLoad) | (value ? __PropertyMask_bIsRegeneratingOnLoad : 0));
		}
	}

	public unsafe int BlueprintSystemVersion
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_BlueprintSystemVersion);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_BlueprintSystemVersion) = value;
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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBlueprint()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBlueprint(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UBlueprint()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Blueprint");
	}

	protected UBlueprint(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
