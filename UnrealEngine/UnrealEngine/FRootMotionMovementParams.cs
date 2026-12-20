using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.RootMotionMovementParams")]
[UnrealStructLayout(80, 16, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 80)]
public class FRootMotionMovementParams : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.RootMotionMovementParams";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bHasRootMotion;

	internal static int __PropertyOffset_BlendWeight;

	internal static int __PropertyOffset_AccumulatedTime;

	internal static int __PropertyOffset_AccumulatedRotationVector;

	internal static int __PropertyOffset_RootMotionTransform;

	public unsafe bool bHasRootMotion
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bHasRootMotion);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bHasRootMotion) = value;
		}
	}

	public unsafe float BlendWeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BlendWeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BlendWeight) = value;
		}
	}

	public unsafe float AccumulatedTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AccumulatedTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AccumulatedTime) = value;
		}
	}

	public unsafe FVector AccumulatedRotationVector
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_AccumulatedRotationVector);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_AccumulatedRotationVector) = value;
		}
	}

	public unsafe FTransform RootMotionTransform
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_RootMotionTransform);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_RootMotionTransform) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.RootMotionMovementParams", ref _ScriptStructPtr);
	}

	public FRootMotionMovementParams()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FRootMotionMovementParams(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FRootMotionMovementParams(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FRootMotionMovementParams(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FRootMotionMovementParams(Pointer, MemoryOwner);
	}
}
