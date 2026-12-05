using System;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.StateMachine;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_ConditionListenBeHit.BP_SM_ConditionListenBeHit_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SM_ConditionListenBeHit_C : UASMConditionBase, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_ConditionListenBeHit.BP_SM_ConditionListenBeHit_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_无受击动作;

	internal static int __PropertyOffset_轻击;

	internal static int __PropertyOffset_重击;

	internal static int __PropertyOffset_击飞;

	internal static int __PropertyOffset_击倒;

	internal static int __PropertyOffset_被弹反;

	internal static int __PropertyOffset_被破弱;

	internal static int __PropertyOffset_策略技Id;

	public unsafe bool 无受击动作
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_无受击动作);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_无受击动作) = value;
		}
	}

	public unsafe bool 轻击
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_轻击);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_轻击) = value;
		}
	}

	public unsafe bool 重击
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_重击);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_重击) = value;
		}
	}

	public unsafe bool 击飞
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_击飞);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_击飞) = value;
		}
	}

	public unsafe bool 击倒
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_击倒);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_击倒) = value;
		}
	}

	public unsafe bool 被弹反
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_被弹反);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_被弹反) = value;
		}
	}

	public unsafe bool 被破弱
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_被破弱);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_被破弱) = value;
		}
	}

	public unsafe int 策略技Id
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_策略技Id);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_策略技Id) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_ConditionListenBeHit.BP_SM_ConditionListenBeHit_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SM_ConditionListenBeHit_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SM_ConditionListenBeHit_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SM_ConditionListenBeHit_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
