using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnPostSended : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnPostSended_ScriptDelegate(in TArray<string>? SendedFiles);

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnPostSended_DelegateParams
	{
		[FieldOffset(0)]
		public byte SendedFiles;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.OnPostSended__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.OnPostSended__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnPostSended()
	{
	}

	public FOnPostSended(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnPostSended(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as FOnPostSended_ScriptDelegate) ?? ((FOnPostSended_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnPostSended_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(FOnPostSended_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(in TArray<string>? SendedFiles)
	{
		__FOnPostSended_DelegateParams* ptr = (__FOnPostSended_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		TArray<string>? obj = SendedFiles;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->SendedFiles));
		}
		ExecuteInternal(ptr);
		SendedFiles?.MoveAssign((nint)(&ptr->SendedFiles));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FOnPostSended_ScriptDelegate obj = (target as FOnPostSended_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<string> SendedFiles = new TArray<string>((nint)(&((__FOnPostSended_DelegateParams*)__Parameters)->SendedFiles), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(in SendedFiles);
		SendedFiles?.CopyTo((nint)(&((__FOnPostSended_DelegateParams*)__Parameters)->SendedFiles));
	}
}
