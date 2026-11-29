using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FSDKPaymentDelegate : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 72)]
	private ref struct __FSDKPaymentDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public byte PaymentInfo;

		[FieldOffset(56)]
		public FString str;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSDK.SDKPaymentDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSDK.SDKPaymentDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSDKPaymentDelegate()
	{
	}

	public FSDKPaymentDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSDKPaymentDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<FPaymentStruct, string>) ?? ((Action<FPaymentStruct, string>)Delegate.CreateDelegate(typeof(Action<FPaymentStruct, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<FPaymentStruct, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<FPaymentStruct, string> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(FPaymentStruct? PaymentInfo, string str)
	{
		__FSDKPaymentDelegate_DelegateParams* ptr = (__FSDKPaymentDelegate_DelegateParams*)(((long)stackalloc byte[87] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		if (PaymentInfo != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FPaymentStruct.StaticStruct(), (nint)(&ptr->PaymentInfo), PaymentInfo.NativePtr);
		}
		FString.CopyFrom(&ptr->str, str);
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<FPaymentStruct, string> obj = (target as Action<FPaymentStruct, string>) ?? throw new ArgumentException(target?.GetType().ToString());
		FPaymentStruct arg = new FPaymentStruct((nint)(&((__FSDKPaymentDelegate_DelegateParams*)__Parameters)->PaymentInfo), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		string arg2 = FString.ToString(&((__FSDKPaymentDelegate_DelegateParams*)__Parameters)->str);
		obj(arg, arg2);
	}
}
