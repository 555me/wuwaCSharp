using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FSharpherealConsoleCommandWithArgsDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FSharpherealConsoleCommandWithArgsDelegate_ScriptDelegate(in TArray<string>? Args);

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FSharpherealConsoleCommandWithArgsDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public byte Args;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Sharphereal.SharpherealConsoleCommandWithArgsDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Sharphereal.SharpherealConsoleCommandWithArgsDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSharpherealConsoleCommandWithArgsDelegate()
	{
	}

	public FSharpherealConsoleCommandWithArgsDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealConsoleCommandWithArgsDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as FSharpherealConsoleCommandWithArgsDelegate_ScriptDelegate) ?? ((FSharpherealConsoleCommandWithArgsDelegate_ScriptDelegate)Delegate.CreateDelegate(typeof(FSharpherealConsoleCommandWithArgsDelegate_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(FSharpherealConsoleCommandWithArgsDelegate_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in TArray<string>? Args)
	{
		__FSharpherealConsoleCommandWithArgsDelegate_DelegateParams* ptr = (__FSharpherealConsoleCommandWithArgsDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		TArray<string>? obj = Args;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Args));
		}
		ExecuteInternal(ptr);
		Args?.MoveAssign((nint)(&ptr->Args));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FSharpherealConsoleCommandWithArgsDelegate_ScriptDelegate obj = (target as FSharpherealConsoleCommandWithArgsDelegate_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<string> Args = new TArray<string>((nint)(&((__FSharpherealConsoleCommandWithArgsDelegate_DelegateParams*)__Parameters)->Args), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(in Args);
		Args?.CopyTo((nint)(&((__FSharpherealConsoleCommandWithArgsDelegate_DelegateParams*)__Parameters)->Args));
	}
}
