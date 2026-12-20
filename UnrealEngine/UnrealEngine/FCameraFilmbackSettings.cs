using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/CinematicCamera.CameraFilmbackSettings")]
[UnrealStructLayout(12, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 12)]
public class FCameraFilmbackSettings : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/CinematicCamera.CameraFilmbackSettings";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_SensorWidth;

	internal static int __PropertyOffset_SensorHeight;

	internal static int __PropertyOffset_SensorAspectRatio;

	public unsafe float SensorWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SensorWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SensorWidth) = value;
		}
	}

	public unsafe float SensorHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SensorHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SensorHeight) = value;
		}
	}

	public unsafe float SensorAspectRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SensorAspectRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SensorAspectRatio) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/CinematicCamera.CameraFilmbackSettings", ref _ScriptStructPtr);
	}

	public FCameraFilmbackSettings()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FCameraFilmbackSettings(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FCameraFilmbackSettings(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FCameraFilmbackSettings(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FCameraFilmbackSettings(Pointer, MemoryOwner);
	}
}
