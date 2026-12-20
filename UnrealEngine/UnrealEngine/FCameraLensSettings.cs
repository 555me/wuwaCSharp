using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CinematicCamera.CameraLensSettings")]
[UnrealStructLayout(24, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FCameraLensSettings : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CinematicCamera.CameraLensSettings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MinFocalLength;

	internal static int __PropertyOffset_MaxFocalLength;

	internal static int __PropertyOffset_MinFStop;

	internal static int __PropertyOffset_MaxFStop;

	internal static int __PropertyOffset_MinimumFocusDistance;

	internal static int __PropertyOffset_DiaphragmBladeCount;

	public unsafe float MinFocalLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinFocalLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinFocalLength) = value;
		}
	}

	public unsafe float MaxFocalLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxFocalLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxFocalLength) = value;
		}
	}

	public unsafe float MinFStop
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinFStop);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinFStop) = value;
		}
	}

	public unsafe float MaxFStop
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxFStop);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxFStop) = value;
		}
	}

	public unsafe float MinimumFocusDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinimumFocusDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinimumFocusDistance) = value;
		}
	}

	public unsafe int DiaphragmBladeCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_DiaphragmBladeCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_DiaphragmBladeCount) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CinematicCamera.CameraLensSettings", ref _ScriptStructPtr);
	}

	public FCameraLensSettings()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FCameraLensSettings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FCameraLensSettings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FCameraLensSettings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FCameraLensSettings(Pointer, MemoryOwner);
	}
}
