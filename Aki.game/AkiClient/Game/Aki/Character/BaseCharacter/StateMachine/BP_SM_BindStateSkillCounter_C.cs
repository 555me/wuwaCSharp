using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.StateMachine;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_BindStateSkillCounter.BP_SM_BindStateSkillCounter_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SM_BindStateSkillCounter_C : UASMBindState, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __CanUseInAnimStateMachine_FunctionParams
	{
		[FieldOffset(0)]
		public bool __Result;
	}

	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_BindStateSkillCounter.BP_SM_BindStateSkillCounter_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SkillIds;

	private TArray<int>? _SkillIds;

	internal static int __PropertyOffset_黑板Key;

	internal static int __PropertyOffset_增加值Min;

	internal static int __PropertyOffset_增加值Max;

	internal static int __PropertyOffset_重置;

	private static nint __CanUseInAnimStateMachine_NativeFunctionPtr;

	public TArray<int> SkillIds
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _SkillIds ?? (_SkillIds = new TArray<int>(((UnrealObject)this).NativePtr + __PropertyOffset_SkillIds, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<int>(SkillIds, value);
		}
	}

	public unsafe string 黑板Key
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑板Key));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_黑板Key), value);
		}
	}

	public unsafe int 增加值Min
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_增加值Min);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_增加值Min) = value;
		}
	}

	public unsafe int 增加值Max
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_增加值Max);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_增加值Max) = value;
		}
	}

	public unsafe bool 重置
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_重置);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_重置) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_BindStateSkillCounter.BP_SM_BindStateSkillCounter_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SM_BindStateSkillCounter_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SM_BindStateSkillCounter_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe override bool CanUseInAnimStateMachine()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__CanUseInAnimStateMachine_FunctionParams* ptr = (__CanUseInAnimStateMachine_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CanUseInAnimStateMachine_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CanUseInAnimStateMachine_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	protected unsafe override bool CanUseInAnimStateMachine_Implementation()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__CanUseInAnimStateMachine_FunctionParams* ptr = (__CanUseInAnimStateMachine_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CanUseInAnimStateMachine_NativeFunctionPtr), (void*)ptr, 1);
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __CanUseInAnimStateMachine_NativeFunctionPtr, (void*)ptr);
		return ptr->__Result;
	}

	protected BP_SM_BindStateSkillCounter_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
