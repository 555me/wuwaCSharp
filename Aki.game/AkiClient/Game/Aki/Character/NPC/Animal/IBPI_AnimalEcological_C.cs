using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.NPC.Animal;

[UnrealObjectPath("/Game/Aki/Character/NPC/Animal/BPI_AnimalEcological.BPI_AnimalEcological_C")]
public interface IBPI_AnimalEcological_C : IUnrealBlueprintInterface, IUnrealInterface, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	protected ref struct __FeedStart_FunctionParams
	{
		[FieldOffset(0)]
		public FGameplayTag GameplayTag;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __GetCurrentActionTime_FunctionParams
	{
		[FieldOffset(0)]
		public float ActionTime;
	}

	const string __ObjectPath = "/Game/Aki/Character/NPC/Animal/BPI_AnimalEcological.BPI_AnimalEcological_C";

	[SkipLocalsInit]
	unsafe void SystemUiEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__SystemUiEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void SystemUiStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__SystemUiStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void FeedStart(FGameplayTag GameplayTag)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		__FeedStart_FunctionParams* ptr = (__FeedStart_FunctionParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_AnimalEcological_C_ReflectionImplementationFields.__FeedStart_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->GameplayTag, GameplayTag);
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__FeedStart_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	unsafe void GetCurrentActionTime(ref float ActionTime)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__GetCurrentActionTime_FunctionParams* ptr = (__GetCurrentActionTime_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(IBPI_AnimalEcological_C_ReflectionImplementationFields.__GetCurrentActionTime_NativeFunctionPtr), (void*)ptr, 1);
		ptr->ActionTime = ActionTime;
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__GetCurrentActionTime_NativeFunctionPtr, (void*)ptr);
		ActionTime = ptr->ActionTime;
	}

	[SkipLocalsInit]
	unsafe void NoneStateEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__NoneStateEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void NoneStateStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__NoneStateStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void StateMachineInitializationComplete()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__StateMachineInitializationComplete_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void InteractEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__InteractEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void InteractStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__InteractStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void IdleEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__IdleEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void IdleStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__IdleStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void UnderAttackEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__UnderAttackEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void UnderAttackStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__UnderAttackStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void AlertEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__AlertEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void AlertStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__AlertStart_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void TakeOffEnd()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__TakeOffEnd_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	unsafe void TakeOffStart()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((IUnrealObject)this).NativePtr, IBPI_AnimalEcological_C_ReflectionImplementationFields.__TakeOffStart_NativeFunctionPtr, (void*)null);
	}
}
