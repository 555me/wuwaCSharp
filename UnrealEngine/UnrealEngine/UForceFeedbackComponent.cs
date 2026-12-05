#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.ForceFeedbackComponent")]
[UnrealStructLayout(800, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 800)]
public class UForceFeedbackComponent : USceneComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.ForceFeedbackComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ForceFeedbackEffect;

	internal static int __PropertyOffset_bAutoDestroy;

	internal static byte __PropertyMask_bAutoDestroy;

	internal static int __PropertyOffset_bStopWhenOwnerDestroyed;

	internal static byte __PropertyMask_bStopWhenOwnerDestroyed;

	internal static int __PropertyOffset_bLooping;

	internal static byte __PropertyMask_bLooping;

	internal static int __PropertyOffset_bIgnoreTimeDilation;

	internal static byte __PropertyMask_bIgnoreTimeDilation;

	internal static int __PropertyOffset_bOverrideAttenuation;

	internal static byte __PropertyMask_bOverrideAttenuation;

	internal static int __PropertyOffset_IntensityMultiplier;

	internal static int __PropertyOffset_AttenuationSettings;

	internal static int __PropertyOffset_OnForceFeedbackFinished;

	private FOnForceFeedbackFinished? _OnForceFeedbackFinished;

	public unsafe UForceFeedbackEffect? ForceFeedbackEffect
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UForceFeedbackEffect>((void**)(NativePtr + __PropertyOffset_ForceFeedbackEffect));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ForceFeedbackEffect), value);
		}
	}

	public unsafe bool bAutoDestroy
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoDestroy) & __PropertyMask_bAutoDestroy) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoDestroy) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoDestroy) & ~__PropertyMask_bAutoDestroy) | (value ? __PropertyMask_bAutoDestroy : 0));
		}
	}

	public unsafe bool bStopWhenOwnerDestroyed
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bStopWhenOwnerDestroyed) & __PropertyMask_bStopWhenOwnerDestroyed) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bStopWhenOwnerDestroyed) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bStopWhenOwnerDestroyed) & ~__PropertyMask_bStopWhenOwnerDestroyed) | (value ? __PropertyMask_bStopWhenOwnerDestroyed : 0));
		}
	}

	public unsafe bool bLooping
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLooping) & __PropertyMask_bLooping) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLooping) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLooping) & ~__PropertyMask_bLooping) | (value ? __PropertyMask_bLooping : 0));
		}
	}

	public unsafe bool bIgnoreTimeDilation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIgnoreTimeDilation) & __PropertyMask_bIgnoreTimeDilation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIgnoreTimeDilation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIgnoreTimeDilation) & ~__PropertyMask_bIgnoreTimeDilation) | (value ? __PropertyMask_bIgnoreTimeDilation : 0));
		}
	}

	public unsafe bool bOverrideAttenuation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bOverrideAttenuation) & __PropertyMask_bOverrideAttenuation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bOverrideAttenuation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bOverrideAttenuation) & ~__PropertyMask_bOverrideAttenuation) | (value ? __PropertyMask_bOverrideAttenuation : 0));
		}
	}

	public unsafe float IntensityMultiplier
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_IntensityMultiplier);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_IntensityMultiplier) = value;
		}
	}

	public unsafe UForceFeedbackAttenuation? AttenuationSettings
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UForceFeedbackAttenuation>((void**)(NativePtr + __PropertyOffset_AttenuationSettings));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AttenuationSettings), value);
		}
	}

	public FOnForceFeedbackFinished OnForceFeedbackFinished
	{
		get
		{
			FastCheckIsValid();
			return _OnForceFeedbackFinished ?? (_OnForceFeedbackFinished = new FOnForceFeedbackFinished(NativePtr + __PropertyOffset_OnForceFeedbackFinished, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnForceFeedbackFinished, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UForceFeedbackComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UForceFeedbackComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void Stop()
	{
		__Stop_Internal(NativePtr);
	}

	public void SetIntensityMultiplier(float NewIntensityMultiplier)
	{
		__SetIntensityMultiplier_Internal(NativePtr, NewIntensityMultiplier);
	}

	public void SetForceFeedbackEffect(UForceFeedbackEffect? NewForceFeedbackEffect)
	{
		__SetForceFeedbackEffect_Internal(NativePtr, NewForceFeedbackEffect?.NativePtr ?? IntPtr.Zero);
	}

	public void Play(float StartTime = 0f)
	{
		__Play_Internal(NativePtr, StartTime);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Stop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIntensityMultiplier_Internal(nint @this, float NewIntensityMultiplier);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetForceFeedbackEffect_Internal(nint @this, nint NewForceFeedbackEffect);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Play_Internal(nint @this, float StartTime);

	static UForceFeedbackComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.ForceFeedbackComponent");
	}

	protected UForceFeedbackComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
