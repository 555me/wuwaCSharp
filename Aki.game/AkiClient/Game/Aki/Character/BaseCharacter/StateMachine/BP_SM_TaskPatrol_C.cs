using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.StateMachine;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_TaskPatrol.BP_SM_TaskPatrol_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SM_TaskPatrol_C : UASMTask, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_TaskPatrol.BP_SM_TaskPatrol_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_移动方式;

	internal static int __PropertyOffset_调试模式;

	internal static int __PropertyOffset_允许打断;

	internal static int __PropertyOffset_指定样条实体配置索引;

	public unsafe int 移动方式
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动方式);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_移动方式) = value;
		}
	}

	public unsafe bool 调试模式
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_调试模式);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_调试模式) = value;
		}
	}

	public unsafe bool 允许打断
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_允许打断);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_允许打断) = value;
		}
	}

	public unsafe int 指定样条实体配置索引
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_指定样条实体配置索引);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_指定样条实体配置索引) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_TaskPatrol.BP_SM_TaskPatrol_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SM_TaskPatrol_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SM_TaskPatrol_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SM_TaskPatrol_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
