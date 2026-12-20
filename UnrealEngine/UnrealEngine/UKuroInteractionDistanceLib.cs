using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroInteractionDistanceLib")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroInteractionDistanceLib : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroInteractionDistanceLib";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroInteractionDistanceLib()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroInteractionDistanceLib(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static TArray<AActor> SortActorsByDistance(AActor? SourceActor, in TArray<AActor>? Actors, bool bUse2D = false)
	{
		return new TArray<AActor>(__SortActorsByDistance_Internal(SourceActor?.NativePtr ?? IntPtr.Zero, (Actors ?? new TArray<AActor>()).NativePtr, bUse2D), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float SmoothInterpTo(float Current, float Target, float DeltaTime, float InterpSpeed, float Tolerance = 0.01f);

	public static void SetMPCVectorParameter(UObject? WorldContextObject, UMaterialParameterCollection? Collection, FName ParameterName, FLinearColor Value)
	{
		__SetMPCVectorParameter_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, ParameterName, Value);
	}

	public static void SetMPCScalarParameter(UObject? WorldContextObject, UMaterialParameterCollection? Collection, FName ParameterName, float Value, bool bForceUpdate = false)
	{
		__SetMPCScalarParameter_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, ParameterName, Value, bForceUpdate);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float NormalizeDistance(float Distance, float MinDistance, float MaxDistance, bool bClamp = true);

	public unsafe static bool IsActorWithinLocationDistance2D(AActor? Actor, FVector Location, float Distance, ref float OutDistance)
	{
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			return __IsActorWithinLocationDistance2D_Internal(Actor?.NativePtr ?? IntPtr.Zero, Location, Distance, ref OutDistance);
		}
	}

	public unsafe static bool IsActorWithinLocationDistance(AActor? Actor, FVector Location, float Distance, ref float OutDistance)
	{
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			return __IsActorWithinLocationDistance_Internal(Actor?.NativePtr ?? IntPtr.Zero, Location, Distance, ref OutDistance);
		}
	}

	public unsafe static bool IsActorWithinDistance2D(AActor? ActorA, AActor? ActorB, float Distance, ref float OutDistance)
	{
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			return __IsActorWithinDistance2D_Internal(ActorA?.NativePtr ?? IntPtr.Zero, ActorB?.NativePtr ?? IntPtr.Zero, Distance, ref OutDistance);
		}
	}

	public unsafe static bool IsActorWithinDistance(AActor? ActorA, AActor? ActorB, float Distance, ref float OutDistance)
	{
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			return __IsActorWithinDistance_Internal(ActorA?.NativePtr ?? IntPtr.Zero, ActorB?.NativePtr ?? IntPtr.Zero, Distance, ref OutDistance);
		}
	}

	public static float GetMPCScalarParameter(UObject? WorldContextObject, UMaterialParameterCollection? Collection, FName ParameterName)
	{
		return __GetMPCScalarParameter_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, Collection?.NativePtr ?? IntPtr.Zero, ParameterName);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetDistanceBetweenLocations2D(FVector LocationA, FVector LocationB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetDistanceBetweenLocations(FVector LocationA, FVector LocationB);

	public static float GetDistanceBetweenActors2D(AActor? ActorA, AActor? ActorB)
	{
		return __GetDistanceBetweenActors2D_Internal(ActorA?.NativePtr ?? IntPtr.Zero, ActorB?.NativePtr ?? IntPtr.Zero);
	}

	public static float GetDistanceBetweenActors(AActor? ActorA, AActor? ActorB)
	{
		return __GetDistanceBetweenActors_Internal(ActorA?.NativePtr ?? IntPtr.Zero, ActorB?.NativePtr ?? IntPtr.Zero);
	}

	public static float GetDistanceActorToLocation2D(AActor? Actor, FVector Location)
	{
		return __GetDistanceActorToLocation2D_Internal(Actor?.NativePtr ?? IntPtr.Zero, Location);
	}

	public static float GetDistanceActorToLocation(AActor? Actor, FVector Location)
	{
		return __GetDistanceActorToLocation_Internal(Actor?.NativePtr ?? IntPtr.Zero, Location);
	}

	public static TArray<AActor> GetActorsWithinDistance(AActor? SourceActor, in TArray<AActor>? Actors, float MaxDistance, bool bUse2D = false)
	{
		return new TArray<AActor>(__GetActorsWithinDistance_Internal(SourceActor?.NativePtr ?? IntPtr.Zero, (Actors ?? new TArray<AActor>()).NativePtr, MaxDistance, bUse2D), null);
	}

	public unsafe static bool FindClosestActor(AActor? SourceActor, in TArray<AActor>? Actors, ref AActor? OutClosestActor, ref float OutDistance, bool bUse2D = false)
	{
		nint OutClosestActor2 = OutClosestActor?.NativePtr ?? IntPtr.Zero;
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			bool result = __FindClosestActor_Internal(SourceActor?.NativePtr ?? IntPtr.Zero, (Actors ?? new TArray<AActor>()).NativePtr, ref OutClosestActor2, ref OutDistance, bUse2D);
			OutClosestActor = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(OutClosestActor2);
			return result;
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float CalculateSquaredFalloff(float Distance, float MaxDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float CalculateLinearFalloff(float Distance, float MaxDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float CalculateExponentialFalloff(float Distance, float MaxDistance, float Exponent = 2f);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool AreLocationsWithinDistance2D(FVector LocationA, FVector LocationB, float Distance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool AreLocationsWithinDistance(FVector LocationA, FVector LocationB, float Distance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SortActorsByDistance_Internal(nint SourceActor, nint Actors, bool bUse2D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMPCVectorParameter_Internal(nint WorldContextObject, nint Collection, FName ParameterName, FLinearColor Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMPCScalarParameter_Internal(nint WorldContextObject, nint Collection, FName ParameterName, float Value, bool bForceUpdate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsActorWithinLocationDistance2D_Internal(nint Actor, FVector Location, float Distance, ref float OutDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsActorWithinLocationDistance_Internal(nint Actor, FVector Location, float Distance, ref float OutDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsActorWithinDistance2D_Internal(nint ActorA, nint ActorB, float Distance, ref float OutDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsActorWithinDistance_Internal(nint ActorA, nint ActorB, float Distance, ref float OutDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMPCScalarParameter_Internal(nint WorldContextObject, nint Collection, FName ParameterName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDistanceBetweenActors2D_Internal(nint ActorA, nint ActorB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDistanceBetweenActors_Internal(nint ActorA, nint ActorB);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDistanceActorToLocation2D_Internal(nint Actor, FVector Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDistanceActorToLocation_Internal(nint Actor, FVector Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetActorsWithinDistance_Internal(nint SourceActor, nint Actors, float MaxDistance, bool bUse2D);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __FindClosestActor_Internal(nint SourceActor, nint Actors, ref nint OutClosestActor, ref float OutDistance, bool bUse2D);

	static UKuroInteractionDistanceLib()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroInteractionDistanceLib");
	}

	protected UKuroInteractionDistanceLib(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
