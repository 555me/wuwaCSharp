using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Niagara.NiagaraFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UNiagaraFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Niagara.NiagaraFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UNiagaraFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UNiagaraFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void SetTextureObjectV2(UNiagaraComponent? NiagaraSystem, string OverrideName, UTexture? Texture)
	{
		FString OverrideName2 = FString.AllocTemp(OverrideName);
		__SetTextureObjectV2_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, in OverrideName2, Texture?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&OverrideName2);
	}

	public unsafe static void SetTextureObject(UNiagaraComponent? NiagaraSystem, string OverrideName, UTexture? Texture)
	{
		FString OverrideName2 = FString.AllocTemp(OverrideName);
		__SetTextureObject_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, in OverrideName2, Texture?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&OverrideName2);
	}

	public unsafe static void SetSkeletalMeshDataInterfaceSamplingRegions(UNiagaraComponent? NiagaraSystem, string OverrideName, in TArray<FName>? SamplingRegions)
	{
		FString OverrideName2 = FString.AllocTemp(OverrideName);
		__SetSkeletalMeshDataInterfaceSamplingRegions_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, in OverrideName2, (SamplingRegions ?? new TArray<FName>()).NativePtr);
		FString.NativeDestruct(&OverrideName2);
	}

	public unsafe static bool SetNiagaraEmitterMesh(UNiagaraSystem? System, string EmitterName, UStaticMesh? NewMesh, int MeshIndex)
	{
		FString EmitterName2 = FString.AllocTemp(EmitterName);
		bool result = __SetNiagaraEmitterMesh_Internal(System?.NativePtr ?? IntPtr.Zero, in EmitterName2, NewMesh?.NativePtr ?? IntPtr.Zero, MeshIndex);
		FString.NativeDestruct(&EmitterName2);
		return result;
	}

	public unsafe static bool SetNiagaraEmitterMaterial(UNiagaraSystem? System, string EmitterName, UMaterialInterface? Material, int MaterialIndex)
	{
		FString EmitterName2 = FString.AllocTemp(EmitterName);
		bool result = __SetNiagaraEmitterMaterial_Internal(System?.NativePtr ?? IntPtr.Zero, in EmitterName2, Material?.NativePtr ?? IntPtr.Zero, MaterialIndex);
		FString.NativeDestruct(&EmitterName2);
		return result;
	}

	public unsafe static void OverrideSystemUserVariableStaticMeshComponent(UNiagaraComponent? NiagaraSystem, string OverrideName, UStaticMeshComponent? StaticMeshComponent)
	{
		FString OverrideName2 = FString.AllocTemp(OverrideName);
		__OverrideSystemUserVariableStaticMeshComponent_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, in OverrideName2, StaticMeshComponent?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&OverrideName2);
	}

	public unsafe static void OverrideSystemUserVariableStaticMesh(UNiagaraComponent? NiagaraSystem, string OverrideName, UStaticMesh? StaticMesh)
	{
		FString OverrideName2 = FString.AllocTemp(OverrideName);
		__OverrideSystemUserVariableStaticMesh_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, in OverrideName2, StaticMesh?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&OverrideName2);
	}

	public unsafe static void OverrideSystemUserVariableSkeletalMeshComponent(UNiagaraComponent? NiagaraSystem, string OverrideName, USkeletalMeshComponent? SkeletalMeshComponent)
	{
		FString OverrideName2 = FString.AllocTemp(OverrideName);
		__OverrideSystemUserVariableSkeletalMeshComponent_Internal(NiagaraSystem?.NativePtr ?? IntPtr.Zero, in OverrideName2, SkeletalMeshComponent?.NativePtr ?? IntPtr.Zero);
		FString.NativeDestruct(&OverrideName2);
	}

	public static void MarkNiagaraScalabilityNeedUpdate(UObject? WorldContextObject)
	{
		__MarkNiagaraScalabilityNeedUpdate_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero);
	}

	public static TArray<FNiagaraAssetInfoEntry> GetTopNiagaraAssets(int TopN)
	{
		return new TArray<FNiagaraAssetInfoEntry>(__GetTopNiagaraAssets_Internal(TopN), null);
	}

	public static FNiagaraGlobalInfoInHUD GetGlobalInfo()
	{
		return new FNiagaraGlobalInfoInHUD(__GetGlobalInfo_Internal(), null);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTextureObjectV2_Internal(nint NiagaraSystem, in FString OverrideName, nint Texture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTextureObject_Internal(nint NiagaraSystem, in FString OverrideName, nint Texture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSkeletalMeshDataInterfaceSamplingRegions_Internal(nint NiagaraSystem, in FString OverrideName, nint SamplingRegions);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetNiagaraEmitterMesh_Internal(nint System, in FString EmitterName, nint NewMesh, int MeshIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetNiagaraEmitterMaterial_Internal(nint System, in FString EmitterName, nint Material, int MaterialIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OverrideSystemUserVariableStaticMeshComponent_Internal(nint NiagaraSystem, in FString OverrideName, nint StaticMeshComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OverrideSystemUserVariableStaticMesh_Internal(nint NiagaraSystem, in FString OverrideName, nint StaticMesh);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OverrideSystemUserVariableSkeletalMeshComponent_Internal(nint NiagaraSystem, in FString OverrideName, nint SkeletalMeshComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MarkNiagaraScalabilityNeedUpdate_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTopNiagaraAssets_Internal(int TopN);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetGlobalInfo_Internal();

	static UNiagaraFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Niagara.NiagaraFunctionLibrary");
	}

	protected UNiagaraFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
