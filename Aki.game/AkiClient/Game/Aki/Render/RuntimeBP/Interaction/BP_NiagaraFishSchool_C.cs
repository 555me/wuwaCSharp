using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Interaction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Interaction/BP_NiagaraFishSchool.BP_NiagaraFishSchool_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_NiagaraFishSchool_C : AKuroNiagaraFishSchool, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __SyncOrbitGameplayTag_FunctionParams
	{
		[FieldOffset(0)]
		public bool bOrbit;
	}

	[StructLayout(LayoutKind.Explicit, Size = 72)]
	protected ref struct __SyncIdleGameplayTag_FunctionParams
	{
		[FieldOffset(0)]
		public bool bIdle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __UpdateDissolve_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	protected ref struct __PlayDissolve_FunctionParams
	{
		[FieldOffset(0)]
		public float Duration;

		[FieldOffset(4)]
		public bool bReverse;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __SetDissolve_FunctionParams
	{
		[FieldOffset(0)]
		public float Progress;
	}

	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __SyncFollowGameplayTag_FunctionParams
	{
		[FieldOffset(0)]
		public bool bFollowing;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetStopFollowDistance_FunctionParams
	{
		[FieldOffset(0)]
		public float Distance;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __SetOrbitDirection_FunctionParams
	{
		[FieldOffset(0)]
		public bool bForward;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __SwitchBehavior_FunctionParams
	{
		[FieldOffset(0)]
		public int Behavior;

		[FieldOffset(8)]
		public nint Target;

		[FieldOffset(16)]
		public nint Path;

		[FieldOffset(24)]
		public bool bSuccess;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __HandleFollowGameplayTagChanged_FunctionParams
	{
		[FieldOffset(0)]
		public bool bFollowing;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Interaction/BP_NiagaraFishSchool.BP_NiagaraFishSchool_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_FollowAnchor;

	internal static int __PropertyOffset_OrbitPath;

	internal static int __PropertyOffset_FollowTarget;

	internal static int __PropertyOffset_bFollowPlayerIfNoTarget;

	internal static int __PropertyOffset_OrbitSplineActor;

	internal static int __PropertyOffset_bEnableFlee;

	internal static int __PropertyOffset_FleeTarget;

	internal static int __PropertyOffset_FleeRadius;

	internal static int __PropertyOffset_FollowOffset;

	internal static int __PropertyOffset_bFollowOffsetInTargetSpace;

	internal static int __PropertyOffset_ActiveFollowActor;

	internal static int __PropertyOffset_bAutoFollowPlayer;

	internal static int __PropertyOffset_bWantFollow;

	internal static int __PropertyOffset_RejoinDistance;

	internal static int __PropertyOffset_FollowTagEntityId;

	internal static int __PropertyOffset_bFollowTagEnding;

	internal static int __PropertyOffset_FollowGameplayTag;

	internal static int __PropertyOffset_DissolveFrom;

	internal static int __PropertyOffset_DissolveTo;

	internal static int __PropertyOffset_DissolveDuration;

	internal static int __PropertyOffset_DissolveElapsed;

	internal static int __PropertyOffset_bDissolvePlaying;

	internal static int __PropertyOffset_IdleTagEntityId;

	internal static int __PropertyOffset_bIdleTagEnding;

	internal static int __PropertyOffset_IdleGameplayTag;

	internal static int __PropertyOffset_OrbitTagEntityId;

	internal static int __PropertyOffset_bOrbitTagEnding;

	internal static int __PropertyOffset_OrbitGameplayTag;

	internal static int __PropertyOffset_PreviousIdleEntityId;

	internal static int __PropertyOffset_PreviousOrbitEntityId;

	private static nint __SyncOrbitGameplayTag_NativeFunctionPtr;

	private static nint __ClearOrbitGameplayTag_NativeFunctionPtr;

	private static nint __ClearIdleGameplayTag_NativeFunctionPtr;

	private static nint __SyncIdleGameplayTag_NativeFunctionPtr;

	private static nint __UpdateDissolve_NativeFunctionPtr;

	private static nint __PlayDissolve_NativeFunctionPtr;

	private static nint __SetDissolve_NativeFunctionPtr;

	private static nint __SyncFollowGameplayTag_NativeFunctionPtr;

	private static nint __ClearFollowGameplayTag_NativeFunctionPtr;

	private static nint __MaintainFollow_NativeFunctionPtr;

	private static nint __SetStopFollowDistance_NativeFunctionPtr;

	private static nint __SetOrbitDirection_NativeFunctionPtr;

	private static nint __SwitchBehavior_NativeFunctionPtr;

	private static nint __UpdateFollowAnchor_NativeFunctionPtr;

	private static nint __ApplyFleeSettings_NativeFunctionPtr;

	private static nint __UserConstructionScript_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __ReceiveTick_NativeFunctionPtr;

	private static nint __HandleFollowGameplayTagChanged_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

	public unsafe USceneComponent? FollowAnchor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowAnchor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowAnchor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USplineComponent? OrbitPath
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OrbitPath));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OrbitPath), (IUnrealUObject)(object)value);
		}
	}

	public unsafe AActor? FollowTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowTarget), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool bFollowPlayerIfNoTarget
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFollowPlayerIfNoTarget);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFollowPlayerIfNoTarget) = value;
		}
	}

	public unsafe AActor? OrbitSplineActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OrbitSplineActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OrbitSplineActor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool bEnableFlee
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableFlee);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableFlee) = value;
		}
	}

	public unsafe AActor? FleeTarget
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FleeTarget));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FleeTarget), (IUnrealUObject)(object)value);
		}
	}

	public unsafe float FleeRadius
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FleeRadius);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FleeRadius) = value;
		}
	}

	public unsafe FVector FollowOffset
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowOffset));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowOffset), value);
		}
	}

	public unsafe bool bFollowOffsetInTargetSpace
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFollowOffsetInTargetSpace);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFollowOffsetInTargetSpace) = value;
		}
	}

	public unsafe AActor? ActiveFollowActor
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<AActor>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ActiveFollowActor));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_ActiveFollowActor), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool bAutoFollowPlayer
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bAutoFollowPlayer);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bAutoFollowPlayer) = value;
		}
	}

	public unsafe bool bWantFollow
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bWantFollow);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bWantFollow) = value;
		}
	}

	public unsafe float RejoinDistance
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RejoinDistance);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RejoinDistance) = value;
		}
	}

	public unsafe int FollowTagEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowTagEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowTagEntityId) = value;
		}
	}

	public unsafe bool bFollowTagEnding
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFollowTagEnding);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFollowTagEnding) = value;
		}
	}

	public unsafe FGameplayTag FollowGameplayTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowGameplayTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowGameplayTag), value);
		}
	}

	public unsafe float DissolveFrom
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveFrom);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveFrom) = value;
		}
	}

	public unsafe float DissolveTo
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveTo);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveTo) = value;
		}
	}

	public unsafe float DissolveDuration
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveDuration);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveDuration) = value;
		}
	}

	public unsafe float DissolveElapsed
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveElapsed);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DissolveElapsed) = value;
		}
	}

	public unsafe bool bDissolvePlaying
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bDissolvePlaying);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bDissolvePlaying) = value;
		}
	}

	public unsafe int IdleTagEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleTagEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleTagEntityId) = value;
		}
	}

	public unsafe bool bIdleTagEnding
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bIdleTagEnding);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bIdleTagEnding) = value;
		}
	}

	public unsafe FGameplayTag IdleGameplayTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleGameplayTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleGameplayTag), value);
		}
	}

	public unsafe int OrbitTagEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_OrbitTagEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_OrbitTagEntityId) = value;
		}
	}

	public unsafe bool bOrbitTagEnding
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bOrbitTagEnding);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bOrbitTagEnding) = value;
		}
	}

	public unsafe FGameplayTag OrbitGameplayTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OrbitGameplayTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OrbitGameplayTag), value);
		}
	}

	public unsafe int PreviousIdleEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PreviousIdleEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PreviousIdleEntityId) = value;
		}
	}

	public unsafe int PreviousOrbitEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PreviousOrbitEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PreviousOrbitEntityId) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Interaction/BP_NiagaraFishSchool.BP_NiagaraFishSchool_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_NiagaraFishSchool_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_NiagaraFishSchool_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void SyncOrbitGameplayTag(bool bOrbit)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SyncOrbitGameplayTag_FunctionParams* ptr = (__SyncOrbitGameplayTag_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SyncOrbitGameplayTag_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bOrbit = bOrbit;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SyncOrbitGameplayTag_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ClearOrbitGameplayTag()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearOrbitGameplayTag_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ClearIdleGameplayTag()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearIdleGameplayTag_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SyncIdleGameplayTag(bool bIdle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SyncIdleGameplayTag_FunctionParams* ptr = (__SyncIdleGameplayTag_FunctionParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SyncIdleGameplayTag_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bIdle = bIdle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SyncIdleGameplayTag_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateDissolve(float DeltaSeconds)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__UpdateDissolve_FunctionParams* ptr = (__UpdateDissolve_FunctionParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__UpdateDissolve_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DeltaSeconds = DeltaSeconds;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateDissolve_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void PlayDissolve(float Duration, bool bReverse)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__PlayDissolve_FunctionParams* ptr = (__PlayDissolve_FunctionParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__PlayDissolve_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Duration = Duration;
		ptr->bReverse = bReverse;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PlayDissolve_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetDissolve(float Progress)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetDissolve_FunctionParams* ptr = (__SetDissolve_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetDissolve_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Progress = Progress;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetDissolve_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SyncFollowGameplayTag(bool bFollowing)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SyncFollowGameplayTag_FunctionParams* ptr = (__SyncFollowGameplayTag_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SyncFollowGameplayTag_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bFollowing = bFollowing;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SyncFollowGameplayTag_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ClearFollowGameplayTag()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearFollowGameplayTag_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void MaintainFollow()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __MaintainFollow_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetStopFollowDistance(float Distance)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetStopFollowDistance_FunctionParams* ptr = (__SetStopFollowDistance_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetStopFollowDistance_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Distance = Distance;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetStopFollowDistance_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetOrbitDirection(bool bForward)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetOrbitDirection_FunctionParams* ptr = (__SetOrbitDirection_FunctionParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetOrbitDirection_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bForward = bForward;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetOrbitDirection_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SwitchBehavior(int Behavior, AActor? Target, USplineComponent? Path, ref bool bSuccess)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SwitchBehavior_FunctionParams* ptr = (__SwitchBehavior_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SwitchBehavior_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Behavior = Behavior;
		ptr->Target = ((Target != null) ? ((UnrealObject)Target).NativePtr : IntPtr.Zero);
		ptr->Path = ((Path != null) ? ((UnrealObject)Path).NativePtr : IntPtr.Zero);
		ptr->bSuccess = bSuccess;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SwitchBehavior_NativeFunctionPtr, (void*)ptr);
		bSuccess = ptr->bSuccess;
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateFollowAnchor()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateFollowAnchor_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ApplyFleeSettings()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ApplyFleeSettings_NativeFunctionPtr, (void*)null);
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
	public unsafe virtual void HandleFollowGameplayTagChanged(bool bFollowing)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__HandleFollowGameplayTagChanged_FunctionParams* ptr = (__HandleFollowGameplayTagChanged_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HandleFollowGameplayTagChanged_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bFollowing = bFollowing;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HandleFollowGameplayTagChanged_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	protected BP_NiagaraFishSchool_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
