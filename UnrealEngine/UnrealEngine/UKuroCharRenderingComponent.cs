using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroCharRenderingComponent")]
[UnrealStructLayout(224, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 224)]
public class UKuroCharRenderingComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroCharRenderingComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MaterialController;

	public unsafe UKuroMaterialControllerComponent? MaterialController
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UKuroMaterialControllerComponent>((void**)(NativePtr + __PropertyOffset_MaterialController));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MaterialController), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroCharRenderingComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCharRenderingComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateHitMesh(float DeltaTime)
	{
		__UpdateHitMesh_Internal(NativePtr, DeltaTime);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnbindCharacterShadowConfigChangedCallback();

	public void PostComponentsVisibilityChanged()
	{
		__PostComponentsVisibilityChanged_Internal(NativePtr);
	}

	public UKuroMaterialControllerComponent? GetSureMaterialController()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroMaterialControllerComponent>(__GetSureMaterialController_Internal(NativePtr));
	}

	public void ClearAllHitMesh()
	{
		__ClearAllHitMesh_Internal(NativePtr);
	}

	public static void BindCharacterShadowConfigChangedCallback(FOnCharacterShadowConfigChanged? Callback)
	{
		__BindCharacterShadowConfigChangedCallback_Internal(Callback?.NativePtr ?? 0);
	}

	public unsafe void AddHitMeshOnSocket(USkeletalMesh? SkeletalMesh, in FTransformDouble WorldTransform, FName Socket, float LastTime, in FTransform MeshTransform)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = WorldTransform;
		ref FTransform reference2 = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference2 = MeshTransform;
		__AddHitMeshOnSocket_Internal(NativePtr, SkeletalMesh?.NativePtr ?? IntPtr.Zero, in reference, Socket, LastTime, in reference2);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateHitMesh_Internal(nint @this, float DeltaTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PostComponentsVisibilityChanged_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSureMaterialController_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearAllHitMesh_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindCharacterShadowConfigChangedCallback_Internal(nint Callback);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddHitMeshOnSocket_Internal(nint @this, nint SkeletalMesh, in FTransformDouble WorldTransform, FName Socket, float LastTime, in FTransform MeshTransform);

	static UKuroCharRenderingComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroCharRenderingComponent");
	}

	protected UKuroCharRenderingComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
