#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.MeshComponent")]
[UnrealStructLayout(1696, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1696)]
public abstract class UMeshComponent : UPrimitiveComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.MeshComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OverrideMaterials;

	private TArray<UMaterialInterface>? _OverrideMaterials;

	internal static int __PropertyOffset_KuroColorChangeMaterials;

	private TArray<UMaterialInterface>? _KuroColorChangeMaterials;

	internal static int __PropertyOffset_bEnableMaterialParameterCaching;

	internal static byte __PropertyMask_bEnableMaterialParameterCaching;

	internal static int __PropertyOffset_bHideLogicallyOnBeginPlay;

	internal static byte __PropertyMask_bHideLogicallyOnBeginPlay;

	public TArray<UMaterialInterface> OverrideMaterials
	{
		get
		{
			FastCheckIsValid();
			return _OverrideMaterials ?? (_OverrideMaterials = new TArray<UMaterialInterface>(NativePtr + __PropertyOffset_OverrideMaterials, this));
		}
		set
		{
			OverrideMaterials.CopyAssign(value);
		}
	}

	public TArray<UMaterialInterface> KuroColorChangeMaterials
	{
		get
		{
			FastCheckIsValid();
			return _KuroColorChangeMaterials ?? (_KuroColorChangeMaterials = new TArray<UMaterialInterface>(NativePtr + __PropertyOffset_KuroColorChangeMaterials, this));
		}
		set
		{
			KuroColorChangeMaterials.CopyAssign(value);
		}
	}

	public unsafe bool bEnableMaterialParameterCaching
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableMaterialParameterCaching) & __PropertyMask_bEnableMaterialParameterCaching) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableMaterialParameterCaching) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableMaterialParameterCaching) & ~__PropertyMask_bEnableMaterialParameterCaching) | (value ? __PropertyMask_bEnableMaterialParameterCaching : 0));
		}
	}

	public unsafe bool bHideLogicallyOnBeginPlay
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHideLogicallyOnBeginPlay) & __PropertyMask_bHideLogicallyOnBeginPlay) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHideLogicallyOnBeginPlay) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHideLogicallyOnBeginPlay) & ~__PropertyMask_bHideLogicallyOnBeginPlay) | (value ? __PropertyMask_bHideLogicallyOnBeginPlay : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetVectorParameterValueOnMaterials(FName ParameterName, FVector ParameterValue)
	{
		__SetVectorParameterValueOnMaterials_Internal(NativePtr, ParameterName, ParameterValue);
	}

	public void SetScalarParameterValueOnMaterials(FName ParameterName, float ParameterValue)
	{
		__SetScalarParameterValueOnMaterials_Internal(NativePtr, ParameterName, ParameterValue);
	}

	public void SetColorChangeMaterial(int ElementIndex, UMaterialInterface? Material)
	{
		__SetColorChangeMaterial_Internal(NativePtr, ElementIndex, Material?.NativePtr ?? IntPtr.Zero);
	}

	public void PrestreamTextures(float Seconds, bool bPrioritizeCharacterTextures, int CinematicTextureGroups = 0)
	{
		__PrestreamTextures_Internal(NativePtr, Seconds, bPrioritizeCharacterTextures, CinematicTextureGroups);
	}

	public bool IsMaterialSlotNameValid(FName MaterialSlotName)
	{
		return __IsMaterialSlotNameValid_Internal(NativePtr, MaterialSlotName);
	}

	public TArray<FName> GetMaterialSlotNames()
	{
		return new TArray<FName>(__GetMaterialSlotNames_Internal(NativePtr), null);
	}

	public TArray<UMaterialInterface> GetMaterials()
	{
		return new TArray<UMaterialInterface>(__GetMaterials_Internal(NativePtr), null);
	}

	public int GetMaterialIndex(FName MaterialSlotName)
	{
		return __GetMaterialIndex_Internal(NativePtr, MaterialSlotName);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVectorParameterValueOnMaterials_Internal(nint @this, FName ParameterName, FVector ParameterValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScalarParameterValueOnMaterials_Internal(nint @this, FName ParameterName, float ParameterValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetColorChangeMaterial_Internal(nint @this, int ElementIndex, nint Material);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PrestreamTextures_Internal(nint @this, float Seconds, bool bPrioritizeCharacterTextures, int CinematicTextureGroups);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsMaterialSlotNameValid_Internal(nint @this, FName MaterialSlotName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMaterialSlotNames_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetMaterials_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetMaterialIndex_Internal(nint @this, FName MaterialSlotName);

	static UMeshComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.MeshComponent");
	}

	protected UMeshComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UMeshComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
