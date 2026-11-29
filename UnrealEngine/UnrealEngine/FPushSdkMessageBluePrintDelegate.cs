using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FPushSdkMessageBluePrintDelegate : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FPushSdkMessageBluePrintDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public FString source;

		[FieldOffset(16)]
		public FString result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroPushSdk.PushSdkMessageBluePrintDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroPushSdk.PushSdkMessageBluePrintDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FPushSdkMessageBluePrintDelegate()
	{
	}

	public FPushSdkMessageBluePrintDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FPushSdkMessageBluePrintDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<string, string>) ?? ((Action<string, string>)Delegate.CreateDelegate(typeof(Action<string, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<string, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<string, string> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(string source, string result)
	{
		__FPushSdkMessageBluePrintDelegate_DelegateParams* ptr = (__FPushSdkMessageBluePrintDelegate_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->source, source);
		FString.CopyFrom(&ptr->result, result);
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<string, string> obj = (target as Action<string, string>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FPushSdkMessageBluePrintDelegate_DelegateParams*)__Parameters)->source);
		string arg2 = FString.ToString(&((__FPushSdkMessageBluePrintDelegate_DelegateParams*)__Parameters)->result);
		obj(arg, arg2);
	}
}
