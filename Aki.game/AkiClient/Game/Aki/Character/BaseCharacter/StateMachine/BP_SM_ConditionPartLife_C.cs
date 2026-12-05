using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.StateMachine;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_ConditionPartLife.BP_SM_ConditionPartLife_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SM_ConditionPartLife_C : UASMConditionBase, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_ConditionPartLife.BP_SM_ConditionPartLife_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_部位名;

	internal static int __PropertyOffset_是否万分比;

	internal static int __PropertyOffset_Min;

	internal static int __PropertyOffset_Max;

	public unsafe string 部位名
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_部位名));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_部位名), value);
		}
	}

	public unsafe bool 是否万分比
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否万分比);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_是否万分比) = value;
		}
	}

	public unsafe int Min
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Min);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Min) = value;
		}
	}

	public unsafe int Max
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Max);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_Max) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_ConditionPartLife.BP_SM_ConditionPartLife_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SM_ConditionPartLife_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SM_ConditionPartLife_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SM_ConditionPartLife_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
