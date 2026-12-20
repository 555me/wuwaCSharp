using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.MobilityKit.Mech.uiABP;

[UnrealObjectPath("/Game/Aki/Character/MobilityKit/Mech/uiABP/ABP_Performance_MechaUI.ABP_Performance_MechaUI_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_Performance_MechaUI_C : UAnimInstance, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetIsDiyLooping_FunctionParams
	{
		[FieldOffset(0)]
		public bool IsDiyLooping;
	}

	[StructLayout(LayoutKind.Explicit, Size = 7)]
	protected ref struct __IsBodyPartState_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EPerformanceMechaState> State;

		[FieldOffset(1)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ForceSetState_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EPerformanceMechaState> State;

		[FieldOffset(1)]
		public bool ForceEnterLoop;

		[FieldOffset(2)]
		public bool ForceInstantBlend;
	}

	[StructLayout(LayoutKind.Explicit, Size = 11)]
	protected ref struct __IsPartState_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EPerformanceMechaState> State;

		[FieldOffset(1)]
		public bool __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __GetIsLooping_FunctionParams
	{
		[FieldOffset(0)]
		public bool isLooping;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __SyncAnimInstance_FunctionParams
	{
		[FieldOffset(0)]
		public nint SourceAnimInstance;
	}

	[StructLayout(LayoutKind.Explicit, Size = 13)]
	protected ref struct __SetState_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EPerformanceMechaState> State;
	}

	public const string __ObjectPath = "/Game/Aki/Character/MobilityKit/Mech/uiABP/ABP_Performance_MechaUI.ABP_Performance_MechaUI_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public static nint __OnEffectEnd__DelegateSignature_NativeFunctionPtr;

	public static nint __OnEffectBegin__DelegateSignature_NativeFunctionPtr;

	internal static int __PropertyOffset_StateInternal;

	internal static int __PropertyOffset_reLoop;

	internal static int __PropertyOffset_OnEffectBegin;

	private OnEffectBegin? _OnEffectBegin;

	internal static int __PropertyOffset_OnEffectEnd;

	private OnEffectEnd? _OnEffectEnd;

	internal static int __PropertyOffset_Mesh;

	internal static int __PropertyOffset_Actor;

	internal static int __PropertyOffset_IsLooping;

	internal static int __PropertyOffset_DirectEnterLoop;

	internal static int __PropertyOffset_ForceEnterLoop;

	internal static int __PropertyOffset_ForceInstantBlend;

	internal static int __PropertyOffset_IsForceSetState;

	internal static int __PropertyOffset_IsDiyLooping;

	private static nint __GetIsDiyLooping_NativeFunctionPtr;

	private static nint __IsBodyPartState_NativeFunctionPtr;

	private static nint __ForceSetState_NativeFunctionPtr;

	private static nint __IsPartState_NativeFunctionPtr;

	private static nint __GetIsLooping_NativeFunctionPtr;

	private static nint __SyncAnimInstance_NativeFunctionPtr;

	private static nint __SetState_NativeFunctionPtr;

	private static nint __BlueprintInitializeAnimation_NativeFunctionPtr;

	private static nint __AnimNoitfy_EnterIdle_NativeFunctionPtr;

	private static nint __AnimNoitfy_EnterPartWeapon_NativeFunctionPtr;

	private static nint __AnimNoitfy_EnterPartPropeller_NativeFunctionPtr;

	public unsafe TEnumAsByte<EPerformanceMechaState> StateInternal
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EPerformanceMechaState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_StateInternal));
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

	public unsafe bool IsLooping
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsLooping);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsLooping) = value;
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

	public unsafe bool ForceEnterLoop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceEnterLoop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceEnterLoop) = value;
		}
	}

	public unsafe bool ForceInstantBlend
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceInstantBlend);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ForceInstantBlend) = value;
		}
	}

	public unsafe bool IsForceSetState
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsForceSetState);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsForceSetState) = value;
		}
	}

	public unsafe bool IsDiyLooping
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDiyLooping);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsDiyLooping) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/MobilityKit/Mech/uiABP/ABP_Performance_MechaUI.ABP_Performance_MechaUI_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_Performance_MechaUI_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_Performance_MechaUI_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void GetIsDiyLooping(ref bool IsDiyLooping)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetIsDiyLooping_FunctionParams* ptr = (__GetIsDiyLooping_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__GetIsDiyLooping_NativeFunctionPtr), (void*)ptr, 1);
		ptr->IsDiyLooping = IsDiyLooping;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __GetIsDiyLooping_NativeFunctionPtr, (void*)ptr);
		IsDiyLooping = ptr->IsDiyLooping;
	}

	[SkipLocalsInit]
	public unsafe virtual bool IsBodyPartState(EPerformanceMechaState State)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__IsBodyPartState_FunctionParams* ptr = (__IsBodyPartState_FunctionParams*)(((long)stackalloc byte[22] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__IsBodyPartState_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->State, TEnumAsByte<EPerformanceMechaState>.op_Implicit(State));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __IsBodyPartState_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	public unsafe virtual void ForceSetState(EPerformanceMechaState State, bool ForceEnterLoop, bool ForceInstantBlend)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ForceSetState_FunctionParams* ptr = (__ForceSetState_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ForceSetState_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->State, TEnumAsByte<EPerformanceMechaState>.op_Implicit(State));
		ptr->ForceEnterLoop = ForceEnterLoop;
		ptr->ForceInstantBlend = ForceInstantBlend;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ForceSetState_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual bool IsPartState(EPerformanceMechaState State)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__IsPartState_FunctionParams* ptr = (__IsPartState_FunctionParams*)(((long)stackalloc byte[26] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__IsPartState_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->State, TEnumAsByte<EPerformanceMechaState>.op_Implicit(State));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __IsPartState_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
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
	public unsafe virtual void SyncAnimInstance(ABP_Performance_MechaUI_C? SourceAnimInstance)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SyncAnimInstance_FunctionParams* ptr = (__SyncAnimInstance_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SyncAnimInstance_NativeFunctionPtr), (void*)ptr, 1);
		ptr->SourceAnimInstance = ((SourceAnimInstance != null) ? ((UnrealObject)SourceAnimInstance).NativePtr : IntPtr.Zero);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SyncAnimInstance_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetState(EPerformanceMechaState State)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__SetState_FunctionParams* ptr = (__SetState_FunctionParams*)(((long)stackalloc byte[28] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetState_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->State, TEnumAsByte<EPerformanceMechaState>.op_Implicit(State));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetState_NativeFunctionPtr, (void*)ptr);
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

	[SkipLocalsInit]
	public unsafe virtual void AnimNoitfy_EnterIdle()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AnimNoitfy_EnterIdle_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void AnimNoitfy_EnterPartWeapon()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AnimNoitfy_EnterPartWeapon_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void AnimNoitfy_EnterPartPropeller()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __AnimNoitfy_EnterPartPropeller_NativeFunctionPtr, (void*)null);
	}

	protected ABP_Performance_MechaUI_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
