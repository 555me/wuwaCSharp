using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCollision.KuroCollisionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroCollisionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroCollision.KuroCollisionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCollisionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCollisionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetFrameSlicedCreationEnabled(bool bEnabled);

	public static void SetCollisionResponseToChannel(UPrimitiveComponent? PrimitiveComponent, ECollisionChannel Channel, ECollisionResponse NewResponse, int InstanceIndex)
	{
		__SetCollisionResponseToChannel_Internal(PrimitiveComponent?.NativePtr ?? IntPtr.Zero, Channel, NewResponse, InstanceIndex);
	}

	public static void GetOverlappingComponents(UPrimitiveComponent? PrimitiveComponent, ref TArray<UPrimitiveComponent>? OutOverlappingComponents, ref TArray<int>? OutOverlappingBodyIndices)
	{
		__GetOverlappingComponents_Internal(PrimitiveComponent?.NativePtr ?? IntPtr.Zero, (OutOverlappingComponents ?? new TArray<UPrimitiveComponent>()).NativePtr, (OutOverlappingBodyIndices ?? new TArray<int>()).NativePtr);
	}

	public static FBodyInstance GetHitResultBodyInstance(in FHitResult? HitResult)
	{
		return new FBodyInstance(__GetHitResultBodyInstance_Internal((HitResult ?? new FHitResult()).NativePtr), null);
	}

	public static TEnumAsByte<ECollisionResponse> GetCollisionResponseToChannel(UPrimitiveComponent? PrimitiveComponent, ECollisionChannel Channel, int InstanceIndex)
	{
		return __GetCollisionResponseToChannel_Internal(PrimitiveComponent?.NativePtr ?? IntPtr.Zero, Channel, InstanceIndex);
	}

	public static FName GetCollisionProfileName(UPrimitiveComponent? PrimitiveComponent, int InstanceIndex)
	{
		return __GetCollisionProfileName_Internal(PrimitiveComponent?.NativePtr ?? IntPtr.Zero, InstanceIndex);
	}

	public static FBodyInstance GetBodyInstance(UKuroHitResult? HitResult, int HitIndex)
	{
		return new FBodyInstance(__GetBodyInstance_Internal(HitResult?.NativePtr ?? IntPtr.Zero, HitIndex), null);
	}

	public unsafe static bool ComponentHasTag(UPrimitiveComponent? PrimitiveComponent, in FName Tag, int InstanceIndex)
	{
		fixed (FName* ptr = &Tag)
		{
			void* ptr2 = ptr;
			return __ComponentHasTag_Internal(PrimitiveComponent?.NativePtr ?? IntPtr.Zero, in Tag, InstanceIndex);
		}
	}

	public static bool CanCharacterStepUp(UPrimitiveComponent? PrimitiveComponent, APawn? Pawn, int InstanceIndex)
	{
		return __CanCharacterStepUp_Internal(PrimitiveComponent?.NativePtr ?? IntPtr.Zero, Pawn?.NativePtr ?? IntPtr.Zero, InstanceIndex);
	}

	public static bool CanCharacterStandOn(UPrimitiveComponent? PrimitiveComponent, int InstanceIndex)
	{
		return __CanCharacterStandOn_Internal(PrimitiveComponent?.NativePtr ?? IntPtr.Zero, InstanceIndex);
	}

	public unsafe static bool ActorHasTag(AActor? InActor, in FName Tag, int InstanceIndex)
	{
		fixed (FName* ptr = &Tag)
		{
			void* ptr2 = ptr;
			return __ActorHasTag_Internal(InActor?.NativePtr ?? IntPtr.Zero, in Tag, InstanceIndex);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCollisionResponseToChannel_Internal(nint PrimitiveComponent, TEnumAsByte<ECollisionChannel> Channel, TEnumAsByte<ECollisionResponse> NewResponse, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetOverlappingComponents_Internal(nint PrimitiveComponent, nint OutOverlappingComponents, nint OutOverlappingBodyIndices);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetHitResultBodyInstance_Internal(nint HitResult);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<ECollisionResponse> __GetCollisionResponseToChannel_Internal(nint PrimitiveComponent, TEnumAsByte<ECollisionChannel> Channel, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FName __GetCollisionProfileName_Internal(nint PrimitiveComponent, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetBodyInstance_Internal(nint HitResult, int HitIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ComponentHasTag_Internal(nint PrimitiveComponent, in FName Tag, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CanCharacterStepUp_Internal(nint PrimitiveComponent, nint Pawn, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __CanCharacterStandOn_Internal(nint PrimitiveComponent, int InstanceIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ActorHasTag_Internal(nint InActor, in FName Tag, int InstanceIndex);

	static UKuroCollisionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroCollision.KuroCollisionLibrary");
	}

	protected UKuroCollisionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
