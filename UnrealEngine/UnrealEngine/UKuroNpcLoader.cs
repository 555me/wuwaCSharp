using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroNpcLoader")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroNpcLoader : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroNpcLoader";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroNpcLoader()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroNpcLoader(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static bool RefreshNpcPartMaterials(AActor? Actor, FName BodyName)
	{
		return __RefreshNpcPartMaterials_Internal(Actor?.NativePtr ?? IntPtr.Zero, BodyName);
	}

	public unsafe static bool LoadNpcWithOptions(AActor? Actor, USkeletalMeshComponent? MainMesh, UKuroNpcCombineAsset? NpcAsset, in FTransform PartTransform, in TArray<FName>? InitialHiddenAttachTypes, ref TArray<USkeletalMeshComponent>? Components, ref string Error)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = PartTransform;
		FString Error2 = FString.AllocTemp(Error);
		bool result = __LoadNpcWithOptions_Internal(Actor?.NativePtr ?? IntPtr.Zero, MainMesh?.NativePtr ?? IntPtr.Zero, NpcAsset?.NativePtr ?? IntPtr.Zero, in reference, (InitialHiddenAttachTypes ?? new TArray<FName>()).NativePtr, (Components ?? new TArray<USkeletalMeshComponent>()).NativePtr, ref Error2);
		Error = FString.ToString(in Error2);
		FString.NativeDestruct(&Error2);
		return result;
	}

	public unsafe static bool LoadNpc(AActor? Actor, USkeletalMeshComponent? MainMesh, UKuroNpcCombineAsset? NpcAsset, in FTransform PartTransform, ref TArray<USkeletalMeshComponent>? Components, ref string Error)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = PartTransform;
		FString Error2 = FString.AllocTemp(Error);
		bool result = __LoadNpc_Internal(Actor?.NativePtr ?? IntPtr.Zero, MainMesh?.NativePtr ?? IntPtr.Zero, NpcAsset?.NativePtr ?? IntPtr.Zero, in reference, (Components ?? new TArray<USkeletalMeshComponent>()).NativePtr, ref Error2);
		Error = FString.ToString(in Error2);
		FString.NativeDestruct(&Error2);
		return result;
	}

	public static USkeletalMeshComponent? GetNpcPart(AActor? Actor, FName BodyName)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__GetNpcPart_Internal(Actor?.NativePtr ?? IntPtr.Zero, BodyName));
	}

	public static void ClearNpc(AActor? Actor)
	{
		__ClearNpc_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	public static void ApplySequenceRenderSettings(USkeletalMeshComponent? MainMesh, in TArray<USkeletalMeshComponent>? ShadowMeshes, int MaxLod, int ForcedLod, bool bCastShadow, bool bOriginalSkeletalVisible)
	{
		__ApplySequenceRenderSettings_Internal(MainMesh?.NativePtr ?? IntPtr.Zero, (ShadowMeshes ?? new TArray<USkeletalMeshComponent>()).NativePtr, MaxLod, ForcedLod, bCastShadow, bOriginalSkeletalVisible);
	}

	public static void ApplySequenceMaterialController(AActor? Actor, bool bAdaptMaterialController)
	{
		__ApplySequenceMaterialController_Internal(Actor?.NativePtr ?? IntPtr.Zero, bAdaptMaterialController);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RefreshNpcPartMaterials_Internal(nint Actor, FName BodyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LoadNpcWithOptions_Internal(nint Actor, nint MainMesh, nint NpcAsset, in FTransform PartTransform, nint InitialHiddenAttachTypes, nint Components, ref FString Error);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __LoadNpc_Internal(nint Actor, nint MainMesh, nint NpcAsset, in FTransform PartTransform, nint Components, ref FString Error);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNpcPart_Internal(nint Actor, FName BodyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearNpc_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplySequenceRenderSettings_Internal(nint MainMesh, nint ShadowMeshes, int MaxLod, int ForcedLod, bool bCastShadow, bool bOriginalSkeletalVisible);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplySequenceMaterialController_Internal(nint Actor, bool bAdaptMaterialController);

	static UKuroNpcLoader()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroNpcLoader");
	}

	protected UKuroNpcLoader(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
