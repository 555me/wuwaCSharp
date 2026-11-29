using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroEffectPointLightDA")]
[UnrealStructLayout(1488, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1488)]
public class UKuroEffectPointLightDA : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroEffectPointLightDA";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_bAffectScene;

	internal static int __PropertyOffset_Position;

	internal static int __PropertyOffset_Color;

	internal static int __PropertyOffset_Intensity;

	internal static int __PropertyOffset_FalloffExponent;

	internal static int __PropertyOffset_AttenuationRadius;

	internal static int __PropertyOffset_bUsePositionCurve;

	internal static int __PropertyOffset_bUseColorCurve;

	internal static int __PropertyOffset_bUseIntensityCurve;

	internal static int __PropertyOffset_bUseFalloffExponentCurve;

	internal static int __PropertyOffset_bUseAttenuationRadiusCurve;

	public unsafe float Duration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public unsafe bool bAffectScene
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAffectScene);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAffectScene) = value;
		}
	}

	public unsafe FVector Position
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Position);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Position) = value;
		}
	}

	public unsafe FLinearColor Color
	{
		get
		{
			return *(FLinearColor*)(NativePtr + __PropertyOffset_Color);
		}
		set
		{
			*(FLinearColor*)(NativePtr + __PropertyOffset_Color) = value;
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

	public unsafe float FalloffExponent
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FalloffExponent);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FalloffExponent) = value;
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

	public unsafe bool bUsePositionCurve
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUsePositionCurve);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUsePositionCurve) = value;
		}
	}

	public unsafe bool bUseColorCurve
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseColorCurve);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseColorCurve) = value;
		}
	}

	public unsafe bool bUseIntensityCurve
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseIntensityCurve);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseIntensityCurve) = value;
		}
	}

	public unsafe bool bUseFalloffExponentCurve
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseFalloffExponentCurve);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseFalloffExponentCurve) = value;
		}
	}

	public unsafe bool bUseAttenuationRadiusCurve
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseAttenuationRadiusCurve);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseAttenuationRadiusCurve) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroEffectPointLightDA()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroEffectPointLightDA(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public FVector GetPositionAtTime(float Time)
	{
		return __GetPositionAtTime_Internal(NativePtr, Time);
	}

	public float GetIntensityAtTime(float Time)
	{
		return __GetIntensityAtTime_Internal(NativePtr, Time);
	}

	public float GetFalloffExponentAtTime(float Time)
	{
		return __GetFalloffExponentAtTime_Internal(NativePtr, Time);
	}

	public FLinearColor GetColorAtTime(float Time)
	{
		return __GetColorAtTime_Internal(NativePtr, Time);
	}

	public float GetAttenuationRadiusAtTime(float Time)
	{
		return __GetAttenuationRadiusAtTime_Internal(NativePtr, Time);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetPositionAtTime_Internal(nint @this, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetIntensityAtTime_Internal(nint @this, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFalloffExponentAtTime_Internal(nint @this, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor __GetColorAtTime_Internal(nint @this, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAttenuationRadiusAtTime_Internal(nint @this, float Time);

	static UKuroEffectPointLightDA()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroEffectPointLightDA");
	}

	protected UKuroEffectPointLightDA(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
