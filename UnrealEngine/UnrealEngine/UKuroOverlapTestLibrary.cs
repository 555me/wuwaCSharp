using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroData.KuroOverlapTestLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroOverlapTestLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroData.KuroOverlapTestLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroOverlapTestLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroOverlapTestLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static bool BoxOverlapBlockingTestByProfile(UObject? WorldContextObject, double BoxPositionX, double BoxPositionY, double BoxPositionZ, FVector BoxHalfExtent, FRotator BoxOrientation, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, string ProfileKey)
	{
		FString ProfileKey2 = FString.AllocTemp(ProfileKey);
		bool result = __BoxOverlapBlockingTestByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, BoxPositionX, BoxPositionY, BoxPositionZ, BoxHalfExtent, BoxOrientation, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, in ProfileKey2);
		FString.NativeDestruct(&ProfileKey2);
		return result;
	}

	public unsafe static bool BoxOverlapBlockingTestByChannel(UObject? WorldContextObject, double BoxPositionX, double BoxPositionY, double BoxPositionZ, FVector BoxHalfExtent, FRotator BoxOrientation, ETraceTypeQuery TraceType, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, string ProfileKey)
	{
		FString ProfileKey2 = FString.AllocTemp(ProfileKey);
		bool result = __BoxOverlapBlockingTestByChannel_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, BoxPositionX, BoxPositionY, BoxPositionZ, BoxHalfExtent, BoxOrientation, TraceType, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, in ProfileKey2);
		FString.NativeDestruct(&ProfileKey2);
		return result;
	}

	public unsafe static bool BoxOverlapAnyTestByProfile(UObject? WorldContextObject, double BoxPositionX, double BoxPositionY, double BoxPositionZ, FVector BoxHalfExtent, FRotator BoxOrientation, FName ProfileName, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, string ProfileKey)
	{
		FString ProfileKey2 = FString.AllocTemp(ProfileKey);
		bool result = __BoxOverlapAnyTestByProfile_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, BoxPositionX, BoxPositionY, BoxPositionZ, BoxHalfExtent, BoxOrientation, ProfileName, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, in ProfileKey2);
		FString.NativeDestruct(&ProfileKey2);
		return result;
	}

	public unsafe static bool BoxOverlapAnyTestByObjectType(UObject? WorldContextObject, double BoxPositionX, double BoxPositionY, double BoxPositionZ, FVector BoxHalfExtent, FRotator BoxOrientation, in TArray<TEnumAsByte<EObjectTypeQuery>>? ObjectTypes, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, string ProfileKey)
	{
		FString ProfileKey2 = FString.AllocTemp(ProfileKey);
		bool result = __BoxOverlapAnyTestByObjectType_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, BoxPositionX, BoxPositionY, BoxPositionZ, BoxHalfExtent, BoxOrientation, (ObjectTypes ?? new TArray<TEnumAsByte<EObjectTypeQuery>>()).NativePtr, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, in ProfileKey2);
		FString.NativeDestruct(&ProfileKey2);
		return result;
	}

	public unsafe static bool BoxOverlapAnyTestByChannel(UObject? WorldContextObject, double BoxPositionX, double BoxPositionY, double BoxPositionZ, FVector BoxHalfExtent, FRotator BoxOrientation, ETraceTypeQuery TraceType, bool bTraceComplex, in TArray<AActor>? ActorsToIgnore, string ProfileKey)
	{
		FString ProfileKey2 = FString.AllocTemp(ProfileKey);
		bool result = __BoxOverlapAnyTestByChannel_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, BoxPositionX, BoxPositionY, BoxPositionZ, BoxHalfExtent, BoxOrientation, TraceType, bTraceComplex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, in ProfileKey2);
		FString.NativeDestruct(&ProfileKey2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoxOverlapBlockingTestByProfile_Internal(nint WorldContextObject, double BoxPositionX, double BoxPositionY, double BoxPositionZ, FVector BoxHalfExtent, FRotator BoxOrientation, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, in FString ProfileKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoxOverlapBlockingTestByChannel_Internal(nint WorldContextObject, double BoxPositionX, double BoxPositionY, double BoxPositionZ, FVector BoxHalfExtent, FRotator BoxOrientation, TEnumAsByte<ETraceTypeQuery> TraceType, bool bTraceComplex, nint ActorsToIgnore, in FString ProfileKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoxOverlapAnyTestByProfile_Internal(nint WorldContextObject, double BoxPositionX, double BoxPositionY, double BoxPositionZ, FVector BoxHalfExtent, FRotator BoxOrientation, FName ProfileName, bool bTraceComplex, nint ActorsToIgnore, in FString ProfileKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoxOverlapAnyTestByObjectType_Internal(nint WorldContextObject, double BoxPositionX, double BoxPositionY, double BoxPositionZ, FVector BoxHalfExtent, FRotator BoxOrientation, nint ObjectTypes, bool bTraceComplex, nint ActorsToIgnore, in FString ProfileKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __BoxOverlapAnyTestByChannel_Internal(nint WorldContextObject, double BoxPositionX, double BoxPositionY, double BoxPositionZ, FVector BoxHalfExtent, FRotator BoxOrientation, TEnumAsByte<ETraceTypeQuery> TraceType, bool bTraceComplex, nint ActorsToIgnore, in FString ProfileKey);

	static UKuroOverlapTestLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroData.KuroOverlapTestLibrary");
	}

	protected UKuroOverlapTestLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
