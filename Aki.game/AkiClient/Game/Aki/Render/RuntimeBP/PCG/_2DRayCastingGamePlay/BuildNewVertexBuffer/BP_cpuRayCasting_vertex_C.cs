using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.Effect;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.PCG._2DRayCastingGamePlay.BuildNewVertexBuffer;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/PCG/2DRayCastingGamePlay/BuildNewVertexBuffer/BP_cpuRayCasting_vertex.BP_cpuRayCasting_vertex_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_cpuRayCasting_vertex_C : AHexagonConsumer, IUnrealUObject, IUnrealObject, IBPI_EffectInterface_C, IUnrealBlueprintInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int Handle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1536)]
	protected ref struct __Rotate_Plane_by_Player_FunctionParams
	{
		[FieldOffset(0)]
		public bool OnPlaneOrNot;

		[FieldOffset(1)]
		public bool StopPlaneReturn;
	}

	[StructLayout(LayoutKind.Explicit, Size = 232)]
	protected ref struct __DebugMovement_FunctionParams
	{
		[FieldOffset(0)]
		public float dt;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetHandle_FunctionParams
	{
		[FieldOffset(0)]
		public int Handle;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/PCG/2DRayCastingGamePlay/BuildNewVertexBuffer/BP_cpuRayCasting_vertex.BP_cpuRayCasting_vertex_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Plane1;

	internal static int __PropertyOffset_Box_Collision;

	internal static int __PropertyOffset_EndPos;

	private TArray<FVector>? _EndPos;

	internal static int __PropertyOffset_RayCastingDetectDis;

	internal static int __PropertyOffset_CountIndex;

	internal static int __PropertyOffset_Vertices;

	private TArray<FVector>? _Vertices;

	internal static int __PropertyOffset_triangles;

	private TArray<int>? _triangles;

	internal static int __PropertyOffset_EffectNormal;

	private FSoftObjectPath? _EffectNormal;

	internal static int __PropertyOffset_stopMeshing;

	internal static int __PropertyOffset_RayStartoRatation;

	internal static int __PropertyOffset_BatchSize;

	internal static int __PropertyOffset_PlayerColOnOrNot;

	internal static int __PropertyOffset_drawdebug;

	internal static int __PropertyOffset_motionOn;

	internal static int __PropertyOffset_C;

	internal static int __PropertyOffset_R;

	internal static int __PropertyOffset_dA;

	internal static int __PropertyOffset_A;

	internal static int __PropertyOffset_debugangle;

	internal static int __PropertyOffset_debugdir;

	internal static int __PropertyOffset_BoundingBoxSize;

	internal static int __PropertyOffset_IgnoreActors;

	private TArray<AActor>? _IgnoreActors;

	internal static int __PropertyOffset_Max_Degree_Angle;

	internal static int __PropertyOffset_Return_Speed_Degrees_Second;

	internal static int __PropertyOffset_Follow_Speed_Degrees_Second;

	internal static int __PropertyOffset_Min_Active_Radius;

	internal static int __PropertyOffset_Max_Active_Radius;

	internal static int __PropertyOffset_Enable跷跷板;

	internal static int __PropertyOffset_RayCastingDetectMax;

	internal static int __PropertyOffset_startWorldPos;

	internal static int __PropertyOffset_DebugMove;

	internal static int __PropertyOffset_bEditorT;

	internal static int __PropertyOffset_bdebugTransform;

	internal static int __PropertyOffset_cap;

	internal static int __PropertyOffset_final;

	internal static int __PropertyOffset_DMat_add;

	internal static int __PropertyOffset_DMat_preview;

	internal static int __PropertyOffset_DMat_preview_ice;

	internal static int __PropertyOffset_DoNotNeedRayCasting;

	internal static int __PropertyOffset_RTSize;

	internal static int __PropertyOffset_是不是冰封状态_;

	internal static int __PropertyOffset_锁定碰撞体模式_跷跷板直接关闭_;

	internal static int __PropertyOffset_多个光片模式_玩家离开立刻停止跷跷板_;

	internal static int __PropertyOffset_startTransform;

	internal static int __PropertyOffset_LastFrameRayCastingDis;

	internal static int __PropertyOffset_LastFrame_是不是冰封状态_;

	internal static int __PropertyOffset_actorBox;

	internal static int __PropertyOffset_SkipTraceBoxOrigins;

	private TArray<FVector>? _SkipTraceBoxOrigins;

	internal static int __PropertyOffset_SkipTraceBoxExtent;

	private TArray<FVector>? _SkipTraceBoxExtent;

	private static nint __GetHandle_NativeFunctionPtr;

	private static nint __boxcollisionConst_NativeFunctionPtr;

	private static nint __Rotate_Plane_by_Player_NativeFunctionPtr;

	private static nint __DebugMovement_NativeFunctionPtr;

	private static nint __Init_All_NativeFunctionPtr;

	private static nint __Init_Triangles_NativeFunctionPtr;

	private static nint __initRay_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __CustomEvent_0_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __CustomEvent1_NativeFunctionPtr;

	private static nint __test_NativeFunctionPtr;

	private static nint __SeveralLightPlane_NativeFunctionPtr;

	private static nint __RemoveHandle_NativeFunctionPtr;

	private static nint __SaveBoxToBp_NativeFunctionPtr;

	private static nint __SetHandle_NativeFunctionPtr;

	private static nint __SaveBoxArrToDA_NativeFunctionPtr;

	public unsafe UStaticMeshComponent? Plane1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Plane1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Plane1), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UBoxComponent? Box_Collision
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBoxComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Box_Collision));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Box_Collision), (IUnrealUObject)(object)value);
		}
	}

	public TArray<FVector> EndPos
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _EndPos ?? (_EndPos = new TArray<FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_EndPos, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector>(EndPos, value);
		}
	}

	public unsafe float RayCastingDetectDis
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RayCastingDetectDis);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RayCastingDetectDis) = value;
		}
	}

	public unsafe int CountIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CountIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_CountIndex) = value;
		}
	}

	public TArray<FVector> Vertices
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _Vertices ?? (_Vertices = new TArray<FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_Vertices, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector>(Vertices, value);
		}
	}

	public TArray<int> triangles
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _triangles ?? (_triangles = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_triangles, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(triangles, value);
		}
	}

	public FSoftObjectPath EffectNormal
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FSoftObjectPath obj = _EffectNormal;
			if (obj == null)
			{
				FSoftObjectPath val = new FSoftObjectPath(((UnrealObject)this).NativePtr + __PropertyOffset_EffectNormal, (UnrealObject)(object)this);
				FSoftObjectPath val2 = val;
				_EffectNormal = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_EffectNormal, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe bool stopMeshing
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_stopMeshing);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_stopMeshing) = value;
		}
	}

	public unsafe FRotator RayStartoRatation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RayStartoRatation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_RayStartoRatation), value);
		}
	}

	public unsafe int BatchSize
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BatchSize);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BatchSize) = value;
		}
	}

	public unsafe bool PlayerColOnOrNot
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerColOnOrNot);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_PlayerColOnOrNot) = value;
		}
	}

	public unsafe bool drawdebug
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_drawdebug);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_drawdebug) = value;
		}
	}

	public unsafe bool motionOn
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_motionOn);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_motionOn) = value;
		}
	}

	public unsafe FVector C
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_C));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_C), value);
		}
	}

	public unsafe float R
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_R);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_R) = value;
		}
	}

	public unsafe float dA
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_dA);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_dA) = value;
		}
	}

	public unsafe float A
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_A);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_A) = value;
		}
	}

	public unsafe float debugangle
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_debugangle);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_debugangle) = value;
		}
	}

	public unsafe int debugdir
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_debugdir);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_debugdir) = value;
		}
	}

	public unsafe float BoundingBoxSize
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoundingBoxSize);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BoundingBoxSize) = value;
		}
	}

	public TArray<AActor> IgnoreActors
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _IgnoreActors ?? (_IgnoreActors = new TArray<AActor>(((UnrealObject)this).NativePtr + __PropertyOffset_IgnoreActors, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<AActor>(IgnoreActors, value);
		}
	}

	public unsafe double Max_Degree_Angle
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Max_Degree_Angle);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Max_Degree_Angle) = value;
		}
	}

	public unsafe double Return_Speed_Degrees_Second
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Return_Speed_Degrees_Second);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Return_Speed_Degrees_Second) = value;
		}
	}

	public unsafe double Follow_Speed_Degrees_Second
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Follow_Speed_Degrees_Second);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Follow_Speed_Degrees_Second) = value;
		}
	}

	public unsafe double Min_Active_Radius
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Min_Active_Radius);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Min_Active_Radius) = value;
		}
	}

	public unsafe double Max_Active_Radius
	{
		get
		{
			return *(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Max_Active_Radius);
		}
		set
		{
			*(double*)(((UnrealObject)this).NativePtr + __PropertyOffset_Max_Active_Radius) = value;
		}
	}

	public unsafe bool Enable跷跷板
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enable跷跷板);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Enable跷跷板) = value;
		}
	}

	public unsafe float RayCastingDetectMax
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RayCastingDetectMax);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RayCastingDetectMax) = value;
		}
	}

	public unsafe FVector startWorldPos
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_startWorldPos));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_startWorldPos), value);
		}
	}

	public unsafe bool DebugMove
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugMove);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugMove) = value;
		}
	}

	public unsafe bool bEditorT
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEditorT);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEditorT) = value;
		}
	}

	public unsafe bool bdebugTransform
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bdebugTransform);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bdebugTransform) = value;
		}
	}

	public unsafe UTextureRenderTarget2D? cap
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_cap));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_cap), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UTextureRenderTarget2D? final
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextureRenderTarget2D>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_final));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_final), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? DMat_add
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMat_add));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMat_add), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? DMat_preview
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMat_preview));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMat_preview), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? DMat_preview_ice
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMat_preview_ice));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMat_preview_ice), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool DoNotNeedRayCasting
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DoNotNeedRayCasting);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DoNotNeedRayCasting) = value;
		}
	}

	public unsafe int RTSize
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RTSize);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_RTSize) = value;
		}
	}

	public unsafe bool 是不是冰封状态_
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是不是冰封状态_);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是不是冰封状态_) = value;
		}
	}

	public unsafe bool 锁定碰撞体模式_跷跷板直接关闭_
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁定碰撞体模式_跷跷板直接关闭_);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_锁定碰撞体模式_跷跷板直接关闭_) = value;
		}
	}

	public unsafe bool 多个光片模式_玩家离开立刻停止跷跷板_
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_多个光片模式_玩家离开立刻停止跷跷板_);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_多个光片模式_玩家离开立刻停止跷跷板_) = value;
		}
	}

	public unsafe FTransform startTransform
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_startTransform));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_startTransform), value);
		}
	}

	public unsafe float LastFrameRayCastingDis
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastFrameRayCastingDis);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastFrameRayCastingDis) = value;
		}
	}

	public unsafe bool LastFrame_是不是冰封状态_
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastFrame_是不是冰封状态_);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastFrame_是不是冰封状态_) = value;
		}
	}

	public unsafe AStaticMeshActor? actorBox
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AStaticMeshActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_actorBox));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_actorBox), (IUnrealUObject)(object)value);
		}
	}

	public TArray<FVector> SkipTraceBoxOrigins
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkipTraceBoxOrigins ?? (_SkipTraceBoxOrigins = new TArray<FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_SkipTraceBoxOrigins, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector>(SkipTraceBoxOrigins, value);
		}
	}

	public TArray<FVector> SkipTraceBoxExtent
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkipTraceBoxExtent ?? (_SkipTraceBoxExtent = new TArray<FVector>(((UnrealObject)this).NativePtr + __PropertyOffset_SkipTraceBoxExtent, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FVector>(SkipTraceBoxExtent, value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/PCG/2DRayCastingGamePlay/BuildNewVertexBuffer/BP_cpuRayCasting_vertex.BP_cpuRayCasting_vertex_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_cpuRayCasting_vertex_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_cpuRayCasting_vertex_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void GetHandle(ref int Handle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetHandle_FunctionParams* ptr = (__GetHandle_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetHandle_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Handle = Handle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetHandle_NativeFunctionPtr, (void*)ptr);
		Handle = ptr->Handle;
	}

	[SkipLocalsInit]
	public unsafe virtual void boxcollisionConst()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __boxcollisionConst_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Rotate_Plane_by_Player(bool OnPlaneOrNot, bool StopPlaneReturn)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__Rotate_Plane_by_Player_FunctionParams* ptr = (__Rotate_Plane_by_Player_FunctionParams*)(((long)stackalloc byte[1551] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Rotate_Plane_by_Player_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OnPlaneOrNot = OnPlaneOrNot;
		ptr->StopPlaneReturn = StopPlaneReturn;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Rotate_Plane_by_Player_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void DebugMovement(float dt)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__DebugMovement_FunctionParams* ptr = (__DebugMovement_FunctionParams*)(((long)stackalloc byte[247] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__DebugMovement_NativeFunctionPtr), (void*)ptr, 1);
		ptr->dt = dt;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DebugMovement_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Init_All()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Init_All_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Init_Triangles()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Init_Triangles_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void initRay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __initRay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void UserConstructionScript()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void UserConstructionScript_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __UserConstructionScript_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CustomEvent_0()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CustomEvent_0_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void EditorTick()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveTick_FunctionParams* ptr = (__ReceiveTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CustomEvent1()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CustomEvent1_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void test()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __test_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SeveralLightPlane()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SeveralLightPlane_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void RemoveHandle()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RemoveHandle_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SaveBoxToBp()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SaveBoxToBp_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetHandle(int Handle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetHandle_FunctionParams* ptr = (__SetHandle_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetHandle_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Handle = Handle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetHandle_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SaveBoxArrToDA()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SaveBoxArrToDA_NativeFunctionPtr, (void*)null);
	}

	protected BP_cpuRayCasting_vertex_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
