using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Light")]
[UnrealStructLayout(1080, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1080)]
public abstract class ALight : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.Light";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LightComponent;

	internal static int __PropertyOffset_KuroGroupFadeInitialIntensity;

	internal static int __PropertyOffset_KuroGroupFadeInitialToonIntensity;

	internal static int __PropertyOffset_KuroGroupFadeInitialToonHardShadowIntensity;

	internal static int __PropertyOffset_KuroGroupFadeInitialToonDistanceBlendIntensity;

	internal static int __PropertyOffset_bEnabled;

	internal static byte __PropertyMask_bEnabled;

	public unsafe ULightComponent? LightComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULightComponent>((void**)(NativePtr + __PropertyOffset_LightComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_LightComponent), value);
		}
	}

	public unsafe float KuroGroupFadeInitialIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroGroupFadeInitialIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroGroupFadeInitialIntensity) = value;
		}
	}

	public unsafe float KuroGroupFadeInitialToonIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroGroupFadeInitialToonIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroGroupFadeInitialToonIntensity) = value;
		}
	}

	public unsafe float KuroGroupFadeInitialToonHardShadowIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroGroupFadeInitialToonHardShadowIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroGroupFadeInitialToonHardShadowIntensity) = value;
		}
	}

	public unsafe float KuroGroupFadeInitialToonDistanceBlendIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroGroupFadeInitialToonDistanceBlendIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroGroupFadeInitialToonDistanceBlendIntensity) = value;
		}
	}

	public unsafe bool bEnabled
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnabled) & __PropertyMask_bEnabled) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnabled) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnabled) & ~__PropertyMask_bEnabled) | (value ? __PropertyMask_bEnabled : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void ToggleEnabled()
	{
		__ToggleEnabled_Internal(NativePtr);
	}

	public void SetLightFunctionScale(FVector NewLightFunctionScale)
	{
		__SetLightFunctionScale_Internal(NativePtr, NewLightFunctionScale);
	}

	public void SetLightFunctionMaterial(UMaterialInterface? NewLightFunctionMaterial)
	{
		__SetLightFunctionMaterial_Internal(NativePtr, NewLightFunctionMaterial?.NativePtr ?? IntPtr.Zero);
	}

	public void SetLightFunctionFadeDistance(float NewLightFunctionFadeDistance)
	{
		__SetLightFunctionFadeDistance_Internal(NativePtr, NewLightFunctionFadeDistance);
	}

	public void SetLightColor(FLinearColor NewLightColor)
	{
		__SetLightColor_Internal(NativePtr, NewLightColor);
	}

	public void SetEnabled(bool bSetEnabled)
	{
		__SetEnabled_Internal(NativePtr, bSetEnabled);
	}

	public void SetCastShadows(bool bNewValue)
	{
		__SetCastShadows_Internal(NativePtr, bNewValue);
	}

	public void SetBrightness(float NewBrightness)
	{
		__SetBrightness_Internal(NativePtr, NewBrightness);
	}

	public void SetAffectTranslucentLighting(bool bNewValue)
	{
		__SetAffectTranslucentLighting_Internal(NativePtr, bNewValue);
	}

	public void OnRep_bEnabled()
	{
		__OnRep_bEnabled_Internal(NativePtr);
	}

	public bool IsEnabled()
	{
		return __IsEnabled_Internal(NativePtr);
	}

	public FLinearColor GetLightColor()
	{
		return __GetLightColor_Internal(NativePtr);
	}

	public float GetBrightness()
	{
		return __GetBrightness_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ToggleEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightFunctionScale_Internal(nint @this, FVector NewLightFunctionScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightFunctionMaterial_Internal(nint @this, nint NewLightFunctionMaterial);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightFunctionFadeDistance_Internal(nint @this, float NewLightFunctionFadeDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightColor_Internal(nint @this, FLinearColor NewLightColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetEnabled_Internal(nint @this, bool bSetEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCastShadows_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetBrightness_Internal(nint @this, float NewBrightness);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAffectTranslucentLighting_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_bEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor __GetLightColor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetBrightness_Internal(nint @this);

	static ALight()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Light");
	}

	protected ALight()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ALight(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
