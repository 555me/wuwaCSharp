#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CinematicCamera.CameraFocusSettings")]
[UnrealStructLayout(96, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 96)]
public class FCameraFocusSettings : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CinematicCamera.CameraFocusSettings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FocusMethod;

	internal static int __PropertyOffset_ManualFocusDistance;

	internal static int __PropertyOffset_TrackingFocusSettings;

	private FCameraTrackingFocusSettings? _TrackingFocusSettings;

	internal static int __PropertyOffset_bDrawDebugFocusPlane;

	internal static byte __PropertyMask_bDrawDebugFocusPlane;

	internal static int __PropertyOffset_DebugFocusPlaneColor;

	internal static int __PropertyOffset_bSmoothFocusChanges;

	internal static byte __PropertyMask_bSmoothFocusChanges;

	internal static int __PropertyOffset_bUseForegroundBlur;

	internal static byte __PropertyMask_bUseForegroundBlur;

	internal static int __PropertyOffset_FocusSmoothingInterpSpeed;

	internal static int __PropertyOffset_FocusOffset;

	public unsafe ECameraFocusMethod FocusMethod
	{
		get
		{
			return *(ECameraFocusMethod*)(NativePtr + __PropertyOffset_FocusMethod);
		}
		set
		{
			*(ECameraFocusMethod*)(NativePtr + __PropertyOffset_FocusMethod) = value;
		}
	}

	public unsafe float ManualFocusDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ManualFocusDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ManualFocusDistance) = value;
		}
	}

	public FCameraTrackingFocusSettings TrackingFocusSettings
	{
		get
		{
			FastCheckIsValid();
			return _TrackingFocusSettings ?? (_TrackingFocusSettings = new FCameraTrackingFocusSettings(NativePtr + __PropertyOffset_TrackingFocusSettings, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FCameraTrackingFocusSettings.StaticStruct(), NativePtr + __PropertyOffset_TrackingFocusSettings, value.NativePtr);
		}
	}

	public unsafe bool bDrawDebugFocusPlane
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawDebugFocusPlane) & __PropertyMask_bDrawDebugFocusPlane) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawDebugFocusPlane) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawDebugFocusPlane) & ~__PropertyMask_bDrawDebugFocusPlane) | (value ? __PropertyMask_bDrawDebugFocusPlane : 0));
		}
	}

	public unsafe FColor DebugFocusPlaneColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_DebugFocusPlaneColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_DebugFocusPlaneColor) = value;
		}
	}

	public unsafe bool bSmoothFocusChanges
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSmoothFocusChanges) & __PropertyMask_bSmoothFocusChanges) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSmoothFocusChanges) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSmoothFocusChanges) & ~__PropertyMask_bSmoothFocusChanges) | (value ? __PropertyMask_bSmoothFocusChanges : 0));
		}
	}

	public unsafe bool bUseForegroundBlur
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bUseForegroundBlur) & __PropertyMask_bUseForegroundBlur) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bUseForegroundBlur) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bUseForegroundBlur) & ~__PropertyMask_bUseForegroundBlur) | (value ? __PropertyMask_bUseForegroundBlur : 0));
		}
	}

	public unsafe float FocusSmoothingInterpSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FocusSmoothingInterpSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FocusSmoothingInterpSpeed) = value;
		}
	}

	public unsafe float FocusOffset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FocusOffset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FocusOffset) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CinematicCamera.CameraFocusSettings", ref _ScriptStructPtr);
	}

	public FCameraFocusSettings()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FCameraFocusSettings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FCameraFocusSettings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FCameraFocusSettings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FCameraFocusSettings(Pointer, MemoryOwner);
	}
}
