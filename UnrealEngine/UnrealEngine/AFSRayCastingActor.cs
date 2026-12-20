using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.FSRayCastingActor")]
[UnrealStructLayout(1544, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1544)]
public class AFSRayCastingActor : AKuroBPActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.FSRayCastingActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bUseAsyncTrace;

	internal static int __PropertyOffset_bDebugAsyncStats;

	public unsafe bool bUseAsyncTrace
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bUseAsyncTrace);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bUseAsyncTrace) = value;
		}
	}

	public unsafe bool bDebugAsyncStats
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bDebugAsyncStats);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bDebugAsyncStats) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AFSRayCastingActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AFSRayCastingActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static double P_FS_PointToIndex_Local_Double(USceneComponent? PlaneComponent, int N)
	{
		return __P_FS_PointToIndex_Local_Double_Internal(PlaneComponent?.NativePtr ?? IntPtr.Zero, N);
	}

	public unsafe bool P_FS_IsPointInTriangle_ZProjection_With_EPS(in FVector P, in FVector A, in FVector B, in FVector C, float EPS, ref float OutDistance, float Epsilon = 1E-06f)
	{
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			return __P_FS_IsPointInTriangle_ZProjection_With_EPS_Internal(NativePtr, in P, in A, in B, in C, EPS, ref OutDistance, Epsilon);
		}
	}

	public unsafe bool P_FS_IsPointInTriangle_ZProjection(in FVector P, in FVector A, in FVector B, in FVector C, ref float OutDistance, float Epsilon = 1E-06f)
	{
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			return __P_FS_IsPointInTriangle_ZProjection_Internal(NativePtr, in P, in A, in B, in C, ref OutDistance, Epsilon);
		}
	}

	public static bool P_FS_IsPlayerOutOfRayCastingRange2D(USceneComponent? PlaneComponent, float InRayCastingDetectDis, bool UseDetectOutofRange)
	{
		return __P_FS_IsPlayerOutOfRayCastingRange2D_Internal(PlaneComponent?.NativePtr ?? IntPtr.Zero, InRayCastingDetectDis, UseDetectOutofRange);
	}

	public void P_FS_InitializeArrays(USceneComponent? PlaneComponent, float RayCastingDetectDis, ref TArray<FVector>? Dir, ref TArray<FVector>? EndPos, ref TArray<float>? Dis, int ParticleCount)
	{
		__P_FS_InitializeArrays_Internal(NativePtr, PlaneComponent?.NativePtr ?? IntPtr.Zero, RayCastingDetectDis, (Dir ?? new TArray<FVector>()).NativePtr, (EndPos ?? new TArray<FVector>()).NativePtr, (Dis ?? new TArray<float>()).NativePtr, ParticleCount);
	}

	public unsafe bool P_FS_DetectPlayer_Two_With_EPS(USceneComponent? PlaneComponent, double Index, int ParticleCount, in TArray<float>? Dis, in TArray<FVector>? Dirs, float eps, ref float OutDistance)
	{
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			return __P_FS_DetectPlayer_Two_With_EPS_Internal(NativePtr, PlaneComponent?.NativePtr ?? IntPtr.Zero, Index, ParticleCount, (Dis ?? new TArray<float>()).NativePtr, (Dirs ?? new TArray<FVector>()).NativePtr, eps, ref OutDistance);
		}
	}

	public unsafe bool P_FS_DetectPlayer_Two(USceneComponent? PlaneComponent, double Index, int ParticleCount, in TArray<float>? Dis, in TArray<FVector>? Dirs, ref float OutDistance)
	{
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			return __P_FS_DetectPlayer_Two_Internal(NativePtr, PlaneComponent?.NativePtr ?? IntPtr.Zero, Index, ParticleCount, (Dis ?? new TArray<float>()).NativePtr, (Dirs ?? new TArray<FVector>()).NativePtr, ref OutDistance);
		}
	}

	public unsafe static FRotator P_FS_ComputeTilt_ByHeightH2(ref FVectorDouble LastFrameNormal, USceneComponent? PlaneComponent, float RayCastingDetectRange, double MaxDegreeAngle, float MinActiveRadius, float MaxActiveRadius, double FollowSpeedRate, double ReturnSpeedRate, bool bPlayerColliding, bool bLinear, ref bool OutDebugBlockReturn, float ReturnBlockVerticalLimit = 80f, float ReturnBlockSwitchThreshold = 80f)
	{
		fixed (FVectorDouble* ptr = &LastFrameNormal)
		{
			void* ptr2 = ptr;
			fixed (bool* ptr3 = &OutDebugBlockReturn)
			{
				void* ptr4 = ptr3;
				return __P_FS_ComputeTilt_ByHeightH2_Internal(ref LastFrameNormal, PlaneComponent?.NativePtr ?? IntPtr.Zero, RayCastingDetectRange, MaxDegreeAngle, MinActiveRadius, MaxActiveRadius, FollowSpeedRate, ReturnSpeedRate, bPlayerColliding, bLinear, ref OutDebugBlockReturn, ReturnBlockVerticalLimit, ReturnBlockSwitchThreshold);
			}
		}
	}

	public unsafe void P_FS_CheckFrontObstacle2_VertexBuffer(USceneComponent? PlaneComponent, float RayCastingDetectDis, UObject? WorldContextObject, ETraceTypeQuery TraceChannel, ref float OutDistance, ref TArray<FVector>? Dir, ref TArray<FVector>? EndPos, ref TArray<float>? Dis, bool debugLine, int CountIndex, int BatchSize, int ParticleCount, ref int OutNewCountIndex, in TArray<AActor>? ActorsToIgnore, bool doNotNeedRayCasting, bool isBeginPlayOrNot, in TArray<FVector>? SkipTraceBoxOrigins, in TArray<FVector>? SkipTraceBoxExtents, ref int OutAsyncReadBack)
	{
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &OutNewCountIndex)
			{
				void* ptr4 = ptr3;
				fixed (int* ptr5 = &OutAsyncReadBack)
				{
					void* ptr6 = ptr5;
					__P_FS_CheckFrontObstacle2_VertexBuffer_Internal(NativePtr, PlaneComponent?.NativePtr ?? IntPtr.Zero, RayCastingDetectDis, WorldContextObject?.NativePtr ?? IntPtr.Zero, TraceChannel, ref OutDistance, (Dir ?? new TArray<FVector>()).NativePtr, (EndPos ?? new TArray<FVector>()).NativePtr, (Dis ?? new TArray<float>()).NativePtr, debugLine, CountIndex, BatchSize, ParticleCount, ref OutNewCountIndex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, doNotNeedRayCasting, isBeginPlayOrNot, (SkipTraceBoxOrigins ?? new TArray<FVector>()).NativePtr, (SkipTraceBoxExtents ?? new TArray<FVector>()).NativePtr, ref OutAsyncReadBack);
				}
			}
		}
	}

	public unsafe static void P_FS_CheckFrontObstacle2_Shuffled(USceneComponent? PlaneComponent, float RayCastingDetectDis, UObject? WorldContextObject, ETraceTypeQuery TraceChannel, ref float OutDistance, ref TArray<FVector>? Dir, ref TArray<FVector>? EndPos, ref TArray<float>? Dis, ref TArray<FName>? ParamNames, UMaterialInstanceDynamic? MID, bool debugLine, int CountIndex, int BatchSize, int ParticleCount, ref int OutNewCountIndex, in TArray<AActor>? ActorsToIgnore, ref TArray<int>? ShuffleOrder, ref FRandomStream Rng, bool bReshuffleWhenWrap)
	{
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &OutNewCountIndex)
			{
				void* ptr4 = ptr3;
				fixed (FRandomStream* ptr5 = &Rng)
				{
					void* ptr6 = ptr5;
					__P_FS_CheckFrontObstacle2_Shuffled_Internal(PlaneComponent?.NativePtr ?? IntPtr.Zero, RayCastingDetectDis, WorldContextObject?.NativePtr ?? IntPtr.Zero, TraceChannel, ref OutDistance, (Dir ?? new TArray<FVector>()).NativePtr, (EndPos ?? new TArray<FVector>()).NativePtr, (Dis ?? new TArray<float>()).NativePtr, (ParamNames ?? new TArray<FName>()).NativePtr, MID?.NativePtr ?? IntPtr.Zero, debugLine, CountIndex, BatchSize, ParticleCount, ref OutNewCountIndex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr, (ShuffleOrder ?? new TArray<int>()).NativePtr, ref Rng, bReshuffleWhenWrap);
				}
			}
		}
	}

	public unsafe void P_FS_CheckFrontObstacle2(USceneComponent? PlaneComponent, float RayCastingDetectDis, UObject? WorldContextObject, ETraceTypeQuery TraceChannel, ref float OutDistance, ref TArray<FVector>? Dir, ref TArray<FVector>? EndPos, ref TArray<float>? Dis, ref TArray<FName>? ParamNames, UMaterialInstanceDynamic? MID, bool debugLine, int CountIndex, int BatchSize, int ParticleCount, ref int OutNewCountIndex, in TArray<AActor>? ActorsToIgnore)
	{
		fixed (float* ptr = &OutDistance)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &OutNewCountIndex)
			{
				void* ptr4 = ptr3;
				__P_FS_CheckFrontObstacle2_Internal(NativePtr, PlaneComponent?.NativePtr ?? IntPtr.Zero, RayCastingDetectDis, WorldContextObject?.NativePtr ?? IntPtr.Zero, TraceChannel, ref OutDistance, (Dir ?? new TArray<FVector>()).NativePtr, (EndPos ?? new TArray<FVector>()).NativePtr, (Dis ?? new TArray<float>()).NativePtr, (ParamNames ?? new TArray<FName>()).NativePtr, MID?.NativePtr ?? IntPtr.Zero, debugLine, CountIndex, BatchSize, ParticleCount, ref OutNewCountIndex, (ActorsToIgnore ?? new TArray<AActor>()).NativePtr);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern double __P_FS_PointToIndex_Local_Double_Internal(nint PlaneComponent, int N);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __P_FS_IsPointInTriangle_ZProjection_With_EPS_Internal(nint @this, in FVector P, in FVector A, in FVector B, in FVector C, float EPS, ref float OutDistance, float Epsilon);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __P_FS_IsPointInTriangle_ZProjection_Internal(nint @this, in FVector P, in FVector A, in FVector B, in FVector C, ref float OutDistance, float Epsilon);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __P_FS_IsPlayerOutOfRayCastingRange2D_Internal(nint PlaneComponent, float InRayCastingDetectDis, bool UseDetectOutofRange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __P_FS_InitializeArrays_Internal(nint @this, nint PlaneComponent, float RayCastingDetectDis, nint Dir, nint EndPos, nint Dis, int ParticleCount);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __P_FS_DetectPlayer_Two_With_EPS_Internal(nint @this, nint PlaneComponent, double Index, int ParticleCount, nint Dis, nint Dirs, float eps, ref float OutDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __P_FS_DetectPlayer_Two_Internal(nint @this, nint PlaneComponent, double Index, int ParticleCount, nint Dis, nint Dirs, ref float OutDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FRotator __P_FS_ComputeTilt_ByHeightH2_Internal(ref FVectorDouble LastFrameNormal, nint PlaneComponent, float RayCastingDetectRange, double MaxDegreeAngle, float MinActiveRadius, float MaxActiveRadius, double FollowSpeedRate, double ReturnSpeedRate, bool bPlayerColliding, bool bLinear, ref bool OutDebugBlockReturn, float ReturnBlockVerticalLimit, float ReturnBlockSwitchThreshold);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __P_FS_CheckFrontObstacle2_VertexBuffer_Internal(nint @this, nint PlaneComponent, float RayCastingDetectDis, nint WorldContextObject, TEnumAsByte<ETraceTypeQuery> TraceChannel, ref float OutDistance, nint Dir, nint EndPos, nint Dis, bool debugLine, int CountIndex, int BatchSize, int ParticleCount, ref int OutNewCountIndex, nint ActorsToIgnore, bool doNotNeedRayCasting, bool isBeginPlayOrNot, nint SkipTraceBoxOrigins, nint SkipTraceBoxExtents, ref int OutAsyncReadBack);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __P_FS_CheckFrontObstacle2_Shuffled_Internal(nint PlaneComponent, float RayCastingDetectDis, nint WorldContextObject, TEnumAsByte<ETraceTypeQuery> TraceChannel, ref float OutDistance, nint Dir, nint EndPos, nint Dis, nint ParamNames, nint MID, bool debugLine, int CountIndex, int BatchSize, int ParticleCount, ref int OutNewCountIndex, nint ActorsToIgnore, nint ShuffleOrder, ref FRandomStream Rng, bool bReshuffleWhenWrap);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __P_FS_CheckFrontObstacle2_Internal(nint @this, nint PlaneComponent, float RayCastingDetectDis, nint WorldContextObject, TEnumAsByte<ETraceTypeQuery> TraceChannel, ref float OutDistance, nint Dir, nint EndPos, nint Dis, nint ParamNames, nint MID, bool debugLine, int CountIndex, int BatchSize, int ParticleCount, ref int OutNewCountIndex, nint ActorsToIgnore);

	static AFSRayCastingActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.FSRayCastingActor");
	}

	protected AFSRayCastingActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
