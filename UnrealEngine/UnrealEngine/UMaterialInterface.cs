using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.MaterialInterface")]
[UnrealStructLayout(400, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 400)]
public abstract class UMaterialInterface : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __GetPhysicalMaterialFromMap_FunctionParams
	{
		[FieldOffset(0)]
		public int Index;

		[FieldOffset(8)]
		public nint __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __GetPhysicalMaterial_FunctionParams
	{
		[FieldOffset(0)]
		public nint __Result;
	}

	public new const string __ObjectPath = "/Script/Engine.MaterialInterface";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __GetPhysicalMaterialFromMap_NativeFunctionPtr;

	private static nint __GetPhysicalMaterial_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetForceMipLevelsToBeResident(bool OverrideForceMiplevelsToBeResident, bool bForceMiplevelsToBeResidentValue, float ForceDuration, int CinematicTextureGroups = 0, bool bFastResponse = false)
	{
		__SetForceMipLevelsToBeResident_Internal(NativePtr, OverrideForceMiplevelsToBeResident, bForceMiplevelsToBeResidentValue, ForceDuration, CinematicTextureGroups, bFastResponse);
	}

	[SkipLocalsInit]
	public unsafe UPhysicalMaterial? GetPhysicalMaterialFromMap(int Index)
	{
		__GetPhysicalMaterialFromMap_FunctionParams* ptr = (__GetPhysicalMaterialFromMap_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetPhysicalMaterialFromMap_NativeFunctionPtr, ptr);
		ptr->Index = Index;
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetPhysicalMaterialFromMap_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UPhysicalMaterial>(ptr->__Result);
	}

	[SkipLocalsInit]
	public unsafe UPhysicalMaterial? GetPhysicalMaterial()
	{
		__GetPhysicalMaterial_FunctionParams* ptr = (__GetPhysicalMaterial_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__GetPhysicalMaterial_NativeFunctionPtr, ptr);
		UnrealReflectionUtils.CallUFunction(NativePtr, __GetPhysicalMaterial_NativeFunctionPtr, ptr);
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UPhysicalMaterial>(ptr->__Result);
	}

	public UMaterial? GetBaseMaterial()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterial>(__GetBaseMaterial_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForceMipLevelsToBeResident_Internal(nint @this, bool OverrideForceMiplevelsToBeResident, bool bForceMiplevelsToBeResidentValue, float ForceDuration, int CinematicTextureGroups, bool bFastResponse);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetBaseMaterial_Internal(nint @this);

	static UMaterialInterface()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.MaterialInterface");
	}

	protected UMaterialInterface()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UMaterialInterface(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
