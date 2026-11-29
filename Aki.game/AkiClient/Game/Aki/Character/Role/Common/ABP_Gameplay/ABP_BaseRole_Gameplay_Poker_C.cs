using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Role.Common.ABP_Gameplay;

[UnrealObjectPath("/Game/Aki/Character/Role/Common/ABP_Gameplay/ABP_BaseRole_Gameplay_Poker.ABP_BaseRole_Gameplay_Poker_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class ABP_BaseRole_Gameplay_Poker_C : UKuroAnimInstance, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 3)]
	protected ref struct __SetPlayerInteractiveStage_FunctionParams
	{
		[FieldOffset(0)]
		public bool isInteractive;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetBeChooseEmotionIndex_FunctionParams
	{
		[FieldOffset(0)]
		public int index;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetPokerIdleState_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EPokerIdleState> IdleState;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __SetPokerState_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EPokerStateType> PokerState;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __BlueprintUpdateAnimation_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTimeX;
	}

	public const string __ObjectPath = "/Game/Aki/Character/Role/Common/ABP_Gameplay/ABP_BaseRole_Gameplay_Poker.ABP_BaseRole_Gameplay_Poker_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PokerState;

	internal static int __PropertyOffset_猜鬼牌表演倒计时;

	internal static int __PropertyOffset_PokerPerformanceIndex;

	internal static int __PropertyOffset_DeltaTimeX;

	internal static int __PropertyOffset_IdleState;

	internal static int __PropertyOffset_bIdleTimerActive;

	internal static int __PropertyOffset_BeChooseEmotionIndex;

	internal static int __PropertyOffset_bPlayerInteractiveStage;

	internal static int __PropertyOffset_bForceEndLoop;

	private static nint __InitPerformanceTickTime_NativeFunctionPtr;

	private static nint __SetPlayerInteractiveStage_NativeFunctionPtr;

	private static nint __SetBeChooseEmotionIndex_NativeFunctionPtr;

	private static nint __ReturnIdel_NativeFunctionPtr;

	private static nint __SetPokerIdleState_NativeFunctionPtr;

	private static nint __SetPokerState_NativeFunctionPtr;

	private static nint __设置猜鬼牌表演倒计时_NativeFunctionPtr;

	private static nint __BlueprintUpdateAnimation_NativeFunctionPtr;

	public unsafe TEnumAsByte<EPokerStateType> PokerState
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EPokerStateType>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PokerState));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_PokerState), value);
		}
	}

	public unsafe float 猜鬼牌表演倒计时
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_猜鬼牌表演倒计时);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_猜鬼牌表演倒计时) = value;
		}
	}

	public unsafe int PokerPerformanceIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PokerPerformanceIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PokerPerformanceIndex) = value;
		}
	}

	public unsafe float DeltaTimeX
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaTimeX);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_DeltaTimeX) = value;
		}
	}

	public unsafe TEnumAsByte<EPokerIdleState> IdleState
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<TEnumAsByte<EPokerIdleState>>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleState));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleState), value);
		}
	}

	public unsafe bool bIdleTimerActive
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bIdleTimerActive);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bIdleTimerActive) = value;
		}
	}

	public unsafe int BeChooseEmotionIndex
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeChooseEmotionIndex);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BeChooseEmotionIndex) = value;
		}
	}

	public unsafe bool bPlayerInteractiveStage
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bPlayerInteractiveStage);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bPlayerInteractiveStage) = value;
		}
	}

	public unsafe bool bForceEndLoop
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bForceEndLoop);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bForceEndLoop) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Role/Common/ABP_Gameplay/ABP_BaseRole_Gameplay_Poker.ABP_BaseRole_Gameplay_Poker_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public ABP_BaseRole_Gameplay_Poker_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public ABP_BaseRole_Gameplay_Poker_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void InitPerformanceTickTime()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InitPerformanceTickTime_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPlayerInteractiveStage(bool isInteractive)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetPlayerInteractiveStage_FunctionParams* ptr = (__SetPlayerInteractiveStage_FunctionParams*)(((long)stackalloc byte[18] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPlayerInteractiveStage_NativeFunctionPtr), (void*)ptr, 1);
		ptr->isInteractive = isInteractive;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPlayerInteractiveStage_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetBeChooseEmotionIndex(int index)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetBeChooseEmotionIndex_FunctionParams* ptr = (__SetBeChooseEmotionIndex_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetBeChooseEmotionIndex_NativeFunctionPtr), (void*)ptr, 1);
		ptr->index = index;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetBeChooseEmotionIndex_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ReturnIdel()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReturnIdel_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPokerIdleState(EPokerIdleState IdleState)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__SetPokerIdleState_FunctionParams* ptr = (__SetPokerIdleState_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPokerIdleState_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->IdleState, TEnumAsByte<EPokerIdleState>.op_Implicit(IdleState));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPokerIdleState_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetPokerState(EPokerStateType PokerState)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__SetPokerState_FunctionParams* ptr = (__SetPokerState_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetPokerState_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->PokerState, TEnumAsByte<EPokerStateType>.op_Implicit(PokerState));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetPokerState_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 设置猜鬼牌表演倒计时()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __设置猜鬼牌表演倒计时_NativeFunctionPtr, (void*)null);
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

	protected ABP_BaseRole_Gameplay_Poker_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
