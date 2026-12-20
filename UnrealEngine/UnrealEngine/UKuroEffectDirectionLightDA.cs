using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.KuroEffectDirectionLightDA")]
[UnrealStructLayout(1192, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1192)]
public class UKuroEffectDirectionLightDA : UDataAsset, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.KuroEffectDirectionLightDA";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_bWriteDirectionTowardsLight;

	internal static int __PropertyOffset_Direction;

	internal static int __PropertyOffset_Color;

	internal static int __PropertyOffset_Intensity;

	internal static int __PropertyOffset_bUseDirectionCurve;

	internal static int __PropertyOffset_bUseColorCurve;

	internal static int __PropertyOffset_bUseIntensityCurve;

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

	public unsafe bool bWriteDirectionTowardsLight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bWriteDirectionTowardsLight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bWriteDirectionTowardsLight) = value;
		}
	}

	public unsafe FVector Direction
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Direction);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Direction) = value;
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

	public unsafe bool bUseDirectionCurve
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseDirectionCurve);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseDirectionCurve) = value;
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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroEffectDirectionLightDA()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroEffectDirectionLightDA(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public float GetIntensityAtTime(float Time)
	{
		return __GetIntensityAtTime_Internal(NativePtr, Time);
	}

	public FVector GetDirectionAtTime(float Time)
	{
		return __GetDirectionAtTime_Internal(NativePtr, Time);
	}

	public FLinearColor GetColorAtTime(float Time)
	{
		return __GetColorAtTime_Internal(NativePtr, Time);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetIntensityAtTime_Internal(nint @this, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetDirectionAtTime_Internal(nint @this, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FLinearColor __GetColorAtTime_Internal(nint @this, float Time);

	static UKuroEffectDirectionLightDA()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.KuroEffectDirectionLightDA");
	}

	protected UKuroEffectDirectionLightDA(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
