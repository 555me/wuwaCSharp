using System;
using System.Runtime.CompilerServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Character.BaseCharacter.StateMachine;

[UnrealObjectPath("/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_TaskMontage.BP_SM_TaskMontage_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_SM_TaskMontage_C : UASMTask, IUnrealUObject, IUnrealObject
{
	public const string __ObjectPath = "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_TaskMontage.BP_SM_TaskMontage_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_MontageName;

	internal static int __PropertyOffset_加载期间隐藏模型;

	internal static int __PropertyOffset_允许打断;

	internal static int __PropertyOffset_BlendInTime;

	internal static int __PropertyOffset_生态蒙太奇强制Push到服务器;

	internal static int __PropertyOffset_ConfigReplaceTag;

	public unsafe string MontageName
	{
		get
		{
			return FString.ToString((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontageName));
		}
		set
		{
			FString.CopyFrom((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_MontageName), value);
		}
	}

	public unsafe bool 加载期间隐藏模型
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_加载期间隐藏模型);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_加载期间隐藏模型) = value;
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

	public unsafe int BlendInTime
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInTime);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_BlendInTime) = value;
		}
	}

	public unsafe bool 生态蒙太奇强制Push到服务器
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_生态蒙太奇强制Push到服务器);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_生态蒙太奇强制Push到服务器) = value;
		}
	}

	public unsafe FGameplayTag ConfigReplaceTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConfigReplaceTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_ConfigReplaceTag), value);
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Character/BaseCharacter/StateMachine/BP_SM_TaskMontage.BP_SM_TaskMontage_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_SM_TaskMontage_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_SM_TaskMontage_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	protected BP_SM_TaskMontage_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
