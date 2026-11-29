using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.Role.Common.Data.Enum;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Role.Common;

[UnrealObjectPath("/Game/Aki/Character/Role/Common/ABP_PerformanceRole.ABP_PerformanceRole_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_PerformanceRole_C : UAnimInstance, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __TriggerElementEnd_FunctionParams
	{
		[FieldOffset(0)]
		public bool bTrigger;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetInstantAttributeBlend_FunctionParams
	{
		[FieldOffset(0)]
		public bool bInstant;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __Set_Current_State_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EPerformanceRoleState> state;
	}

	[StructLayout(LayoutKind.Explicit, Size = 6)]
	protected ref struct __Is_Same_State_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EPerformanceRoleState> NewState;

		[FieldOffset(1)]
		public TEnumAsByte<EPerformanceRoleState> StateInternal;

		[FieldOffset(2)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetIsLooping_FunctionParams
	{
		[FieldOffset(0)]
		public bool isLooping;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __DebugLine_FunctionParams
	{
		[FieldOffset(0)]
		public FVector LineStart;

		[FieldOffset(12)]
		public FVector LineEnd;

		[FieldOffset(24)]
		public FLinearColor LineColor;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetPerformDelay_FunctionParams
	{
		[FieldOffset(0)]
		public float PerformTime;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SyncAnimInstance_FunctionParams
	{
		[FieldOffset(0)]
		public nint SourceAnimInstance;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __GetHeadApha_FunctionParams
	{
		[FieldOffset(0)]
		public float __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 14)]
	protected ref struct __SetState_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EPerformanceRoleState> State;

		[FieldOffset(1)]
		public bool reLoop;

		[FieldOffset(2)]
		public bool reLoopFromLoopToStart;

		[FieldOffset(3)]
		public bool WaitLaseStateEnd;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __BlueprintUpdateAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTimeX;
	}

	public const string __ObjectPath = "/Game/Aki/Character/Role/Common/ABP_PerformanceRole.ABP_PerformanceRole_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnEffectEnd__DelegateSignature_NativeFunctionPtr;

	public static nint __OnEffectBegin__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_StateInternal;

	internal static int __PropertyOffset_reLoop;

	internal static int __PropertyOffset_bForceChange;

	internal static int __PropertyOffset_Delta_Time_X;

	internal static int __PropertyOffset_HeadAlpha;

	internal static int __PropertyOffset_OnEffectBegin;

	private OnEffectBegin? _OnEffectBegin;

	internal static int __PropertyOffset_OnEffectEnd;

	private OnEffectEnd? _OnEffectEnd;

	internal static int __PropertyOffset_PerformDelay;

	internal static int __PropertyOffset_CurPerformTime;

	internal static int __PropertyOffset_bForceChange_Perform;

	internal static int __PropertyOffset_CacheViewportSize;

	internal static int __PropertyOffset_LookAtWorld_Position;

	internal static int __PropertyOffset_Mesh;

	internal static int __PropertyOffset_LookAtDirection;

	internal static int __PropertyOffset_IsCreateRoleState;

	internal static int __PropertyOffset_CreateRoleStartLocation;

	internal static int __PropertyOffset_CreateRoleEndLocation;

	internal static int __PropertyOffset_CreateRoleMoveAllTime;

	internal static int __PropertyOffset_Actor;

	internal static int __PropertyOffset_CreateRoleMoveCurrentTime;

	internal static int __PropertyOffset_CreateRoleStartRotation;

	internal static int __PropertyOffset_CreateRoleEndLocationOffset;

	internal static int __PropertyOffset_CreateRoleEndRotation;

	internal static int __PropertyOffset_CreateRoleEndRotationOffset;

	internal static int __PropertyOffset_CreateRoleMovePlayRate;

	internal static int __PropertyOffset_HasInitCreateRoleInfo;

	internal static int __PropertyOffset_isLooping;

	internal static int __PropertyOffset_bInitCreateRoleInfo;

	internal static int __PropertyOffset_InSkillRotate;

	internal static int __PropertyOffset_InSkillEndRotate;

	internal static int __PropertyOffset_TempRotate;

	internal static int __PropertyOffset_BlinkAlpha;

	internal static int __PropertyOffset_InBlinking;

	internal static int __PropertyOffset_BlinkEndTime;

	internal static int __PropertyOffset_眨眼动画时长;

	internal static int __PropertyOffset_此轮眨眼动画总时长;

	internal static int __PropertyOffset_SameStateArray01;

	private TArray<TEnumAsByte<EPerformanceRoleState>>? _SameStateArray01;

	internal static int __PropertyOffset_False;

	internal static int __PropertyOffset_DirectEnterLoop;

	internal static int __PropertyOffset_CurrentState;

	internal static int __PropertyOffset_reLoopFromLoopToStart;

	internal static int __PropertyOffset_bForceEnterLoop;

	internal static int __PropertyOffset_bInstantAttributeBlend;

	internal static int __PropertyOffset_bTriggerElementEnd;

	private static nint __TriggerElementEnd_NativeFunctionPtr;

	private static nint __SetInstantAttributeBlend_NativeFunctionPtr;

	private static nint __TryForceEnterLoop_NativeFunctionPtr;

	private static nint __Set_Current_State_NativeFunctionPtr;

	private static nint __Is_Same_State_NativeFunctionPtr;

	private static nint __UpdateBlinkInfo_NativeFunctionPtr;

	private static nint __SkillRotate_NativeFunctionPtr;

	private static nint __GetIsLooping_NativeFunctionPtr;

	private static nint __ClearCreateRoleState_NativeFunctionPtr;

	private static nint __UpdateCreateRoleLocation_NativeFunctionPtr;

	private static nint __DebugLine_NativeFunctionPtr;

	private static nint __UpdateLookAtRotation_NativeFunctionPtr;

	private static nint __UpdatePerfromTime_NativeFunctionPtr;

	private static nint __SetPerformDelay_NativeFunctionPtr;

	private static nint __SyncAnimInstance_NativeFunctionPtr;

	private static nint __UpdateHeadRotator_NativeFunctionPtr;

	private static nint __GetHeadApha_NativeFunctionPtr;

	private static nint __SetState_NativeFunctionPtr;

	private static nint __BlueprintUpdateAnimation_NativeFunctionPtr;

	private static nint __BlueprintInitializeAnimation_NativeFunctionPtr;

	public unsafe TEnumAsByte<EPerformanceRoleState> StateInternal
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EPerformanceRoleState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateInternal));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateInternal), value);
		}
	}

	public unsafe bool reLoop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_reLoop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_reLoop) = value;
		}
	}

	public unsafe bool bForceChange
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bForceChange);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bForceChange) = value;
		}
	}

	public unsafe float Delta_Time_X
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Delta_Time_X);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_Delta_Time_X) = value;
		}
	}

	public unsafe float HeadAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeadAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_HeadAlpha) = value;
		}
	}

	public OnEffectBegin OnEffectBegin
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnEffectBegin ?? (_OnEffectBegin = new OnEffectBegin(((UnrealObject)this).NativePtr + __PropertyOffset_OnEffectBegin, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnEffectBegin, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public OnEffectEnd OnEffectEnd
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _OnEffectEnd ?? (_OnEffectEnd = new OnEffectEnd(((UnrealObject)this).NativePtr + __PropertyOffset_OnEffectEnd, (UnrealObject?)(object)this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(((UnrealObject)this).NativePtr + __PropertyOffset_OnEffectEnd, (value != null) ? ((UnrealObject)value).NativePtr : 0);
		}
	}

	public unsafe float PerformDelay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerformDelay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_PerformDelay) = value;
		}
	}

	public unsafe float CurPerformTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurPerformTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurPerformTime) = value;
		}
	}

	public unsafe bool bForceChange_Perform
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bForceChange_Perform);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bForceChange_Perform) = value;
		}
	}

	public unsafe FVector2D CacheViewportSize
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector2D>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CacheViewportSize));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CacheViewportSize), value);
		}
	}

	public unsafe FVector LookAtWorld_Position
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LookAtWorld_Position));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LookAtWorld_Position), value);
		}
	}

	public unsafe USkeletalMeshComponent? Mesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Mesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Mesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVector LookAtDirection
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LookAtDirection));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_LookAtDirection), value);
		}
	}

	public unsafe bool IsCreateRoleState
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsCreateRoleState);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsCreateRoleState) = value;
		}
	}

	public unsafe FVector CreateRoleStartLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleStartLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleStartLocation), value);
		}
	}

	public unsafe FVector CreateRoleEndLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleEndLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleEndLocation), value);
		}
	}

	public unsafe float CreateRoleMoveAllTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleMoveAllTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleMoveAllTime) = value;
		}
	}

	public unsafe TsUiSceneRoleActor? Actor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<TsUiSceneRoleActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Actor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Actor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float CreateRoleMoveCurrentTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleMoveCurrentTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleMoveCurrentTime) = value;
		}
	}

	public unsafe FRotator CreateRoleStartRotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleStartRotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleStartRotation), value);
		}
	}

	public unsafe FVector CreateRoleEndLocationOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleEndLocationOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleEndLocationOffset), value);
		}
	}

	public unsafe FRotator CreateRoleEndRotation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleEndRotation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleEndRotation), value);
		}
	}

	public unsafe FRotator CreateRoleEndRotationOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FRotator>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleEndRotationOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleEndRotationOffset), value);
		}
	}

	public unsafe float CreateRoleMovePlayRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleMovePlayRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CreateRoleMovePlayRate) = value;
		}
	}

	public unsafe bool HasInitCreateRoleInfo
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HasInitCreateRoleInfo);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_HasInitCreateRoleInfo) = value;
		}
	}

	public unsafe bool isLooping
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_isLooping);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_isLooping) = value;
		}
	}

	public unsafe bool bInitCreateRoleInfo
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bInitCreateRoleInfo);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bInitCreateRoleInfo) = value;
		}
	}

	public unsafe bool InSkillRotate
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InSkillRotate);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InSkillRotate) = value;
		}
	}

	public unsafe bool InSkillEndRotate
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InSkillEndRotate);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InSkillEndRotate) = value;
		}
	}

	public unsafe bool TempRotate
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TempRotate);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_TempRotate) = value;
		}
	}

	public unsafe float BlinkAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlinkAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlinkAlpha) = value;
		}
	}

	public unsafe bool InBlinking
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InBlinking);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_InBlinking) = value;
		}
	}

	public unsafe float BlinkEndTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlinkEndTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlinkEndTime) = value;
		}
	}

	public unsafe float 眨眼动画时长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_眨眼动画时长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_眨眼动画时长) = value;
		}
	}

	public unsafe float 此轮眨眼动画总时长
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_此轮眨眼动画总时长);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_此轮眨眼动画总时长) = value;
		}
	}

	public TArray<TEnumAsByte<EPerformanceRoleState>> SameStateArray01
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SameStateArray01 ?? (_SameStateArray01 = new TArray<TEnumAsByte<EPerformanceRoleState>>(((UnrealObject)this).NativePtr + __PropertyOffset_SameStateArray01, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<TEnumAsByte<EPerformanceRoleState>>(SameStateArray01, value);
		}
	}

	public unsafe bool False
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_False);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_False) = value;
		}
	}

	public unsafe bool DirectEnterLoop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DirectEnterLoop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_DirectEnterLoop) = value;
		}
	}

	public unsafe TEnumAsByte<EPerformanceRoleState> CurrentState
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EPerformanceRoleState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentState));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_CurrentState), value);
		}
	}

	public unsafe bool reLoopFromLoopToStart
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_reLoopFromLoopToStart);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_reLoopFromLoopToStart) = value;
		}
	}

	public unsafe bool bForceEnterLoop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bForceEnterLoop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bForceEnterLoop) = value;
		}
	}

	public unsafe bool bInstantAttributeBlend
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bInstantAttributeBlend);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bInstantAttributeBlend) = value;
		}
	}

	public unsafe bool bTriggerElementEnd
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bTriggerElementEnd);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bTriggerElementEnd) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Role/Common/ABP_PerformanceRole.ABP_PerformanceRole_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_PerformanceRole_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_PerformanceRole_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void TriggerElementEnd(bool bTrigger)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__TriggerElementEnd_FunctionParams* ptr = (__TriggerElementEnd_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TriggerElementEnd_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bTrigger = bTrigger;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TriggerElementEnd_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetInstantAttributeBlend(bool bInstant)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetInstantAttributeBlend_FunctionParams* ptr = (__SetInstantAttributeBlend_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetInstantAttributeBlend_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bInstant = bInstant;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetInstantAttributeBlend_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void TryForceEnterLoop()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TryForceEnterLoop_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void Set_Current_State(EPerformanceRoleState state)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__Set_Current_State_FunctionParams* ptr = (__Set_Current_State_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Set_Current_State_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->state, TEnumAsByte<EPerformanceRoleState>.op_Implicit(state));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Set_Current_State_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual bool Is_Same_State(EPerformanceRoleState NewState, in EPerformanceRoleState StateInternal)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		__Is_Same_State_FunctionParams* ptr = (__Is_Same_State_FunctionParams*)(((long)stackalloc byte[21] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__Is_Same_State_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->NewState, TEnumAsByte<EPerformanceRoleState>.op_Implicit(NewState));
		Unsafe.Write(&ptr->StateInternal, TEnumAsByte<EPerformanceRoleState>.op_Implicit(StateInternal));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Is_Same_State_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateBlinkInfo()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateBlinkInfo_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SkillRotate()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SkillRotate_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void GetIsLooping(ref bool isLooping)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetIsLooping_FunctionParams* ptr = (__GetIsLooping_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetIsLooping_NativeFunctionPtr), (void*)ptr, 1);
		ptr->isLooping = isLooping;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetIsLooping_NativeFunctionPtr, (void*)ptr);
		isLooping = ptr->isLooping;
	}

	[SkipLocalsInit]
	public unsafe virtual void ClearCreateRoleState()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearCreateRoleState_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateCreateRoleLocation()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateCreateRoleLocation_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void DebugLine(FVector LineStart, FVector LineEnd, FLinearColor LineColor)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		__DebugLine_FunctionParams* ptr = (__DebugLine_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__DebugLine_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->LineStart, LineStart);
		Unsafe.Write(&ptr->LineEnd, LineEnd);
		Unsafe.Write(&ptr->LineColor, LineColor);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DebugLine_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateLookAtRotation()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateLookAtRotation_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdatePerfromTime()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdatePerfromTime_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPerformDelay(float PerformTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetPerformDelay_FunctionParams* ptr = (__SetPerformDelay_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPerformDelay_NativeFunctionPtr), (void*)ptr, 1);
		ptr->PerformTime = PerformTime;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPerformDelay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SyncAnimInstance(ABP_PerformanceRole_C? SourceAnimInstance)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SyncAnimInstance_FunctionParams* ptr = (__SyncAnimInstance_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SyncAnimInstance_NativeFunctionPtr), (void*)ptr, 1);
		ptr->SourceAnimInstance = ((SourceAnimInstance != null) ? ((UnrealObject)SourceAnimInstance).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SyncAnimInstance_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateHeadRotator()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateHeadRotator_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual float GetHeadApha()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetHeadApha_FunctionParams* ptr = (__GetHeadApha_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetHeadApha_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetHeadApha_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void SetState(EPerformanceRoleState State, bool reLoop, bool reLoopFromLoopToStart, bool WaitLaseStateEnd)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__SetState_FunctionParams* ptr = (__SetState_FunctionParams*)(((long)stackalloc byte[29] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetState_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->State, TEnumAsByte<EPerformanceRoleState>.op_Implicit(State));
		ptr->reLoop = reLoop;
		ptr->reLoopFromLoopToStart = reLoopFromLoopToStart;
		ptr->WaitLaseStateEnd = WaitLaseStateEnd;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetState_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void BlueprintUpdateAnimation(float DeltaTimeX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BlueprintUpdateAnimation_FunctionParams* ptr = (__BlueprintUpdateAnimation_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BlueprintUpdateAnimation_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTimeX = DeltaTimeX;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BlueprintUpdateAnimation_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void BlueprintUpdateAnimation_Implementation(float DeltaTimeX)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__BlueprintUpdateAnimation_FunctionParams* ptr = (__BlueprintUpdateAnimation_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__BlueprintUpdateAnimation_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaTimeX = DeltaTimeX;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BlueprintUpdateAnimation_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void BlueprintInitializeAnimation()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __BlueprintInitializeAnimation_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void BlueprintInitializeAnimation_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __BlueprintInitializeAnimation_NativeFunctionPtr, (void*)null);
	}

	protected ABP_PerformanceRole_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
