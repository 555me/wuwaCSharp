using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroVehicle.MotorFloatRange")]
[UnrealStructLayout(24, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 24)]
public class FMotorFloatRange : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroVehicle.MotorFloatRange";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_FromMin;

	internal static int __PropertyOffset_FromMax;

	internal static int __PropertyOffset_ToMin;

	internal static int __PropertyOffset_ToMax;

	internal static int __PropertyOffset_Curve;

	public unsafe float FromMin
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FromMin);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FromMin) = value;
		}
	}

	public unsafe float FromMax
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_FromMax);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_FromMax) = value;
		}
	}

	public unsafe float ToMin
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ToMin);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ToMin) = value;
		}
	}

	public unsafe float ToMax
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ToMax);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ToMax) = value;
		}
	}

	public unsafe UCurveFloat? Curve
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCurveFloat>((void**)(NativePtr + __PropertyOffset_Curve));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_Curve), value);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroVehicle.MotorFloatRange", ref _ScriptStructPtr);
	}

	public FMotorFloatRange()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMotorFloatRange(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMotorFloatRange(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMotorFloatRange(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMotorFloatRange(Pointer, MemoryOwner);
	}
}
