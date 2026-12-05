using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnPerceptionEventTrigger : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnPerceptionEventTrigger_ScriptDelegate(in TArray<AActor>? AddActor, in TArray<AActor>? RemoveActor, in TArray<int>? RemoveActorIds, int Num);

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	private ref struct __FOnPerceptionEventTrigger_DelegateParams
	{
		[FieldOffset(0)]
		public byte AddActor;

		[FieldOffset(16)]
		public byte RemoveActor;

		[FieldOffset(32)]
		public byte RemoveActorIds;

		[FieldOffset(48)]
		public int Num;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.OnPerceptionEventTrigger__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.OnPerceptionEventTrigger__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnPerceptionEventTrigger()
	{
	}

	public FOnPerceptionEventTrigger(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnPerceptionEventTrigger(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as FOnPerceptionEventTrigger_ScriptDelegate) ?? ((FOnPerceptionEventTrigger_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnPerceptionEventTrigger_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(FOnPerceptionEventTrigger_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(FOnPerceptionEventTrigger_ScriptDelegate Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(in TArray<AActor>? AddActor, in TArray<AActor>? RemoveActor, in TArray<int>? RemoveActorIds, int Num)
	{
		__FOnPerceptionEventTrigger_DelegateParams* ptr = (__FOnPerceptionEventTrigger_DelegateParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		TArray<AActor>? obj = AddActor;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->AddActor));
		}
		TArray<AActor>? obj2 = RemoveActor;
		if (obj2 != null)
		{
			obj2.MoveTo((nint)(&ptr->RemoveActor));
		}
		TArray<int>? obj3 = RemoveActorIds;
		if (obj3 != null)
		{
			obj3.MoveTo((nint)(&ptr->RemoveActorIds));
		}
		ptr->Num = Num;
		BroadcastInternal(ptr);
		AddActor?.MoveAssign((nint)(&ptr->AddActor));
		RemoveActor?.MoveAssign((nint)(&ptr->RemoveActor));
		RemoveActorIds?.MoveAssign((nint)(&ptr->RemoveActorIds));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FOnPerceptionEventTrigger_ScriptDelegate obj = (target as FOnPerceptionEventTrigger_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<AActor> AddActor = new TArray<AActor>((nint)(&((__FOnPerceptionEventTrigger_DelegateParams*)__Parameters)->AddActor), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		TArray<AActor> RemoveActor = new TArray<AActor>((nint)(&((__FOnPerceptionEventTrigger_DelegateParams*)__Parameters)->RemoveActor), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		TArray<int> RemoveActorIds = new TArray<int>((nint)(&((__FOnPerceptionEventTrigger_DelegateParams*)__Parameters)->RemoveActorIds), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(in AddActor, in RemoveActor, in RemoveActorIds, ((__FOnPerceptionEventTrigger_DelegateParams*)__Parameters)->Num);
		AddActor?.CopyTo((nint)(&((__FOnPerceptionEventTrigger_DelegateParams*)__Parameters)->AddActor));
		RemoveActor?.CopyTo((nint)(&((__FOnPerceptionEventTrigger_DelegateParams*)__Parameters)->RemoveActor));
		RemoveActorIds?.CopyTo((nint)(&((__FOnPerceptionEventTrigger_DelegateParams*)__Parameters)->RemoveActorIds));
	}
}
