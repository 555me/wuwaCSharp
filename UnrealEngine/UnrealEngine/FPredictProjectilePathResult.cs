#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PredictProjectilePathResult")]
[UnrealStructLayout(192, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 192)]
public class FPredictProjectilePathResult : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.PredictProjectilePathResult";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_PathData;

	private TArray<FPredictProjectilePathPointData>? _PathData;

	internal static int __PropertyOffset_LastTraceDestination;

	private FPredictProjectilePathPointData? _LastTraceDestination;

	internal static int __PropertyOffset_HitResult;

	private FHitResult? _HitResult;

	public TArray<FPredictProjectilePathPointData> PathData
	{
		get
		{
			FastCheckIsValid();
			return _PathData ?? (_PathData = new TArray<FPredictProjectilePathPointData>(NativePtr + __PropertyOffset_PathData, MemoryOwner ?? this));
		}
		set
		{
			PathData.CopyAssign(value);
		}
	}

	public FPredictProjectilePathPointData LastTraceDestination
	{
		get
		{
			FastCheckIsValid();
			return _LastTraceDestination ?? (_LastTraceDestination = new FPredictProjectilePathPointData(NativePtr + __PropertyOffset_LastTraceDestination, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FPredictProjectilePathPointData.StaticStruct(), NativePtr + __PropertyOffset_LastTraceDestination, value.NativePtr);
		}
	}

	public FHitResult HitResult
	{
		get
		{
			FastCheckIsValid();
			return _HitResult ?? (_HitResult = new FHitResult(NativePtr + __PropertyOffset_HitResult, MemoryOwner ?? this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FHitResult.StaticStruct(), NativePtr + __PropertyOffset_HitResult, value.NativePtr);
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.PredictProjectilePathResult", ref _ScriptStructPtr);
	}

	public FPredictProjectilePathResult()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FPredictProjectilePathResult(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FPredictProjectilePathResult(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FPredictProjectilePathResult(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FPredictProjectilePathResult(Pointer, MemoryOwner);
	}
}
