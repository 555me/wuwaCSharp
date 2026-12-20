using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.KuroMovementSetting")]
[UnrealStructLayout(88, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 88)]
public class FKuroMovementSetting : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.KuroMovementSetting";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Acceleration;

	internal static int __PropertyOffset_ControllerRotationSpeed;

	internal static int __PropertyOffset_ControllerRotationSpeedSetting;

	internal static int __PropertyOffset_FastSwimSpeed;

	internal static int __PropertyOffset_GroundFriction;

	internal static int __PropertyOffset_MovementCurve;

	internal static int __PropertyOffset_NormalSwimSpeed;

	internal static int __PropertyOffset_RotationRateCurve;

	internal static int __PropertyOffset_RunSpeed;

	internal static int __PropertyOffset_SprintSpeed;

	internal static int __PropertyOffset_SwingAcceleration;

	internal static int __PropertyOffset_SwingSpeed;

	internal static int __PropertyOffset_WalkSpeed;

	public unsafe float Acceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Acceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Acceleration) = value;
		}
	}

	public unsafe float ControllerRotationSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ControllerRotationSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ControllerRotationSpeed) = value;
		}
	}

	public unsafe FKuroMovementRotationSetting ControllerRotationSpeedSetting
	{
		get
		{
			return *(FKuroMovementRotationSetting*)(NativePtr + __PropertyOffset_ControllerRotationSpeedSetting);
		}
		set
		{
			*(FKuroMovementRotationSetting*)(NativePtr + __PropertyOffset_ControllerRotationSpeedSetting) = value;
		}
	}

	public unsafe float FastSwimSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FastSwimSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FastSwimSpeed) = value;
		}
	}

	public unsafe float GroundFriction
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GroundFriction);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GroundFriction) = value;
		}
	}

	public unsafe UCurveVector? MovementCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveVector>((void**)(NativePtr + __PropertyOffset_MovementCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MovementCurve), value);
		}
	}

	public unsafe float NormalSwimSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NormalSwimSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NormalSwimSpeed) = value;
		}
	}

	public unsafe UCurveFloat? RotationRateCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_RotationRateCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_RotationRateCurve), value);
		}
	}

	public unsafe float RunSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RunSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RunSpeed) = value;
		}
	}

	public unsafe float SprintSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SprintSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SprintSpeed) = value;
		}
	}

	public unsafe float SwingAcceleration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SwingAcceleration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SwingAcceleration) = value;
		}
	}

	public unsafe float SwingSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SwingSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SwingSpeed) = value;
		}
	}

	public unsafe float WalkSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WalkSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WalkSpeed) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.KuroMovementSetting", ref _ScriptStructPtr);
	}

	public FKuroMovementSetting()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FKuroMovementSetting(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroMovementSetting(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FKuroMovementSetting(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FKuroMovementSetting(Pointer, MemoryOwner);
	}
}
