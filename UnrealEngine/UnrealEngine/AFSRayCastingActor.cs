using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.FSRayCastingActor")]
[UnrealStructLayout(1544, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1544)]
public class AFSRayCastingActor : AKuroBPActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __P_FS_PointToIndex_Local_Double_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlaneComponent;

		[FieldOffset(8)]
		public int N;

		[FieldOffset(16)]
		public double __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __P_FS_IsPointInTriangle_ZProjection_With_EPS_FunctionParams
	{
		[FieldOffset(0)]
		public FVector P;

		[FieldOffset(12)]
		public FVector A;

		[FieldOffset(24)]
		public FVector B;

		[FieldOffset(36)]
		public FVector C;

		[FieldOffset(48)]
		public float EPS;

		[FieldOffset(52)]
		public float OutDistance;

		[FieldOffset(56)]
		public float Epsilon;

		[FieldOffset(60)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 60)]
	protected ref struct __P_FS_IsPointInTriangle_ZProjection_FunctionParams
	{
		[FieldOffset(0)]
		public FVector P;

		[FieldOffset(12)]
		public FVector A;

		[FieldOffset(24)]
		public FVector B;

		[FieldOffset(36)]
		public FVector C;

		[FieldOffset(48)]
		public float OutDistance;

		[FieldOffset(52)]
		public float Epsilon;

		[FieldOffset(56)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __P_FS_IsPlayerOutOfRayCastingRange2D_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlaneComponent;

		[FieldOffset(8)]
		public float InRayCastingDetectDis;

		[FieldOffset(12)]
		public bool UseDetectOutofRange;

		[FieldOffset(13)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __P_FS_InitializeArrays_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlaneComponent;

		[FieldOffset(8)]
		public float RayCastingDetectDis;

		[FieldOffset(16)]
		public byte Dir;

		[FieldOffset(32)]
		public byte EndPos;

		[FieldOffset(48)]
		public byte Dis;

		[FieldOffset(64)]
		public int ParticleCount;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __P_FS_DetectPlayer_Two_With_EPS_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlaneComponent;

		[FieldOffset(8)]
		public double Index;

		[FieldOffset(16)]
		public int ParticleCount;

		[FieldOffset(24)]
		public byte Dis;

		[FieldOffset(40)]
		public byte Dirs;

		[FieldOffset(56)]
		public float eps;

		[FieldOffset(60)]
		public float OutDistance;

		[FieldOffset(64)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __P_FS_DetectPlayer_Two_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlaneComponent;

		[FieldOffset(8)]
		public double Index;

		[FieldOffset(16)]
		public int ParticleCount;

		[FieldOffset(24)]
		public byte Dis;

		[FieldOffset(40)]
		public byte Dirs;

		[FieldOffset(56)]
		public float OutDistance;

		[FieldOffset(60)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __P_FS_ComputeTilt_ByHeightH2_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble LastFrameNormal;

		[FieldOffset(24)]
		public nint PlaneComponent;

		[FieldOffset(32)]
		public float RayCastingDetectRange;

		[FieldOffset(40)]
		public double MaxDegreeAngle;

		[FieldOffset(48)]
		public float MinActiveRadius;

		[FieldOffset(52)]
		public float MaxActiveRadius;

		[FieldOffset(56)]
		public double FollowSpeedRate;

		[FieldOffset(64)]
		public double ReturnSpeedRate;

		[FieldOffset(72)]
		public bool bPlayerColliding;

		[FieldOffset(73)]
		public bool bLinear;

		[FieldOffset(74)]
		public bool OutDebugBlockReturn;

		[FieldOffset(76)]
		public float ReturnBlockVerticalLimit;

		[FieldOffset(80)]
		public float ReturnBlockSwitchThreshold;

		[FieldOffset(84)]
		public FRotator __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 168)]
	protected ref struct __P_FS_CheckFrontObstacle2_VertexBuffer_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlaneComponent;

		[FieldOffset(8)]
		public float RayCastingDetectDis;

		[FieldOffset(16)]
		public nint WorldContextObject;

		[FieldOffset(24)]
		public TEnumAsByte<ETraceTypeQuery> TraceChannel;

		[FieldOffset(28)]
		public float OutDistance;

		[FieldOffset(32)]
		public byte Dir;

		[FieldOffset(48)]
		public byte EndPos;

		[FieldOffset(64)]
		public byte Dis;

		[FieldOffset(80)]
		public bool debugLine;

		[FieldOffset(84)]
		public int CountIndex;

		[FieldOffset(88)]
		public int BatchSize;

		[FieldOffset(92)]
		public int ParticleCount;

		[FieldOffset(96)]
		public int OutNewCountIndex;

		[FieldOffset(104)]
		public byte ActorsToIgnore;

		[FieldOffset(120)]
		public bool doNotNeedRayCasting;

		[FieldOffset(121)]
		public bool isBeginPlayOrNot;

		[FieldOffset(128)]
		public byte SkipTraceBoxOrigins;

		[FieldOffset(144)]
		public byte SkipTraceBoxExtents;

		[FieldOffset(160)]
		public int OutAsyncReadBack;
	}

	[StructLayout(LayoutKind.Explicit, Size = 176)]
	protected ref struct __P_FS_CheckFrontObstacle2_Shuffled_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlaneComponent;

		[FieldOffset(8)]
		public float RayCastingDetectDis;

		[FieldOffset(16)]
		public nint WorldContextObject;

		[FieldOffset(24)]
		public TEnumAsByte<ETraceTypeQuery> TraceChannel;

		[FieldOffset(28)]
		public float OutDistance;

		[FieldOffset(32)]
		public byte Dir;

		[FieldOffset(48)]
		public byte EndPos;

		[FieldOffset(64)]
		public byte Dis;

		[FieldOffset(80)]
		public byte ParamNames;

		[FieldOffset(96)]
		public nint MID;

		[FieldOffset(104)]
		public bool debugLine;

		[FieldOffset(108)]
		public int CountIndex;

		[FieldOffset(112)]
		public int BatchSize;

		[FieldOffset(116)]
		public int ParticleCount;

		[FieldOffset(120)]
		public int OutNewCountIndex;

		[FieldOffset(128)]
		public byte ActorsToIgnore;

		[FieldOffset(144)]
		public byte ShuffleOrder;

		[FieldOffset(160)]
		public FRandomStream Rng;

		[FieldOffset(168)]
		public bool bReshuffleWhenWrap;
	}

	[StructLayout(LayoutKind.Explicit, Size = 144)]
	protected ref struct __P_FS_CheckFrontObstacle2_FunctionParams
	{
		[FieldOffset(0)]
		public nint PlaneComponent;

		[FieldOffset(8)]
		public float RayCastingDetectDis;

		[FieldOffset(16)]
		public nint WorldContextObject;

		[FieldOffset(24)]
		public TEnumAsByte<ETraceTypeQuery> TraceChannel;

		[FieldOffset(28)]
		public float OutDistance;

		[FieldOffset(32)]
		public byte Dir;

		[FieldOffset(48)]
		public byte EndPos;

		[FieldOffset(64)]
		public byte Dis;

		[FieldOffset(80)]
		public byte ParamNames;

		[FieldOffset(96)]
		public nint MID;

		[FieldOffset(104)]
		public bool debugLine;

		[FieldOffset(108)]
		public int CountIndex;

		[FieldOffset(112)]
		public int BatchSize;

		[FieldOffset(116)]
		public int ParticleCount;

		[FieldOffset(120)]
		public int OutNewCountIndex;

		[FieldOffset(128)]
		public byte ActorsToIgnore;
	}

	public new const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.FSRayCastingActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bUseAsyncTrace;

	internal static int __PropertyOffset_bDebugAsyncStats;

	private static nint __P_FS_PointToIndex_Local_Double_NativeFunctionPtr;

	private static nint __P_FS_IsPointInTriangle_ZProjection_With_EPS_NativeFunctionPtr;

	private static nint __P_FS_IsPointInTriangle_ZProjection_NativeFunctionPtr;

	private static nint __P_FS_IsPlayerOutOfRayCastingRange2D_NativeFunctionPtr;

	private static nint __P_FS_InitializeArrays_NativeFunctionPtr;

	private static nint __P_FS_DetectPlayer_Two_With_EPS_NativeFunctionPtr;

	private static nint __P_FS_DetectPlayer_Two_NativeFunctionPtr;

	private static nint __P_FS_ComputeTilt_ByHeightH2_NativeFunctionPtr;

	private static nint __P_FS_CheckFrontObstacle2_VertexBuffer_NativeFunctionPtr;

	private static nint __P_FS_CheckFrontObstacle2_Shuffled_NativeFunctionPtr;

	private static nint __P_FS_CheckFrontObstacle2_NativeFunctionPtr;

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

	[SkipLocalsInit]
	public unsafe static double P_FS_PointToIndex_Local_Double(USceneComponent? PlaneComponent, int N)
	{
		__P_FS_PointToIndex_Local_Double_FunctionParams* ptr = (__P_FS_PointToIndex_Local_Double_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__P_FS_PointToIndex_Local_Double_NativeFunctionPtr, ptr);
		ptr->PlaneComponent = PlaneComponent?.NativePtr ?? IntPtr.Zero;
		ptr->N = N;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __P_FS_PointToIndex_Local_Double_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool P_FS_IsPointInTriangle_ZProjection_With_EPS(in FVector P, in FVector A, in FVector B, in FVector C, float EPS, ref float OutDistance, float Epsilon = 1E-06f)
	{
		__P_FS_IsPointInTriangle_ZProjection_With_EPS_FunctionParams* ptr = (__P_FS_IsPointInTriangle_ZProjection_With_EPS_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__P_FS_IsPointInTriangle_ZProjection_With_EPS_NativeFunctionPtr, ptr);
		ptr->P = P;
		ptr->A = A;
		ptr->B = B;
		ptr->C = C;
		ptr->EPS = EPS;
		ptr->OutDistance = OutDistance;
		ptr->Epsilon = Epsilon;
		UnrealReflectionUtils.CallUFunction(NativePtr, __P_FS_IsPointInTriangle_ZProjection_With_EPS_NativeFunctionPtr, ptr);
		OutDistance = ptr->OutDistance;
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe bool P_FS_IsPointInTriangle_ZProjection(in FVector P, in FVector A, in FVector B, in FVector C, ref float OutDistance, float Epsilon = 1E-06f)
	{
		__P_FS_IsPointInTriangle_ZProjection_FunctionParams* ptr = (__P_FS_IsPointInTriangle_ZProjection_FunctionParams*)(((long)stackalloc byte[75] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__P_FS_IsPointInTriangle_ZProjection_NativeFunctionPtr, ptr);
		ptr->P = P;
		ptr->A = A;
		ptr->B = B;
		ptr->C = C;
		ptr->OutDistance = OutDistance;
		ptr->Epsilon = Epsilon;
		UnrealReflectionUtils.CallUFunction(NativePtr, __P_FS_IsPointInTriangle_ZProjection_NativeFunctionPtr, ptr);
		OutDistance = ptr->OutDistance;
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe static bool P_FS_IsPlayerOutOfRayCastingRange2D(USceneComponent? PlaneComponent, float InRayCastingDetectDis, bool UseDetectOutofRange)
	{
		__P_FS_IsPlayerOutOfRayCastingRange2D_FunctionParams* ptr = (__P_FS_IsPlayerOutOfRayCastingRange2D_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__P_FS_IsPlayerOutOfRayCastingRange2D_NativeFunctionPtr, ptr);
		ptr->PlaneComponent = PlaneComponent?.NativePtr ?? IntPtr.Zero;
		ptr->InRayCastingDetectDis = InRayCastingDetectDis;
		ptr->UseDetectOutofRange = UseDetectOutofRange;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __P_FS_IsPlayerOutOfRayCastingRange2D_NativeFunctionPtr, ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void P_FS_InitializeArrays(USceneComponent? PlaneComponent, float RayCastingDetectDis, ref TArray<FVector>? Dir, ref TArray<FVector>? EndPos, ref TArray<float>? Dis, int ParticleCount)
	{
		__P_FS_InitializeArrays_FunctionParams* ptr = (__P_FS_InitializeArrays_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__P_FS_InitializeArrays_NativeFunctionPtr, ptr);
		ptr->PlaneComponent = PlaneComponent?.NativePtr ?? IntPtr.Zero;
		ptr->RayCastingDetectDis = RayCastingDetectDis;
		TArray<FVector>? obj = Dir;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Dir));
		}
		TArray<FVector>? obj2 = EndPos;
		if (obj2 != null)
		{
			obj2.MoveTo((nint)(&ptr->EndPos));
		}
		TArray<float>? obj3 = Dis;
		if (obj3 != null)
		{
			obj3.MoveTo((nint)(&ptr->Dis));
		}
		ptr->ParticleCount = ParticleCount;
		UnrealReflectionUtils.CallUFunction(NativePtr, __P_FS_InitializeArrays_NativeFunctionPtr, ptr);
		Dir?.MoveAssign((nint)(&ptr->Dir));
		EndPos?.MoveAssign((nint)(&ptr->EndPos));
		Dis?.MoveAssign((nint)(&ptr->Dis));
		UnrealReflectionUtils.DestroyStruct(__P_FS_InitializeArrays_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe bool P_FS_DetectPlayer_Two_With_EPS(USceneComponent? PlaneComponent, double Index, int ParticleCount, in TArray<float>? Dis, in TArray<FVector>? Dirs, float eps, ref float OutDistance)
	{
		__P_FS_DetectPlayer_Two_With_EPS_FunctionParams* ptr = (__P_FS_DetectPlayer_Two_With_EPS_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__P_FS_DetectPlayer_Two_With_EPS_NativeFunctionPtr, ptr);
		ptr->PlaneComponent = PlaneComponent?.NativePtr ?? IntPtr.Zero;
		ptr->Index = Index;
		ptr->ParticleCount = ParticleCount;
		TArray<float>? obj = Dis;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Dis));
		}
		TArray<FVector>? obj2 = Dirs;
		if (obj2 != null)
		{
			obj2.MoveTo((nint)(&ptr->Dirs));
		}
		ptr->eps = eps;
		ptr->OutDistance = OutDistance;
		UnrealReflectionUtils.CallUFunction(NativePtr, __P_FS_DetectPlayer_Two_With_EPS_NativeFunctionPtr, ptr);
		Dis?.MoveAssign((nint)(&ptr->Dis));
		Dirs?.MoveAssign((nint)(&ptr->Dirs));
		OutDistance = ptr->OutDistance;
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__P_FS_DetectPlayer_Two_With_EPS_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe bool P_FS_DetectPlayer_Two(USceneComponent? PlaneComponent, double Index, int ParticleCount, in TArray<float>? Dis, in TArray<FVector>? Dirs, ref float OutDistance)
	{
		__P_FS_DetectPlayer_Two_FunctionParams* ptr = (__P_FS_DetectPlayer_Two_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__P_FS_DetectPlayer_Two_NativeFunctionPtr, ptr);
		ptr->PlaneComponent = PlaneComponent?.NativePtr ?? IntPtr.Zero;
		ptr->Index = Index;
		ptr->ParticleCount = ParticleCount;
		TArray<float>? obj = Dis;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Dis));
		}
		TArray<FVector>? obj2 = Dirs;
		if (obj2 != null)
		{
			obj2.MoveTo((nint)(&ptr->Dirs));
		}
		ptr->OutDistance = OutDistance;
		UnrealReflectionUtils.CallUFunction(NativePtr, __P_FS_DetectPlayer_Two_NativeFunctionPtr, ptr);
		Dis?.MoveAssign((nint)(&ptr->Dis));
		Dirs?.MoveAssign((nint)(&ptr->Dirs));
		OutDistance = ptr->OutDistance;
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(__P_FS_DetectPlayer_Two_NativeFunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	public unsafe static FRotator P_FS_ComputeTilt_ByHeightH2(ref FVectorDouble LastFrameNormal, USceneComponent? PlaneComponent, float RayCastingDetectRange, double MaxDegreeAngle, float MinActiveRadius, float MaxActiveRadius, double FollowSpeedRate, double ReturnSpeedRate, bool bPlayerColliding, bool bLinear, ref bool OutDebugBlockReturn, float ReturnBlockVerticalLimit = 80f, float ReturnBlockSwitchThreshold = 80f)
	{
		__P_FS_ComputeTilt_ByHeightH2_FunctionParams* ptr = (__P_FS_ComputeTilt_ByHeightH2_FunctionParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__P_FS_ComputeTilt_ByHeightH2_NativeFunctionPtr, ptr);
		ptr->LastFrameNormal = LastFrameNormal;
		ptr->PlaneComponent = PlaneComponent?.NativePtr ?? IntPtr.Zero;
		ptr->RayCastingDetectRange = RayCastingDetectRange;
		ptr->MaxDegreeAngle = MaxDegreeAngle;
		ptr->MinActiveRadius = MinActiveRadius;
		ptr->MaxActiveRadius = MaxActiveRadius;
		ptr->FollowSpeedRate = FollowSpeedRate;
		ptr->ReturnSpeedRate = ReturnSpeedRate;
		ptr->bPlayerColliding = bPlayerColliding;
		ptr->bLinear = bLinear;
		ptr->OutDebugBlockReturn = OutDebugBlockReturn;
		ptr->ReturnBlockVerticalLimit = ReturnBlockVerticalLimit;
		ptr->ReturnBlockSwitchThreshold = ReturnBlockSwitchThreshold;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __P_FS_ComputeTilt_ByHeightH2_NativeFunctionPtr, ptr);
		LastFrameNormal = ptr->LastFrameNormal;
		OutDebugBlockReturn = ptr->OutDebugBlockReturn;
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe void P_FS_CheckFrontObstacle2_VertexBuffer(USceneComponent? PlaneComponent, float RayCastingDetectDis, UObject? WorldContextObject, ETraceTypeQuery TraceChannel, ref float OutDistance, ref TArray<FVector>? Dir, ref TArray<FVector>? EndPos, ref TArray<float>? Dis, bool debugLine, int CountIndex, int BatchSize, int ParticleCount, ref int OutNewCountIndex, in TArray<AActor>? ActorsToIgnore, bool doNotNeedRayCasting, bool isBeginPlayOrNot, in TArray<FVector>? SkipTraceBoxOrigins, in TArray<FVector>? SkipTraceBoxExtents, ref int OutAsyncReadBack)
	{
		__P_FS_CheckFrontObstacle2_VertexBuffer_FunctionParams* ptr = (__P_FS_CheckFrontObstacle2_VertexBuffer_FunctionParams*)(((long)stackalloc byte[183] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__P_FS_CheckFrontObstacle2_VertexBuffer_NativeFunctionPtr, ptr);
		ptr->PlaneComponent = PlaneComponent?.NativePtr ?? IntPtr.Zero;
		ptr->RayCastingDetectDis = RayCastingDetectDis;
		ptr->WorldContextObject = WorldContextObject?.NativePtr ?? IntPtr.Zero;
		ptr->TraceChannel = TraceChannel;
		ptr->OutDistance = OutDistance;
		TArray<FVector>? obj = Dir;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Dir));
		}
		TArray<FVector>? obj2 = EndPos;
		if (obj2 != null)
		{
			obj2.MoveTo((nint)(&ptr->EndPos));
		}
		TArray<float>? obj3 = Dis;
		if (obj3 != null)
		{
			obj3.MoveTo((nint)(&ptr->Dis));
		}
		ptr->debugLine = debugLine;
		ptr->CountIndex = CountIndex;
		ptr->BatchSize = BatchSize;
		ptr->ParticleCount = ParticleCount;
		ptr->OutNewCountIndex = OutNewCountIndex;
		TArray<AActor>? obj4 = ActorsToIgnore;
		if (obj4 != null)
		{
			obj4.MoveTo((nint)(&ptr->ActorsToIgnore));
		}
		ptr->doNotNeedRayCasting = doNotNeedRayCasting;
		ptr->isBeginPlayOrNot = isBeginPlayOrNot;
		TArray<FVector>? obj5 = SkipTraceBoxOrigins;
		if (obj5 != null)
		{
			obj5.MoveTo((nint)(&ptr->SkipTraceBoxOrigins));
		}
		TArray<FVector>? obj6 = SkipTraceBoxExtents;
		if (obj6 != null)
		{
			obj6.MoveTo((nint)(&ptr->SkipTraceBoxExtents));
		}
		ptr->OutAsyncReadBack = OutAsyncReadBack;
		UnrealReflectionUtils.CallUFunction(NativePtr, __P_FS_CheckFrontObstacle2_VertexBuffer_NativeFunctionPtr, ptr);
		OutDistance = ptr->OutDistance;
		Dir?.MoveAssign((nint)(&ptr->Dir));
		EndPos?.MoveAssign((nint)(&ptr->EndPos));
		Dis?.MoveAssign((nint)(&ptr->Dis));
		OutNewCountIndex = ptr->OutNewCountIndex;
		ActorsToIgnore?.MoveAssign((nint)(&ptr->ActorsToIgnore));
		SkipTraceBoxOrigins?.MoveAssign((nint)(&ptr->SkipTraceBoxOrigins));
		SkipTraceBoxExtents?.MoveAssign((nint)(&ptr->SkipTraceBoxExtents));
		OutAsyncReadBack = ptr->OutAsyncReadBack;
		UnrealReflectionUtils.DestroyStruct(__P_FS_CheckFrontObstacle2_VertexBuffer_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe static void P_FS_CheckFrontObstacle2_Shuffled(USceneComponent? PlaneComponent, float RayCastingDetectDis, UObject? WorldContextObject, ETraceTypeQuery TraceChannel, ref float OutDistance, ref TArray<FVector>? Dir, ref TArray<FVector>? EndPos, ref TArray<float>? Dis, ref TArray<FName>? ParamNames, UMaterialInstanceDynamic? MID, bool debugLine, int CountIndex, int BatchSize, int ParticleCount, ref int OutNewCountIndex, in TArray<AActor>? ActorsToIgnore, ref TArray<int>? ShuffleOrder, ref FRandomStream Rng, bool bReshuffleWhenWrap)
	{
		__P_FS_CheckFrontObstacle2_Shuffled_FunctionParams* ptr = (__P_FS_CheckFrontObstacle2_Shuffled_FunctionParams*)(((long)stackalloc byte[191] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__P_FS_CheckFrontObstacle2_Shuffled_NativeFunctionPtr, ptr);
		ptr->PlaneComponent = PlaneComponent?.NativePtr ?? IntPtr.Zero;
		ptr->RayCastingDetectDis = RayCastingDetectDis;
		ptr->WorldContextObject = WorldContextObject?.NativePtr ?? IntPtr.Zero;
		ptr->TraceChannel = TraceChannel;
		ptr->OutDistance = OutDistance;
		TArray<FVector>? obj = Dir;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Dir));
		}
		TArray<FVector>? obj2 = EndPos;
		if (obj2 != null)
		{
			obj2.MoveTo((nint)(&ptr->EndPos));
		}
		TArray<float>? obj3 = Dis;
		if (obj3 != null)
		{
			obj3.MoveTo((nint)(&ptr->Dis));
		}
		TArray<FName>? obj4 = ParamNames;
		if (obj4 != null)
		{
			obj4.MoveTo((nint)(&ptr->ParamNames));
		}
		ptr->MID = MID?.NativePtr ?? IntPtr.Zero;
		ptr->debugLine = debugLine;
		ptr->CountIndex = CountIndex;
		ptr->BatchSize = BatchSize;
		ptr->ParticleCount = ParticleCount;
		ptr->OutNewCountIndex = OutNewCountIndex;
		TArray<AActor>? obj5 = ActorsToIgnore;
		if (obj5 != null)
		{
			obj5.MoveTo((nint)(&ptr->ActorsToIgnore));
		}
		TArray<int>? obj6 = ShuffleOrder;
		if (obj6 != null)
		{
			obj6.MoveTo((nint)(&ptr->ShuffleOrder));
		}
		ptr->Rng = Rng;
		ptr->bReshuffleWhenWrap = bReshuffleWhenWrap;
		UnrealReflectionUtils.CallUFunction(_ClassDefaultObjectPtr, __P_FS_CheckFrontObstacle2_Shuffled_NativeFunctionPtr, ptr);
		OutDistance = ptr->OutDistance;
		Dir?.MoveAssign((nint)(&ptr->Dir));
		EndPos?.MoveAssign((nint)(&ptr->EndPos));
		Dis?.MoveAssign((nint)(&ptr->Dis));
		ParamNames?.MoveAssign((nint)(&ptr->ParamNames));
		OutNewCountIndex = ptr->OutNewCountIndex;
		ActorsToIgnore?.MoveAssign((nint)(&ptr->ActorsToIgnore));
		ShuffleOrder?.MoveAssign((nint)(&ptr->ShuffleOrder));
		Rng = ptr->Rng;
		UnrealReflectionUtils.DestroyStruct(__P_FS_CheckFrontObstacle2_Shuffled_NativeFunctionPtr, ptr);
	}

	[SkipLocalsInit]
	public unsafe void P_FS_CheckFrontObstacle2(USceneComponent? PlaneComponent, float RayCastingDetectDis, UObject? WorldContextObject, ETraceTypeQuery TraceChannel, ref float OutDistance, ref TArray<FVector>? Dir, ref TArray<FVector>? EndPos, ref TArray<float>? Dis, ref TArray<FName>? ParamNames, UMaterialInstanceDynamic? MID, bool debugLine, int CountIndex, int BatchSize, int ParticleCount, ref int OutNewCountIndex, in TArray<AActor>? ActorsToIgnore)
	{
		__P_FS_CheckFrontObstacle2_FunctionParams* ptr = (__P_FS_CheckFrontObstacle2_FunctionParams*)(((long)stackalloc byte[159] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(__P_FS_CheckFrontObstacle2_NativeFunctionPtr, ptr);
		ptr->PlaneComponent = PlaneComponent?.NativePtr ?? IntPtr.Zero;
		ptr->RayCastingDetectDis = RayCastingDetectDis;
		ptr->WorldContextObject = WorldContextObject?.NativePtr ?? IntPtr.Zero;
		ptr->TraceChannel = TraceChannel;
		ptr->OutDistance = OutDistance;
		TArray<FVector>? obj = Dir;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Dir));
		}
		TArray<FVector>? obj2 = EndPos;
		if (obj2 != null)
		{
			obj2.MoveTo((nint)(&ptr->EndPos));
		}
		TArray<float>? obj3 = Dis;
		if (obj3 != null)
		{
			obj3.MoveTo((nint)(&ptr->Dis));
		}
		TArray<FName>? obj4 = ParamNames;
		if (obj4 != null)
		{
			obj4.MoveTo((nint)(&ptr->ParamNames));
		}
		ptr->MID = MID?.NativePtr ?? IntPtr.Zero;
		ptr->debugLine = debugLine;
		ptr->CountIndex = CountIndex;
		ptr->BatchSize = BatchSize;
		ptr->ParticleCount = ParticleCount;
		ptr->OutNewCountIndex = OutNewCountIndex;
		TArray<AActor>? obj5 = ActorsToIgnore;
		if (obj5 != null)
		{
			obj5.MoveTo((nint)(&ptr->ActorsToIgnore));
		}
		UnrealReflectionUtils.CallUFunction(NativePtr, __P_FS_CheckFrontObstacle2_NativeFunctionPtr, ptr);
		OutDistance = ptr->OutDistance;
		Dir?.MoveAssign((nint)(&ptr->Dir));
		EndPos?.MoveAssign((nint)(&ptr->EndPos));
		Dis?.MoveAssign((nint)(&ptr->Dis));
		ParamNames?.MoveAssign((nint)(&ptr->ParamNames));
		OutNewCountIndex = ptr->OutNewCountIndex;
		ActorsToIgnore?.MoveAssign((nint)(&ptr->ActorsToIgnore));
		UnrealReflectionUtils.DestroyStruct(__P_FS_CheckFrontObstacle2_NativeFunctionPtr, ptr);
	}

	static AFSRayCastingActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroRenderingRuntimeBPPlugin.FSRayCastingActor");
	}

	protected AFSRayCastingActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
