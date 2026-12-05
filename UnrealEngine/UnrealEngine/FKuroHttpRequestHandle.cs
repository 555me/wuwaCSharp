using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FKuroHttpRequestHandle : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FKuroHttpRequestHandle_DelegateParams
	{
		[FieldOffset(0)]
		public FString ModuleName;

		[FieldOffset(16)]
		public nint RequestProxy;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroNetwork.KuroHttpRequestHandle__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroNetwork.KuroHttpRequestHandle__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroHttpRequestHandle()
	{
	}

	public FKuroHttpRequestHandle(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroHttpRequestHandle(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<string, UKuroHttpServerRequestProxy>) ?? ((Action<string, UKuroHttpServerRequestProxy>)Delegate.CreateDelegate(typeof(Action<string, UKuroHttpServerRequestProxy>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<string, UKuroHttpServerRequestProxy?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(string ModuleName, UKuroHttpServerRequestProxy? RequestProxy)
	{
		__FKuroHttpRequestHandle_DelegateParams* ptr = (__FKuroHttpRequestHandle_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->ModuleName, ModuleName);
		ptr->RequestProxy = RequestProxy?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<string, UKuroHttpServerRequestProxy> obj = (target as Action<string, UKuroHttpServerRequestProxy>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FKuroHttpRequestHandle_DelegateParams*)__Parameters)->ModuleName);
		UKuroHttpServerRequestProxy orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKuroHttpServerRequestProxy>(((__FKuroHttpRequestHandle_DelegateParams*)__Parameters)->RequestProxy);
		obj(arg, orCreateUObjectByNativePointer);
	}
}
