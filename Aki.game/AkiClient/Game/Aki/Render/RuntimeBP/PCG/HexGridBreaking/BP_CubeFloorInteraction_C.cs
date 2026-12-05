using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.PCG.HexGridBreaking;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/PCG/HexGridBreaking/BP_CubeFloorInteraction.BP_CubeFloorInteraction_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_CubeFloorInteraction_C : AKuroBPEditorTickActor, IUnrealUObject, IUnrealObject, IBulletHitActorInterface, IUnrealNativeInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __OnBulletHit_FunctionParams
	{
		[FieldOffset(0)]
		public int BulletEntityId;

		[FieldOffset(8)]
		public FVectorDouble HitPoint;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __EditorTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	internal static int __InterfaceOffset_IBulletHitActorInterface;

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/PCG/HexGridBreaking/BP_CubeFloorInteraction.BP_CubeFloorInteraction_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SM_Hub_Pro_101AL_FX;

	internal static int __PropertyOffset_DefaultSceneRoot;

	internal static int __PropertyOffset_AtackTime;

	internal static int __PropertyOffset_In_Delta_Time;

	internal static int __PropertyOffset_OriginPosition;

	internal static int __PropertyOffset_Start;

	internal static int __PropertyOffset_NewVar_0;

	internal static int __PropertyOffset_Frame;

	internal static int __PropertyOffset_LastPosition;

	internal static int __PropertyOffset_Tick;

	internal static int __PropertyOffset_Runtime;

	internal static int __PropertyOffset_Delay;

	internal static int __PropertyOffset_MaxDistanceLimit;

	internal static int __PropertyOffset_Count;

	internal static int __PropertyOffset_AttackPosition;

	private TMap<int, FVector2D>? _AttackPosition;

	internal static int __PropertyOffset_FinishTime;

	internal static int __PropertyOffset_普通子弹;

	internal static int __PropertyOffset_冲击波速度;

	internal static int __PropertyOffset_终结子弹;

	internal static int __PropertyOffset_终结效果速度;

	internal static int __PropertyOffset_终结技延迟;

	internal static int __PropertyOffset_ShockTime;

	internal static int __PropertyOffset_冲击波子弹;

	internal static int __PropertyOffset_FinishDitherTime;

	internal static int __PropertyOffset_DebugString;

	internal static int __PropertyOffset_FinishTimeCurve;

	private FKuroCurveFloat? _FinishTimeCurve;

	internal static int __PropertyOffset_终结效果消散速度;

	internal static int __PropertyOffset_终结消散延迟;

	internal static int __PropertyOffset_FinishDissiveCurve;

	private FKuroCurveFloat? _FinishDissiveCurve;

	internal static int __PropertyOffset_test;

	private static nint __Shock_NativeFunctionPtr;

	private static nint __Finish_NativeFunctionPtr;

	private static nint __Pound_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __OnBulletHit_NativeFunctionPtr;

	private static nint __EditorTick_NativeFunctionPtr;

	private static nint __Debug_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	public unsafe UStaticMeshComponent? SM_Hub_Pro_101AL_FX
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Hub_Pro_101AL_FX));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_Hub_Pro_101AL_FX), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USceneComponent? DefaultSceneRoot
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DefaultSceneRoot), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float AtackTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AtackTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_AtackTime) = value;
		}
	}

	public unsafe float In_Delta_Time
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_In_Delta_Time);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_In_Delta_Time) = value;
		}
	}

	public unsafe FVector OriginPosition
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OriginPosition));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OriginPosition), value);
		}
	}

	public unsafe bool Start
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Start);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Start) = value;
		}
	}

	public unsafe float NewVar_0
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NewVar_0);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_NewVar_0) = value;
		}
	}

	public unsafe int Frame
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Frame);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Frame) = value;
		}
	}

	public unsafe FVector LastPosition
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastPosition));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LastPosition), value);
		}
	}

	public unsafe bool Tick
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tick);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Tick) = value;
		}
	}

	public unsafe bool Runtime
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Runtime);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_Runtime) = value;
		}
	}

	public unsafe float Delay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Delay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Delay) = value;
		}
	}

	public unsafe float MaxDistanceLimit
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxDistanceLimit);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxDistanceLimit) = value;
		}
	}

	public unsafe int Count
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Count);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Count) = value;
		}
	}

	public TMap<int, FVector2D> AttackPosition
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _AttackPosition ?? (_AttackPosition = new TMap<int, FVector2D>(((UnrealObject)this).NativePtr + __PropertyOffset_AttackPosition, (UnrealObject)(object)this));
		}
		set
		{
			TMapExtensions.CopyAssign<int, FVector2D>(AttackPosition, value);
		}
	}

	public unsafe float FinishTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FinishTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FinishTime) = value;
		}
	}

	public unsafe string 普通子弹
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_普通子弹));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_普通子弹), value);
		}
	}

	public unsafe float 冲击波速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲击波速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲击波速度) = value;
		}
	}

	public unsafe string 终结子弹
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_终结子弹));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_终结子弹), value);
		}
	}

	public unsafe float 终结效果速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_终结效果速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_终结效果速度) = value;
		}
	}

	public unsafe float 终结技延迟
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_终结技延迟);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_终结技延迟) = value;
		}
	}

	public unsafe float ShockTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShockTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ShockTime) = value;
		}
	}

	public unsafe string 冲击波子弹
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲击波子弹));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_冲击波子弹), value);
		}
	}

	public unsafe float FinishDitherTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FinishDitherTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FinishDitherTime) = value;
		}
	}

	public unsafe string DebugString
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugString));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_DebugString), value);
		}
	}

	public FKuroCurveFloat FinishTimeCurve
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _FinishTimeCurve;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_FinishTimeCurve, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_FinishTimeCurve = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_FinishTimeCurve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float 终结效果消散速度
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_终结效果消散速度);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_终结效果消散速度) = value;
		}
	}

	public unsafe float 终结消散延迟
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_终结消散延迟);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_终结消散延迟) = value;
		}
	}

	public FKuroCurveFloat FinishDissiveCurve
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Expected Obj, but got Unknown
			//IL_002b: Expected Obj, but got Unknown
			((UnrealObject)this).FastCheckIsValid();
			FKuroCurveFloat obj = _FinishDissiveCurve;
			if (obj == null)
			{
				FKuroCurveFloat val = new FKuroCurveFloat(((UnrealObject)this).NativePtr + __PropertyOffset_FinishDissiveCurve, (UnrealObject)(object)this);
				FKuroCurveFloat val2 = val;
				_FinishDissiveCurve = val;
				obj = val2;
			}
			return obj;
		}
		set
		{
			//IL_0000: Unknown result type (might be due to invalid IL or missing references)
			UnrealReflectionUtils.CopyNativeStruct(FKuroCurveFloat.StaticStruct(), ((UnrealObject)this).NativePtr + __PropertyOffset_FinishDissiveCurve, ((UnrealObject)value).NativePtr, 1, false);
		}
	}

	public unsafe float test
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_test);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_test) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/PCG/HexGridBreaking/BP_CubeFloorInteraction.BP_CubeFloorInteraction_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	int IBulletHitActorInterface.InterfaceOffset()
	{
		return __InterfaceOffset_IBulletHitActorInterface;
	}

	public BP_CubeFloorInteraction_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_CubeFloorInteraction_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void Shock()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Shock_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Finish()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Finish_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Pound()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Pound_NativeFunctionPtr, (void*)null);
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
	public unsafe virtual void OnBulletHit(int BulletEntityId, in FVectorDouble HitPoint)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		__OnBulletHit_FunctionParams* ptr = (__OnBulletHit_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnBulletHit_NativeFunctionPtr), (void*)ptr, 1);
		ptr->BulletEntityId = BulletEntityId;
		Unsafe.Write(&ptr->HitPoint, HitPoint);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnBulletHit_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnBulletHit_Implementation(int BulletEntityId, in FVectorDouble HitPoint)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		__OnBulletHit_FunctionParams* ptr = (__OnBulletHit_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__OnBulletHit_NativeFunctionPtr), (void*)ptr, 1);
		ptr->BulletEntityId = BulletEntityId;
		Unsafe.Write(&ptr->HitPoint, HitPoint);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnBulletHit_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void EditorTick(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void EditorTick_Implementation(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__EditorTick_FunctionParams* ptr = (__EditorTick_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__EditorTick_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __EditorTick_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void Debug()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Debug_NativeFunctionPtr, (void*)null);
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

	protected BP_CubeFloorInteraction_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
