using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLogDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	private ref struct __FLogDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public FName Category;

		[FieldOffset(12)]
		public int Verbosity;

		[FieldOffset(16)]
		public FString Format;

		[FieldOffset(32)]
		public FString Message;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroLogAnalyzer.LogDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroLogAnalyzer.LogDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLogDelegate()
	{
	}

	public FLogDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLogDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FName, int, string, string>) ?? ((Action<FName, int, string, string>)Delegate.CreateDelegate(typeof(Action<FName, int, string, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FName, int, string, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in FName Category, int Verbosity, string Format, string Message)
	{
		__FLogDelegate_DelegateParams* ptr = (__FLogDelegate_DelegateParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Category = Category;
		ptr->Verbosity = Verbosity;
		FString.CopyFrom(&ptr->Format, Format);
		FString.CopyFrom(&ptr->Message, Message);
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<FName, int, string, string>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg3: FString.ToString(&((__FLogDelegate_DelegateParams*)__Parameters)->Format), arg4: FString.ToString(&((__FLogDelegate_DelegateParams*)__Parameters)->Message), arg1: ((__FLogDelegate_DelegateParams*)__Parameters)->Category, arg2: ((__FLogDelegate_DelegateParams*)__Parameters)->Verbosity);
	}
}
