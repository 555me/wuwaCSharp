#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.LevelStreaming")]
[UnrealStructLayout(480, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 480)]
public abstract class ULevelStreaming : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.LevelStreaming";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_WorldAsset;

	internal static int __PropertyOffset_StreamingPriority;

	internal static int __PropertyOffset_PackageNameToLoad;

	internal static int __PropertyOffset_LODPackageNames;

	private TArray<FName>? _LODPackageNames;

	internal static int __PropertyOffset_LevelTransform;

	internal static int __PropertyOffset_bClientOnlyVisible;

	internal static int __PropertyOffset_LevelLODIndex;

	internal static int __PropertyOffset_bShouldBeVisible;

	internal static byte __PropertyMask_bShouldBeVisible;

	internal static int __PropertyOffset_bShouldBeLoaded;

	internal static byte __PropertyMask_bShouldBeLoaded;

	internal static int __PropertyOffset_bLocked;

	internal static byte __PropertyMask_bLocked;

	internal static int __PropertyOffset_bIsStatic;

	internal static byte __PropertyMask_bIsStatic;

	internal static int __PropertyOffset_bShouldBlockOnLoad;

	internal static byte __PropertyMask_bShouldBlockOnLoad;

	internal static int __PropertyOffset_bShouldBlockOnUnload;

	internal static byte __PropertyMask_bShouldBlockOnUnload;

	internal static int __PropertyOffset_bDisableDistanceStreaming;

	internal static byte __PropertyMask_bDisableDistanceStreaming;

	internal static int __PropertyOffset_bDrawOnLevelStatusMap;

	internal static byte __PropertyMask_bDrawOnLevelStatusMap;

	internal static int __PropertyOffset_LevelColor;

	internal static int __PropertyOffset_MinTimeBetweenVolumeUnloadRequests;

	internal static int __PropertyOffset_OnLevelLoaded;

	private FLevelStreamingLoadedStatus? _OnLevelLoaded;

	internal static int __PropertyOffset_OnLevelUnloaded;

	private FLevelStreamingLoadedStatus? _OnLevelUnloaded;

	internal static int __PropertyOffset_OnLevelShown;

	private FLevelStreamingVisibilityStatus? _OnLevelShown;

	internal static int __PropertyOffset_OnLevelHidden;

	private FLevelStreamingVisibilityStatus? _OnLevelHidden;

	internal static int __PropertyOffset_LoadedLevel;

	internal static int __PropertyOffset_PendingUnloadLevel;

	public TSoftObjectPtr<UWorld> WorldAsset
	{
		get
		{
			return new TSoftObjectPtr<UWorld>(NativePtr + __PropertyOffset_WorldAsset, this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(NativePtr + __PropertyOffset_WorldAsset, value?.NativePtr ?? IntPtr.Zero);
		}
	}

	public unsafe int StreamingPriority
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_StreamingPriority);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_StreamingPriority) = value;
		}
	}

	public unsafe FName PackageNameToLoad
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_PackageNameToLoad);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_PackageNameToLoad) = value;
		}
	}

	public TArray<FName> LODPackageNames
	{
		get
		{
			FastCheckIsValid();
			return _LODPackageNames ?? (_LODPackageNames = new TArray<FName>(NativePtr + __PropertyOffset_LODPackageNames, this));
		}
		set
		{
			LODPackageNames.CopyAssign(value);
		}
	}

	public unsafe FTransform LevelTransform
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_LevelTransform);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_LevelTransform) = value;
		}
	}

	public unsafe bool bClientOnlyVisible
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bClientOnlyVisible);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bClientOnlyVisible) = value;
		}
	}

	public unsafe int LevelLODIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_LevelLODIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_LevelLODIndex) = value;
		}
	}

	public unsafe bool bShouldBeVisible
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShouldBeVisible) & __PropertyMask_bShouldBeVisible) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShouldBeVisible) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShouldBeVisible) & ~__PropertyMask_bShouldBeVisible) | (value ? __PropertyMask_bShouldBeVisible : 0));
		}
	}

	public unsafe bool bShouldBeLoaded
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShouldBeLoaded) & __PropertyMask_bShouldBeLoaded) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShouldBeLoaded) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShouldBeLoaded) & ~__PropertyMask_bShouldBeLoaded) | (value ? __PropertyMask_bShouldBeLoaded : 0));
		}
	}

	public unsafe bool bLocked
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLocked) & __PropertyMask_bLocked) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLocked) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLocked) & ~__PropertyMask_bLocked) | (value ? __PropertyMask_bLocked : 0));
		}
	}

	public unsafe bool bIsStatic
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsStatic) & __PropertyMask_bIsStatic) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsStatic) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsStatic) & ~__PropertyMask_bIsStatic) | (value ? __PropertyMask_bIsStatic : 0));
		}
	}

	public unsafe bool bShouldBlockOnLoad
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShouldBlockOnLoad) & __PropertyMask_bShouldBlockOnLoad) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShouldBlockOnLoad) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShouldBlockOnLoad) & ~__PropertyMask_bShouldBlockOnLoad) | (value ? __PropertyMask_bShouldBlockOnLoad : 0));
		}
	}

	public unsafe bool bShouldBlockOnUnload
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShouldBlockOnUnload) & __PropertyMask_bShouldBlockOnUnload) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShouldBlockOnUnload) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShouldBlockOnUnload) & ~__PropertyMask_bShouldBlockOnUnload) | (value ? __PropertyMask_bShouldBlockOnUnload : 0));
		}
	}

	public unsafe bool bDisableDistanceStreaming
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableDistanceStreaming) & __PropertyMask_bDisableDistanceStreaming) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableDistanceStreaming) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableDistanceStreaming) & ~__PropertyMask_bDisableDistanceStreaming) | (value ? __PropertyMask_bDisableDistanceStreaming : 0));
		}
	}

	public unsafe bool bDrawOnLevelStatusMap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawOnLevelStatusMap) & __PropertyMask_bDrawOnLevelStatusMap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawOnLevelStatusMap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawOnLevelStatusMap) & ~__PropertyMask_bDrawOnLevelStatusMap) | (value ? __PropertyMask_bDrawOnLevelStatusMap : 0));
		}
	}

	public unsafe FLinearColor LevelColor
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_LevelColor);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_LevelColor) = value;
		}
	}

	public unsafe float MinTimeBetweenVolumeUnloadRequests
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinTimeBetweenVolumeUnloadRequests);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinTimeBetweenVolumeUnloadRequests) = value;
		}
	}

	public FLevelStreamingLoadedStatus OnLevelLoaded
	{
		get
		{
			FastCheckIsValid();
			return _OnLevelLoaded ?? (_OnLevelLoaded = new FLevelStreamingLoadedStatus(NativePtr + __PropertyOffset_OnLevelLoaded, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnLevelLoaded, value?.NativePtr ?? 0);
		}
	}

	public FLevelStreamingLoadedStatus OnLevelUnloaded
	{
		get
		{
			FastCheckIsValid();
			return _OnLevelUnloaded ?? (_OnLevelUnloaded = new FLevelStreamingLoadedStatus(NativePtr + __PropertyOffset_OnLevelUnloaded, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnLevelUnloaded, value?.NativePtr ?? 0);
		}
	}

	public FLevelStreamingVisibilityStatus OnLevelShown
	{
		get
		{
			FastCheckIsValid();
			return _OnLevelShown ?? (_OnLevelShown = new FLevelStreamingVisibilityStatus(NativePtr + __PropertyOffset_OnLevelShown, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnLevelShown, value?.NativePtr ?? 0);
		}
	}

	public FLevelStreamingVisibilityStatus OnLevelHidden
	{
		get
		{
			FastCheckIsValid();
			return _OnLevelHidden ?? (_OnLevelHidden = new FLevelStreamingVisibilityStatus(NativePtr + __PropertyOffset_OnLevelHidden, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnLevelHidden, value?.NativePtr ?? 0);
		}
	}

	public unsafe ULevel? LoadedLevel
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULevel>((void**)(NativePtr + __PropertyOffset_LoadedLevel));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LoadedLevel), value);
		}
	}

	public unsafe ULevel? PendingUnloadLevel
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULevel>((void**)(NativePtr + __PropertyOffset_PendingUnloadLevel));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PendingUnloadLevel), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public bool ShouldBeLoaded()
	{
		return __ShouldBeLoaded_Internal(NativePtr);
	}

	public void SetShouldBeVisible(bool bInShouldBeVisible)
	{
		__SetShouldBeVisible_Internal(NativePtr, bInShouldBeVisible);
	}

	public void SetShouldBeLoaded(bool bInShouldBeLoaded)
	{
		__SetShouldBeLoaded_Internal(NativePtr, bInShouldBeLoaded);
	}

	public void SetPriority(int NewPriority)
	{
		__SetPriority_Internal(NativePtr, NewPriority);
	}

	public void SetLevelLODIndex(int LODIndex)
	{
		__SetLevelLODIndex_Internal(NativePtr, LODIndex);
	}

	public void SetIsRequestingUnloadAndRemoval(bool bInIsRequestingUnloadAndRemoval)
	{
		__SetIsRequestingUnloadAndRemoval_Internal(NativePtr, bInIsRequestingUnloadAndRemoval);
	}

	public bool IsStreamingStatePending()
	{
		return __IsStreamingStatePending_Internal(NativePtr);
	}

	public bool IsLevelVisible()
	{
		return __IsLevelVisible_Internal(NativePtr);
	}

	public bool IsLevelLoaded()
	{
		return __IsLevelLoaded_Internal(NativePtr);
	}

	public FName GetWorldAssetPackageFName()
	{
		return __GetWorldAssetPackageFName_Internal(NativePtr);
	}

	public ULevel? GetLoadedLevel()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevel>(__GetLoadedLevel_Internal(NativePtr));
	}

	public bool GetIsRequestingUnloadAndRemoval()
	{
		return __GetIsRequestingUnloadAndRemoval_Internal(NativePtr);
	}

	public unsafe ULevelStreaming? CreateInstance(string UniqueInstanceName)
	{
		FString UniqueInstanceName2 = FString.AllocTemp(UniqueInstanceName);
		ULevelStreaming? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelStreaming>(__CreateInstance_Internal(NativePtr, in UniqueInstanceName2));
		FString.NativeDestruct(&UniqueInstanceName2);
		return orCreateUObjectByNativePointer;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ShouldBeLoaded_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShouldBeVisible_Internal(nint @this, bool bInShouldBeVisible);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShouldBeLoaded_Internal(nint @this, bool bInShouldBeLoaded);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPriority_Internal(nint @this, int NewPriority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLevelLODIndex_Internal(nint @this, int LODIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsRequestingUnloadAndRemoval_Internal(nint @this, bool bInIsRequestingUnloadAndRemoval);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsStreamingStatePending_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLevelVisible_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLevelLoaded_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetWorldAssetPackageFName_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLoadedLevel_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetIsRequestingUnloadAndRemoval_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateInstance_Internal(nint @this, in FString UniqueInstanceName);

	static ULevelStreaming()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.LevelStreaming");
	}

	protected ULevelStreaming()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ULevelStreaming(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
