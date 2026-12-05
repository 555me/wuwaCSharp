using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.DecalComponent")]
[UnrealStructLayout(656, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 656)]
public class UDecalComponent : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.DecalComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_DecalMaterial;

	internal static int __PropertyOffset_SortOrder;

	internal static int __PropertyOffset_FadeScreenSize;

	internal static int __PropertyOffset_FadeStartDelay;

	internal static int __PropertyOffset_FadeDuration;

	internal static int __PropertyOffset_FadeInDuration;

	internal static int __PropertyOffset_FadeInStartDelay;

	internal static int __PropertyOffset_IsUIScenePrimitive;

	internal static int __PropertyOffset_ZFadingFactor;

	internal static int __PropertyOffset_ZFadingPower;

	internal static int __PropertyOffset_ForceRenderScene;

	internal static int __PropertyOffset_ForceRenderCharactor;

	internal static int __PropertyOffset_bLocalPostProcessMode;

	internal static int __PropertyOffset_ForceDisablePreStencil;

	internal static int __PropertyOffset_bDestroyOwnerAfterFade;

	internal static byte __PropertyMask_bDestroyOwnerAfterFade;

	internal static int __PropertyOffset_DecalSize;

	public unsafe UMaterialInterface? DecalMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_DecalMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DecalMaterial), value);
		}
	}

	public unsafe int SortOrder
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SortOrder);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SortOrder) = value;
		}
	}

	public unsafe float FadeScreenSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FadeScreenSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FadeScreenSize) = value;
		}
	}

	public unsafe float FadeStartDelay
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FadeStartDelay);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FadeStartDelay) = value;
		}
	}

	public unsafe float FadeDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FadeDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FadeDuration) = value;
		}
	}

	public unsafe float FadeInDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FadeInDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FadeInDuration) = value;
		}
	}

	public unsafe float FadeInStartDelay
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FadeInStartDelay);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FadeInStartDelay) = value;
		}
	}

	public unsafe bool IsUIScenePrimitive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsUIScenePrimitive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsUIScenePrimitive) = value;
		}
	}

	public unsafe float ZFadingFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ZFadingFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ZFadingFactor) = value;
		}
	}

	public unsafe float ZFadingPower
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ZFadingPower);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ZFadingPower) = value;
		}
	}

	public unsafe bool ForceRenderScene
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ForceRenderScene);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ForceRenderScene) = value;
		}
	}

	public unsafe bool ForceRenderCharactor
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ForceRenderCharactor);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ForceRenderCharactor) = value;
		}
	}

	public unsafe bool bLocalPostProcessMode
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLocalPostProcessMode);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLocalPostProcessMode) = value;
		}
	}

	public unsafe bool ForceDisablePreStencil
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ForceDisablePreStencil);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ForceDisablePreStencil) = value;
		}
	}

	public unsafe bool bDestroyOwnerAfterFade
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDestroyOwnerAfterFade) & __PropertyMask_bDestroyOwnerAfterFade) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDestroyOwnerAfterFade) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDestroyOwnerAfterFade) & ~__PropertyMask_bDestroyOwnerAfterFade) | (value ? __PropertyMask_bDestroyOwnerAfterFade : 0));
		}
	}

	public unsafe FVector DecalSize
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_DecalSize);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_DecalSize) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UDecalComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UDecalComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetSortOrder(int Value)
	{
		__SetSortOrder_Internal(NativePtr, Value);
	}

	public void SetIsUIScenePrimitive(bool bValue)
	{
		__SetIsUIScenePrimitive_Internal(NativePtr, bValue);
	}

	public void SetForceRenderScene(bool bForceRender = false)
	{
		__SetForceRenderScene_Internal(NativePtr, bForceRender);
	}

	public void SetForceRenderCharactor(bool bForceRender = false)
	{
		__SetForceRenderCharactor_Internal(NativePtr, bForceRender);
	}

	public void SetFadeScreenSize(float NewFadeScreenSize)
	{
		__SetFadeScreenSize_Internal(NativePtr, NewFadeScreenSize);
	}

	public void SetFadeOut(float StartDelay, float Duration, bool DestroyOwnerAfterFade = true)
	{
		__SetFadeOut_Internal(NativePtr, StartDelay, Duration, DestroyOwnerAfterFade);
	}

	public void SetFadeIn(float StartDelay, float Duaration)
	{
		__SetFadeIn_Internal(NativePtr, StartDelay, Duaration);
	}

	public void SetDecalMaterial(UMaterialInterface? NewDecalMaterial)
	{
		__SetDecalMaterial_Internal(NativePtr, NewDecalMaterial?.NativePtr ?? IntPtr.Zero);
	}

	public float GetFadeStartDelay()
	{
		return __GetFadeStartDelay_Internal(NativePtr);
	}

	public float GetFadeInStartDelay()
	{
		return __GetFadeInStartDelay_Internal(NativePtr);
	}

	public float GetFadeInDuration()
	{
		return __GetFadeInDuration_Internal(NativePtr);
	}

	public float GetFadeDuration()
	{
		return __GetFadeDuration_Internal(NativePtr);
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
	private static extern void __SetSortOrder_Internal(nint @this, int Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsUIScenePrimitive_Internal(nint @this, bool bValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForceRenderScene_Internal(nint @this, bool bForceRender);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForceRenderCharactor_Internal(nint @this, bool bForceRender);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFadeScreenSize_Internal(nint @this, float NewFadeScreenSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFadeOut_Internal(nint @this, float StartDelay, float Duration, bool DestroyOwnerAfterFade);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFadeIn_Internal(nint @this, float StartDelay, float Duaration);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDecalMaterial_Internal(nint @this, nint NewDecalMaterial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFadeStartDelay_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFadeInStartDelay_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFadeInDuration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFadeDuration_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetDecalMaterial_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateDynamicMaterialInstance_Internal(nint @this);

	static UDecalComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.DecalComponent");
	}

	protected UDecalComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
