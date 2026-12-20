using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroAnim.QuadrupedControlConfig")]
[UnrealStructLayout(44, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 44)]
public class FQuadrupedControlConfig : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroAnim.QuadrupedControlConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_WalkInputHalfAngle;

	internal static int __PropertyOffset_RunInputHalfAngle;

	internal static int __PropertyOffset_BackwardInputThreshold;

	internal static int __PropertyOffset_BackwardInputHalfAngle;

	internal static int __PropertyOffset_FrontAngleScale;

	internal static int __PropertyOffset_FrontTurnSpeed;

	internal static int __PropertyOffset_FrontReturnSpeed;

	internal static int __PropertyOffset_FrontNormalizeAngle;

	internal static int __PropertyOffset_MinTurnSpeed;

	internal static int __PropertyOffset_SlowdownStartAngle;

	internal static int __PropertyOffset_MinSpeedRatio;

	public unsafe float WalkInputHalfAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_WalkInputHalfAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_WalkInputHalfAngle) = value;
		}
	}

	public unsafe float RunInputHalfAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_RunInputHalfAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_RunInputHalfAngle) = value;
		}
	}

	public unsafe float BackwardInputThreshold
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BackwardInputThreshold);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BackwardInputThreshold) = value;
		}
	}

	public unsafe float BackwardInputHalfAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BackwardInputHalfAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BackwardInputHalfAngle) = value;
		}
	}

	public unsafe float FrontAngleScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FrontAngleScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FrontAngleScale) = value;
		}
	}

	public unsafe float FrontTurnSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FrontTurnSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FrontTurnSpeed) = value;
		}
	}

	public unsafe float FrontReturnSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FrontReturnSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FrontReturnSpeed) = value;
		}
	}

	public unsafe float FrontNormalizeAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FrontNormalizeAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FrontNormalizeAngle) = value;
		}
	}

	public unsafe float MinTurnSpeed
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinTurnSpeed);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinTurnSpeed) = value;
		}
	}

	public unsafe float SlowdownStartAngle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_SlowdownStartAngle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_SlowdownStartAngle) = value;
		}
	}

	public unsafe float MinSpeedRatio
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinSpeedRatio);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinSpeedRatio) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroAnim.QuadrupedControlConfig", ref _ScriptStructPtr);
	}

	public FQuadrupedControlConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FQuadrupedControlConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FQuadrupedControlConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FQuadrupedControlConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FQuadrupedControlConfig(Pointer, MemoryOwner);
	}
}
