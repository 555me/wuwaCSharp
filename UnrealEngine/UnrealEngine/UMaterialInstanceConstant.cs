using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.MaterialInstanceConstant")]
[UnrealStructLayout(1912, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1912)]
public class UMaterialInstanceConstant : UMaterialInstance, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 28)]
	protected ref struct __K2_GetVectorParameterValue_FunctionParams
	{
		[FieldOffset(0)]
		public FName ParameterName;

		[FieldOffset(12)]
		public FLinearColor __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __K2_GetTextureParameterValue_FunctionParams
	{
		[FieldOffset(0)]
		public FName ParameterName;

		[FieldOffset(16)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __K2_GetScalarParameterValue_FunctionParams
	{
		[FieldOffset(0)]
		public FName ParameterName;

		[FieldOffset(12)]
		public float __Result;
	}

	public new const string __ObjectPath = "/Script/Engine.MaterialInstanceConstant";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __K2_GetVectorParameterValue_NativeFunctionPtr;

	private static nint __K2_GetTextureParameterValue_NativeFunctionPtr;

	private static nint __K2_GetScalarParameterValue_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UMaterialInstanceConstant()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UMaterialInstanceConstant(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe FLinearColor K2_GetVectorParameterValue(FName ParameterName)
	{
		__K2_GetVectorParameterValue_FunctionParams* ptr = (__K2_GetVectorParameterValue_FunctionParams*)(((long)stackalloc byte[43] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__K2_GetVectorParameterValue_NativeFunctionPtr, ptr);
		ptr->ParameterName = ParameterName;
		UnrealReflectionUtils.CallUFunction(NativePtr, __K2_GetVectorParameterValue_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe UTexture? K2_GetTextureParameterValue(FName ParameterName)
	{
		__K2_GetTextureParameterValue_FunctionParams* ptr = (__K2_GetTextureParameterValue_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__K2_GetTextureParameterValue_NativeFunctionPtr, ptr);
		ptr->ParameterName = ParameterName;
		UnrealReflectionUtils.CallUFunction(NativePtr, __K2_GetTextureParameterValue_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UTexture>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe float K2_GetScalarParameterValue(FName ParameterName)
	{
		__K2_GetScalarParameterValue_FunctionParams* ptr = (__K2_GetScalarParameterValue_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__K2_GetScalarParameterValue_NativeFunctionPtr, ptr);
		ptr->ParameterName = ParameterName;
		UnrealReflectionUtils.CallUFunction(NativePtr, __K2_GetScalarParameterValue_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	static UMaterialInstanceConstant()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.MaterialInstanceConstant");
	}

	protected UMaterialInstanceConstant(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
