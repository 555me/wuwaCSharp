using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroVehicle.MotorBodyShapeConfig")]
[UnrealStructLayout(64, 16, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 64)]
public class FMotorBodyShapeConfig : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroVehicle.MotorBodyShapeConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_LocalTrans;

	internal static int __PropertyOffset_HalfHeight;

	internal static int __PropertyOffset_Radius;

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

	public unsafe float HalfHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HalfHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HalfHeight) = value;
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

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroVehicle.MotorBodyShapeConfig", ref _ScriptStructPtr);
	}

	public FMotorBodyShapeConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMotorBodyShapeConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMotorBodyShapeConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMotorBodyShapeConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMotorBodyShapeConfig(Pointer, MemoryOwner);
	}
}
