using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.DecalActor")]
[UnrealStructLayout(1072, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1072)]
public class ADecalActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.DecalActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Decal;

	public unsafe UDecalComponent? Decal
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UDecalComponent>((void**)(NativePtr + __PropertyOffset_Decal));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Decal), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ADecalActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ADecalActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetDecalMaterial(UMaterialInterface? NewDecalMaterial)
	{
		__SetDecalMaterial_Internal(NativePtr, NewDecalMaterial?.NativePtr ?? IntPtr.Zero);
	}

	public UMaterialInterface? GetDecalMaterial()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInterface>(__GetDecalMaterial_Internal(NativePtr));
	}

	public UMaterialInstanceDynamic? CreateDynamicMaterialInstance()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UMaterialInstanceDynamic>(__CreateDynamicMaterialInstance_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDecalMaterial_Internal(nint @this, nint NewDecalMaterial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDecalMaterial_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateDynamicMaterialInstance_Internal(nint @this);

	static ADecalActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.DecalActor");
	}

	protected ADecalActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
