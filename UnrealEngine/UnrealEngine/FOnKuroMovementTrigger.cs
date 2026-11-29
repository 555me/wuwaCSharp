using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnKuroMovementTrigger : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnKuroMovementTrigger_ScriptDelegate(in TArray<FOverlapActorRecord>? Records);

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnKuroMovementTrigger_DelegateParams
	{
		[FieldOffset(0)]
		public byte Records;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroMovement.OnKuroMovementTrigger__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroMovement.OnKuroMovementTrigger__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnKuroMovementTrigger()
	{
	}

	public FOnKuroMovementTrigger(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnKuroMovementTrigger(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as FOnKuroMovementTrigger_ScriptDelegate) ?? ((FOnKuroMovementTrigger_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnKuroMovementTrigger_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(FOnKuroMovementTrigger_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(FOnKuroMovementTrigger_ScriptDelegate Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(in TArray<FOverlapActorRecord>? Records)
	{
		__FOnKuroMovementTrigger_DelegateParams* ptr = (__FOnKuroMovementTrigger_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		TArray<FOverlapActorRecord>? obj = Records;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Records));
		}
		BroadcastInternal(ptr);
		Records?.MoveAssign((nint)(&ptr->Records));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FOnKuroMovementTrigger_ScriptDelegate obj = (target as FOnKuroMovementTrigger_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<FOverlapActorRecord> Records = new TArray<FOverlapActorRecord>((nint)(&((__FOnKuroMovementTrigger_DelegateParams*)__Parameters)->Records), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(in Records);
		Records?.CopyTo((nint)(&((__FOnKuroMovementTrigger_DelegateParams*)__Parameters)->Records));
	}
}
