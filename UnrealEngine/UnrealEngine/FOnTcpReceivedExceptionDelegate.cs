using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnTcpReceivedExceptionDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FOnTcpReceivedExceptionDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public int SeqNo;

		[FieldOffset(4)]
		public short RpdId;

		[FieldOffset(8)]
		public uint ErrorCode;

		[FieldOffset(16)]
		public FArrayBuffer StringBuffer;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroNetwork.OnTcpReceivedExceptionDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroNetwork.OnTcpReceivedExceptionDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnTcpReceivedExceptionDelegate()
	{
	}

	public FOnTcpReceivedExceptionDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnTcpReceivedExceptionDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int, short, uint, FArrayBuffer>) ?? ((Action<int, short, uint, FArrayBuffer>)Delegate.CreateDelegate(typeof(Action<int, short, uint, FArrayBuffer>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int, short, uint, FArrayBuffer> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int SeqNo, short RpdId, uint ErrorCode, FArrayBuffer StringBuffer)
	{
		__FOnTcpReceivedExceptionDelegate_DelegateParams* ptr = (__FOnTcpReceivedExceptionDelegate_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->SeqNo = SeqNo;
		ptr->RpdId = RpdId;
		ptr->ErrorCode = ErrorCode;
		ptr->StringBuffer = StringBuffer;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, short, uint, FArrayBuffer>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnTcpReceivedExceptionDelegate_DelegateParams*)__Parameters)->SeqNo, ((__FOnTcpReceivedExceptionDelegate_DelegateParams*)__Parameters)->RpdId, ((__FOnTcpReceivedExceptionDelegate_DelegateParams*)__Parameters)->ErrorCode, ((__FOnTcpReceivedExceptionDelegate_DelegateParams*)__Parameters)->StringBuffer);
	}
}
