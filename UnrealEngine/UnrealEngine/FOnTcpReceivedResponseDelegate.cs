using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnTcpReceivedResponseDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FOnTcpReceivedResponseDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public int SeqNo;

		[FieldOffset(4)]
		public short RpdId;

		[FieldOffset(6)]
		public ushort MessageId;

		[FieldOffset(8)]
		public FArrayBuffer MessageBuffer;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroNetwork.OnTcpReceivedResponseDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroNetwork.OnTcpReceivedResponseDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnTcpReceivedResponseDelegate()
	{
	}

	public FOnTcpReceivedResponseDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnTcpReceivedResponseDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int, short, ushort, FArrayBuffer>) ?? ((Action<int, short, ushort, FArrayBuffer>)Delegate.CreateDelegate(typeof(Action<int, short, ushort, FArrayBuffer>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int, short, ushort, FArrayBuffer> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int SeqNo, short RpdId, ushort MessageId, FArrayBuffer MessageBuffer)
	{
		__FOnTcpReceivedResponseDelegate_DelegateParams* ptr = (__FOnTcpReceivedResponseDelegate_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->SeqNo = SeqNo;
		ptr->RpdId = RpdId;
		ptr->MessageId = MessageId;
		ptr->MessageBuffer = MessageBuffer;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, short, ushort, FArrayBuffer>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnTcpReceivedResponseDelegate_DelegateParams*)__Parameters)->SeqNo, ((__FOnTcpReceivedResponseDelegate_DelegateParams*)__Parameters)->RpdId, ((__FOnTcpReceivedResponseDelegate_DelegateParams*)__Parameters)->MessageId, ((__FOnTcpReceivedResponseDelegate_DelegateParams*)__Parameters)->MessageBuffer);
	}
}
