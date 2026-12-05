using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.MaterialInstanceDynamic")]
[UnrealStructLayout(1968, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1968)]
public class UMaterialInstanceDynamic : UMaterialInstance, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.MaterialInstanceDynamic";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMaterialInstanceDynamic()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMaterialInstanceDynamic(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetVectorParameterValue(FName ParameterName, FLinearColor Value)
	{
		__SetVectorParameterValue_Internal(NativePtr, ParameterName, Value);
	}

	public void SetTextureParameterValue(FName ParameterName, UTexture? Value)
	{
		__SetTextureParameterValue_Internal(NativePtr, ParameterName, Value?.NativePtr ?? IntPtr.Zero);
	}

	public void SetScalarParameterValue(FName ParameterName, float Value)
	{
		__SetScalarParameterValue_Internal(NativePtr, ParameterName, Value);
	}

	public void K2_InterpolateMaterialInstanceParams(UMaterialInstance? SourceA, UMaterialInstance? SourceB, float Alpha)
	{
		__K2_InterpolateMaterialInstanceParams_Internal(NativePtr, SourceA?.NativePtr ?? IntPtr.Zero, SourceB?.NativePtr ?? IntPtr.Zero, Alpha);
	}

	public FLinearColor K2_GetVectorParameterValue(FName ParameterName)
	{
		return __K2_GetVectorParameterValue_Internal(NativePtr, ParameterName);
	}

	public UTexture? K2_GetTextureParameterValue(FName ParameterName)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture>(__K2_GetTextureParameterValue_Internal(NativePtr, ParameterName));
	}

	public float K2_GetScalarParameterValue(FName ParameterName)
	{
		return __K2_GetScalarParameterValue_Internal(NativePtr, ParameterName);
	}

	public void K2_CopyMaterialInstanceParameters(UMaterialInterface? Source, bool bQuickParametersOnly = false)
	{
		__K2_CopyMaterialInstanceParameters_Internal(NativePtr, Source?.NativePtr ?? IntPtr.Zero, bQuickParametersOnly);
	}

	public void CopyParameterOverrides(UMaterialInstance? MaterialInstance)
	{
		__CopyParameterOverrides_Internal(NativePtr, MaterialInstance?.NativePtr ?? IntPtr.Zero);
	}

	public void CopyInterpParameters(UMaterialInstance? Source)
	{
		__CopyInterpParameters_Internal(NativePtr, Source?.NativePtr ?? IntPtr.Zero);
	}

	public void BatchSetParameters(in TMap<FName, float>? ScalarParameters, in TMap<FName, FLinearColor>? VectorParameters, in TMap<FName, UTexture>? TextureParameters, bool bReset)
	{
		__BatchSetParameters_Internal(NativePtr, (ScalarParameters ?? new TMap<FName, float>()).NativeMapPtr, (VectorParameters ?? new TMap<FName, FLinearColor>()).NativeMapPtr, (TextureParameters ?? new TMap<FName, UTexture>()).NativeMapPtr, bReset);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVectorParameterValue_Internal(nint @this, FName ParameterName, FLinearColor Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTextureParameterValue_Internal(nint @this, FName ParameterName, nint Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScalarParameterValue_Internal(nint @this, FName ParameterName, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_InterpolateMaterialInstanceParams_Internal(nint @this, nint SourceA, nint SourceB, float Alpha);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor __K2_GetVectorParameterValue_Internal(nint @this, FName ParameterName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __K2_GetTextureParameterValue_Internal(nint @this, FName ParameterName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __K2_GetScalarParameterValue_Internal(nint @this, FName ParameterName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_CopyMaterialInstanceParameters_Internal(nint @this, nint Source, bool bQuickParametersOnly);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CopyParameterOverrides_Internal(nint @this, nint MaterialInstance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CopyInterpParameters_Internal(nint @this, nint Source);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BatchSetParameters_Internal(nint @this, nint ScalarParameters, nint VectorParameters, nint TextureParameters, bool bReset);

	static UMaterialInstanceDynamic()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.MaterialInstanceDynamic");
	}

	protected UMaterialInstanceDynamic(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
