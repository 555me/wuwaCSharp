using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/NavigationSystem.NavigationData")]
[UnrealStructLayout(1632, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1632)]
public abstract class ANavigationData : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/NavigationSystem.NavigationData";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RenderingComp;

	internal static int __PropertyOffset_bEnableDrawing;

	internal static byte __PropertyMask_bEnableDrawing;

	internal static int __PropertyOffset_bForceRebuildOnLoad;

	internal static byte __PropertyMask_bForceRebuildOnLoad;

	internal static int __PropertyOffset_bAutoDestroyWhenNoNavigation;

	internal static byte __PropertyMask_bAutoDestroyWhenNoNavigation;

	internal static int __PropertyOffset_bCanBeMainNavData;

	internal static byte __PropertyMask_bCanBeMainNavData;

	internal static int __PropertyOffset_bCanSpawnOnRebuild;

	internal static byte __PropertyMask_bCanSpawnOnRebuild;

	internal static int __PropertyOffset_bRebuildAtRuntime_DEPRECATED;

	internal static byte __PropertyMask_bRebuildAtRuntime_DEPRECATED;

	internal static int __PropertyOffset_ObservedPathsTickInterval;

	internal static int __PropertyOffset_DataVersion;

	public unsafe UPrimitiveComponent? RenderingComp
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPrimitiveComponent>((void**)(NativePtr + __PropertyOffset_RenderingComp));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RenderingComp), value);
		}
	}

	public unsafe bool bEnableDrawing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableDrawing) & __PropertyMask_bEnableDrawing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableDrawing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableDrawing) & ~__PropertyMask_bEnableDrawing) | (value ? __PropertyMask_bEnableDrawing : 0));
		}
	}

	public unsafe bool bForceRebuildOnLoad
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bForceRebuildOnLoad) & __PropertyMask_bForceRebuildOnLoad) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bForceRebuildOnLoad) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bForceRebuildOnLoad) & ~__PropertyMask_bForceRebuildOnLoad) | (value ? __PropertyMask_bForceRebuildOnLoad : 0));
		}
	}

	public unsafe bool bAutoDestroyWhenNoNavigation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoDestroyWhenNoNavigation) & __PropertyMask_bAutoDestroyWhenNoNavigation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoDestroyWhenNoNavigation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoDestroyWhenNoNavigation) & ~__PropertyMask_bAutoDestroyWhenNoNavigation) | (value ? __PropertyMask_bAutoDestroyWhenNoNavigation : 0));
		}
	}

	public unsafe bool bCanBeMainNavData
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCanBeMainNavData) & __PropertyMask_bCanBeMainNavData) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCanBeMainNavData) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCanBeMainNavData) & ~__PropertyMask_bCanBeMainNavData) | (value ? __PropertyMask_bCanBeMainNavData : 0));
		}
	}

	public unsafe bool bCanSpawnOnRebuild
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCanSpawnOnRebuild) & __PropertyMask_bCanSpawnOnRebuild) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCanSpawnOnRebuild) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCanSpawnOnRebuild) & ~__PropertyMask_bCanSpawnOnRebuild) | (value ? __PropertyMask_bCanSpawnOnRebuild : 0));
		}
	}

	public unsafe bool bRebuildAtRuntime_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bRebuildAtRuntime_DEPRECATED) & __PropertyMask_bRebuildAtRuntime_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bRebuildAtRuntime_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bRebuildAtRuntime_DEPRECATED) & ~__PropertyMask_bRebuildAtRuntime_DEPRECATED) | (value ? __PropertyMask_bRebuildAtRuntime_DEPRECATED : 0));
		}
	}

	public unsafe float ObservedPathsTickInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ObservedPathsTickInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ObservedPathsTickInterval) = value;
		}
	}

	public unsafe uint DataVersion
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_DataVersion);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_DataVersion) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static ANavigationData()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/NavigationSystem.NavigationData");
	}

	protected ANavigationData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ANavigationData(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
