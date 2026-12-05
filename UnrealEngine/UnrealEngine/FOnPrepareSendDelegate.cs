using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnPrepareSendDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnPrepareSendDelegate_ScriptDelegate(in TArray<string>? FileNames);

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnPrepareSendDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public byte FileNames;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.OnPrepareSendDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.OnPrepareSendDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnPrepareSendDelegate()
	{
	}

	public FOnPrepareSendDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnPrepareSendDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as FOnPrepareSendDelegate_ScriptDelegate) ?? ((FOnPrepareSendDelegate_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnPrepareSendDelegate_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(FOnPrepareSendDelegate_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in TArray<string>? FileNames)
	{
		__FOnPrepareSendDelegate_DelegateParams* ptr = (__FOnPrepareSendDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		TArray<string>? obj = FileNames;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->FileNames));
		}
		ExecuteInternal(ptr);
		FileNames?.MoveAssign((nint)(&ptr->FileNames));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FOnPrepareSendDelegate_ScriptDelegate obj = (target as FOnPrepareSendDelegate_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<string> FileNames = new TArray<string>((nint)(&((__FOnPrepareSendDelegate_DelegateParams*)__Parameters)->FileNames), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(in FileNames);
		FileNames?.CopyTo((nint)(&((__FOnPrepareSendDelegate_DelegateParams*)__Parameters)->FileNames));
	}
}
