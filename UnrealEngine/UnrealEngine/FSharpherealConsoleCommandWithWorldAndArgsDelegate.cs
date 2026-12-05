using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FSharpherealConsoleCommandWithWorldAndArgsDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FSharpherealConsoleCommandWithWorldAndArgsDelegate_ScriptDelegate(in TArray<string>? Args, UWorld? World);

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FSharpherealConsoleCommandWithWorldAndArgsDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public byte Args;

		[FieldOffset(16)]
		public nint World;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Sharphereal.SharpherealConsoleCommandWithWorldAndArgsDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Sharphereal.SharpherealConsoleCommandWithWorldAndArgsDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSharpherealConsoleCommandWithWorldAndArgsDelegate()
	{
	}

	public FSharpherealConsoleCommandWithWorldAndArgsDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealConsoleCommandWithWorldAndArgsDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as FSharpherealConsoleCommandWithWorldAndArgsDelegate_ScriptDelegate) ?? ((FSharpherealConsoleCommandWithWorldAndArgsDelegate_ScriptDelegate)Delegate.CreateDelegate(typeof(FSharpherealConsoleCommandWithWorldAndArgsDelegate_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(FSharpherealConsoleCommandWithWorldAndArgsDelegate_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in TArray<string>? Args, UWorld? World)
	{
		__FSharpherealConsoleCommandWithWorldAndArgsDelegate_DelegateParams* ptr = (__FSharpherealConsoleCommandWithWorldAndArgsDelegate_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		TArray<string>? obj = Args;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Args));
		}
		ptr->World = World?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		Args?.MoveAssign((nint)(&ptr->Args));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FSharpherealConsoleCommandWithWorldAndArgsDelegate_ScriptDelegate obj = (target as FSharpherealConsoleCommandWithWorldAndArgsDelegate_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<string> Args = new TArray<string>((nint)(&((__FSharpherealConsoleCommandWithWorldAndArgsDelegate_DelegateParams*)__Parameters)->Args), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		UWorld orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UWorld>(((__FSharpherealConsoleCommandWithWorldAndArgsDelegate_DelegateParams*)__Parameters)->World);
		obj(in Args, orCreateUObjectByNativePointer);
		Args?.CopyTo((nint)(&((__FSharpherealConsoleCommandWithWorldAndArgsDelegate_DelegateParams*)__Parameters)->Args));
	}
}
