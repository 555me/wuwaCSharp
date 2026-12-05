using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FSDKGetSharePlatformDelegate : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 40)]
	private ref struct __FSDKGetSharePlatformDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public int code;

		[FieldOffset(8)]
		public FString value;

		[FieldOffset(24)]
		public FString msg;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSDK.SDKGetSharePlatformDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSDK.SDKGetSharePlatformDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSDKGetSharePlatformDelegate()
	{
	}

	public FSDKGetSharePlatformDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSDKGetSharePlatformDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<int, string, string>) ?? ((Action<int, string, string>)Delegate.CreateDelegate(typeof(Action<int, string, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<int, string, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<int, string, string> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(int code, string value, string msg)
	{
		__FSDKGetSharePlatformDelegate_DelegateParams* ptr = (__FSDKGetSharePlatformDelegate_DelegateParams*)(((long)stackalloc byte[55] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->code = code;
		FString.CopyFrom(&ptr->value, value);
		FString.CopyFrom(&ptr->msg, msg);
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, string, string>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: FString.ToString(&((__FSDKGetSharePlatformDelegate_DelegateParams*)__Parameters)->value), arg3: FString.ToString(&((__FSDKGetSharePlatformDelegate_DelegateParams*)__Parameters)->msg), arg1: ((__FSDKGetSharePlatformDelegate_DelegateParams*)__Parameters)->code);
	}
}
