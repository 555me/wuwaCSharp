using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using AkiClient.Game.Aki.Character.BaseCharacter.Abilities.GA;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.Role.FemaleM.Xiakong.Abilities.GA;

[UnrealObjectPath("/Game/Aki/Character/Role/FemaleM/Xiakong/Abilities/GA/GA_Xiakong_Burst.GA_Xiakong_Burst_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class GA_Xiakong_Burst_C : GA_Base_C, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __SetIsInterrupt_FunctionParams
	{
		[FieldOffset(0)]
		public bool value;
	}

	[StructLayout(LayoutKind.Explicit, Size = 232)]
	protected ref struct __判定结果_FunctionParams
	{
		[FieldOffset(0)]
		public bool 是否成功;

		[FieldOffset(1)]
		public bool 是否后台自动判定;

		[FieldOffset(4)]
		public int 颜色类型;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected new ref struct __K2_OnEndAbility_FunctionParams
	{
		[FieldOffset(0)]
		public bool bWasCancelled;
	}

	public new const string __ObjectPath = "/Game/Aki/Character/Role/FemaleM/Xiakong/Abilities/GA/GA_Xiakong_Burst.GA_Xiakong_Burst_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_夏空;

	internal static int __PropertyOffset_IsInterrupt;

	internal static int __PropertyOffset_Ak_Event01;

	internal static int __PropertyOffset_目标;

	internal static int __PropertyOffset_Ak_Event02;

	private static nint __Buff校验_NativeFunctionPtr;

	private static nint __SetIsInterrupt_NativeFunctionPtr;

	private static nint __判定结果_NativeFunctionPtr;

	private static nint __OnTick_5D118C384AE61F1C80292E812B331739_NativeFunctionPtr;

	private static nint __OnCancelled_5D118C384AE61F1C80292E812B331739_NativeFunctionPtr;

	private static nint __OnInterrupted_5D118C384AE61F1C80292E812B331739_NativeFunctionPtr;

	private static nint __OnBlendOut_5D118C384AE61F1C80292E812B331739_NativeFunctionPtr;

	private static nint __OnCompleted_5D118C384AE61F1C80292E812B331739_NativeFunctionPtr;

	private static nint __K2_ActivateAbility_NativeFunctionPtr;

	private static nint __K2_OnEndAbility_NativeFunctionPtr;

	public unsafe int 夏空
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_夏空);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_夏空) = value;
		}
	}

	public unsafe bool IsInterrupt
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInterrupt);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_IsInterrupt) = value;
		}
	}

	public unsafe UAkAudioEvent? Ak_Event01
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Ak_Event01));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Ak_Event01), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UAkAudioEvent? 目标
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_目标));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_目标), (IUnrealUObject)(object)value);
		}
	}

	public unsafe UAkAudioEvent? Ak_Event02
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Ak_Event02));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_Ak_Event02), (IUnrealUObject)(object)value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/Role/FemaleM/Xiakong/Abilities/GA/GA_Xiakong_Burst.GA_Xiakong_Burst_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public GA_Xiakong_Burst_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public GA_Xiakong_Burst_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void Buff校验()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __Buff校验_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetIsInterrupt(bool value)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetIsInterrupt_FunctionParams* ptr = (__SetIsInterrupt_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetIsInterrupt_NativeFunctionPtr), (void*)ptr, 1);
		ptr->value = value;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetIsInterrupt_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void 判定结果(bool 是否成功, bool 是否后台自动判定, int 颜色类型)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__判定结果_FunctionParams* ptr = (__判定结果_FunctionParams*)(((long)stackalloc byte[247] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__判定结果_NativeFunctionPtr), (void*)ptr, 1);
		ptr->是否成功 = 是否成功;
		ptr->是否后台自动判定 = 是否后台自动判定;
		ptr->颜色类型 = 颜色类型;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __判定结果_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnTick_5D118C384AE61F1C80292E812B331739()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnTick_5D118C384AE61F1C80292E812B331739_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnCancelled_5D118C384AE61F1C80292E812B331739()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnCancelled_5D118C384AE61F1C80292E812B331739_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnInterrupted_5D118C384AE61F1C80292E812B331739()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnInterrupted_5D118C384AE61F1C80292E812B331739_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnBlendOut_5D118C384AE61F1C80292E812B331739()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnBlendOut_5D118C384AE61F1C80292E812B331739_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void OnCompleted_5D118C384AE61F1C80292E812B331739()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __OnCompleted_5D118C384AE61F1C80292E812B331739_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void K2_ActivateAbility()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __K2_ActivateAbility_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe override void K2_ActivateAbility_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __K2_ActivateAbility_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void K2_OnEndAbility(bool bWasCancelled)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__K2_OnEndAbility_FunctionParams* ptr = (__K2_OnEndAbility_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__K2_OnEndAbility_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bWasCancelled = bWasCancelled;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __K2_OnEndAbility_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe override void K2_OnEndAbility_Implementation(bool bWasCancelled)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__K2_OnEndAbility_FunctionParams* ptr = (__K2_OnEndAbility_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__K2_OnEndAbility_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bWasCancelled = bWasCancelled;
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __K2_OnEndAbility_NativeFunctionPtr, (void*)ptr);
	}

	protected GA_Xiakong_Burst_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
