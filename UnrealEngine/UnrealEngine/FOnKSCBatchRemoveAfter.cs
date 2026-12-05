using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnKSCBatchRemoveAfter : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnKSCBatchRemoveAfter_ScriptDelegate(in TArray<FKSC_RemoveContext>? RemoveContext);

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnKSCBatchRemoveAfter_DelegateParams
	{
		[FieldOffset(0)]
		public byte RemoveContext;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSimpleCombat.OnKSCBatchRemoveAfter__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSimpleCombat.OnKSCBatchRemoveAfter__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnKSCBatchRemoveAfter()
	{
	}

	public FOnKSCBatchRemoveAfter(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnKSCBatchRemoveAfter(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as FOnKSCBatchRemoveAfter_ScriptDelegate) ?? ((FOnKSCBatchRemoveAfter_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnKSCBatchRemoveAfter_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(FOnKSCBatchRemoveAfter_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in TArray<FKSC_RemoveContext>? RemoveContext)
	{
		__FOnKSCBatchRemoveAfter_DelegateParams* ptr = (__FOnKSCBatchRemoveAfter_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		TArray<FKSC_RemoveContext>? obj = RemoveContext;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->RemoveContext));
		}
		ExecuteInternal(ptr);
		RemoveContext?.MoveAssign((nint)(&ptr->RemoveContext));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FOnKSCBatchRemoveAfter_ScriptDelegate obj = (target as FOnKSCBatchRemoveAfter_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<FKSC_RemoveContext> RemoveContext = new TArray<FKSC_RemoveContext>((nint)(&((__FOnKSCBatchRemoveAfter_DelegateParams*)__Parameters)->RemoveContext), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(in RemoveContext);
		RemoveContext?.CopyTo((nint)(&((__FOnKSCBatchRemoveAfter_DelegateParams*)__Parameters)->RemoveContext));
	}
}
