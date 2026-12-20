using System;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CinematicCamera.CameraLookatTrackingSettings")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 88)]
public class FCameraLookatTrackingSettings : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CinematicCamera.CameraLookatTrackingSettings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bEnableLookAtTracking;

	internal static byte __PropertyMask_bEnableLookAtTracking;

	internal static int __PropertyOffset_bDrawDebugLookAtTrackingPosition;

	internal static byte __PropertyMask_bDrawDebugLookAtTrackingPosition;

	internal static int __PropertyOffset_LookAtTrackingInterpSpeed;

	internal static int __PropertyOffset_ActorToTrack;

	internal static int __PropertyOffset_RelativeOffset;

	internal static int __PropertyOffset_bAllowRoll;

	internal static byte __PropertyMask_bAllowRoll;

	public unsafe bool bEnableLookAtTracking
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableLookAtTracking) & __PropertyMask_bEnableLookAtTracking) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableLookAtTracking) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableLookAtTracking) & ~__PropertyMask_bEnableLookAtTracking) | (value ? __PropertyMask_bEnableLookAtTracking : 0));
		}
	}

	public unsafe bool bDrawDebugLookAtTrackingPosition
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawDebugLookAtTrackingPosition) & __PropertyMask_bDrawDebugLookAtTrackingPosition) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawDebugLookAtTrackingPosition) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawDebugLookAtTrackingPosition) & ~__PropertyMask_bDrawDebugLookAtTrackingPosition) | (value ? __PropertyMask_bDrawDebugLookAtTrackingPosition : 0));
		}
	}

	public unsafe float LookAtTrackingInterpSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LookAtTrackingInterpSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LookAtTrackingInterpSpeed) = value;
		}
	}

	public TSoftObjectPtr<AActor> ActorToTrack
	{
		get
		{
			return new TSoftObjectPtr<AActor>(NativePtr + __PropertyOffset_ActorToTrack, MemoryOwner ?? this);
		}
		set
		{
			FSoftObjectPtr.NativeCopy(NativePtr + __PropertyOffset_ActorToTrack, value?.NativePtr ?? IntPtr.Zero);
		}
	}

	public unsafe FVector RelativeOffset
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_RelativeOffset);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_RelativeOffset) = value;
		}
	}

	public unsafe bool bAllowRoll
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowRoll) & __PropertyMask_bAllowRoll) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowRoll) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowRoll) & ~__PropertyMask_bAllowRoll) | (value ? __PropertyMask_bAllowRoll : 0));
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CinematicCamera.CameraLookatTrackingSettings", ref _ScriptStructPtr);
	}

	public FCameraLookatTrackingSettings()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FCameraLookatTrackingSettings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FCameraLookatTrackingSettings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FCameraLookatTrackingSettings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FCameraLookatTrackingSettings(Pointer, MemoryOwner);
	}
}
