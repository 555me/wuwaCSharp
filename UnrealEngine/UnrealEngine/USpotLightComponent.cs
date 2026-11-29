using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SpotLightComponent")]
[UnrealStructLayout(1296, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1296)]
public class USpotLightComponent : UPointLightComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.SpotLightComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SpotLightShadowDistance;

	internal static int __PropertyOffset_ShadowFadeDistancePercent;

	internal static int __PropertyOffset_ShadowCastMinScreenRadius;

	internal static int __PropertyOffset_InnerConeAngle;

	internal static int __PropertyOffset_OuterConeAngle;

	internal static int __PropertyOffset_VolumetricScatteringViewDependence;

	internal static int __PropertyOffset_bCastPerObjShadows;

	internal static byte __PropertyMask_bCastPerObjShadows;

	internal static int __PropertyOffset_bUseColorfulLightFunction;

	internal static byte __PropertyMask_bUseColorfulLightFunction;

	internal static int __PropertyOffset_bUseColorfulLFOnToonShading;

	internal static byte __PropertyMask_bUseColorfulLFOnToonShading;

	internal static int __PropertyOffset_bUseAsVolumetricLight;

	internal static byte __PropertyMask_bUseAsVolumetricLight;

	internal static int __PropertyOffset_bCastToonShadow;

	internal static byte __PropertyMask_bCastToonShadow;

	public unsafe float SpotLightShadowDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpotLightShadowDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpotLightShadowDistance) = value;
		}
	}

	public unsafe float ShadowFadeDistancePercent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ShadowFadeDistancePercent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ShadowFadeDistancePercent) = value;
		}
	}

	public unsafe float ShadowCastMinScreenRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ShadowCastMinScreenRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ShadowCastMinScreenRadius) = value;
		}
	}

	public unsafe float InnerConeAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InnerConeAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InnerConeAngle) = value;
		}
	}

	public unsafe float OuterConeAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OuterConeAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OuterConeAngle) = value;
		}
	}

	public unsafe float VolumetricScatteringViewDependence
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_VolumetricScatteringViewDependence);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_VolumetricScatteringViewDependence) = value;
		}
	}

	public unsafe bool bCastPerObjShadows
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastPerObjShadows) & __PropertyMask_bCastPerObjShadows) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastPerObjShadows) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastPerObjShadows) & ~__PropertyMask_bCastPerObjShadows) | (value ? __PropertyMask_bCastPerObjShadows : 0));
		}
	}

	public unsafe bool bUseColorfulLightFunction
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseColorfulLightFunction) & __PropertyMask_bUseColorfulLightFunction) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseColorfulLightFunction) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseColorfulLightFunction) & ~__PropertyMask_bUseColorfulLightFunction) | (value ? __PropertyMask_bUseColorfulLightFunction : 0));
		}
	}

	public unsafe bool bUseColorfulLFOnToonShading
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseColorfulLFOnToonShading) & __PropertyMask_bUseColorfulLFOnToonShading) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseColorfulLFOnToonShading) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseColorfulLFOnToonShading) & ~__PropertyMask_bUseColorfulLFOnToonShading) | (value ? __PropertyMask_bUseColorfulLFOnToonShading : 0));
		}
	}

	public unsafe bool bUseAsVolumetricLight
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseAsVolumetricLight) & __PropertyMask_bUseAsVolumetricLight) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseAsVolumetricLight) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseAsVolumetricLight) & ~__PropertyMask_bUseAsVolumetricLight) | (value ? __PropertyMask_bUseAsVolumetricLight : 0));
		}
	}

	public unsafe bool bCastToonShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCastToonShadow) & __PropertyMask_bCastToonShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCastToonShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCastToonShadow) & ~__PropertyMask_bCastToonShadow) | (value ? __PropertyMask_bCastToonShadow : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USpotLightComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USpotLightComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetVolumetricScatteringViewDependence(float NewValue)
	{
		__SetVolumetricScatteringViewDependence_Internal(NativePtr, NewValue);
	}

	public void SetOuterConeAngle(float NewOuterConeAngle)
	{
		__SetOuterConeAngle_Internal(NativePtr, NewOuterConeAngle);
	}

	public void SetInnerConeAngle(float NewInnerConeAngle)
	{
		__SetInnerConeAngle_Internal(NativePtr, NewInnerConeAngle);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVolumetricScatteringViewDependence_Internal(nint @this, float NewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOuterConeAngle_Internal(nint @this, float NewOuterConeAngle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInnerConeAngle_Internal(nint @this, float NewInnerConeAngle);

	static USpotLightComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.SpotLightComponent");
	}

	protected USpotLightComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
