using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.LocalLightComponent")]
[UnrealStructLayout(1184, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1184)]
public abstract class ULocalLightComponent : ULightComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.LocalLightComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Radius_DEPRECATED;

	internal static int __PropertyOffset_AttenuationRadius;

	internal static int __PropertyOffset_IndrectInfluenceFactor;

	internal static int __PropertyOffset_bUseLightFunctionOnMobile;

	internal static byte __PropertyMask_bUseLightFunctionOnMobile;

	internal static int __PropertyOffset_bEnableCullVolume;

	internal static byte __PropertyMask_bEnableCullVolume;

	internal static int __PropertyOffset_CullVolumePointA;

	internal static int __PropertyOffset_CullVolumePointB;

	internal static int __PropertyOffset_CullVolumePointC;

	internal static int __PropertyOffset_bDisableMovablePrimitiveShadow;

	internal static byte __PropertyMask_bDisableMovablePrimitiveShadow;

	public unsafe float Radius_DEPRECATED
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Radius_DEPRECATED);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Radius_DEPRECATED) = value;
		}
	}

	public unsafe float AttenuationRadius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AttenuationRadius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AttenuationRadius) = value;
		}
	}

	public unsafe float IndrectInfluenceFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_IndrectInfluenceFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_IndrectInfluenceFactor) = value;
		}
	}

	public unsafe bool bUseLightFunctionOnMobile
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseLightFunctionOnMobile) & __PropertyMask_bUseLightFunctionOnMobile) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseLightFunctionOnMobile) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseLightFunctionOnMobile) & ~__PropertyMask_bUseLightFunctionOnMobile) | (value ? __PropertyMask_bUseLightFunctionOnMobile : 0));
		}
	}

	public unsafe bool bEnableCullVolume
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableCullVolume) & __PropertyMask_bEnableCullVolume) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableCullVolume) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableCullVolume) & ~__PropertyMask_bEnableCullVolume) | (value ? __PropertyMask_bEnableCullVolume : 0));
		}
	}

	public unsafe FVector4 CullVolumePointA
	{
		get
		{
			return *(FVector4*)(NativePtr + __PropertyOffset_CullVolumePointA);
		}
		set
		{
			*(FVector4*)(NativePtr + __PropertyOffset_CullVolumePointA) = value;
		}
	}

	public unsafe FVector4 CullVolumePointB
	{
		get
		{
			return *(FVector4*)(NativePtr + __PropertyOffset_CullVolumePointB);
		}
		set
		{
			*(FVector4*)(NativePtr + __PropertyOffset_CullVolumePointB) = value;
		}
	}

	public unsafe FVector4 CullVolumePointC
	{
		get
		{
			return *(FVector4*)(NativePtr + __PropertyOffset_CullVolumePointC);
		}
		set
		{
			*(FVector4*)(NativePtr + __PropertyOffset_CullVolumePointC) = value;
		}
	}

	public unsafe bool bDisableMovablePrimitiveShadow
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDisableMovablePrimitiveShadow) & __PropertyMask_bDisableMovablePrimitiveShadow) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDisableMovablePrimitiveShadow) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDisableMovablePrimitiveShadow) & ~__PropertyMask_bDisableMovablePrimitiveShadow) | (value ? __PropertyMask_bDisableMovablePrimitiveShadow : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetUseLightFunctionOnMobile(bool bNewValue)
	{
		__SetUseLightFunctionOnMobile_Internal(NativePtr, bNewValue);
	}

	public void SetAttenuationRadius(float NewRadius)
	{
		__SetAttenuationRadius_Internal(NativePtr, NewRadius);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUseLightFunctionOnMobile_Internal(nint @this, bool bNewValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAttenuationRadius_Internal(nint @this, float NewRadius);

	static ULocalLightComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.LocalLightComponent");
	}

	protected ULocalLightComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ULocalLightComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
