using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnFileReadAsync : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FOnFileReadAsync_DelegateParams
	{
		[FieldOffset(0)]
		public bool IsSuccess;

		[FieldOffset(8)]
		public FString FileContent;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroEditorRuntime.OnFileReadAsync__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroEditorRuntime.OnFileReadAsync__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnFileReadAsync()
	{
	}

	public FOnFileReadAsync(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnFileReadAsync(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<bool, string>) ?? ((Action<bool, string>)Delegate.CreateDelegate(typeof(Action<bool, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<bool, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(bool IsSuccess, string FileContent)
	{
		__FOnFileReadAsync_DelegateParams* ptr = (__FOnFileReadAsync_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->IsSuccess = IsSuccess;
		FString.CopyFrom(&ptr->FileContent, FileContent);
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, string>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: FString.ToString(&((__FOnFileReadAsync_DelegateParams*)__Parameters)->FileContent), arg1: ((__FOnFileReadAsync_DelegateParams*)__Parameters)->IsSuccess);
	}
}
