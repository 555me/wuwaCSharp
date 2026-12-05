using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnReceivedTcpExceptionDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	private ref struct __FOnReceivedTcpExceptionDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public uint ErrorCode;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroNetwork.OnReceivedTcpExceptionDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroNetwork.OnReceivedTcpExceptionDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnReceivedTcpExceptionDelegate()
	{
	}

	public FOnReceivedTcpExceptionDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnReceivedTcpExceptionDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<uint>) ?? ((Action<uint>)Delegate.CreateDelegate(typeof(Action<uint>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<uint> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(uint ErrorCode)
	{
		__FOnReceivedTcpExceptionDelegate_DelegateParams* ptr = (__FOnReceivedTcpExceptionDelegate_DelegateParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->ErrorCode = ErrorCode;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<uint>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnReceivedTcpExceptionDelegate_DelegateParams*)__Parameters)->ErrorCode);
	}
}
