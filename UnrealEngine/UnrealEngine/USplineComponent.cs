#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SplineComponent")]
[UnrealStructLayout(1952, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1952)]
public class USplineComponent : UPrimitiveComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.SplineComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SplineCurves;

	private FSplineCurves? _SplineCurves;

	internal static int __PropertyOffset_SplineInfo_DEPRECATED;

	private FInterpCurveVector? _SplineInfo_DEPRECATED;

	internal static int __PropertyOffset_SplineRotInfo_DEPRECATED;

	private FInterpCurveQuat? _SplineRotInfo_DEPRECATED;

	internal static int __PropertyOffset_SplineScaleInfo_DEPRECATED;

	private FInterpCurveVector? _SplineScaleInfo_DEPRECATED;

	internal static int __PropertyOffset_SplineReparamTable_DEPRECATED;

	private FInterpCurveFloat? _SplineReparamTable_DEPRECATED;

	internal static int __PropertyOffset_bAllowSplineEditingPerInstance_DEPRECATED;

	internal static int __PropertyOffset_ReparamStepsPerSegment;

	internal static int __PropertyOffset_Duration;

	internal static int __PropertyOffset_bStationaryEndpoints;

	internal static int __PropertyOffset_bSplineHasBeenEdited;

	internal static int __PropertyOffset_bModifiedByConstructionScript;

	internal static int __PropertyOffset_bInputSplinePointsToConstructionScript;

	internal static int __PropertyOffset_bDrawDebug;

	internal static int __PropertyOffset_bClosedLoop;

	internal static int __PropertyOffset_bLoopPositionOverride;

	internal static int __PropertyOffset_LoopPosition;

	internal static int __PropertyOffset_DefaultUpVector;

	public FSplineCurves SplineCurves
	{
		get
		{
			FastCheckIsValid();
			return _SplineCurves ?? (_SplineCurves = new FSplineCurves(NativePtr + __PropertyOffset_SplineCurves, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSplineCurves.StaticStruct(), NativePtr + __PropertyOffset_SplineCurves, value.NativePtr);
		}
	}

	public FInterpCurveVector SplineInfo_DEPRECATED
	{
		get
		{
			FastCheckIsValid();
			return _SplineInfo_DEPRECATED ?? (_SplineInfo_DEPRECATED = new FInterpCurveVector(NativePtr + __PropertyOffset_SplineInfo_DEPRECATED, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FInterpCurveVector.StaticStruct(), NativePtr + __PropertyOffset_SplineInfo_DEPRECATED, value.NativePtr);
		}
	}

	public FInterpCurveQuat SplineRotInfo_DEPRECATED
	{
		get
		{
			FastCheckIsValid();
			return _SplineRotInfo_DEPRECATED ?? (_SplineRotInfo_DEPRECATED = new FInterpCurveQuat(NativePtr + __PropertyOffset_SplineRotInfo_DEPRECATED, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FInterpCurveQuat.StaticStruct(), NativePtr + __PropertyOffset_SplineRotInfo_DEPRECATED, value.NativePtr);
		}
	}

	public FInterpCurveVector SplineScaleInfo_DEPRECATED
	{
		get
		{
			FastCheckIsValid();
			return _SplineScaleInfo_DEPRECATED ?? (_SplineScaleInfo_DEPRECATED = new FInterpCurveVector(NativePtr + __PropertyOffset_SplineScaleInfo_DEPRECATED, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FInterpCurveVector.StaticStruct(), NativePtr + __PropertyOffset_SplineScaleInfo_DEPRECATED, value.NativePtr);
		}
	}

	public FInterpCurveFloat SplineReparamTable_DEPRECATED
	{
		get
		{
			FastCheckIsValid();
			return _SplineReparamTable_DEPRECATED ?? (_SplineReparamTable_DEPRECATED = new FInterpCurveFloat(NativePtr + __PropertyOffset_SplineReparamTable_DEPRECATED, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FInterpCurveFloat.StaticStruct(), NativePtr + __PropertyOffset_SplineReparamTable_DEPRECATED, value.NativePtr);
		}
	}

	public unsafe bool bAllowSplineEditingPerInstance_DEPRECATED
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAllowSplineEditingPerInstance_DEPRECATED);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAllowSplineEditingPerInstance_DEPRECATED) = value;
		}
	}

	public unsafe int ReparamStepsPerSegment
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ReparamStepsPerSegment);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ReparamStepsPerSegment) = value;
		}
	}

	public unsafe float Duration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Duration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Duration) = value;
		}
	}

	public unsafe bool bStationaryEndpoints
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStationaryEndpoints);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStationaryEndpoints) = value;
		}
	}

	public unsafe bool bSplineHasBeenEdited
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSplineHasBeenEdited);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSplineHasBeenEdited) = value;
		}
	}

	public unsafe bool bModifiedByConstructionScript
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bModifiedByConstructionScript);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bModifiedByConstructionScript) = value;
		}
	}

	public unsafe bool bInputSplinePointsToConstructionScript
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInputSplinePointsToConstructionScript);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInputSplinePointsToConstructionScript) = value;
		}
	}

	public unsafe bool bDrawDebug
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDrawDebug);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDrawDebug) = value;
		}
	}

	public unsafe bool bClosedLoop
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bClosedLoop);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bClosedLoop) = value;
		}
	}

	public unsafe bool bLoopPositionOverride
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLoopPositionOverride);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLoopPositionOverride) = value;
		}
	}

	public unsafe float LoopPosition
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_LoopPosition);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_LoopPosition) = value;
		}
	}

	public unsafe FVector DefaultUpVector
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_DefaultUpVector);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_DefaultUpVector) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USplineComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USplineComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateSpline()
	{
		__UpdateSpline_Internal(NativePtr);
	}

	public void SetWorldLocationAtSplinePoint(int PointIndex, in FVector InLocation)
	{
		__SetWorldLocationAtSplinePoint_Internal(NativePtr, PointIndex, in InLocation);
	}

	public void SetUpVectorAtSplinePoint(int PointIndex, in FVector InUpVector, ESplineCoordinateSpace CoordinateSpace, bool bUpdateSpline = true)
	{
		__SetUpVectorAtSplinePoint_Internal(NativePtr, PointIndex, in InUpVector, CoordinateSpace, bUpdateSpline);
	}

	public void SetUnselectedSplineSegmentColor(in FLinearColor SegmentColor)
	{
		__SetUnselectedSplineSegmentColor_Internal(NativePtr, in SegmentColor);
	}

	public void SetTangentsAtSplinePoint(int PointIndex, in FVector InArriveTangent, in FVector InLeaveTangent, ESplineCoordinateSpace CoordinateSpace, bool bUpdateSpline = true)
	{
		__SetTangentsAtSplinePoint_Internal(NativePtr, PointIndex, in InArriveTangent, in InLeaveTangent, CoordinateSpace, bUpdateSpline);
	}

	public void SetTangentColor(in FLinearColor TangentColor)
	{
		__SetTangentColor_Internal(NativePtr, in TangentColor);
	}

	public void SetTangentAtSplinePoint(int PointIndex, in FVector InTangent, ESplineCoordinateSpace CoordinateSpace, bool bUpdateSpline = true)
	{
		__SetTangentAtSplinePoint_Internal(NativePtr, PointIndex, in InTangent, CoordinateSpace, bUpdateSpline);
	}

	public void SetSplineWorldPoints(in TArray<FVector>? Points)
	{
		__SetSplineWorldPoints_Internal(NativePtr, (Points ?? new TArray<FVector>()).NativePtr);
	}

	public void SetSplinePointType(int PointIndex, ESplinePointType Type, bool bUpdateSpline = true)
	{
		__SetSplinePointType_Internal(NativePtr, PointIndex, Type, bUpdateSpline);
	}

	public void SetSplinePoints(in TArray<FVector>? Points, ESplineCoordinateSpace CoordinateSpace, bool bUpdateSpline = true)
	{
		__SetSplinePoints_Internal(NativePtr, (Points ?? new TArray<FVector>()).NativePtr, CoordinateSpace, bUpdateSpline);
	}

	public void SetSplineLocalPoints(in TArray<FVector>? Points)
	{
		__SetSplineLocalPoints_Internal(NativePtr, (Points ?? new TArray<FVector>()).NativePtr);
	}

	public void SetSelectedSplineSegmentColor(in FLinearColor SegmentColor)
	{
		__SetSelectedSplineSegmentColor_Internal(NativePtr, in SegmentColor);
	}

	public void SetScaleAtSplinePoint(int PointIndex, in FVector InScaleVector, bool bUpdateSpline = true)
	{
		__SetScaleAtSplinePoint_Internal(NativePtr, PointIndex, in InScaleVector, bUpdateSpline);
	}

	public void SetRotationAtSplinePoint(int PointIndex, in FRotator InRotation, ESplineCoordinateSpace CoordinateSpace, bool bUpdateSpline = true)
	{
		__SetRotationAtSplinePoint_Internal(NativePtr, PointIndex, in InRotation, CoordinateSpace, bUpdateSpline);
	}

	public void SetLocationAtSplinePoint(int PointIndex, in FVector InLocation, ESplineCoordinateSpace CoordinateSpace, bool bUpdateSpline = true)
	{
		__SetLocationAtSplinePoint_Internal(NativePtr, PointIndex, in InLocation, CoordinateSpace, bUpdateSpline);
	}

	public void SetDrawDebug(bool bShow)
	{
		__SetDrawDebug_Internal(NativePtr, bShow);
	}

	public void SetDefaultUpVector(in FVector UpVector, ESplineCoordinateSpace CoordinateSpace)
	{
		__SetDefaultUpVector_Internal(NativePtr, in UpVector, CoordinateSpace);
	}

	public void SetClosedLoopAtPosition(bool bInClosedLoop, float Key, bool bUpdateSpline = true)
	{
		__SetClosedLoopAtPosition_Internal(NativePtr, bInClosedLoop, Key, bUpdateSpline);
	}

	public void SetClosedLoop(bool bInClosedLoop, bool bUpdateSpline = true)
	{
		__SetClosedLoop_Internal(NativePtr, bInClosedLoop, bUpdateSpline);
	}

	public void RemoveSplinePoint(int Index, bool bUpdateSpline = true)
	{
		__RemoveSplinePoint_Internal(NativePtr, Index, bUpdateSpline);
	}

	public bool IsClosedLoop()
	{
		return __IsClosedLoop_Internal(NativePtr);
	}

	public FVector GetWorldTangentAtDistanceAlongSpline(float Distance)
	{
		return __GetWorldTangentAtDistanceAlongSpline_Internal(NativePtr, Distance);
	}

	public FRotator GetWorldRotationAtTime(float Time, bool bUseConstantVelocity = false)
	{
		return __GetWorldRotationAtTime_Internal(NativePtr, Time, bUseConstantVelocity);
	}

	public FRotator GetWorldRotationAtDistanceAlongSpline(float Distance)
	{
		return __GetWorldRotationAtDistanceAlongSpline_Internal(NativePtr, Distance);
	}

	public FVector GetWorldLocationAtTime(float Time, bool bUseConstantVelocity = false)
	{
		return __GetWorldLocationAtTime_Internal(NativePtr, Time, bUseConstantVelocity);
	}

	public FVector GetWorldLocationAtSplinePoint(int PointIndex)
	{
		return __GetWorldLocationAtSplinePoint_Internal(NativePtr, PointIndex);
	}

	public FVector GetWorldLocationAtDistanceAlongSpline(float Distance)
	{
		return __GetWorldLocationAtDistanceAlongSpline_Internal(NativePtr, Distance);
	}

	public FVector GetWorldDirectionAtTime(float Time, bool bUseConstantVelocity = false)
	{
		return __GetWorldDirectionAtTime_Internal(NativePtr, Time, bUseConstantVelocity);
	}

	public FVector GetWorldDirectionAtDistanceAlongSpline(float Distance)
	{
		return __GetWorldDirectionAtDistanceAlongSpline_Internal(NativePtr, Distance);
	}

	public FVector GetVectorPropertyAtSplinePoint(int Index, FName PropertyName)
	{
		return __GetVectorPropertyAtSplinePoint_Internal(NativePtr, Index, PropertyName);
	}

	public FVector GetVectorPropertyAtSplineInputKey(float InKey, FName PropertyName)
	{
		return __GetVectorPropertyAtSplineInputKey_Internal(NativePtr, InKey, PropertyName);
	}

	public FVector GetUpVectorAtTime(float Time, ESplineCoordinateSpace CoordinateSpace, bool bUseConstantVelocity = false)
	{
		return __GetUpVectorAtTime_Internal(NativePtr, Time, CoordinateSpace, bUseConstantVelocity);
	}

	public FVector GetUpVectorAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetUpVectorAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public FVector GetUpVectorAtSplineInputKey(float InKey, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetUpVectorAtSplineInputKey_Internal(NativePtr, InKey, CoordinateSpace);
	}

	public FVector GetUpVectorAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetUpVectorAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace);
	}

	public FTransform GetTransformAtTime(float Time, ESplineCoordinateSpace CoordinateSpace, bool bUseConstantVelocity = false, bool bUseScale = false)
	{
		return __GetTransformAtTime_Internal(NativePtr, Time, CoordinateSpace, bUseConstantVelocity, bUseScale);
	}

	public FTransform GetTransformAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace, bool bUseScale = false)
	{
		return __GetTransformAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace, bUseScale);
	}

	public FTransform GetTransformAtSplineInputKey(float InKey, ESplineCoordinateSpace CoordinateSpace, bool bUseScale = false)
	{
		return __GetTransformAtSplineInputKey_Internal(NativePtr, InKey, CoordinateSpace, bUseScale);
	}

	public FTransform GetTransformAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace, bool bUseScale = false)
	{
		return __GetTransformAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace, bUseScale);
	}

	public FVector GetTangentAtTime(float Time, ESplineCoordinateSpace CoordinateSpace, bool bUseConstantVelocity = false)
	{
		return __GetTangentAtTime_Internal(NativePtr, Time, CoordinateSpace, bUseConstantVelocity);
	}

	public FVector GetTangentAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetTangentAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public FVector GetTangentAtSplineInputKey(float InKey, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetTangentAtSplineInputKey_Internal(NativePtr, InKey, CoordinateSpace);
	}

	public FVector GetTangentAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetTangentAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace);
	}

	public TEnumAsByte<ESplinePointType> GetSplinePointType(int PointIndex)
	{
		return __GetSplinePointType_Internal(NativePtr, PointIndex);
	}

	public float GetSplineLength()
	{
		return __GetSplineLength_Internal(NativePtr);
	}

	public FVector GetScaleAtTime(float Time, bool bUseConstantVelocity = false)
	{
		return __GetScaleAtTime_Internal(NativePtr, Time, bUseConstantVelocity);
	}

	public FVector GetScaleAtSplinePoint(int PointIndex)
	{
		return __GetScaleAtSplinePoint_Internal(NativePtr, PointIndex);
	}

	public FVector GetScaleAtSplineInputKey(float InKey)
	{
		return __GetScaleAtSplineInputKey_Internal(NativePtr, InKey);
	}

	public FVector GetScaleAtDistanceAlongSpline(float Distance)
	{
		return __GetScaleAtDistanceAlongSpline_Internal(NativePtr, Distance);
	}

	public FRotator GetRotationAtTime(float Time, ESplineCoordinateSpace CoordinateSpace, bool bUseConstantVelocity = false)
	{
		return __GetRotationAtTime_Internal(NativePtr, Time, CoordinateSpace, bUseConstantVelocity);
	}

	public FRotator GetRotationAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetRotationAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public FRotator GetRotationAtSplineInputKey(float InKey, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetRotationAtSplineInputKey_Internal(NativePtr, InKey, CoordinateSpace);
	}

	public FRotator GetRotationAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetRotationAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace);
	}

	public float GetRollAtTime(float Time, ESplineCoordinateSpace CoordinateSpace, bool bUseConstantVelocity = false)
	{
		return __GetRollAtTime_Internal(NativePtr, Time, CoordinateSpace, bUseConstantVelocity);
	}

	public float GetRollAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetRollAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public float GetRollAtSplineInputKey(float InKey, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetRollAtSplineInputKey_Internal(NativePtr, InKey, CoordinateSpace);
	}

	public float GetRollAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetRollAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace);
	}

	public FVector GetRightVectorAtTime(float Time, ESplineCoordinateSpace CoordinateSpace, bool bUseConstantVelocity = false)
	{
		return __GetRightVectorAtTime_Internal(NativePtr, Time, CoordinateSpace, bUseConstantVelocity);
	}

	public FVector GetRightVectorAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetRightVectorAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public FVector GetRightVectorAtSplineInputKey(float InKey, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetRightVectorAtSplineInputKey_Internal(NativePtr, InKey, CoordinateSpace);
	}

	public FVector GetRightVectorAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetRightVectorAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace);
	}

	public TArray<FSplinePoint> GetPoints()
	{
		return new TArray<FSplinePoint>(__GetPoints_Internal(NativePtr), null);
	}

	public int GetNumberOfSplineSegments()
	{
		return __GetNumberOfSplineSegments_Internal(NativePtr);
	}

	public int GetNumberOfSplinePoints()
	{
		return __GetNumberOfSplinePoints_Internal(NativePtr);
	}

	public FVector GetLocationAtTime(float Time, ESplineCoordinateSpace CoordinateSpace, bool bUseConstantVelocity = false)
	{
		return __GetLocationAtTime_Internal(NativePtr, Time, CoordinateSpace, bUseConstantVelocity);
	}

	public FVector GetLocationAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetLocationAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public FVector GetLocationAtSplineInputKey(float InKey, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetLocationAtSplineInputKey_Internal(NativePtr, InKey, CoordinateSpace);
	}

	public FVector GetLocationAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetLocationAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace);
	}

	public unsafe void GetLocationAndTangentAtSplinePoint(int PointIndex, ref FVector Location, ref FVector Tangent, ESplineCoordinateSpace CoordinateSpace)
	{
		fixed (FVector* ptr = &Location)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &Tangent)
			{
				void* ptr4 = ptr3;
				__GetLocationAndTangentAtSplinePoint_Internal(NativePtr, PointIndex, ref Location, ref Tangent, CoordinateSpace);
			}
		}
	}

	public unsafe FVector GetLocationAndKeyAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace, ref float Key)
	{
		fixed (float* ptr = &Key)
		{
			void* ptr2 = ptr;
			return __GetLocationAndKeyAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace, ref Key);
		}
	}

	public unsafe void GetLocalLocationAndTangentAtSplinePoint(int PointIndex, ref FVector LocalLocation, ref FVector LocalTangent)
	{
		fixed (FVector* ptr = &LocalLocation)
		{
			void* ptr2 = ptr;
			fixed (FVector* ptr3 = &LocalTangent)
			{
				void* ptr4 = ptr3;
				__GetLocalLocationAndTangentAtSplinePoint_Internal(NativePtr, PointIndex, ref LocalLocation, ref LocalTangent);
			}
		}
	}

	public FVector GetLeaveTangentAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetLeaveTangentAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public float GetInputKeyAtDistanceAlongSpline(float Distance)
	{
		return __GetInputKeyAtDistanceAlongSpline_Internal(NativePtr, Distance);
	}

	public float GetFloatPropertyAtSplinePoint(int Index, FName PropertyName)
	{
		return __GetFloatPropertyAtSplinePoint_Internal(NativePtr, Index, PropertyName);
	}

	public float GetFloatPropertyAtSplineInputKey(float InKey, FName PropertyName)
	{
		return __GetFloatPropertyAtSplineInputKey_Internal(NativePtr, InKey, PropertyName);
	}

	public float GetDistanceAlongSplineAtSplinePoint(int PointIndex)
	{
		return __GetDistanceAlongSplineAtSplinePoint_Internal(NativePtr, PointIndex);
	}

	public float GetDistanceAlongSplineAtSplineInputKey(float InKey)
	{
		return __GetDistanceAlongSplineAtSplineInputKey_Internal(NativePtr, InKey);
	}

	public FVector GetDirectionAtTime(float Time, ESplineCoordinateSpace CoordinateSpace, bool bUseConstantVelocity = false)
	{
		return __GetDirectionAtTime_Internal(NativePtr, Time, CoordinateSpace, bUseConstantVelocity);
	}

	public FVector GetDirectionAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetDirectionAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public FVector GetDirectionAtSplineInputKey(float InKey, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetDirectionAtSplineInputKey_Internal(NativePtr, InKey, CoordinateSpace);
	}

	public FVector GetDirectionAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetDirectionAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace);
	}

	public FVector GetDefaultUpVector(ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetDefaultUpVector_Internal(NativePtr, CoordinateSpace);
	}

	public FVector GetArriveTangentAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __GetArriveTangentAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public FVector FindUpVectorClosestToWorldLocation(in FVector WorldLocation, ESplineCoordinateSpace CoordinateSpace)
	{
		return __FindUpVectorClosestToWorldLocation_Internal(NativePtr, in WorldLocation, CoordinateSpace);
	}

	public FTransform FindTransformClosestToWorldLocation(in FVector WorldLocation, ESplineCoordinateSpace CoordinateSpace, bool bUseScale = false)
	{
		return __FindTransformClosestToWorldLocation_Internal(NativePtr, in WorldLocation, CoordinateSpace, bUseScale);
	}

	public FVector FindTangentClosestToWorldLocation(in FVector WorldLocation, ESplineCoordinateSpace CoordinateSpace)
	{
		return __FindTangentClosestToWorldLocation_Internal(NativePtr, in WorldLocation, CoordinateSpace);
	}

	public FVector FindScaleClosestToWorldLocation(in FVector WorldLocation)
	{
		return __FindScaleClosestToWorldLocation_Internal(NativePtr, in WorldLocation);
	}

	public FRotator FindRotationClosestToWorldLocation(in FVector WorldLocation, ESplineCoordinateSpace CoordinateSpace)
	{
		return __FindRotationClosestToWorldLocation_Internal(NativePtr, in WorldLocation, CoordinateSpace);
	}

	public float FindRollClosestToWorldLocation(in FVector WorldLocation, ESplineCoordinateSpace CoordinateSpace)
	{
		return __FindRollClosestToWorldLocation_Internal(NativePtr, in WorldLocation, CoordinateSpace);
	}

	public FVector FindRightVectorClosestToWorldLocation(in FVector WorldLocation, ESplineCoordinateSpace CoordinateSpace)
	{
		return __FindRightVectorClosestToWorldLocation_Internal(NativePtr, in WorldLocation, CoordinateSpace);
	}

	public FVector FindLocationClosestToWorldLocation(in FVector WorldLocation, ESplineCoordinateSpace CoordinateSpace)
	{
		return __FindLocationClosestToWorldLocation_Internal(NativePtr, in WorldLocation, CoordinateSpace);
	}

	public float FindInputKeyClosestToWorldLocationInRange(in FVector WorldLocation, int StartKey, int EndKey)
	{
		return __FindInputKeyClosestToWorldLocationInRange_Internal(NativePtr, in WorldLocation, StartKey, EndKey);
	}

	public float FindInputKeyClosestToWorldLocationByPartitionInGravity(in FVector WorldLocation, FVector GravityDirect, float SearchRadius, float HeightLimit)
	{
		return __FindInputKeyClosestToWorldLocationByPartitionInGravity_Internal(NativePtr, in WorldLocation, GravityDirect, SearchRadius, HeightLimit);
	}

	public float FindInputKeyClosestToWorldLocationByPartition(in FVector WorldLocation, float SearchRadius)
	{
		return __FindInputKeyClosestToWorldLocationByPartition_Internal(NativePtr, in WorldLocation, SearchRadius);
	}

	public float FindInputKeyClosestToWorldLocation(in FVector WorldLocation)
	{
		return __FindInputKeyClosestToWorldLocation_Internal(NativePtr, in WorldLocation);
	}

	public FVector FindDirectionClosestToWorldLocation(in FVector WorldLocation, ESplineCoordinateSpace CoordinateSpace)
	{
		return __FindDirectionClosestToWorldLocation_Internal(NativePtr, in WorldLocation, CoordinateSpace);
	}

	public void D_SetUpVectorAtSplinePoint(int PointIndex, in FVectorDouble InUpVector, ESplineCoordinateSpace CoordinateSpace, bool bUpdateSpline = true)
	{
		__D_SetUpVectorAtSplinePoint_Internal(NativePtr, PointIndex, in InUpVector, CoordinateSpace, bUpdateSpline);
	}

	public void D_SetTangentsAtSplinePoint(int PointIndex, in FVectorDouble InArriveTangent, in FVectorDouble InLeaveTangent, ESplineCoordinateSpace CoordinateSpace, bool bUpdateSpline = true)
	{
		__D_SetTangentsAtSplinePoint_Internal(NativePtr, PointIndex, in InArriveTangent, in InLeaveTangent, CoordinateSpace, bUpdateSpline);
	}

	public void D_SetTangentAtSplinePoint(int PointIndex, in FVectorDouble InTangent, ESplineCoordinateSpace CoordinateSpace, bool bUpdateSpline = true)
	{
		__D_SetTangentAtSplinePoint_Internal(NativePtr, PointIndex, in InTangent, CoordinateSpace, bUpdateSpline);
	}

	public void D_SetSplinePoints(in TArray<FVectorDouble>? Points, ESplineCoordinateSpace CoordinateSpace, bool bUpdateSpline = true)
	{
		__D_SetSplinePoints_Internal(NativePtr, (Points ?? new TArray<FVectorDouble>()).NativePtr, CoordinateSpace, bUpdateSpline);
	}

	public void D_SetLocationAtSplinePoint(int PointIndex, in FVectorDouble InLocation, ESplineCoordinateSpace CoordinateSpace, bool bUpdateSpline = true)
	{
		__D_SetLocationAtSplinePoint_Internal(NativePtr, PointIndex, in InLocation, CoordinateSpace, bUpdateSpline);
	}

	public void D_SetDefaultUpVector(in FVectorDouble UpVector, ESplineCoordinateSpace CoordinateSpace)
	{
		__D_SetDefaultUpVector_Internal(NativePtr, in UpVector, CoordinateSpace);
	}

	public FVectorDouble D_GetVectorPropertyAtSplinePoint(int Index, FName PropertyName)
	{
		return __D_GetVectorPropertyAtSplinePoint_Internal(NativePtr, Index, PropertyName);
	}

	public FVectorDouble D_GetVectorPropertyAtSplineInputKey(float InKey, FName PropertyName)
	{
		return __D_GetVectorPropertyAtSplineInputKey_Internal(NativePtr, InKey, PropertyName);
	}

	public FVectorDouble D_GetUpVectorAtTime(float Time, ESplineCoordinateSpace CoordinateSpace, bool bUseConstantVelocity = false)
	{
		return __D_GetUpVectorAtTime_Internal(NativePtr, Time, CoordinateSpace, bUseConstantVelocity);
	}

	public FVectorDouble D_GetUpVectorAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetUpVectorAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public FVectorDouble D_GetUpVectorAtSplineInputKey(float InKey, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetUpVectorAtSplineInputKey_Internal(NativePtr, InKey, CoordinateSpace);
	}

	public FVectorDouble D_GetUpVectorAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetUpVectorAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace);
	}

	public FTransformDouble D_GetTransformAtTime(float Time, ESplineCoordinateSpace CoordinateSpace, bool bUseConstantVelocity = false, bool bUseScale = false)
	{
		return __D_GetTransformAtTime_Internal(NativePtr, Time, CoordinateSpace, bUseConstantVelocity, bUseScale);
	}

	public FTransformDouble D_GetTransformAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace, bool bUseScale = false)
	{
		return __D_GetTransformAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace, bUseScale);
	}

	public FTransformDouble D_GetTransformAtSplineInputKey(float InKey, ESplineCoordinateSpace CoordinateSpace, bool bUseScale = false)
	{
		return __D_GetTransformAtSplineInputKey_Internal(NativePtr, InKey, CoordinateSpace, bUseScale);
	}

	public FTransformDouble D_GetTransformAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace, bool bUseScale = false)
	{
		return __D_GetTransformAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace, bUseScale);
	}

	public FVectorDouble D_GetTangentAtTime(float Time, ESplineCoordinateSpace CoordinateSpace, bool bUseConstantVelocity = false)
	{
		return __D_GetTangentAtTime_Internal(NativePtr, Time, CoordinateSpace, bUseConstantVelocity);
	}

	public FVectorDouble D_GetTangentAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetTangentAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public FVectorDouble D_GetTangentAtSplineInputKey(float InKey, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetTangentAtSplineInputKey_Internal(NativePtr, InKey, CoordinateSpace);
	}

	public FVectorDouble D_GetTangentAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetTangentAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace);
	}

	public FVectorDouble D_GetScaleAtDistanceAlongSpline(float Distance)
	{
		return __D_GetScaleAtDistanceAlongSpline_Internal(NativePtr, Distance);
	}

	public FVectorDouble D_GetRightVectorAtTime(float Time, ESplineCoordinateSpace CoordinateSpace, bool bUseConstantVelocity = false)
	{
		return __D_GetRightVectorAtTime_Internal(NativePtr, Time, CoordinateSpace, bUseConstantVelocity);
	}

	public FVectorDouble D_GetRightVectorAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetRightVectorAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public FVectorDouble D_GetRightVectorAtSplineInputKey(float InKey, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetRightVectorAtSplineInputKey_Internal(NativePtr, InKey, CoordinateSpace);
	}

	public FVectorDouble D_GetRightVectorAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetRightVectorAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace);
	}

	public FVectorDouble D_GetLocationAtTime(float Time, ESplineCoordinateSpace CoordinateSpace, bool bUseConstantVelocity = false)
	{
		return __D_GetLocationAtTime_Internal(NativePtr, Time, CoordinateSpace, bUseConstantVelocity);
	}

	public FVectorDouble D_GetLocationAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetLocationAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public FVectorDouble D_GetLocationAtSplineInputKey(float InKey, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetLocationAtSplineInputKey_Internal(NativePtr, InKey, CoordinateSpace);
	}

	public FVectorDouble D_GetLocationAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetLocationAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace);
	}

	public unsafe void D_GetLocationAndTangentAtSplinePoint(int PointIndex, ref FVectorDouble Location, ref FVectorDouble Tangent, ESplineCoordinateSpace CoordinateSpace)
	{
		fixed (FVectorDouble* ptr = &Location)
		{
			void* ptr2 = ptr;
			fixed (FVectorDouble* ptr3 = &Tangent)
			{
				void* ptr4 = ptr3;
				__D_GetLocationAndTangentAtSplinePoint_Internal(NativePtr, PointIndex, ref Location, ref Tangent, CoordinateSpace);
			}
		}
	}

	public unsafe FVectorDouble D_GetLocationAndKeyAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace, ref float Key)
	{
		fixed (float* ptr = &Key)
		{
			void* ptr2 = ptr;
			return __D_GetLocationAndKeyAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace, ref Key);
		}
	}

	public FVectorDouble D_GetLeaveTangentAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetLeaveTangentAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public FVectorDouble D_GetDirectionAtTime(float Time, ESplineCoordinateSpace CoordinateSpace, bool bUseConstantVelocity = false)
	{
		return __D_GetDirectionAtTime_Internal(NativePtr, Time, CoordinateSpace, bUseConstantVelocity);
	}

	public FVectorDouble D_GetDirectionAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetDirectionAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public FVectorDouble D_GetDirectionAtSplineInputKey(float InKey, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetDirectionAtSplineInputKey_Internal(NativePtr, InKey, CoordinateSpace);
	}

	public FVectorDouble D_GetDirectionAtDistanceAlongSpline(float Distance, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetDirectionAtDistanceAlongSpline_Internal(NativePtr, Distance, CoordinateSpace);
	}

	public FVectorDouble D_GetDefaultUpVector(ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetDefaultUpVector_Internal(NativePtr, CoordinateSpace);
	}

	public FVectorDouble D_GetArriveTangentAtSplinePoint(int PointIndex, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_GetArriveTangentAtSplinePoint_Internal(NativePtr, PointIndex, CoordinateSpace);
	}

	public FVectorDouble D_FindUpVectorClosestToWorldLocation(in FVectorDouble WorldLocation, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_FindUpVectorClosestToWorldLocation_Internal(NativePtr, in WorldLocation, CoordinateSpace);
	}

	public FTransformDouble D_FindTransformClosestToWorldLocation(in FVectorDouble WorldLocation, ESplineCoordinateSpace CoordinateSpace, bool bUseScale = false)
	{
		return __D_FindTransformClosestToWorldLocation_Internal(NativePtr, in WorldLocation, CoordinateSpace, bUseScale);
	}

	public FVectorDouble D_FindTangentClosestToWorldLocation(in FVectorDouble WorldLocation, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_FindTangentClosestToWorldLocation_Internal(NativePtr, in WorldLocation, CoordinateSpace);
	}

	public FVectorDouble D_FindRightVectorClosestToWorldLocation(in FVectorDouble WorldLocation, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_FindRightVectorClosestToWorldLocation_Internal(NativePtr, in WorldLocation, CoordinateSpace);
	}

	public FVectorDouble D_FindLocationClosestToWorldLocation(in FVectorDouble WorldLocation, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_FindLocationClosestToWorldLocation_Internal(NativePtr, in WorldLocation, CoordinateSpace);
	}

	public float D_FindInputKeyClosestToWorldLocationInRange(in FVectorDouble WorldLocation, int StartKey, int EndKey)
	{
		return __D_FindInputKeyClosestToWorldLocationInRange_Internal(NativePtr, in WorldLocation, StartKey, EndKey);
	}

	public float D_FindInputKeyClosestToWorldLocationInGravity(in FVectorDouble WorldLocation, FVector GravityDirect, float HeightLimit)
	{
		return __D_FindInputKeyClosestToWorldLocationInGravity_Internal(NativePtr, in WorldLocation, GravityDirect, HeightLimit);
	}

	public float D_FindInputKeyClosestToWorldLocationByPartitionInGravity(in FVectorDouble WorldLocation, FVector GravityDirect, float SearchRadius, float HeightLimit)
	{
		return __D_FindInputKeyClosestToWorldLocationByPartitionInGravity_Internal(NativePtr, in WorldLocation, GravityDirect, SearchRadius, HeightLimit);
	}

	public float D_FindInputKeyClosestToWorldLocationByPartition(in FVectorDouble WorldLocation, float SearchRadius)
	{
		return __D_FindInputKeyClosestToWorldLocationByPartition_Internal(NativePtr, in WorldLocation, SearchRadius);
	}

	public float D_FindInputKeyClosestToWorldLocation(in FVectorDouble WorldLocation)
	{
		return __D_FindInputKeyClosestToWorldLocation_Internal(NativePtr, in WorldLocation);
	}

	public FVectorDouble D_FindDirectionClosestToWorldLocation(in FVectorDouble WorldLocation, ESplineCoordinateSpace CoordinateSpace)
	{
		return __D_FindDirectionClosestToWorldLocation_Internal(NativePtr, in WorldLocation, CoordinateSpace);
	}

	public void D_AddSplinePointAtIndex(in FVectorDouble Position, int Index, ESplineCoordinateSpace CoordinateSpace, bool bUpdateSpline = true)
	{
		__D_AddSplinePointAtIndex_Internal(NativePtr, in Position, Index, CoordinateSpace, bUpdateSpline);
	}

	public void D_AddSplinePoint(in FVectorDouble Position, ESplineCoordinateSpace CoordinateSpace, bool bUpdateSpline = true)
	{
		__D_AddSplinePoint_Internal(NativePtr, in Position, CoordinateSpace, bUpdateSpline);
	}

	public void ClearSplinePoints(bool bUpdateSpline = true)
	{
		__ClearSplinePoints_Internal(NativePtr, bUpdateSpline);
	}

	public void AddSplineWorldPoint(in FVector Position)
	{
		__AddSplineWorldPoint_Internal(NativePtr, in Position);
	}

	public void AddSplinePointAtIndex(in FVector Position, int Index, ESplineCoordinateSpace CoordinateSpace, bool bUpdateSpline = true)
	{
		__AddSplinePointAtIndex_Internal(NativePtr, in Position, Index, CoordinateSpace, bUpdateSpline);
	}

	public void AddSplinePoint(in FVector Position, ESplineCoordinateSpace CoordinateSpace, bool bUpdateSpline = true)
	{
		__AddSplinePoint_Internal(NativePtr, in Position, CoordinateSpace, bUpdateSpline);
	}

	public void AddSplineLocalPoint(in FVector Position)
	{
		__AddSplineLocalPoint_Internal(NativePtr, in Position);
	}

	public void AddPoints(in TArray<FSplinePoint>? Points, bool bUpdateSpline = true)
	{
		__AddPoints_Internal(NativePtr, (Points ?? new TArray<FSplinePoint>()).NativePtr, bUpdateSpline);
	}

	public void AddPoint(in FSplinePoint? Point, bool bUpdateSpline = true)
	{
		__AddPoint_Internal(NativePtr, (Point ?? new FSplinePoint()).NativePtr, bUpdateSpline);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateSpline_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetWorldLocationAtSplinePoint_Internal(nint @this, int PointIndex, in FVector InLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUpVectorAtSplinePoint_Internal(nint @this, int PointIndex, in FVector InUpVector, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUnselectedSplineSegmentColor_Internal(nint @this, in FLinearColor SegmentColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTangentsAtSplinePoint_Internal(nint @this, int PointIndex, in FVector InArriveTangent, in FVector InLeaveTangent, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTangentColor_Internal(nint @this, in FLinearColor TangentColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTangentAtSplinePoint_Internal(nint @this, int PointIndex, in FVector InTangent, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSplineWorldPoints_Internal(nint @this, nint Points);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSplinePointType_Internal(nint @this, int PointIndex, TEnumAsByte<ESplinePointType> Type, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSplinePoints_Internal(nint @this, nint Points, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSplineLocalPoints_Internal(nint @this, nint Points);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSelectedSplineSegmentColor_Internal(nint @this, in FLinearColor SegmentColor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScaleAtSplinePoint_Internal(nint @this, int PointIndex, in FVector InScaleVector, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRotationAtSplinePoint_Internal(nint @this, int PointIndex, in FRotator InRotation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLocationAtSplinePoint_Internal(nint @this, int PointIndex, in FVector InLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDrawDebug_Internal(nint @this, bool bShow);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDefaultUpVector_Internal(nint @this, in FVector UpVector, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetClosedLoopAtPosition_Internal(nint @this, bool bInClosedLoop, float Key, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetClosedLoop_Internal(nint @this, bool bInClosedLoop, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveSplinePoint_Internal(nint @this, int Index, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsClosedLoop_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetWorldTangentAtDistanceAlongSpline_Internal(nint @this, float Distance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetWorldRotationAtTime_Internal(nint @this, float Time, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetWorldRotationAtDistanceAlongSpline_Internal(nint @this, float Distance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetWorldLocationAtTime_Internal(nint @this, float Time, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetWorldLocationAtSplinePoint_Internal(nint @this, int PointIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetWorldLocationAtDistanceAlongSpline_Internal(nint @this, float Distance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetWorldDirectionAtTime_Internal(nint @this, float Time, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetWorldDirectionAtDistanceAlongSpline_Internal(nint @this, float Distance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetVectorPropertyAtSplinePoint_Internal(nint @this, int Index, FName PropertyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetVectorPropertyAtSplineInputKey_Internal(nint @this, float InKey, FName PropertyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetUpVectorAtTime_Internal(nint @this, float Time, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetUpVectorAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetUpVectorAtSplineInputKey_Internal(nint @this, float InKey, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetUpVectorAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetTransformAtTime_Internal(nint @this, float Time, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseConstantVelocity, bool bUseScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetTransformAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetTransformAtSplineInputKey_Internal(nint @this, float InKey, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __GetTransformAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetTangentAtTime_Internal(nint @this, float Time, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetTangentAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetTangentAtSplineInputKey_Internal(nint @this, float InKey, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetTangentAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern TEnumAsByte<ESplinePointType> __GetSplinePointType_Internal(nint @this, int PointIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSplineLength_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetScaleAtTime_Internal(nint @this, float Time, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetScaleAtSplinePoint_Internal(nint @this, int PointIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetScaleAtSplineInputKey_Internal(nint @this, float InKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetScaleAtDistanceAlongSpline_Internal(nint @this, float Distance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetRotationAtTime_Internal(nint @this, float Time, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetRotationAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetRotationAtSplineInputKey_Internal(nint @this, float InKey, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __GetRotationAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRollAtTime_Internal(nint @this, float Time, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRollAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRollAtSplineInputKey_Internal(nint @this, float InKey, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetRollAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetRightVectorAtTime_Internal(nint @this, float Time, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetRightVectorAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetRightVectorAtSplineInputKey_Internal(nint @this, float InKey, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetRightVectorAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPoints_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumberOfSplineSegments_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNumberOfSplinePoints_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetLocationAtTime_Internal(nint @this, float Time, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetLocationAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetLocationAtSplineInputKey_Internal(nint @this, float InKey, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetLocationAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetLocationAndTangentAtSplinePoint_Internal(nint @this, int PointIndex, ref FVector Location, ref FVector Tangent, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetLocationAndKeyAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, ref float Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetLocalLocationAndTangentAtSplinePoint_Internal(nint @this, int PointIndex, ref FVector LocalLocation, ref FVector LocalTangent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetLeaveTangentAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetInputKeyAtDistanceAlongSpline_Internal(nint @this, float Distance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFloatPropertyAtSplinePoint_Internal(nint @this, int Index, FName PropertyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetFloatPropertyAtSplineInputKey_Internal(nint @this, float InKey, FName PropertyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDistanceAlongSplineAtSplinePoint_Internal(nint @this, int PointIndex);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetDistanceAlongSplineAtSplineInputKey_Internal(nint @this, float InKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetDirectionAtTime_Internal(nint @this, float Time, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetDirectionAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetDirectionAtSplineInputKey_Internal(nint @this, float InKey, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetDirectionAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetDefaultUpVector_Internal(nint @this, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetArriveTangentAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __FindUpVectorClosestToWorldLocation_Internal(nint @this, in FVector WorldLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransform __FindTransformClosestToWorldLocation_Internal(nint @this, in FVector WorldLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __FindTangentClosestToWorldLocation_Internal(nint @this, in FVector WorldLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __FindScaleClosestToWorldLocation_Internal(nint @this, in FVector WorldLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __FindRotationClosestToWorldLocation_Internal(nint @this, in FVector WorldLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __FindRollClosestToWorldLocation_Internal(nint @this, in FVector WorldLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __FindRightVectorClosestToWorldLocation_Internal(nint @this, in FVector WorldLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __FindLocationClosestToWorldLocation_Internal(nint @this, in FVector WorldLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __FindInputKeyClosestToWorldLocationInRange_Internal(nint @this, in FVector WorldLocation, int StartKey, int EndKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __FindInputKeyClosestToWorldLocationByPartitionInGravity_Internal(nint @this, in FVector WorldLocation, FVector GravityDirect, float SearchRadius, float HeightLimit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __FindInputKeyClosestToWorldLocationByPartition_Internal(nint @this, in FVector WorldLocation, float SearchRadius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __FindInputKeyClosestToWorldLocation_Internal(nint @this, in FVector WorldLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __FindDirectionClosestToWorldLocation_Internal(nint @this, in FVector WorldLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_SetUpVectorAtSplinePoint_Internal(nint @this, int PointIndex, in FVectorDouble InUpVector, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_SetTangentsAtSplinePoint_Internal(nint @this, int PointIndex, in FVectorDouble InArriveTangent, in FVectorDouble InLeaveTangent, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_SetTangentAtSplinePoint_Internal(nint @this, int PointIndex, in FVectorDouble InTangent, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_SetSplinePoints_Internal(nint @this, nint Points, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_SetLocationAtSplinePoint_Internal(nint @this, int PointIndex, in FVectorDouble InLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_SetDefaultUpVector_Internal(nint @this, in FVectorDouble UpVector, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetVectorPropertyAtSplinePoint_Internal(nint @this, int Index, FName PropertyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetVectorPropertyAtSplineInputKey_Internal(nint @this, float InKey, FName PropertyName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetUpVectorAtTime_Internal(nint @this, float Time, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetUpVectorAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetUpVectorAtSplineInputKey_Internal(nint @this, float InKey, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetUpVectorAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_GetTransformAtTime_Internal(nint @this, float Time, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseConstantVelocity, bool bUseScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_GetTransformAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_GetTransformAtSplineInputKey_Internal(nint @this, float InKey, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_GetTransformAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetTangentAtTime_Internal(nint @this, float Time, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetTangentAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetTangentAtSplineInputKey_Internal(nint @this, float InKey, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetTangentAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetScaleAtDistanceAlongSpline_Internal(nint @this, float Distance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetRightVectorAtTime_Internal(nint @this, float Time, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetRightVectorAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetRightVectorAtSplineInputKey_Internal(nint @this, float InKey, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetRightVectorAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetLocationAtTime_Internal(nint @this, float Time, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetLocationAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetLocationAtSplineInputKey_Internal(nint @this, float InKey, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetLocationAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_GetLocationAndTangentAtSplinePoint_Internal(nint @this, int PointIndex, ref FVectorDouble Location, ref FVectorDouble Tangent, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetLocationAndKeyAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, ref float Key);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetLeaveTangentAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetDirectionAtTime_Internal(nint @this, float Time, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseConstantVelocity);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetDirectionAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetDirectionAtSplineInputKey_Internal(nint @this, float InKey, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetDirectionAtDistanceAlongSpline_Internal(nint @this, float Distance, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetDefaultUpVector_Internal(nint @this, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_GetArriveTangentAtSplinePoint_Internal(nint @this, int PointIndex, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_FindUpVectorClosestToWorldLocation_Internal(nint @this, in FVectorDouble WorldLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FTransformDouble __D_FindTransformClosestToWorldLocation_Internal(nint @this, in FVectorDouble WorldLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUseScale);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_FindTangentClosestToWorldLocation_Internal(nint @this, in FVectorDouble WorldLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_FindRightVectorClosestToWorldLocation_Internal(nint @this, in FVectorDouble WorldLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_FindLocationClosestToWorldLocation_Internal(nint @this, in FVectorDouble WorldLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __D_FindInputKeyClosestToWorldLocationInRange_Internal(nint @this, in FVectorDouble WorldLocation, int StartKey, int EndKey);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __D_FindInputKeyClosestToWorldLocationInGravity_Internal(nint @this, in FVectorDouble WorldLocation, FVector GravityDirect, float HeightLimit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __D_FindInputKeyClosestToWorldLocationByPartitionInGravity_Internal(nint @this, in FVectorDouble WorldLocation, FVector GravityDirect, float SearchRadius, float HeightLimit);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __D_FindInputKeyClosestToWorldLocationByPartition_Internal(nint @this, in FVectorDouble WorldLocation, float SearchRadius);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __D_FindInputKeyClosestToWorldLocation_Internal(nint @this, in FVectorDouble WorldLocation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __D_FindDirectionClosestToWorldLocation_Internal(nint @this, in FVectorDouble WorldLocation, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_AddSplinePointAtIndex_Internal(nint @this, in FVectorDouble Position, int Index, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_AddSplinePoint_Internal(nint @this, in FVectorDouble Position, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearSplinePoints_Internal(nint @this, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddSplineWorldPoint_Internal(nint @this, in FVector Position);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddSplinePointAtIndex_Internal(nint @this, in FVector Position, int Index, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddSplinePoint_Internal(nint @this, in FVector Position, TEnumAsByte<ESplineCoordinateSpace> CoordinateSpace, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddSplineLocalPoint_Internal(nint @this, in FVector Position);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddPoints_Internal(nint @this, nint Points, bool bUpdateSpline);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddPoint_Internal(nint @this, nint Point, bool bUpdateSpline);

	static USplineComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.SplineComponent");
	}

	protected USplineComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
