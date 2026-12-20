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
	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __SyncOrbitGameplayTag_FunctionParams
	{
		[FieldOffset(0)]
		public bool bOrbit;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __SyncIdleGameplayTag_FunctionParams
	{
		[FieldOffset(0)]
		public bool bIdle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __SyncFollowGameplayTag_FunctionParams
	{
		[FieldOffset(0)]
		public bool bFollowing;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __HandleSchoolBehaviorChanged_FunctionParams
	{
		[FieldOffset(0)]
		public EKuroNiagaraFishSchoolBehavior OldBehavior;

		[FieldOffset(1)]
		public EKuroNiagaraFishSchoolBehavior NewBehavior;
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

	internal static int __PropertyOffset_OrbitPath;

	internal static int __PropertyOffset_FollowTagEntityId;

	internal static int __PropertyOffset_bFollowTagEnding;

	internal static int __PropertyOffset_FollowGameplayTag;

	internal static int __PropertyOffset_IdleTagEntityId;

	internal static int __PropertyOffset_bIdleTagEnding;

	internal static int __PropertyOffset_IdleGameplayTag;

	internal static int __PropertyOffset_OrbitTagEntityId;

	internal static int __PropertyOffset_bOrbitTagEnding;

	internal static int __PropertyOffset_OrbitGameplayTag;

	internal static int __PropertyOffset_PreviousIdleEntityId;

	internal static int __PropertyOffset_PreviousOrbitEntityId;

	private static nint __RefreshFishGameplayTags_NativeFunctionPtr;

	private static nint __SyncOrbitGameplayTag_NativeFunctionPtr;

	private static nint __ClearOrbitGameplayTag_NativeFunctionPtr;

	private static nint __ClearIdleGameplayTag_NativeFunctionPtr;

	private static nint __SyncIdleGameplayTag_NativeFunctionPtr;

	private static nint __SyncFollowGameplayTag_NativeFunctionPtr;

	private static nint __ClearFollowGameplayTag_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __HandleSchoolBehaviorChanged_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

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
	public unsafe virtual void RefreshFishGameplayTags()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RefreshFishGameplayTags_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SyncOrbitGameplayTag(bool bOrbit)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SyncOrbitGameplayTag_FunctionParams* ptr = (__SyncOrbitGameplayTag_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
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
		__SyncIdleGameplayTag_FunctionParams* ptr = (__SyncIdleGameplayTag_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SyncIdleGameplayTag_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bIdle = bIdle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SyncIdleGameplayTag_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SyncFollowGameplayTag(bool bFollowing)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SyncFollowGameplayTag_FunctionParams* ptr = (__SyncFollowGameplayTag_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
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
	public unsafe virtual void HandleSchoolBehaviorChanged(EKuroNiagaraFishSchoolBehavior OldBehavior, EKuroNiagaraFishSchoolBehavior NewBehavior)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__HandleSchoolBehaviorChanged_FunctionParams* ptr = (__HandleSchoolBehaviorChanged_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HandleSchoolBehaviorChanged_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->OldBehavior, OldBehavior);
		Unsafe.Write(&ptr->NewBehavior, NewBehavior);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HandleSchoolBehaviorChanged_NativeFunctionPtr, (void*)ptr);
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
