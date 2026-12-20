using System;
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CinematicCamera.CameraTrackingFocusSettings")]
[UnrealStructLayout(64, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 64)]
public class FCameraTrackingFocusSettings : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CinematicCamera.CameraTrackingFocusSettings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_ActorToTrack;

	internal static int __PropertyOffset_RelativeOffset;

	internal static int __PropertyOffset_bDrawDebugTrackingFocusPoint;

	internal static byte __PropertyMask_bDrawDebugTrackingFocusPoint;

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

	public unsafe bool bDrawDebugTrackingFocusPoint
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawDebugTrackingFocusPoint) & __PropertyMask_bDrawDebugTrackingFocusPoint) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawDebugTrackingFocusPoint) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawDebugTrackingFocusPoint) & ~__PropertyMask_bDrawDebugTrackingFocusPoint) | (value ? __PropertyMask_bDrawDebugTrackingFocusPoint : 0));
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CinematicCamera.CameraTrackingFocusSettings", ref _ScriptStructPtr);
	}

	public FCameraTrackingFocusSettings()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FCameraTrackingFocusSettings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FCameraTrackingFocusSettings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FCameraTrackingFocusSettings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FCameraTrackingFocusSettings(Pointer, MemoryOwner);
	}
}
