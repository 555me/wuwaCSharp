using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PredictProjectilePathPointData")]
[UnrealStructLayout(28, 4, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 28)]
public class FPredictProjectilePathPointData : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.PredictProjectilePathPointData";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_Location;

	internal static int __PropertyOffset_Velocity;

	internal static int __PropertyOffset_Time;

	public unsafe FVector Location
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Location);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Location) = value;
		}
	}

	public unsafe FVector Velocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_Velocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_Velocity) = value;
		}
	}

	public unsafe float Time
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Time);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Time) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.PredictProjectilePathPointData", ref _ScriptStructPtr);
	}

	public FPredictProjectilePathPointData()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FPredictProjectilePathPointData(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FPredictProjectilePathPointData(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FPredictProjectilePathPointData(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FPredictProjectilePathPointData(Pointer, MemoryOwner);
	}
}
