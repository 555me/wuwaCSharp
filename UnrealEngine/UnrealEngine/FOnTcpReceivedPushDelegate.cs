using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnTcpReceivedPushDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FOnTcpReceivedPushDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public int SeqNo;

		[FieldOffset(4)]
		public ushort MessageId;

		[FieldOffset(8)]
		public FArrayBuffer MessageBuffer;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroNetwork.OnTcpReceivedPushDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroNetwork.OnTcpReceivedPushDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnTcpReceivedPushDelegate()
	{
	}

	public FOnTcpReceivedPushDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnTcpReceivedPushDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int, ushort, FArrayBuffer>) ?? ((Action<int, ushort, FArrayBuffer>)Delegate.CreateDelegate(typeof(Action<int, ushort, FArrayBuffer>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int, ushort, FArrayBuffer> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int SeqNo, ushort MessageId, FArrayBuffer MessageBuffer)
	{
		__FOnTcpReceivedPushDelegate_DelegateParams* ptr = (__FOnTcpReceivedPushDelegate_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->SeqNo = SeqNo;
		ptr->MessageId = MessageId;
		ptr->MessageBuffer = MessageBuffer;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, ushort, FArrayBuffer>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnTcpReceivedPushDelegate_DelegateParams*)__Parameters)->SeqNo, ((__FOnTcpReceivedPushDelegate_DelegateParams*)__Parameters)->MessageId, ((__FOnTcpReceivedPushDelegate_DelegateParams*)__Parameters)->MessageBuffer);
	}
}
