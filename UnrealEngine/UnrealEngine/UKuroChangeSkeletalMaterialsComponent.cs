using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroChangeSkeletalMaterialsComponent")]
[UnrealStructLayout(216, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 216)]
public class UKuroChangeSkeletalMaterialsComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroChangeSkeletalMaterialsComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroChangeSkeletalMaterialsComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroChangeSkeletalMaterialsComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void ChangeMaterialsWithTextures(USkeletalMeshComponent? SkeletalMeshComponent, FName ParameterName, in TArray<TSoftObjectPtr<UTexture2D>>? Textures)
	{
		__ChangeMaterialsWithTextures_Internal(NativePtr, SkeletalMeshComponent?.NativePtr ?? IntPtr.Zero, ParameterName, (Textures ?? new TArray<TSoftObjectPtr<UTexture2D>>()).NativePtr);
	}

	public void ChangeMaterialsWithDataAsset(UKuroChangeMaterialsTextures? DataAsset)
	{
		__ChangeMaterialsWithDataAsset_Internal(NativePtr, DataAsset?.NativePtr ?? IntPtr.Zero);
	}

	public void CancelChangeMaterials()
	{
		__CancelChangeMaterials_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ChangeMaterialsWithTextures_Internal(nint @this, nint SkeletalMeshComponent, FName ParameterName, nint Textures);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ChangeMaterialsWithDataAsset_Internal(nint @this, nint DataAsset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CancelChangeMaterials_Internal(nint @this);

	static UKuroChangeSkeletalMaterialsComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroChangeSkeletalMaterialsComponent");
	}

	protected UKuroChangeSkeletalMaterialsComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
