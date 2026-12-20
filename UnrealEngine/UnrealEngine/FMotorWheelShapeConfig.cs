using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroVehicle.MotorWheelShapeConfig")]
[UnrealStructLayout(64, 16, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 64)]
public class FMotorWheelShapeConfig : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroVehicle.MotorWheelShapeConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_LocalTrans;

	internal static int __PropertyOffset_Radius;

	internal static int __PropertyOffset_Width;

	internal static int __PropertyOffset_AccurateCheckCount;

	internal static int __PropertyOffset_BowShapeWheelWidthScale;

	public unsafe FTransform LocalTrans
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_LocalTrans);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_LocalTrans) = value;
		}
	}

	public unsafe float Radius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Radius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Radius) = value;
		}
	}

	public unsafe float Width
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Width);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Width) = value;
		}
	}

	public unsafe int AccurateCheckCount
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_AccurateCheckCount);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_AccurateCheckCount) = value;
		}
	}

	public unsafe float BowShapeWheelWidthScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BowShapeWheelWidthScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BowShapeWheelWidthScale) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroVehicle.MotorWheelShapeConfig", ref _ScriptStructPtr);
	}

	public FMotorWheelShapeConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMotorWheelShapeConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMotorWheelShapeConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMotorWheelShapeConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMotorWheelShapeConfig(Pointer, MemoryOwner);
	}
}
