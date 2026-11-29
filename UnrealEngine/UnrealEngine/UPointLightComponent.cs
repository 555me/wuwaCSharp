using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PointLightComponent")]
[UnrealStructLayout(1264, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1264)]
public class UPointLightComponent : ULocalLightComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.PointLightComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PointLightShadowDistance;

	internal static int __PropertyOffset_PointShadowFadeDistancePercent;

	internal static int __PropertyOffset_bUseInverseSquaredFalloff;

	internal static byte __PropertyMask_bUseInverseSquaredFalloff;

	internal static int __PropertyOffset_LightFalloffExponent;

	internal static int __PropertyOffset_SourceRadius;

	internal static int __PropertyOffset_SoftSourceRadius;

	internal static int __PropertyOffset_SourceLength;

	internal static int __PropertyOffset_bEnableRainLightParameter;

	internal static int __PropertyOffset_SourceRadius_Rain;

	internal static int __PropertyOffset_SoftSourceRadius_Rain;

	internal static int __PropertyOffset_SourceLength_Rain;

	internal static int __PropertyOffset_bCastSpecialPrimShadow;

	internal static byte __PropertyMask_bCastSpecialPrimShadow;

	internal static int __PropertyOffset_bExcludeFromTODLightManager;

	internal static int __PropertyOffset_bKuroMirrorAttenuation;

	internal static int __PropertyOffset_KuroAttenuationNearDist;

	internal static int __PropertyOffset_KuroAttenuationNearBlur;

	internal static int __PropertyOffset_KuroConeSize;

	internal static int __PropertyOffset_KuroConeBlurSize;

	internal static int __PropertyOffset_KuroRectSize;

	internal static int __PropertyOffset_KuroRectBlurSize;

	public unsafe float PointLightShadowDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PointLightShadowDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PointLightShadowDistance) = value;
		}
	}

	public unsafe float PointShadowFadeDistancePercent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PointShadowFadeDistancePercent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PointShadowFadeDistancePercent) = value;
		}
	}

	public unsafe bool bUseInverseSquaredFalloff
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseInverseSquaredFalloff) & __PropertyMask_bUseInverseSquaredFalloff) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseInverseSquaredFalloff) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseInverseSquaredFalloff) & ~__PropertyMask_bUseInverseSquaredFalloff) | (value ? __PropertyMask_bUseInverseSquaredFalloff : 0));
		}
	}

	public unsafe float LightFalloffExponent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LightFalloffExponent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LightFalloffExponent) = value;
		}
	}

	public unsafe float SourceRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SourceRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SourceRadius) = value;
		}
	}

	public unsafe float SoftSourceRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SoftSourceRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SoftSourceRadius) = value;
		}
	}

	public unsafe float SourceLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SourceLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SourceLength) = value;
		}
	}

	public unsafe bool bEnableRainLightParameter
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableRainLightParameter);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableRainLightParameter) = value;
		}
	}

	public unsafe float SourceRadius_Rain
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SourceRadius_Rain);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SourceRadius_Rain) = value;
		}
	}

	public unsafe float SoftSourceRadius_Rain
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SoftSourceRadius_Rain);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SoftSourceRadius_Rain) = value;
		}
	}

	public unsafe float SourceLength_Rain
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SourceLength_Rain);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SourceLength_Rain) = value;
		}
	}

	public unsafe bool bCastSpecialPrimShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastSpecialPrimShadow) & __PropertyMask_bCastSpecialPrimShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastSpecialPrimShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastSpecialPrimShadow) & ~__PropertyMask_bCastSpecialPrimShadow) | (value ? __PropertyMask_bCastSpecialPrimShadow : 0));
		}
	}

	public unsafe bool bExcludeFromTODLightManager
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bExcludeFromTODLightManager);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bExcludeFromTODLightManager) = value;
		}
	}

	public unsafe bool bKuroMirrorAttenuation
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bKuroMirrorAttenuation);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bKuroMirrorAttenuation) = value;
		}
	}

	public unsafe float KuroAttenuationNearDist
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroAttenuationNearDist);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroAttenuationNearDist) = value;
		}
	}

	public unsafe float KuroAttenuationNearBlur
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroAttenuationNearBlur);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroAttenuationNearBlur) = value;
		}
	}

	public unsafe float KuroConeSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroConeSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroConeSize) = value;
		}
	}

	public unsafe float KuroConeBlurSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroConeBlurSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroConeBlurSize) = value;
		}
	}

	public unsafe float KuroRectSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroRectSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroRectSize) = value;
		}
	}

	public unsafe float KuroRectBlurSize
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_KuroRectBlurSize);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_KuroRectBlurSize) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UPointLightComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UPointLightComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetSourceRadius(float bNewValue)
	{
		__SetSourceRadius_Internal(NativePtr, bNewValue);
	}

	public void SetSourceLength(float NewValue)
	{
		__SetSourceLength_Internal(NativePtr, NewValue);
	}

	public void SetSoftSourceRadius(float bNewValue)
	{
		__SetSoftSourceRadius_Internal(NativePtr, bNewValue);
	}

	public void SetRainLerp(float NewValue)
	{
		__SetRainLerp_Internal(NativePtr, NewValue);
	}

	public void SetLightFalloffExponent(float NewLightFalloffExponent)
	{
		__SetLightFalloffExponent_Internal(NativePtr, NewLightFalloffExponent);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSourceRadius_Internal(nint @this, float bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSourceLength_Internal(nint @this, float NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSoftSourceRadius_Internal(nint @this, float bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRainLerp_Internal(nint @this, float NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLightFalloffExponent_Internal(nint @this, float NewLightFalloffExponent);

	static UPointLightComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.PointLightComponent");
	}

	protected UPointLightComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
