using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroFlowerFlyingLocationParams")]
[UnrealStructLayout(80, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 80)]
public class FKuroFlowerFlyingLocationParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroMovement.KuroFlowerFlyingLocationParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_DeadZoneCenterHeight;

	internal static int __PropertyOffset_DeadZoneThickness;

	internal static int __PropertyOffset_LimitBrakeDeceleration;

	internal static int __PropertyOffset_SoftZoneThickness;

	internal static int __PropertyOffset_DiveFlattenDistance;

	internal static int __PropertyOffset_ReturnMaxSpeed;

	internal static int __PropertyOffset_EscapePitch;

	internal static int __PropertyOffset_ForceDescendPitch;

	internal static int __PropertyOffset_InputDeadZone;

	internal static int __PropertyOffset_GroundTraceDistance;

	internal static int __PropertyOffset_bUseAsyncTrace;

	public unsafe float DeadZoneCenterHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DeadZoneCenterHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DeadZoneCenterHeight) = value;
		}
	}

	public unsafe FVector2D DeadZoneThickness
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_DeadZoneThickness);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_DeadZoneThickness) = value;
		}
	}

	public unsafe float LimitBrakeDeceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LimitBrakeDeceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LimitBrakeDeceleration) = value;
		}
	}

	public unsafe FVector2D SoftZoneThickness
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_SoftZoneThickness);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_SoftZoneThickness) = value;
		}
	}

	public unsafe float DiveFlattenDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DiveFlattenDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DiveFlattenDistance) = value;
		}
	}

	public unsafe float ReturnMaxSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ReturnMaxSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ReturnMaxSpeed) = value;
		}
	}

	public unsafe float EscapePitch
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EscapePitch);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EscapePitch) = value;
		}
	}

	public unsafe float ForceDescendPitch
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ForceDescendPitch);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ForceDescendPitch) = value;
		}
	}

	public unsafe FVector2D InputDeadZone
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_InputDeadZone);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_InputDeadZone) = value;
		}
	}

	public unsafe float GroundTraceDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GroundTraceDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GroundTraceDistance) = value;
		}
	}

	public unsafe bool bUseAsyncTrace
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseAsyncTrace);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseAsyncTrace) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroMovement.KuroFlowerFlyingLocationParams", ref _ScriptStructPtr);
	}

	public FKuroFlowerFlyingLocationParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroFlowerFlyingLocationParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroFlowerFlyingLocationParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroFlowerFlyingLocationParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroFlowerFlyingLocationParams(Pointer, MemoryOwner);
	}
}
