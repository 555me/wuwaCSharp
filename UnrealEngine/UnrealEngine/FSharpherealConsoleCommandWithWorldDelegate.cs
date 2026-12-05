using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FSharpherealConsoleCommandWithWorldDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FSharpherealConsoleCommandWithWorldDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public nint World;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Sharphereal.SharpherealConsoleCommandWithWorldDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Sharphereal.SharpherealConsoleCommandWithWorldDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSharpherealConsoleCommandWithWorldDelegate()
	{
	}

	public FSharpherealConsoleCommandWithWorldDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSharpherealConsoleCommandWithWorldDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<UWorld>) ?? ((Action<UWorld>)Delegate.CreateDelegate(typeof(Action<UWorld>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<UWorld?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(UWorld? World)
	{
		__FSharpherealConsoleCommandWithWorldDelegate_DelegateParams* ptr = (__FSharpherealConsoleCommandWithWorldDelegate_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->World = World?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UWorld> obj = (target as Action<UWorld>) ?? throw new ArgumentException(target?.GetType().ToString());
		UWorld orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UWorld>(((__FSharpherealConsoleCommandWithWorldDelegate_DelegateParams*)__Parameters)->World);
		obj(orCreateUObjectByNativePointer);
	}
}
