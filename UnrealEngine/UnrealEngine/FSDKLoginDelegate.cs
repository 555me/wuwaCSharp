using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FSDKLoginDelegate : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 88)]
	private ref struct __FSDKLoginDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public byte LoginInfo;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSDK.SDKLoginDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSDK.SDKLoginDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSDKLoginDelegate()
	{
	}

	public FSDKLoginDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSDKLoginDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<FLoginStruct>) ?? ((Action<FLoginStruct>)Delegate.CreateDelegate(typeof(Action<FLoginStruct>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<FLoginStruct> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<FLoginStruct> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(FLoginStruct? LoginInfo)
	{
		__FSDKLoginDelegate_DelegateParams* ptr = (__FSDKLoginDelegate_DelegateParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		if (LoginInfo != null)
		{
			UnrealReflectionUtils.CopyNativeStruct(FLoginStruct.StaticStruct(), (nint)(&ptr->LoginInfo), LoginInfo.NativePtr);
		}
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<FLoginStruct> obj = (target as Action<FLoginStruct>) ?? throw new ArgumentException(target?.GetType().ToString());
		FLoginStruct obj2 = new FLoginStruct((nint)(&((__FSDKLoginDelegate_DelegateParams*)__Parameters)->LoginInfo), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(obj2);
	}
}
