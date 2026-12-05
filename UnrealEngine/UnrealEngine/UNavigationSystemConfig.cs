#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.NavigationSystemConfig")]
[UnrealStructLayout(104, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 104)]
public class UNavigationSystemConfig : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.NavigationSystemConfig";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_NavigationSystemClass;

	private FSoftClassPath? _NavigationSystemClass;

	internal static int __PropertyOffset_DefaultAgentName;

	internal static int __PropertyOffset_bEnableNavMeshMultiPlatform;

	internal static byte __PropertyMask_bEnableNavMeshMultiPlatform;

	internal static int __PropertyOffset_bIsOverriden;

	internal static byte __PropertyMask_bIsOverriden;

	public FSoftClassPath NavigationSystemClass
	{
		get
		{
			FastCheckIsValid();
			return _NavigationSystemClass ?? (_NavigationSystemClass = new FSoftClassPath(NativePtr + __PropertyOffset_NavigationSystemClass, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftClassPath.StaticStruct(), NativePtr + __PropertyOffset_NavigationSystemClass, value.NativePtr);
		}
	}

	public unsafe FName DefaultAgentName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_DefaultAgentName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_DefaultAgentName) = value;
		}
	}

	public unsafe bool bEnableNavMeshMultiPlatform
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableNavMeshMultiPlatform) & __PropertyMask_bEnableNavMeshMultiPlatform) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableNavMeshMultiPlatform) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableNavMeshMultiPlatform) & ~__PropertyMask_bEnableNavMeshMultiPlatform) | (value ? __PropertyMask_bEnableNavMeshMultiPlatform : 0));
		}
	}

	public unsafe bool bIsOverriden
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsOverriden) & __PropertyMask_bIsOverriden) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsOverriden) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsOverriden) & ~__PropertyMask_bIsOverriden) | (value ? __PropertyMask_bIsOverriden : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UNavigationSystemConfig()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UNavigationSystemConfig(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UNavigationSystemConfig()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.NavigationSystemConfig");
	}

	protected UNavigationSystemConfig(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
