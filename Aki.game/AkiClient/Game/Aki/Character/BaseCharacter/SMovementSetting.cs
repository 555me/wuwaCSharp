using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter;

[HasGetTypeHash]
[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/SMovementSetting.SMovementSetting")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class SMovementSetting : UnrealUserDefinedStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/SMovementSetting.SMovementSetting";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_WalkSpeed;

	internal static int __PropertyOffset_RunSpeed;

	internal static int __PropertyOffset_SprintSpeed;

	internal static int __PropertyOffset_SwingSpeed;

	internal static int __PropertyOffset_Acceleration;

	internal static int __PropertyOffset_SwingAcceleration;

	internal static int __PropertyOffset_GroundFriction;

	internal static int __PropertyOffset_MovementCurve;

	internal static int __PropertyOffset_RotationRateCurve;

	internal static int __PropertyOffset_NormalSwimSpeed;

	internal static int __PropertyOffset_FastSwimSpeed;

	internal static int __PropertyOffset_ControllerRotationSpeed;

	internal static int __PropertyOffset_ControllerRotationSpeedSetting;

	private SMovementRotationSetting? _ControllerRotationSpeedSetting;

	public unsafe float WalkSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WalkSpeed) = value;
		}
	}

	public unsafe float RunSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RunSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RunSpeed) = value;
		}
	}

	public unsafe float SprintSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SprintSpeed) = value;
		}
	}

	public unsafe float SwingSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SwingSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SwingSpeed) = value;
		}
	}

	public unsafe float Acceleration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Acceleration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Acceleration) = value;
		}
	}

	public unsafe float SwingAcceleration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SwingAcceleration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_SwingAcceleration) = value;
		}
	}

	public unsafe float GroundFriction
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundFriction);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_GroundFriction) = value;
		}
	}

	public unsafe UCurveVector? MovementCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveVector>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MovementCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_MovementCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UCurveFloat? RotationRateCurve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationRateCurve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_RotationRateCurve), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float NormalSwimSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NormalSwimSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NormalSwimSpeed) = value;
		}
	}

	public unsafe float FastSwimSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FastSwimSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FastSwimSpeed) = value;
		}
	}

	public unsafe float ControllerRotationSpeed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ControllerRotationSpeed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ControllerRotationSpeed) = value;
		}
	}

	public SMovementRotationSetting ControllerRotationSpeedSetting
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _ControllerRotationSpeedSetting ?? (_ControllerRotationSpeedSetting = new SMovementRotationSetting(((UnrealObject)this).NativePtr + __PropertyOffset_ControllerRotationSpeedSetting, (UnrealObject?)(((object)((UnrealProxyObject)this).MemoryOwner) ?? ((object)this))));
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(SMovementRotationSetting.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_ControllerRotationSpeedSetting, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public static UScriptStructStackOnlyPtr StaticStruct()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit((_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Game/Aki/Character/BaseCharacter/SMovementSetting.SMovementSetting", ref _ScriptStructPtr));
	}

	public SMovementSetting()
	{
	}

	protected override nint GetUStructPtr()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		return UScriptStructStackOnlyPtr.op_Implicit(StaticStruct());
	}

	public SMovementSetting(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public SMovementSetting(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return (IUnrealScriptStructProxy)(object)new SMovementSetting(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return (IUnrealScriptStructProxy)(object)new SMovementSetting(Pointer, MemoryOwner);
	}
}
