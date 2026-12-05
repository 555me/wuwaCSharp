using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameplay.KuroLevelPlayLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroLevelPlayLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameplay.KuroLevelPlayLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroLevelPlayLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroLevelPlayLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void RegisterBaseItemInfo(UClassStackOnlyPtr BaseItemClass, string EntityIdName)
	{
		FString EntityIdName2 = FString.AllocTemp(EntityIdName);
		__RegisterBaseItemInfo_Internal(BaseItemClass._NativePtr, in EntityIdName2);
		FString.NativeDestruct(&EntityIdName2);
	}

	public static bool IsSimulatePhysics(UPrimitiveComponent? PrimitiveComponent)
	{
		return __IsSimulatePhysics_Internal(PrimitiveComponent?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static UWorld? GetWorldInPackage(string PackageName)
	{
		FString PackageName2 = FString.AllocTemp(PackageName);
		UWorld? orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UWorld>(__GetWorldInPackage_Internal(in PackageName2));
		FString.NativeDestruct(&PackageName2);
		return orCreateUObjectByNativePointer;
	}

	public unsafe static void GetPersistentLevelActorsInPackage(string PackageName, ref TArray<AActor>? OutLevelActors)
	{
		FString PackageName2 = FString.AllocTemp(PackageName);
		__GetPersistentLevelActorsInPackage_Internal(in PackageName2, (OutLevelActors ?? new TArray<AActor>()).NativePtr);
		FString.NativeDestruct(&PackageName2);
	}

	public static int GetEntityIdByBaseItem(AActor? Actor)
	{
		return __GetEntityIdByBaseItem_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static string GetCurrentLevelRefPath(UObject? WorldContextObject)
	{
		return FString.ToStringAndDeleteNativePtr(__GetCurrentLevelRefPath_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero));
	}

	public static void GetAllActorsInPersistentLevel(UObject? WorldContextObject, ref TArray<AActor>? OutLevelActors)
	{
		__GetAllActorsInPersistentLevel_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, (OutLevelActors ?? new TArray<AActor>()).NativePtr);
	}

	public unsafe static bool GetActorScreenBoundingBox(APlayerController? PlayerController, AActor? Actor, ref FVector2D ScreenMin, ref FVector2D ScreenMax)
	{
		fixed (FVector2D* ptr = &ScreenMin)
		{
			void* ptr2 = ptr;
			fixed (FVector2D* ptr3 = &ScreenMax)
			{
				void* ptr4 = ptr3;
				return __GetActorScreenBoundingBox_Internal(PlayerController?.NativePtr ?? IntPtr.Zero, Actor?.NativePtr ?? IntPtr.Zero, ref ScreenMin, ref ScreenMax);
			}
		}
	}

	public static FBox GetActorComponentsBoundingBox(AActor? Actor, bool bNonColliding = false, bool bIncludeFromChildActors = false)
	{
		return __GetActorComponentsBoundingBox_Internal(Actor?.NativePtr ?? IntPtr.Zero, bNonColliding, bIncludeFromChildActors);
	}

	public static void FakeRemoveAlwaysLoadedActorsFromWorld(UWorld? World)
	{
		__FakeRemoveAlwaysLoadedActorsFromWorld_Internal(World?.NativePtr ?? IntPtr.Zero);
	}

	public static void FakeAddAlwaysLoadedActorsToWorld(UWorld? World)
	{
		__FakeAddAlwaysLoadedActorsToWorld_Internal(World?.NativePtr ?? IntPtr.Zero);
	}

	public static void ApplyWorldOffset(USceneComponent? SceneComponent, in FVector InWorldOffset, bool bWorldShift)
	{
		__ApplyWorldOffset_Internal(SceneComponent?.NativePtr ?? IntPtr.Zero, in InWorldOffset, bWorldShift);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterBaseItemInfo_Internal(nint BaseItemClass, in FString EntityIdName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsSimulatePhysics_Internal(nint PrimitiveComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetWorldInPackage_Internal(in FString PackageName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetPersistentLevelActorsInPackage_Internal(in FString PackageName, nint OutLevelActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetEntityIdByBaseItem_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetCurrentLevelRefPath_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetAllActorsInPersistentLevel_Internal(nint WorldContextObject, nint OutLevelActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetActorScreenBoundingBox_Internal(nint PlayerController, nint Actor, ref FVector2D ScreenMin, ref FVector2D ScreenMax);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FBox __GetActorComponentsBoundingBox_Internal(nint Actor, bool bNonColliding, bool bIncludeFromChildActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FakeRemoveAlwaysLoadedActorsFromWorld_Internal(nint World);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FakeAddAlwaysLoadedActorsToWorld_Internal(nint World);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyWorldOffset_Internal(nint SceneComponent, in FVector InWorldOffset, bool bWorldShift);

	static UKuroLevelPlayLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameplay.KuroLevelPlayLibrary");
	}

	protected UKuroLevelPlayLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
