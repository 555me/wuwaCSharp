using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AkAudio.AkComponent")]
[UnrealStructLayout(960, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 960)]
public class UAkComponent : UAkGameObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AkAudio.AkComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_StopWhenOwnerDestroyed;

	internal static int __PropertyOffset_AttenuationScalingFactor;

	internal static int __PropertyOffset_bUseReverbVolumes;

	internal static int __PropertyOffset_bEnableOcclusion;

	public unsafe bool StopWhenOwnerDestroyed
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_StopWhenOwnerDestroyed);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_StopWhenOwnerDestroyed) = value;
		}
	}

	public unsafe float AttenuationScalingFactor
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AttenuationScalingFactor);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AttenuationScalingFactor) = value;
		}
	}

	public unsafe bool bUseReverbVolumes
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseReverbVolumes);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseReverbVolumes) = value;
		}
	}

	public unsafe bool bEnableOcclusion
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnableOcclusion);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnableOcclusion) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAkComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAkComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UseReverbVolumes(bool inUseReverbVolumes)
	{
		__UseReverbVolumes_Internal(NativePtr, inUseReverbVolumes);
	}

	public unsafe void SetSwitch(UAkSwitchValue? SwitchValue, string SwitchGroup, string SwitchState)
	{
		FString SwitchGroup2 = FString.AllocTemp(SwitchGroup);
		FString SwitchState2 = FString.AllocTemp(SwitchState);
		__SetSwitch_Internal(NativePtr, SwitchValue?.NativePtr ?? IntPtr.Zero, in SwitchGroup2, in SwitchState2);
		FString.NativeDestruct(&SwitchGroup2);
		FString.NativeDestruct(&SwitchState2);
	}

	public void SetStopWhenOwnerDestroyed(bool bStopWhenOwnerDestroyed)
	{
		__SetStopWhenOwnerDestroyed_Internal(NativePtr, bStopWhenOwnerDestroyed);
	}

	public void SetOutputBusVolume(float BusVolume)
	{
		__SetOutputBusVolume_Internal(NativePtr, BusVolume);
	}

	public void SetLocationOffsets(in TArray<FVector>? Offsets)
	{
		__SetLocationOffsets_Internal(NativePtr, (Offsets ?? new TArray<FVector>()).NativePtr);
	}

	public void SetListeners(in TArray<UAkComponent>? Listeners)
	{
		__SetListeners_Internal(NativePtr, (Listeners ?? new TArray<UAkComponent>()).NativePtr);
	}

	public void SetAttenuationScalingFactor(float Value)
	{
		__SetAttenuationScalingFactor_Internal(NativePtr, Value);
	}

	public float GetAttenuationRadius()
	{
		return __GetAttenuationRadius_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UseReverbVolumes_Internal(nint @this, bool inUseReverbVolumes);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSwitch_Internal(nint @this, nint SwitchValue, in FString SwitchGroup, in FString SwitchState);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetStopWhenOwnerDestroyed_Internal(nint @this, bool bStopWhenOwnerDestroyed);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOutputBusVolume_Internal(nint @this, float BusVolume);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLocationOffsets_Internal(nint @this, nint Offsets);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetListeners_Internal(nint @this, nint Listeners);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAttenuationScalingFactor_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAttenuationRadius_Internal(nint @this);

	static UAkComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AkAudio.AkComponent");
	}

	protected UAkComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
