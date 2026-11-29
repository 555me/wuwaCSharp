using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using AkiClient.Game.Aki.Character.BaseCharacter.Camera;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.NPC.Common;

[UnrealObjectPath("/Game/Aki/Character/NPC/Common/ABP_SimpleNPC_TimeStop.ABP_SimpleNPC_TimeStop_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_SimpleNPC_TimeStop_C : UKuroAnimInstance, IUnrealUObject, IUnrealObject, IBPI_Animation_C, IUnrealBlueprintInterface, IUnrealInterface
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __InterfaceJumpPressed_FunctionParams
	{
		[FieldOffset(0)]
		public float Speed;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __InterfaceSetBodyPitch_FunctionParams
	{
		[FieldOffset(0)]
		public float TargetPitch;

		[FieldOffset(4)]
		public float Time;

		[FieldOffset(8)]
		public byte Curve;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __InterfaceControlPoint_FunctionParams
	{
		[FieldOffset(0)]
		public FVector Offset;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __InterfaceManipulateInteractDirection_FunctionParams
	{
		[FieldOffset(0)]
		public float 角度;
	}

	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __InterfaceFixHookDirect_FunctionParams
	{
		[FieldOffset(0)]
		public FVector Offset;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __InterfaceSimulateJump_FunctionParams
	{
		[FieldOffset(0)]
		public float Speed;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __BlueprintUpdateAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTimeX;
	}

	public const string __ObjectPath = "/Game/Aki/Character/NPC/Common/ABP_SimpleNPC_TimeStop.ABP_SimpleNPC_TimeStop_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_角色蓝图;

	internal static int __PropertyOffset_ifPlayIdleAction;

	internal static int __PropertyOffset_IdleMontageArray;

	private TArray<UAnimMontage>? _IdleMontageArray;

	internal static int __PropertyOffset_角色Mesh;

	internal static int __PropertyOffset_SightDirect;

	internal static int __PropertyOffset_IsBeingImpacted;

	internal static int __PropertyOffset_SightLockMode;

	internal static int __PropertyOffset_NpcEntityId;

	internal static int __PropertyOffset_CollisionDirection;

	internal static int __PropertyOffset_CollisionStrength;

	internal static int __PropertyOffset_IsBeingAttacked;

	internal static int __PropertyOffset_ExpresionAlpha;

	internal static int __PropertyOffset_RandomEpresionEndTime;

	internal static int __PropertyOffset_眨眼动画时长;

	internal static int __PropertyOffset_此轮眨眼动画总时长;

	internal static int __PropertyOffset_眨眼中;

	internal static int __PropertyOffset_状态_地区运动模式;

	internal static int __PropertyOffset_EnableTurnMode;

	internal static int __PropertyOffset_TurnYawRate;

	internal static int __PropertyOffset_IsForceUpdateSourceAnimation;

	private static nint __InterfaceJumpPressed_NativeFunctionPtr;

	private static nint __更新眨眼_NativeFunctionPtr;

	private static nint __更新角色碰撞_NativeFunctionPtr;

	private static nint __更新视线_NativeFunctionPtr;

	private static nint __InterfaceSetBodyPitch_NativeFunctionPtr;

	private static nint __InterfaceControlPoint_NativeFunctionPtr;

	private static nint __InterfaceManipulateInteractDirection_NativeFunctionPtr;

	private static nint __InterfaceFixHookDirect_NativeFunctionPtr;

	private static nint __InterfaceSimulateJump_NativeFunctionPtr;

	private static nint __ClimbDash_NativeFunctionPtr;

	private static nint __BlueprintInitializeAnimation_NativeFunctionPtr;

	private static nint __BlueprintUpdateAnimation_NativeFunctionPtr;

	private static nint __OnComponentStart_NativeFunctionPtr;

	public unsafe BP_BaseNPC_C? 角色蓝图
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<BP_BaseNPC_C>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色蓝图));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色蓝图), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool ifPlayIdleAction
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ifPlayIdleAction);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_ifPlayIdleAction) = value;
		}
	}

	public TArray<UAnimMontage> IdleMontageArray
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _IdleMontageArray ?? (_IdleMontageArray = new TArray<UAnimMontage>(((UnrealObject)this).NativePtr + __PropertyOffset_IdleMontageArray, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<UAnimMontage>(IdleMontageArray, value);
		}
	}

	public unsafe USkeletalMeshComponent? 角色Mesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色Mesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_角色Mesh), (IUnrealUObject)(object)value);
		}
	}

	public unsafe FVector SightDirect
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightDirect));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightDirect), value);
		}
	}

	public unsafe bool IsBeingImpacted
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBeingImpacted);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBeingImpacted) = value;
		}
	}

	public unsafe SightLockMode SightLockMode
	{
		get
		{
			return (SightLockMode)(*(byte*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightLockMode));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000f: Expected I4, but got Unknown
			*(sbyte*)(((UnrealObject)this).NativePtr + __PropertyOffset_SightLockMode) = (sbyte)(int)value;
		}
	}

	public unsafe int NpcEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_NpcEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_NpcEntityId) = value;
		}
	}

	public unsafe float CollisionDirection
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionDirection);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionDirection) = value;
		}
	}

	public unsafe float CollisionStrength
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionStrength);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_CollisionStrength) = value;
		}
	}

	public unsafe bool IsBeingAttacked
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBeingAttacked);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsBeingAttacked) = value;
		}
	}

	public unsafe float ExpresionAlpha
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExpresionAlpha);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_ExpresionAlpha) = value;
		}
	}

	public unsafe float RandomEpresionEndTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomEpresionEndTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_RandomEpresionEndTime) = value;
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

	public unsafe bool 眨眼中
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_眨眼中);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_眨眼中) = value;
		}
	}

	public unsafe bool 状态_地区运动模式
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地区运动模式);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_状态_地区运动模式) = value;
		}
	}

	public unsafe bool EnableTurnMode
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableTurnMode);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_EnableTurnMode) = value;
		}
	}

	public unsafe float TurnYawRate
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnYawRate);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_TurnYawRate) = value;
		}
	}

	public unsafe bool IsForceUpdateSourceAnimation
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsForceUpdateSourceAnimation);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsForceUpdateSourceAnimation) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/NPC/Common/ABP_SimpleNPC_TimeStop.ABP_SimpleNPC_TimeStop_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_SimpleNPC_TimeStop_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_SimpleNPC_TimeStop_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void InterfaceJumpPressed(ref float Speed)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceJumpPressed_FunctionParams* ptr = (__InterfaceJumpPressed_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InterfaceJumpPressed_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Speed = Speed;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InterfaceJumpPressed_NativeFunctionPtr, (void*)ptr);
		Speed = ptr->Speed;
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新眨眼()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新眨眼_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新角色碰撞()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新角色碰撞_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void 更新视线()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __更新视线_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void InterfaceSetBodyPitch(float TargetPitch, float Time, SFloatCurve? Curve)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceSetBodyPitch_FunctionParams* ptr = (__InterfaceSetBodyPitch_FunctionParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InterfaceSetBodyPitch_NativeFunctionPtr), (void*)ptr, 1);
		ptr->TargetPitch = TargetPitch;
		ptr->Time = Time;
		if ((UnrealScriptStructProxy)(object)Curve != (UnrealScriptStructProxy)null)
		{
			UnrealReflectionUtils.CopyNativeStruct(SFloatCurve.StaticStruct(), (nint)(&ptr->Curve), ((UnrealObject)Curve).NativePtr, 1, false);
		}
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InterfaceSetBodyPitch_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void InterfaceControlPoint(FVector Offset)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceControlPoint_FunctionParams* ptr = (__InterfaceControlPoint_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InterfaceControlPoint_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Offset, Offset);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InterfaceControlPoint_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void InterfaceManipulateInteractDirection(float 角度)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceManipulateInteractDirection_FunctionParams* ptr = (__InterfaceManipulateInteractDirection_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InterfaceManipulateInteractDirection_NativeFunctionPtr), (void*)ptr, 1);
		ptr->角度 = 角度;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InterfaceManipulateInteractDirection_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void InterfaceFixHookDirect(FVector Offset)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceFixHookDirect_FunctionParams* ptr = (__InterfaceFixHookDirect_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InterfaceFixHookDirect_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->Offset, Offset);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InterfaceFixHookDirect_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void InterfaceSimulateJump(float Speed)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__InterfaceSimulateJump_FunctionParams* ptr = (__InterfaceSimulateJump_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__InterfaceSimulateJump_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Speed = Speed;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InterfaceSimulateJump_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ClimbDash()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClimbDash_NativeFunctionPtr, (void*)null);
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
	public unsafe override void OnComponentStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnComponentStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void OnComponentStart_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __OnComponentStart_NativeFunctionPtr, (void*)null);
	}

	protected ABP_SimpleNPC_TimeStop_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
