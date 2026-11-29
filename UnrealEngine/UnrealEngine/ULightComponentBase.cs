using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.LightComponentBase")]
[UnrealStructLayout(656, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 656)]
public abstract class ULightComponentBase : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.LightComponentBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_LightGuid;

	internal static int __PropertyOffset_Brightness_DEPRECATED;

	internal static int __PropertyOffset_Intensity;

	internal static int __PropertyOffset_LightColor;

	internal static int __PropertyOffset_bAffectsWorld;

	internal static byte __PropertyMask_bAffectsWorld;

	internal static int __PropertyOffset_CastShadows;

	internal static byte __PropertyMask_CastShadows;

	internal static int __PropertyOffset_CastStaticShadows;

	internal static byte __PropertyMask_CastStaticShadows;

	internal static int __PropertyOffset_CastDynamicShadows;

	internal static byte __PropertyMask_CastDynamicShadows;

	internal static int __PropertyOffset_bAffectTranslucentLighting;

	internal static byte __PropertyMask_bAffectTranslucentLighting;

	internal static int __PropertyOffset_bTransmission;

	internal static byte __PropertyMask_bTransmission;

	internal static int __PropertyOffset_bCastVolumetricShadow;

	internal static byte __PropertyMask_bCastVolumetricShadow;

	internal static int __PropertyOffset_bCastDeepShadow;

	internal static byte __PropertyMask_bCastDeepShadow;

	internal static int __PropertyOffset_bCastRaytracedShadow;

	internal static byte __PropertyMask_bCastRaytracedShadow;

	internal static int __PropertyOffset_bAffectReflection;

	internal static byte __PropertyMask_bAffectReflection;

	internal static int __PropertyOffset_bAffectGlobalIllumination;

	internal static byte __PropertyMask_bAffectGlobalIllumination;

	internal static int __PropertyOffset_DeepShadowLayerDistribution;

	internal static int __PropertyOffset_IndirectLightingIntensity;

	internal static int __PropertyOffset_VolumetricScatteringIntensity;

	internal static int __PropertyOffset_VolumetricFogScatteringIntensity;

	internal static int __PropertyOffset_SamplesPerPixel;

	public unsafe FGuid LightGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_LightGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_LightGuid) = value;
		}
	}

	public unsafe float Brightness_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Brightness_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Brightness_DEPRECATED) = value;
		}
	}

	public unsafe float Intensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Intensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Intensity) = value;
		}
	}

	public unsafe FColor LightColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_LightColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_LightColor) = value;
		}
	}

	public unsafe bool bAffectsWorld
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAffectsWorld) & __PropertyMask_bAffectsWorld) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAffectsWorld) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAffectsWorld) & ~__PropertyMask_bAffectsWorld) | (value ? __PropertyMask_bAffectsWorld : 0));
		}
	}

	public unsafe bool CastShadows
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_CastShadows) & __PropertyMask_CastShadows) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_CastShadows) = (byte)((*(byte*)(NativePtr + __PropertyOffset_CastShadows) & ~__PropertyMask_CastShadows) | (value ? __PropertyMask_CastShadows : 0));
		}
	}

	public unsafe bool CastStaticShadows
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_CastStaticShadows) & __PropertyMask_CastStaticShadows) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_CastStaticShadows) = (byte)((*(byte*)(NativePtr + __PropertyOffset_CastStaticShadows) & ~__PropertyMask_CastStaticShadows) | (value ? __PropertyMask_CastStaticShadows : 0));
		}
	}

	public unsafe bool CastDynamicShadows
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_CastDynamicShadows) & __PropertyMask_CastDynamicShadows) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_CastDynamicShadows) = (byte)((*(byte*)(NativePtr + __PropertyOffset_CastDynamicShadows) & ~__PropertyMask_CastDynamicShadows) | (value ? __PropertyMask_CastDynamicShadows : 0));
		}
	}

	public unsafe bool bAffectTranslucentLighting
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAffectTranslucentLighting) & __PropertyMask_bAffectTranslucentLighting) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAffectTranslucentLighting) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAffectTranslucentLighting) & ~__PropertyMask_bAffectTranslucentLighting) | (value ? __PropertyMask_bAffectTranslucentLighting : 0));
		}
	}

	public unsafe bool bTransmission
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bTransmission) & __PropertyMask_bTransmission) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bTransmission) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bTransmission) & ~__PropertyMask_bTransmission) | (value ? __PropertyMask_bTransmission : 0));
		}
	}

	public unsafe bool bCastVolumetricShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastVolumetricShadow) & __PropertyMask_bCastVolumetricShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastVolumetricShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastVolumetricShadow) & ~__PropertyMask_bCastVolumetricShadow) | (value ? __PropertyMask_bCastVolumetricShadow : 0));
		}
	}

	public unsafe bool bCastDeepShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastDeepShadow) & __PropertyMask_bCastDeepShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastDeepShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastDeepShadow) & ~__PropertyMask_bCastDeepShadow) | (value ? __PropertyMask_bCastDeepShadow : 0));
		}
	}

	public unsafe bool bCastRaytracedShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastRaytracedShadow) & __PropertyMask_bCastRaytracedShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastRaytracedShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastRaytracedShadow) & ~__PropertyMask_bCastRaytracedShadow) | (value ? __PropertyMask_bCastRaytracedShadow : 0));
		}
	}

	public unsafe bool bAffectReflection
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAffectReflection) & __PropertyMask_bAffectReflection) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAffectReflection) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAffectReflection) & ~__PropertyMask_bAffectReflection) | (value ? __PropertyMask_bAffectReflection : 0));
		}
	}

	public unsafe bool bAffectGlobalIllumination
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAffectGlobalIllumination) & __PropertyMask_bAffectGlobalIllumination) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAffectGlobalIllumination) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAffectGlobalIllumination) & ~__PropertyMask_bAffectGlobalIllumination) | (value ? __PropertyMask_bAffectGlobalIllumination : 0));
		}
	}

	public unsafe float DeepShadowLayerDistribution
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DeepShadowLayerDistribution);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DeepShadowLayerDistribution) = value;
		}
	}

	public unsafe float IndirectLightingIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_IndirectLightingIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_IndirectLightingIntensity) = value;
		}
	}

	public unsafe float VolumetricScatteringIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VolumetricScatteringIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VolumetricScatteringIntensity) = value;
		}
	}

	public unsafe float VolumetricFogScatteringIntensity
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VolumetricFogScatteringIntensity);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VolumetricFogScatteringIntensity) = value;
		}
	}

	public unsafe int SamplesPerPixel
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SamplesPerPixel);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SamplesPerPixel) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetSamplesPerPixel(int NewValue)
	{
		__SetSamplesPerPixel_Internal(NativePtr, NewValue);
	}

	public void SetCastVolumetricShadow(bool bNewValue)
	{
		__SetCastVolumetricShadow_Internal(NativePtr, bNewValue);
	}

	public void SetCastShadows(bool bNewValue)
	{
		__SetCastShadows_Internal(NativePtr, bNewValue);
	}

	public void SetCastRaytracedShadow(bool bNewValue)
	{
		__SetCastRaytracedShadow_Internal(NativePtr, bNewValue);
	}

	public void SetCastDeepShadow(bool bNewValue)
	{
		__SetCastDeepShadow_Internal(NativePtr, bNewValue);
	}

	public void SetAffectReflection(bool bNewValue)
	{
		__SetAffectReflection_Internal(NativePtr, bNewValue);
	}

	public void SetAffectGlobalIllumination(bool bNewValue)
	{
		__SetAffectGlobalIllumination_Internal(NativePtr, bNewValue);
	}

	public FLinearColor GetLightColor()
	{
		return __GetLightColor_Internal(NativePtr);
	}

	public bool GetCastShadows()
	{
		return __GetCastShadows_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSamplesPerPixel_Internal(nint @this, int NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCastVolumetricShadow_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCastShadows_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCastRaytracedShadow_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCastDeepShadow_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAffectReflection_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAffectGlobalIllumination_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor __GetLightColor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetCastShadows_Internal(nint @this);

	static ULightComponentBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.LightComponentBase");
	}

	protected ULightComponentBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ULightComponentBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
