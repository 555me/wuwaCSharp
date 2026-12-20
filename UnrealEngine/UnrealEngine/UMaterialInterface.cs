using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.MaterialInterface")]
[UnrealStructLayout(400, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 400)]
public abstract class UMaterialInterface : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.MaterialInterface";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetForceMipLevelsToBeResident(bool OverrideForceMiplevelsToBeResident, bool bForceMiplevelsToBeResidentValue, float ForceDuration, int CinematicTextureGroups = 0, bool bFastResponse = false)
	{
		__SetForceMipLevelsToBeResident_Internal(NativePtr, OverrideForceMiplevelsToBeResident, bForceMiplevelsToBeResidentValue, ForceDuration, CinematicTextureGroups, bFastResponse);
	}

	public UPhysicalMaterial? GetPhysicalMaterialFromMap(int Index)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UPhysicalMaterial>(__GetPhysicalMaterialFromMap_Internal(NativePtr, Index));
	}

	public UPhysicalMaterial? GetPhysicalMaterial()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UPhysicalMaterial>(__GetPhysicalMaterial_Internal(NativePtr));
	}

	public UMaterial? GetBaseMaterial()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterial>(__GetBaseMaterial_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForceMipLevelsToBeResident_Internal(nint @this, bool OverrideForceMiplevelsToBeResident, bool bForceMiplevelsToBeResidentValue, float ForceDuration, int CinematicTextureGroups, bool bFastResponse);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPhysicalMaterialFromMap_Internal(nint @this, int Index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPhysicalMaterial_Internal(nint @this);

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
