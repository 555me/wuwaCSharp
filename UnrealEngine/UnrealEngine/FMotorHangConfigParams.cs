#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroVehicle.MotorHangConfigParams")]
[UnrealStructLayout(72, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 72)]
public class FMotorHangConfigParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroVehicle.MotorHangConfigParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_MaxDist;

	internal static int __PropertyOffset_GPerCm;

	internal static int __PropertyOffset_Damping;

	private FMotorFloatRange? _Damping;

	internal static int __PropertyOffset_RotateDamping;

	private FMotorFloatRange? _RotateDamping;

	internal static int __PropertyOffset_LimitDirect;

	public unsafe float MaxDist
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxDist);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxDist) = value;
		}
	}

	public unsafe float GPerCm
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_GPerCm);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_GPerCm) = value;
		}
	}

	public FMotorFloatRange Damping
	{
		get
		{
			FastCheckIsValid();
			return _Damping ?? (_Damping = new FMotorFloatRange(NativePtr + __PropertyOffset_Damping, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_Damping, value.NativePtr);
		}
	}

	public FMotorFloatRange RotateDamping
	{
		get
		{
			FastCheckIsValid();
			return _RotateDamping ?? (_RotateDamping = new FMotorFloatRange(NativePtr + __PropertyOffset_RotateDamping, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorFloatRange.StaticStruct(), NativePtr + __PropertyOffset_RotateDamping, value.NativePtr);
		}
	}

	public unsafe FVector LimitDirect
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_LimitDirect);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_LimitDirect) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroVehicle.MotorHangConfigParams", ref _ScriptStructPtr);
	}

	public FMotorHangConfigParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMotorHangConfigParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMotorHangConfigParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMotorHangConfigParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMotorHangConfigParams(Pointer, MemoryOwner);
	}
}
