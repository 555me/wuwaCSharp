using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.TimelineComponent")]
[UnrealStructLayout(416, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 416)]
public class UTimelineComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.TimelineComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bIgnoreTimeDilation;

	internal static byte __PropertyMask_bIgnoreTimeDilation;

	private static nint __OnRep_Timeline_NativeFunctionPtr;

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

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UTimelineComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UTimelineComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void Stop()
	{
		__Stop_Internal(NativePtr);
	}

	public void SetVectorCurve(UCurveVector? NewVectorCurve, FName VectorTrackName)
	{
		__SetVectorCurve_Internal(NativePtr, NewVectorCurve?.NativePtr ?? IntPtr.Zero, VectorTrackName);
	}

	public void SetTimelineLength(float NewLength)
	{
		__SetTimelineLength_Internal(NativePtr, NewLength);
	}

	public void SetPlayRate(float NewRate)
	{
		__SetPlayRate_Internal(NativePtr, NewRate);
	}

	public void SetPlaybackPosition(float NewPosition, bool bFireEvents, bool bFireUpdate = true)
	{
		__SetPlaybackPosition_Internal(NativePtr, NewPosition, bFireEvents, bFireUpdate);
	}

	public void SetNewTime(float NewTime)
	{
		__SetNewTime_Internal(NativePtr, NewTime);
	}

	public void SetLooping(bool bNewLooping)
	{
		__SetLooping_Internal(NativePtr, bNewLooping);
	}

	public void SetIgnoreTimeDilation(bool bNewIgnoreTimeDilation)
	{
		__SetIgnoreTimeDilation_Internal(NativePtr, bNewIgnoreTimeDilation);
	}

	public void SetFloatCurve(UCurveFloat? NewFloatCurve, FName FloatTrackName)
	{
		__SetFloatCurve_Internal(NativePtr, NewFloatCurve?.NativePtr ?? IntPtr.Zero, FloatTrackName);
	}

	public void ReverseFromEnd()
	{
		__ReverseFromEnd_Internal(NativePtr);
	}

	public void Reverse()
	{
		__Reverse_Internal(NativePtr);
	}

	public void PlayFromStart()
	{
		__PlayFromStart_Internal(NativePtr);
	}

	public void Play()
	{
		__Play_Internal(NativePtr);
	}

	[SkipLocalsInit]
	public unsafe void OnRep_Timeline()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __OnRep_Timeline_NativeFunctionPtr, null);
	}

	public void MoveInterpFloatForLastKey(FName FloatTrackName, float Time)
	{
		__MoveInterpFloatForLastKey_Internal(NativePtr, FloatTrackName, Time);
	}

	public bool IsReversing()
	{
		return __IsReversing_Internal(NativePtr);
	}

	public bool IsPlaying()
	{
		return __IsPlaying_Internal(NativePtr);
	}

	public bool IsLooping()
	{
		return __IsLooping_Internal(NativePtr);
	}

	public float GetTimelineLength()
	{
		return __GetTimelineLength_Internal(NativePtr);
	}

	public float GetPlayRate()
	{
		return __GetPlayRate_Internal(NativePtr);
	}

	public float GetPlaybackPosition()
	{
		return __GetPlaybackPosition_Internal(NativePtr);
	}

	public bool GetIgnoreTimeDilation()
	{
		return __GetIgnoreTimeDilation_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Stop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVectorCurve_Internal(nint @this, nint NewVectorCurve, FName VectorTrackName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTimelineLength_Internal(nint @this, float NewLength);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlayRate_Internal(nint @this, float NewRate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetPlaybackPosition_Internal(nint @this, float NewPosition, bool bFireEvents, bool bFireUpdate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetNewTime_Internal(nint @this, float NewTime);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLooping_Internal(nint @this, bool bNewLooping);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIgnoreTimeDilation_Internal(nint @this, bool bNewIgnoreTimeDilation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetFloatCurve_Internal(nint @this, nint NewFloatCurve, FName FloatTrackName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReverseFromEnd_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Reverse_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayFromStart_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Play_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MoveInterpFloatForLastKey_Internal(nint @this, FName FloatTrackName, float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsReversing_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPlaying_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsLooping_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetTimelineLength_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetPlayRate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetPlaybackPosition_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetIgnoreTimeDilation_Internal(nint @this);

	static UTimelineComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.TimelineComponent");
	}

	protected UTimelineComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
