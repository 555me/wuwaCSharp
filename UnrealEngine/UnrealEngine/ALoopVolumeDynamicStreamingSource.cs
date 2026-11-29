#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/EndlessCity.LoopVolumeDynamicStreamingSource")]
[UnrealStructLayout(1240, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1240)]
public class ALoopVolumeDynamicStreamingSource : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/EndlessCity.LoopVolumeDynamicStreamingSource";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bMasterEnabled;

	internal static int __PropertyOffset_BoundsVolume;

	internal static int __PropertyOffset_BufferDistance;

	internal static int __PropertyOffset_bDiagonalPrediction;

	internal static int __PropertyOffset_bStreamingSourceShouldBlockOnSlowStreaming;

	internal static int __PropertyOffset_bDisablePredictedCellRender;

	internal static int __PropertyOffset_PredictedLoadingRangeScale;

	internal static int __PropertyOffset_PredictedTargetBehavior;

	internal static int __PropertyOffset_PredictedTargetGrids;

	private TArray<FName>? _PredictedTargetGrids;

	internal static int __PropertyOffset_bUseGlobalStreamingPortalPriority;

	internal static int __PropertyOffset_PredictedPriority;

	internal static int __PropertyOffset_bPredictedUseVelocityContributionToCellsSorting;

	internal static int __PropertyOffset_bPredictedForce2D;

	public unsafe bool bMasterEnabled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bMasterEnabled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bMasterEnabled) = value;
		}
	}

	public unsafe AVolume? BoundsVolume
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AVolume>((void**)(NativePtr + __PropertyOffset_BoundsVolume));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BoundsVolume), value);
		}
	}

	public unsafe float BufferDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BufferDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BufferDistance) = value;
		}
	}

	public unsafe bool bDiagonalPrediction
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDiagonalPrediction);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDiagonalPrediction) = value;
		}
	}

	public unsafe bool bStreamingSourceShouldBlockOnSlowStreaming
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStreamingSourceShouldBlockOnSlowStreaming);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStreamingSourceShouldBlockOnSlowStreaming) = value;
		}
	}

	public unsafe bool bDisablePredictedCellRender
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDisablePredictedCellRender);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDisablePredictedCellRender) = value;
		}
	}

	public unsafe float PredictedLoadingRangeScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_PredictedLoadingRangeScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_PredictedLoadingRangeScale) = value;
		}
	}

	public unsafe EStreamingSourceTargetBehavior PredictedTargetBehavior
	{
		get
		{
			return *(EStreamingSourceTargetBehavior*)(NativePtr + __PropertyOffset_PredictedTargetBehavior);
		}
		set
		{
			*(EStreamingSourceTargetBehavior*)(NativePtr + __PropertyOffset_PredictedTargetBehavior) = value;
		}
	}

	public TArray<FName> PredictedTargetGrids
	{
		get
		{
			FastCheckIsValid();
			return _PredictedTargetGrids ?? (_PredictedTargetGrids = new TArray<FName>(NativePtr + __PropertyOffset_PredictedTargetGrids, this));
		}
		set
		{
			PredictedTargetGrids.CopyAssign(value);
		}
	}

	public unsafe bool bUseGlobalStreamingPortalPriority
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseGlobalStreamingPortalPriority);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseGlobalStreamingPortalPriority) = value;
		}
	}

	public unsafe EStreamingSourcePriority PredictedPriority
	{
		get
		{
			return *(EStreamingSourcePriority*)(NativePtr + __PropertyOffset_PredictedPriority);
		}
		set
		{
			*(EStreamingSourcePriority*)(NativePtr + __PropertyOffset_PredictedPriority) = value;
		}
	}

	public unsafe bool bPredictedUseVelocityContributionToCellsSorting
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPredictedUseVelocityContributionToCellsSorting);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPredictedUseVelocityContributionToCellsSorting) = value;
		}
	}

	public unsafe bool bPredictedForce2D
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bPredictedForce2D);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bPredictedForce2D) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ALoopVolumeDynamicStreamingSource()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ALoopVolumeDynamicStreamingSource(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetMasterEnabled(bool bEnabled)
	{
		__SetMasterEnabled_Internal(NativePtr, bEnabled);
	}

	public void ForceUpdateStreamingSources()
	{
		__ForceUpdateStreamingSources_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMasterEnabled_Internal(nint @this, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ForceUpdateStreamingSources_Internal(nint @this);

	static ALoopVolumeDynamicStreamingSource()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/EndlessCity.LoopVolumeDynamicStreamingSource");
	}

	protected ALoopVolumeDynamicStreamingSource(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
