#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.AnimUpdateRateParameters")]
[UnrealStructLayout(168, 8, UnrealReflectionPropertyTypeCode.UnrealScriptStructProxy, PropertiesSize = 168)]
public class FAnimUpdateRateParameters : UnrealScriptStructProxy, IUnrealScriptStructProxy, IUnrealScriptStruct, IUnrealObject
{
	public const string __ObjectPath = "/Script/Engine.AnimUpdateRateParameters";

	private static nint _ScriptStructPtr;

	internal static int __PropertyOffset_bInterpolateSkippedFrames;

	internal static byte __PropertyMask_bInterpolateSkippedFrames;

	internal static int __PropertyOffset_bShouldUseLodMap;

	internal static byte __PropertyMask_bShouldUseLodMap;

	internal static int __PropertyOffset_bShouldUseDistanceMap;

	internal static byte __PropertyMask_bShouldUseDistanceMap;

	internal static int __PropertyOffset_bShouldUseMinLod;

	internal static byte __PropertyMask_bShouldUseMinLod;

	internal static int __PropertyOffset_bSkipUpdate;

	internal static byte __PropertyMask_bSkipUpdate;

	internal static int __PropertyOffset_bSkipEvaluation;

	internal static byte __PropertyMask_bSkipEvaluation;

	internal static int __PropertyOffset_UpdateRate;

	internal static int __PropertyOffset_EvaluationRate;

	internal static int __PropertyOffset_TickedPoseOffestTime;

	internal static int __PropertyOffset_AdditionalTime;

	internal static int __PropertyOffset_BaseNonRenderedUpdateRate;

	internal static int __PropertyOffset_MaxEvalRateForInterpolation;

	internal static int __PropertyOffset_BaseVisibleDistanceFactorThesholds;

	private TArray<float>? _BaseVisibleDistanceFactorThesholds;

	internal static int __PropertyOffset_LODToFrameSkipMap;

	private TMap<int, int>? _LODToFrameSkipMap;

	internal static int __PropertyOffset_BaseVisibleDistanceThresholds;

	private TArray<float>? _BaseVisibleDistanceThresholds;

	internal static int __PropertyOffset_BaseVisibleScreenRatioThresholds;

	private TArray<float>? _BaseVisibleScreenRatioThresholds;

	internal static int __PropertyOffset_SkippedUpdateFrames;

	internal static int __PropertyOffset_SkippedEvalFrames;

	public unsafe bool bInterpolateSkippedFrames
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bInterpolateSkippedFrames) & __PropertyMask_bInterpolateSkippedFrames) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bInterpolateSkippedFrames) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bInterpolateSkippedFrames) & ~__PropertyMask_bInterpolateSkippedFrames) | (value ? __PropertyMask_bInterpolateSkippedFrames : 0));
		}
	}

	public unsafe bool bShouldUseLodMap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShouldUseLodMap) & __PropertyMask_bShouldUseLodMap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShouldUseLodMap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShouldUseLodMap) & ~__PropertyMask_bShouldUseLodMap) | (value ? __PropertyMask_bShouldUseLodMap : 0));
		}
	}

	public unsafe bool bShouldUseDistanceMap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShouldUseDistanceMap) & __PropertyMask_bShouldUseDistanceMap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShouldUseDistanceMap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShouldUseDistanceMap) & ~__PropertyMask_bShouldUseDistanceMap) | (value ? __PropertyMask_bShouldUseDistanceMap : 0));
		}
	}

	public unsafe bool bShouldUseMinLod
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShouldUseMinLod) & __PropertyMask_bShouldUseMinLod) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShouldUseMinLod) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShouldUseMinLod) & ~__PropertyMask_bShouldUseMinLod) | (value ? __PropertyMask_bShouldUseMinLod : 0));
		}
	}

	public unsafe bool bSkipUpdate
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSkipUpdate) & __PropertyMask_bSkipUpdate) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSkipUpdate) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSkipUpdate) & ~__PropertyMask_bSkipUpdate) | (value ? __PropertyMask_bSkipUpdate : 0));
		}
	}

	public unsafe bool bSkipEvaluation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSkipEvaluation) & __PropertyMask_bSkipEvaluation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSkipEvaluation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSkipEvaluation) & ~__PropertyMask_bSkipEvaluation) | (value ? __PropertyMask_bSkipEvaluation : 0));
		}
	}

	public unsafe int UpdateRate
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_UpdateRate);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_UpdateRate) = value;
		}
	}

	public unsafe int EvaluationRate
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EvaluationRate);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EvaluationRate) = value;
		}
	}

	public unsafe float TickedPoseOffestTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_TickedPoseOffestTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_TickedPoseOffestTime) = value;
		}
	}

	public unsafe float AdditionalTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AdditionalTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AdditionalTime) = value;
		}
	}

	public unsafe int BaseNonRenderedUpdateRate
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_BaseNonRenderedUpdateRate);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_BaseNonRenderedUpdateRate) = value;
		}
	}

	public unsafe int MaxEvalRateForInterpolation
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxEvalRateForInterpolation);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxEvalRateForInterpolation) = value;
		}
	}

	public TArray<float> BaseVisibleDistanceFactorThesholds
	{
		get
		{
			FastCheckIsValid();
			return _BaseVisibleDistanceFactorThesholds ?? (_BaseVisibleDistanceFactorThesholds = new TArray<float>(NativePtr + __PropertyOffset_BaseVisibleDistanceFactorThesholds, MemoryOwner ?? this));
		}
		set
		{
			BaseVisibleDistanceFactorThesholds.CopyAssign(value);
		}
	}

	public TMap<int, int> LODToFrameSkipMap
	{
		get
		{
			FastCheckIsValid();
			return _LODToFrameSkipMap ?? (_LODToFrameSkipMap = new TMap<int, int>(NativePtr + __PropertyOffset_LODToFrameSkipMap, MemoryOwner ?? this));
		}
		set
		{
			LODToFrameSkipMap.CopyAssign(value);
		}
	}

	public TArray<float> BaseVisibleDistanceThresholds
	{
		get
		{
			FastCheckIsValid();
			return _BaseVisibleDistanceThresholds ?? (_BaseVisibleDistanceThresholds = new TArray<float>(NativePtr + __PropertyOffset_BaseVisibleDistanceThresholds, MemoryOwner ?? this));
		}
		set
		{
			BaseVisibleDistanceThresholds.CopyAssign(value);
		}
	}

	public TArray<float> BaseVisibleScreenRatioThresholds
	{
		get
		{
			FastCheckIsValid();
			return _BaseVisibleScreenRatioThresholds ?? (_BaseVisibleScreenRatioThresholds = new TArray<float>(NativePtr + __PropertyOffset_BaseVisibleScreenRatioThresholds, MemoryOwner ?? this));
		}
		set
		{
			BaseVisibleScreenRatioThresholds.CopyAssign(value);
		}
	}

	public unsafe int SkippedUpdateFrames
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SkippedUpdateFrames);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SkippedUpdateFrames) = value;
		}
	}

	public unsafe int SkippedEvalFrames
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SkippedEvalFrames);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SkippedEvalFrames) = value;
		}
	}

	public new static UScriptStructStackOnlyPtr StaticStruct()
	{
		return (_ScriptStructPtr != 0) ? _ScriptStructPtr : UObjectGlobals.StaticLoadScriptStruct("/Script/Engine.AnimUpdateRateParameters", ref _ScriptStructPtr);
	}

	public FAnimUpdateRateParameters()
	{
	}

	protected override nint GetUStructPtr()
	{
		return (nint)StaticStruct();
	}

	public FAnimUpdateRateParameters(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAnimUpdateRateParameters(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public new static IUnrealScriptStructProxy CreateFromPointer(nint Pointer)
	{
		return new FAnimUpdateRateParameters(Pointer, bWithMoveAssign: false, bWithCopyAssignIfCannotMove: true);
	}

	public new static IUnrealScriptStructProxy CreateReferenceFromPointer(nint Pointer, UnrealObject MemoryOwner)
	{
		return new FAnimUpdateRateParameters(Pointer, MemoryOwner);
	}
}
