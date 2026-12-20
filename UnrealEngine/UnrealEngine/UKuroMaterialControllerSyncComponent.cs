using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialControllerSyncComponent")]
[UnrealStructLayout(320, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 320)]
public class UKuroMaterialControllerSyncComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialControllerSyncComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroMaterialControllerSyncComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroMaterialControllerSyncComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void Unbind()
	{
		__Unbind_Internal(NativePtr);
	}

	public void Bind(UKuroMaterialControllerComponent? InSourceController, UKuroMaterialControllerComponent? InTargetController, FName InSyncName = default(FName), bool bInForceMainBody = false)
	{
		__Bind_Internal(NativePtr, InSourceController?.NativePtr ?? IntPtr.Zero, InTargetController?.NativePtr ?? IntPtr.Zero, InSyncName, bInForceMainBody);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Unbind_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Bind_Internal(nint @this, nint InSourceController, nint InTargetController, FName InSyncName, bool bInForceMainBody);

	static UKuroMaterialControllerSyncComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroMaterialControllerSyncComponent");
	}

	protected UKuroMaterialControllerSyncComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
