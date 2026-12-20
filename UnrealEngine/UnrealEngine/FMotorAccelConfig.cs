#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroVehicle.MotorAccelConfig")]
[UnrealStructLayout(384, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 384)]
public class FMotorAccelConfig : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroVehicle.MotorAccelConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bDoubleDrive;

	internal static int __PropertyOffset_BackWheelRate;

	private FMotorFloatRange? _BackWheelRate;

	internal static int __PropertyOffset_NormalDrag;

	internal static int __PropertyOffset_FrontWheelBrakingDrag;

	internal static int __PropertyOffset_BackWheelBrakingDrag;

	internal static int __PropertyOffset_DragNormalNoInput;

	internal static int __PropertyOffset_BackMoveBrakingDragAbs;

	internal static int __PropertyOffset_BackMoveBrakingDragRate;

	internal static int __PropertyOffset_PowerAccel;

	private FMotorFloatRange? _PowerAccel;

	internal static int __PropertyOffset_MaxTimeLengthWhenNoSupport;

	internal static int __PropertyOffset_RotateAccelNormal;

	internal static int __PropertyOffset_TurnSpeedNormal;

	private FMotorFloatRange? _TurnSpeedNormal;

	internal static int __PropertyOffset_TurnSpeedRateNormal;

	private FMotorFloatRange? _TurnSpeedRateNormal;

	internal static int __PropertyOffset_RotateAccelFrontBraking;

	internal static int __PropertyOffset_TurnSpeedFrontBraking;

	private FMotorFloatRange? _TurnSpeedFrontBraking;

	internal static int __PropertyOffset_TurnSpeedRateFrontBraking;

	private FMotorFloatRange? _TurnSpeedRateFrontBraking;

	internal static int __PropertyOffset_RotateAccelBackMove;

	internal static int __PropertyOffset_TurnSpeedBackMove;

	private FMotorFloatRange? _TurnSpeedBackMove;

	internal static int __PropertyOffset_FrontWheelPressureRateIncreaseBackBraking;

	private FMotorFloatRange? _FrontWheelPressureRateIncreaseBackBraking;

	internal static int __PropertyOffset_FrontWheelAccelRateBackBraking;

	private FMotorFloatRange? _FrontWheelAccelRateBackBraking;

	internal static int __PropertyOffset_RotateAccelBackBraking;

	private FMotorFloatRange? _RotateAccelBackBraking;

	internal static int __PropertyOffset_RotateAccelRateBackBraking;

	private FMotorFloatRange? _RotateAccelRateBackBraking;

	internal static int __PropertyOffset_TurnSpeedBackBraking;

	private FMotorFloatRange? _TurnSpeedBackBraking;

	internal static int __PropertyOffset_TurnSpeedRateBackBraking;

	private FMotorFloatRange? _TurnSpeedRateBackBraking;

	internal static int __PropertyOffset_MaxSpeed;

	internal static int __PropertyOffset_MaxBackSpeed;

	internal static int __PropertyOffset_MaxSpeedInTurn;

	public unsafe bool bDoubleDrive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDoubleDrive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDoubleDrive) = value;
		}
	}

	public FMotorFloatRange BackWheelRate
	{
		get
		{
			FastCheckIsValid();
			return _BackWheelRate ?? (_BackWheelRate = new FMotorFloatRange(NativePtr + __PropertyOffset_BackWheelRate, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_BackWheelRate, value.NativePtr);
		}
	}

	public unsafe float NormalDrag
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_NormalDrag);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_NormalDrag) = value;
		}
	}

	public unsafe float FrontWheelBrakingDrag
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FrontWheelBrakingDrag);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FrontWheelBrakingDrag) = value;
		}
	}

	public unsafe float BackWheelBrakingDrag
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BackWheelBrakingDrag);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BackWheelBrakingDrag) = value;
		}
	}

	public unsafe float DragNormalNoInput
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DragNormalNoInput);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DragNormalNoInput) = value;
		}
	}

	public unsafe float BackMoveBrakingDragAbs
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BackMoveBrakingDragAbs);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BackMoveBrakingDragAbs) = value;
		}
	}

	public unsafe float BackMoveBrakingDragRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BackMoveBrakingDragRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BackMoveBrakingDragRate) = value;
		}
	}

	public FMotorFloatRange PowerAccel
	{
		get
		{
			FastCheckIsValid();
			return _PowerAccel ?? (_PowerAccel = new FMotorFloatRange(NativePtr + __PropertyOffset_PowerAccel, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_PowerAccel, value.NativePtr);
		}
	}

	public unsafe float MaxTimeLengthWhenNoSupport
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxTimeLengthWhenNoSupport);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxTimeLengthWhenNoSupport) = value;
		}
	}

	public unsafe float RotateAccelNormal
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RotateAccelNormal);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RotateAccelNormal) = value;
		}
	}

	public FMotorFloatRange TurnSpeedNormal
	{
		get
		{
			FastCheckIsValid();
			return _TurnSpeedNormal ?? (_TurnSpeedNormal = new FMotorFloatRange(NativePtr + __PropertyOffset_TurnSpeedNormal, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_TurnSpeedNormal, value.NativePtr);
		}
	}

	public FMotorFloatRange TurnSpeedRateNormal
	{
		get
		{
			FastCheckIsValid();
			return _TurnSpeedRateNormal ?? (_TurnSpeedRateNormal = new FMotorFloatRange(NativePtr + __PropertyOffset_TurnSpeedRateNormal, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_TurnSpeedRateNormal, value.NativePtr);
		}
	}

	public unsafe float RotateAccelFrontBraking
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RotateAccelFrontBraking);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RotateAccelFrontBraking) = value;
		}
	}

	public FMotorFloatRange TurnSpeedFrontBraking
	{
		get
		{
			FastCheckIsValid();
			return _TurnSpeedFrontBraking ?? (_TurnSpeedFrontBraking = new FMotorFloatRange(NativePtr + __PropertyOffset_TurnSpeedFrontBraking, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_TurnSpeedFrontBraking, value.NativePtr);
		}
	}

	public FMotorFloatRange TurnSpeedRateFrontBraking
	{
		get
		{
			FastCheckIsValid();
			return _TurnSpeedRateFrontBraking ?? (_TurnSpeedRateFrontBraking = new FMotorFloatRange(NativePtr + __PropertyOffset_TurnSpeedRateFrontBraking, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_TurnSpeedRateFrontBraking, value.NativePtr);
		}
	}

	public unsafe float RotateAccelBackMove
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RotateAccelBackMove);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RotateAccelBackMove) = value;
		}
	}

	public FMotorFloatRange TurnSpeedBackMove
	{
		get
		{
			FastCheckIsValid();
			return _TurnSpeedBackMove ?? (_TurnSpeedBackMove = new FMotorFloatRange(NativePtr + __PropertyOffset_TurnSpeedBackMove, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_TurnSpeedBackMove, value.NativePtr);
		}
	}

	public FMotorFloatRange FrontWheelPressureRateIncreaseBackBraking
	{
		get
		{
			FastCheckIsValid();
			return _FrontWheelPressureRateIncreaseBackBraking ?? (_FrontWheelPressureRateIncreaseBackBraking = new FMotorFloatRange(NativePtr + __PropertyOffset_FrontWheelPressureRateIncreaseBackBraking, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_FrontWheelPressureRateIncreaseBackBraking, value.NativePtr);
		}
	}

	public FMotorFloatRange FrontWheelAccelRateBackBraking
	{
		get
		{
			FastCheckIsValid();
			return _FrontWheelAccelRateBackBraking ?? (_FrontWheelAccelRateBackBraking = new FMotorFloatRange(NativePtr + __PropertyOffset_FrontWheelAccelRateBackBraking, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_FrontWheelAccelRateBackBraking, value.NativePtr);
		}
	}

	public FMotorFloatRange RotateAccelBackBraking
	{
		get
		{
			FastCheckIsValid();
			return _RotateAccelBackBraking ?? (_RotateAccelBackBraking = new FMotorFloatRange(NativePtr + __PropertyOffset_RotateAccelBackBraking, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_RotateAccelBackBraking, value.NativePtr);
		}
	}

	public FMotorFloatRange RotateAccelRateBackBraking
	{
		get
		{
			FastCheckIsValid();
			return _RotateAccelRateBackBraking ?? (_RotateAccelRateBackBraking = new FMotorFloatRange(NativePtr + __PropertyOffset_RotateAccelRateBackBraking, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_RotateAccelRateBackBraking, value.NativePtr);
		}
	}

	public FMotorFloatRange TurnSpeedBackBraking
	{
		get
		{
			FastCheckIsValid();
			return _TurnSpeedBackBraking ?? (_TurnSpeedBackBraking = new FMotorFloatRange(NativePtr + __PropertyOffset_TurnSpeedBackBraking, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_TurnSpeedBackBraking, value.NativePtr);
		}
	}

	public FMotorFloatRange TurnSpeedRateBackBraking
	{
		get
		{
			FastCheckIsValid();
			return _TurnSpeedRateBackBraking ?? (_TurnSpeedRateBackBraking = new FMotorFloatRange(NativePtr + __PropertyOffset_TurnSpeedRateBackBraking, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_TurnSpeedRateBackBraking, value.NativePtr);
		}
	}

	public unsafe float MaxSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxSpeed) = value;
		}
	}

	public unsafe float MaxBackSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxBackSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxBackSpeed) = value;
		}
	}

	public unsafe float MaxSpeedInTurn
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxSpeedInTurn);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxSpeedInTurn) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroVehicle.MotorAccelConfig", ref _ScriptStructPtr);
	}

	public FMotorAccelConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMotorAccelConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMotorAccelConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMotorAccelConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMotorAccelConfig(Pointer, MemoryOwner);
	}
}
