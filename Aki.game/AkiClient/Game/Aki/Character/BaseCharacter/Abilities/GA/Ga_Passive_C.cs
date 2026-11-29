using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.Abilities.GA;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/Abilities/GA/Ga_Passive.Ga_Passive_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class Ga_Passive_C : GA_Base_C, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected new ref struct __K2_OnEndAbility_FunctionParams
	{
		[FieldOffset(0)]
		public bool bWasCancelled;
	}

	public new const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/Abilities/GA/Ga_Passive.Ga_Passive_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	private static nint __K2_ActivateAbility_NativeFunctionPtr;

	private static nint __K2_OnEndAbility_NativeFunctionPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/Abilities/GA/Ga_Passive.Ga_Passive_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public Ga_Passive_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public Ga_Passive_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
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

	protected Ga_Passive_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
