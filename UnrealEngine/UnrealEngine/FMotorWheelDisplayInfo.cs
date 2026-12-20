using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.MotorWheelDisplayInfo")]
[UnrealStructLayout(20, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 20)]
public class FMotorWheelDisplayInfo : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroAnim.MotorWheelDisplayInfo";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_WheelLocation;

	internal static int __PropertyOffset_WheelSpeed;

	internal static int __PropertyOffset_WheelAccel;

	public unsafe FVector WheelLocation
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_WheelLocation);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_WheelLocation) = value;
		}
	}

	public unsafe float WheelSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WheelSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WheelSpeed) = value;
		}
	}

	public unsafe float WheelAccel
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WheelAccel);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WheelAccel) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroAnim.MotorWheelDisplayInfo", ref _ScriptStructPtr);
	}

	public FMotorWheelDisplayInfo()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMotorWheelDisplayInfo(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMotorWheelDisplayInfo(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMotorWheelDisplayInfo(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMotorWheelDisplayInfo(Pointer, MemoryOwner);
	}
}
