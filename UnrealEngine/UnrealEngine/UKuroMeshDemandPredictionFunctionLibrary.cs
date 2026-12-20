using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMipStreamer.KuroMeshDemandPredictionFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroMeshDemandPredictionFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroMipStreamer.KuroMeshDemandPredictionFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroMeshDemandPredictionFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroMeshDemandPredictionFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static int UpdateFormationMipRequest(int Handle, in TArray<USkeletalMeshComponent>? Components, in TArray<USkeletalMesh>? BundleMeshes, UCameraComponent? Camera, FVector TargetRoot, FRotator TargetRotation, FVector ArmOffset, FRotator ArmRotation, float ArmLength, float TargetFOV, bool bDisplayStateVerified)
	{
		return __UpdateFormationMipRequest_Internal(Handle, (Components ?? new TArray<USkeletalMeshComponent>()).NativePtr, (BundleMeshes ?? new TArray<USkeletalMesh>()).NativePtr, Camera?.NativePtr ?? IntPtr.Zero, TargetRoot, TargetRotation, ArmOffset, ArmRotation, ArmLength, TargetFOV, bDisplayStateVerified);
	}

	public unsafe static string FindFormationSpriteAtlasPath(UObject? Sprite)
	{
		return FString.ToStringAndDeleteNativePtr(__FindFormationSpriteAtlasPath_Internal(Sprite?.NativePtr ?? IntPtr.Zero));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EndFormationMipRequest(int Handle);

	public unsafe static int BeginFormationMipRequest(string RequestContext)
	{
		FString RequestContext2 = FString.AllocTemp(RequestContext);
		int result = __BeginFormationMipRequest_Internal(in RequestContext2);
		FString.NativeDestruct(&RequestContext2);
		return result;
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __UpdateFormationMipRequest_Internal(int Handle, nint Components, nint BundleMeshes, nint Camera, FVector TargetRoot, FRotator TargetRotation, FVector ArmOffset, FRotator ArmRotation, float ArmLength, float TargetFOV, bool bDisplayStateVerified);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __FindFormationSpriteAtlasPath_Internal(nint Sprite);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __BeginFormationMipRequest_Internal(in FString RequestContext);

	static UKuroMeshDemandPredictionFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroMipStreamer.KuroMeshDemandPredictionFunctionLibrary");
	}

	protected UKuroMeshDemandPredictionFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
