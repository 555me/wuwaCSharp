using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Render.RuntimeBP.PCG.Physics_Actor;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.SwingInteraction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/SwingInteraction/BP_QiuQian.BP_QiuQian_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_QiuQian_C : BP_PhysicsActor_C, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 5)]
	protected ref struct __SetDMIOffsetEnable_FunctionParams
	{
		[FieldOffset(0)]
		public bool OffsetEnable;
	}

	[StructLayout(LayoutKind.Explicit, Size = 116)]
	protected ref struct __solve_FunctionParams
	{
		[FieldOffset(0)]
		public bool isPinned;

		[FieldOffset(4)]
		public FVector pos;

		[FieldOffset(16)]
		public FVector linkPos;

		[FieldOffset(28)]
		public float targetLen;

		[FieldOffset(32)]
		public FVector emitterOriginPos;

		[FieldOffset(44)]
		public FVector pos_new;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public new const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/SwingInteraction/BP_QiuQian.BP_QiuQian_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SM_SwingSingleRopeR;

	internal static int __PropertyOffset_SM_SwingSingleRopeL;

	internal static int __PropertyOffset_SM_SwingTop;

	internal static int __PropertyOffset_StaticMesh_0;

	internal static int __PropertyOffset_NameList;

	private TArray<FName>? _NameList;

	internal static int __PropertyOffset_debugDraw;

	internal static int __PropertyOffset_bUseConstantDt;

	internal static int __PropertyOffset_ConstantDt;

	internal static int __PropertyOffset_StartOffset;

	internal static int __PropertyOffset_particleCount;

	internal static int __PropertyOffset_linkDis;

	internal static int __PropertyOffset_accel_ext;

	internal static int __PropertyOffset_collisionR;

	internal static int __PropertyOffset_volDamping;

	internal static int __PropertyOffset_startPos;

	internal static int __PropertyOffset_endPos;

	internal static int __PropertyOffset_leftPos;

	internal static int __PropertyOffset_rightPos;

	internal static int __PropertyOffset_leftNorm;

	internal static int __PropertyOffset_rightNorm;

	internal static int __PropertyOffset_pushStrength;

	internal static int __PropertyOffset_endParticleMassScale;

	internal static int __PropertyOffset_debugDrawDuration;

	internal static int __PropertyOffset_IsEnable;

	internal static int __PropertyOffset_IsPC;

	internal static int __PropertyOffset_DMI_RopeL;

	internal static int __PropertyOffset_DMI_RopeR;

	internal static int __PropertyOffset_MaxDistance;

	internal static int __PropertyOffset_IsWarm;

	internal static int __PropertyOffset_WarmTime;

	private static nint __InitializeParticleArr_NativeFunctionPtr;

	private static nint __SetDMIOffsetEnable_NativeFunctionPtr;

	private static nint __UpdateaDMI_NativeFunctionPtr;

	private static nint __InitializeDMI_NativeFunctionPtr;

	private static nint __solve_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __place_plank_event_NativeFunctionPtr;

	private static nint __OnLogicEnable_NativeFunctionPtr;

	private static nint __OnLogicDisable_NativeFunctionPtr;

	public unsafe UStaticMeshComponent? SM_SwingSingleRopeR
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_SwingSingleRopeR));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_SwingSingleRopeR), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_SwingSingleRopeL
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_SwingSingleRopeL));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_SwingSingleRopeL), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? SM_SwingTop
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_SwingTop));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_SM_SwingTop), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UStaticMeshComponent? StaticMesh_0
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh_0));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_StaticMesh_0), (IUnrealUObject)(object)value);
		}
	}

	public TArray<FName> NameList
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _NameList ?? (_NameList = new TArray<FName>(((UnrealObject)this).NativePtr + __PropertyOffset_NameList, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FName>(NameList, value);
		}
	}

	public unsafe bool debugDraw
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_debugDraw);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_debugDraw) = value;
		}
	}

	public unsafe bool bUseConstantDt
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUseConstantDt);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bUseConstantDt) = value;
		}
	}

	public unsafe float ConstantDt
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConstantDt);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConstantDt) = value;
		}
	}

	public unsafe FVector StartOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StartOffset), value);
		}
	}

	public unsafe int particleCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_particleCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_particleCount) = value;
		}
	}

	public unsafe float linkDis
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_linkDis);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_linkDis) = value;
		}
	}

	public unsafe FVector accel_ext
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_accel_ext));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_accel_ext), value);
		}
	}

	public unsafe float collisionR
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_collisionR);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_collisionR) = value;
		}
	}

	public unsafe float volDamping
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_volDamping);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_volDamping) = value;
		}
	}

	public unsafe FVector startPos
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_startPos));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_startPos), value);
		}
	}

	public unsafe FVector endPos
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_endPos));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_endPos), value);
		}
	}

	public unsafe FVector leftPos
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_leftPos));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_leftPos), value);
		}
	}

	public unsafe FVector rightPos
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_rightPos));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_rightPos), value);
		}
	}

	public unsafe FVector leftNorm
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_leftNorm));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_leftNorm), value);
		}
	}

	public unsafe FVector rightNorm
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_rightNorm));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_rightNorm), value);
		}
	}

	public unsafe float pushStrength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_pushStrength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_pushStrength) = value;
		}
	}

	public unsafe float endParticleMassScale
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_endParticleMassScale);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_endParticleMassScale) = value;
		}
	}

	public unsafe float debugDrawDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_debugDrawDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_debugDrawDuration) = value;
		}
	}

	public unsafe bool IsEnable
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEnable);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsEnable) = value;
		}
	}

	public unsafe bool IsPC
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPC);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsPC) = value;
		}
	}

	public unsafe UMaterialInstanceDynamic? DMI_RopeL
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_RopeL));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_RopeL), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UMaterialInstanceDynamic? DMI_RopeR
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInstanceDynamic>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_RopeR));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_DMI_RopeR), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float MaxDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_MaxDistance) = value;
		}
	}

	public unsafe bool IsWarm
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsWarm);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsWarm) = value;
		}
	}

	public unsafe float WarmTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WarmTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_WarmTime) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/SwingInteraction/BP_QiuQian.BP_QiuQian_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_QiuQian_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_QiuQian_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void InitializeParticleArr()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InitializeParticleArr_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetDMIOffsetEnable(bool OffsetEnable)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetDMIOffsetEnable_FunctionParams* ptr = (__SetDMIOffsetEnable_FunctionParams*)(((long)stackalloc byte[20] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetDMIOffsetEnable_NativeFunctionPtr), (void*)ptr, 1);
		ptr->OffsetEnable = OffsetEnable;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetDMIOffsetEnable_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateaDMI()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateaDMI_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void InitializeDMI()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InitializeDMI_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void solve(bool isPinned, FVector pos, FVector linkPos, float targetLen, FVector emitterOriginPos, ref FVector pos_new)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		__solve_FunctionParams* ptr = (__solve_FunctionParams*)(((long)stackalloc byte[131] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__solve_NativeFunctionPtr), (void*)ptr, 1);
		ptr->isPinned = isPinned;
		Unsafe.Write(&ptr->pos, pos);
		Unsafe.Write(&ptr->linkPos, linkPos);
		ptr->targetLen = targetLen;
		Unsafe.Write(&ptr->emitterOriginPos, emitterOriginPos);
		Unsafe.Write(&ptr->pos_new, pos_new);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __solve_NativeFunctionPtr, (void*)ptr);
		pos_new = ptr->pos_new;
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
	public unsafe virtual void place_plank_event()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __place_plank_event_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void OnLogicEnable()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnLogicEnable_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe override void OnLogicEnable_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnLogicEnable_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void OnLogicDisable()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnLogicDisable_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe override void OnLogicDisable_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnLogicDisable_NativeFunctionPtr, (void*)null);
	}

	protected BP_QiuQian_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
