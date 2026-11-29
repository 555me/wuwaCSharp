using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FDNSResolutionDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FDNSResolutionDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public int ErrorCode;

		[FieldOffset(8)]
		public byte IpList;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroNetwork.DNSResolutionDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroNetwork.DNSResolutionDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FDNSResolutionDelegate()
	{
	}

	public FDNSResolutionDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FDNSResolutionDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int, TArray<string>>) ?? ((Action<int, TArray<string>>)Delegate.CreateDelegate(typeof(Action<int, TArray<string>>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int, TArray<string>> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int ErrorCode, TArray<string>? IpList)
	{
		__FDNSResolutionDelegate_DelegateParams* ptr = (__FDNSResolutionDelegate_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->ErrorCode = ErrorCode;
		IpList?.CopyTo((nint)(&ptr->IpList));
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, TArray<string>>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: new TArray<string>((nint)(&((__FDNSResolutionDelegate_DelegateParams*)__Parameters)->IpList), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg1: ((__FDNSResolutionDelegate_DelegateParams*)__Parameters)->ErrorCode);
	}
}
