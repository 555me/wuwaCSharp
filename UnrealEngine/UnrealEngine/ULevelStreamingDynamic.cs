using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.LevelStreamingDynamic")]
[UnrealStructLayout(496, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 496)]
public class ULevelStreamingDynamic : ULevelStreaming, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.LevelStreamingDynamic";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bInitiallyLoaded;

	internal static byte __PropertyMask_bInitiallyLoaded;

	internal static int __PropertyOffset_bInitiallyVisible;

	internal static byte __PropertyMask_bInitiallyVisible;

	public unsafe bool bInitiallyLoaded
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bInitiallyLoaded) & __PropertyMask_bInitiallyLoaded) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bInitiallyLoaded) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bInitiallyLoaded) & ~__PropertyMask_bInitiallyLoaded) | (value ? __PropertyMask_bInitiallyLoaded : 0));
		}
	}

	public unsafe bool bInitiallyVisible
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bInitiallyVisible) & __PropertyMask_bInitiallyVisible) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bInitiallyVisible) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bInitiallyVisible) & ~__PropertyMask_bInitiallyVisible) | (value ? __PropertyMask_bInitiallyVisible : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULevelStreamingDynamic()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULevelStreamingDynamic(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static ULevelStreamingDynamic? LoadLevelInstanceBySoftObjectPtr(UObject? WorldContextObject, TSoftObjectPtr<UWorld> Level, FVector Location, FRotator Rotation, ref bool bOutSuccess, string OptionalLevelNameOverride = "", TSubclassOf<ULevelStreamingDynamic> OptionalLevelStreamingClass = default(TSubclassOf<ULevelStreamingDynamic>))
	{
		FString OptionalLevelNameOverride2 = FString.AllocTemp(OptionalLevelNameOverride);
		fixed (bool* ptr = &bOutSuccess)
		{
			void* ptr2 = ptr;
			ULevelStreamingDynamic? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelStreamingDynamic>(__LoadLevelInstanceBySoftObjectPtr_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, (Level ?? new TSoftObjectPtr<UWorld>()).NativePtr, Location, Rotation, ref bOutSuccess, in OptionalLevelNameOverride2, OptionalLevelStreamingClass._NativePtr));
			FString.NativeDestruct(&OptionalLevelNameOverride2);
			return orCreateUObjectByNativePointer;
		}
	}

	public unsafe static ULevelStreamingDynamic? LoadLevelInstance(UObject? WorldContextObject, string LevelName, FVector Location, FRotator Rotation, ref bool bOutSuccess, string OptionalLevelNameOverride = "", TSubclassOf<ULevelStreamingDynamic> OptionalLevelStreamingClass = default(TSubclassOf<ULevelStreamingDynamic>))
	{
		FString LevelName2 = FString.AllocTemp(LevelName);
		FString OptionalLevelNameOverride2 = FString.AllocTemp(OptionalLevelNameOverride);
		fixed (bool* ptr = &bOutSuccess)
		{
			void* ptr2 = ptr;
			ULevelStreamingDynamic? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelStreamingDynamic>(__LoadLevelInstance_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in LevelName2, Location, Rotation, ref bOutSuccess, in OptionalLevelNameOverride2, OptionalLevelStreamingClass._NativePtr));
			FString.NativeDestruct(&LevelName2);
			FString.NativeDestruct(&OptionalLevelNameOverride2);
			return orCreateUObjectByNativePointer;
		}
	}

	public unsafe static ULevelStreamingDynamic? D_LoadLevelInstance(UObject? WorldContextObject, string LevelName, FVectorDouble Location, FRotator Rotation, ref bool bOutSuccess, string OptionalLevelNameOverride = "", TSubclassOf<ULevelStreamingDynamic> OptionalLevelStreamingClass = default(TSubclassOf<ULevelStreamingDynamic>))
	{
		FString LevelName2 = FString.AllocTemp(LevelName);
		FString OptionalLevelNameOverride2 = FString.AllocTemp(OptionalLevelNameOverride);
		fixed (bool* ptr = &bOutSuccess)
		{
			void* ptr2 = ptr;
			ULevelStreamingDynamic? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<ULevelStreamingDynamic>(__D_LoadLevelInstance_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, in LevelName2, Location, Rotation, ref bOutSuccess, in OptionalLevelNameOverride2, OptionalLevelStreamingClass._NativePtr));
			FString.NativeDestruct(&LevelName2);
			FString.NativeDestruct(&OptionalLevelNameOverride2);
			return orCreateUObjectByNativePointer;
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LoadLevelInstanceBySoftObjectPtr_Internal(nint WorldContextObject, nint Level, FVector Location, FRotator Rotation, ref bool bOutSuccess, in FString OptionalLevelNameOverride, nint OptionalLevelStreamingClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __LoadLevelInstance_Internal(nint WorldContextObject, in FString LevelName, FVector Location, FRotator Rotation, ref bool bOutSuccess, in FString OptionalLevelNameOverride, nint OptionalLevelStreamingClass);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __D_LoadLevelInstance_Internal(nint WorldContextObject, in FString LevelName, FVectorDouble Location, FRotator Rotation, ref bool bOutSuccess, in FString OptionalLevelNameOverride, nint OptionalLevelStreamingClass);

	static ULevelStreamingDynamic()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.LevelStreamingDynamic");
	}

	protected ULevelStreamingDynamic(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
