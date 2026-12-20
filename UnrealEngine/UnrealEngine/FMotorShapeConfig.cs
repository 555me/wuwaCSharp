#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroVehicle.MotorShapeConfig")]
[UnrealStructLayout(208, 16, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 208)]
public class FMotorShapeConfig : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/KuroVehicle.MotorShapeConfig";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_BodyShape;

	private FMotorBodyShapeConfig? _BodyShape;

	internal static int __PropertyOffset_BodyOtherShapes;

	private TArray<FMotorBodyShapeConfig>? _BodyOtherShapes;

	internal static int __PropertyOffset_FrontWheelShape;

	private FMotorWheelShapeConfig? _FrontWheelShape;

	internal static int __PropertyOffset_BackWheelShape;

	private FMotorWheelShapeConfig? _BackWheelShape;

	public FMotorBodyShapeConfig BodyShape
	{
		get
		{
			FastCheckIsValid();
			return _BodyShape ?? (_BodyShape = new FMotorBodyShapeConfig(NativePtr + __PropertyOffset_BodyShape, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorBodyShapeConfig.StaticStruct(), NativePtr + __PropertyOffset_BodyShape, value.NativePtr);
		}
	}

	public TArray<FMotorBodyShapeConfig> BodyOtherShapes
	{
		get
		{
			FastCheckIsValid();
			return _BodyOtherShapes ?? (_BodyOtherShapes = new TArray<FMotorBodyShapeConfig>(NativePtr + __PropertyOffset_BodyOtherShapes, MemoryOwner ?? this));
		}
		set
		{
			BodyOtherShapes.CopyAssign(value);
		}
	}

	public FMotorWheelShapeConfig FrontWheelShape
	{
		get
		{
			FastCheckIsValid();
			return _FrontWheelShape ?? (_FrontWheelShape = new FMotorWheelShapeConfig(NativePtr + __PropertyOffset_FrontWheelShape, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorWheelShapeConfig.StaticStruct(), NativePtr + __PropertyOffset_FrontWheelShape, value.NativePtr);
		}
	}

	public FMotorWheelShapeConfig BackWheelShape
	{
		get
		{
			FastCheckIsValid();
			return _BackWheelShape ?? (_BackWheelShape = new FMotorWheelShapeConfig(NativePtr + __PropertyOffset_BackWheelShape, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FMotorWheelShapeConfig.StaticStruct(), NativePtr + __PropertyOffset_BackWheelShape, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/KuroVehicle.MotorShapeConfig", ref _ScriptStructPtr);
	}

	public FMotorShapeConfig()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FMotorShapeConfig(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FMotorShapeConfig(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FMotorShapeConfig(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FMotorShapeConfig(Pointer, MemoryOwner);
	}
}
