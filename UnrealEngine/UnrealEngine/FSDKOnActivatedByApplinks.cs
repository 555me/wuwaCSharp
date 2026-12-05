using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FSDKOnActivatedByApplinks : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 48)]
	private ref struct __FSDKOnActivatedByApplinks_DelegateParams
	{
		[FieldOffset(0)]
		public FString Host;

		[FieldOffset(16)]
		public FString DeepValue;

		[FieldOffset(32)]
		public FString Source;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSDK.SDKOnActivatedByApplinks__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSDK.SDKOnActivatedByApplinks__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSDKOnActivatedByApplinks()
	{
	}

	public FSDKOnActivatedByApplinks(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSDKOnActivatedByApplinks(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<string, string, string>) ?? ((Action<string, string, string>)Delegate.CreateDelegate(typeof(Action<string, string, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<string, string, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<string, string, string> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(string Host, string DeepValue, string Source)
	{
		__FSDKOnActivatedByApplinks_DelegateParams* ptr = (__FSDKOnActivatedByApplinks_DelegateParams*)(((long)stackalloc byte[63] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->Host, Host);
		FString.CopyFrom(&ptr->DeepValue, DeepValue);
		FString.CopyFrom(&ptr->Source, Source);
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<string, string, string> obj = (target as Action<string, string, string>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FSDKOnActivatedByApplinks_DelegateParams*)__Parameters)->Host);
		string arg2 = FString.ToString(&((__FSDKOnActivatedByApplinks_DelegateParams*)__Parameters)->DeepValue);
		string arg3 = FString.ToString(&((__FSDKOnActivatedByApplinks_DelegateParams*)__Parameters)->Source);
		obj(arg, arg2, arg3);
	}
}
