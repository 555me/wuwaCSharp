using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroMovement.KuroBudClimbingFloatingParams")]
[UnrealStructLayout(44, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 44)]
public class FKuroBudClimbingFloatingParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroMovement.KuroBudClimbingFloatingParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FlySpeed;

	internal static int __PropertyOffset_SpeedChangeAcceleration;

	internal static int __PropertyOffset_LaunchEndSpeed;

	internal static int __PropertyOffset_MaxRoll;

	internal static int __PropertyOffset_TurnSpeed;

	internal static int __PropertyOffset_ReturnSpeed;

	internal static int __PropertyOffset_RollSmoothRatio;

	internal static int __PropertyOffset_InputDeadZone;

	internal static int __PropertyOffset_HeightPullRate;

	internal static int __PropertyOffset_MaxHeightPullSpeed;

	internal static int __PropertyOffset_EndBrakeDistance;

	public unsafe float FlySpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FlySpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FlySpeed) = value;
		}
	}

	public unsafe float SpeedChangeAcceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SpeedChangeAcceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SpeedChangeAcceleration) = value;
		}
	}

	public unsafe float LaunchEndSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LaunchEndSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LaunchEndSpeed) = value;
		}
	}

	public unsafe float MaxRoll
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxRoll);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxRoll) = value;
		}
	}

	public unsafe float TurnSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TurnSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TurnSpeed) = value;
		}
	}

	public unsafe float ReturnSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ReturnSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ReturnSpeed) = value;
		}
	}

	public unsafe float RollSmoothRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RollSmoothRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RollSmoothRatio) = value;
		}
	}

	public unsafe float InputDeadZone
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_InputDeadZone);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_InputDeadZone) = value;
		}
	}

	public unsafe float HeightPullRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HeightPullRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HeightPullRate) = value;
		}
	}

	public unsafe float MaxHeightPullSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxHeightPullSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxHeightPullSpeed) = value;
		}
	}

	public unsafe float EndBrakeDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_EndBrakeDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_EndBrakeDistance) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroMovement.KuroBudClimbingFloatingParams", ref _ScriptStructPtr);
	}

	public FKuroBudClimbingFloatingParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroBudClimbingFloatingParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroBudClimbingFloatingParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroBudClimbingFloatingParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroBudClimbingFloatingParams(Pointer, MemoryOwner);
	}
}
