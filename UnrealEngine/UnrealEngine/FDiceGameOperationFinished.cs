using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FDiceGameOperationFinished : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FDiceGameOperationFinished_DelegateParams
	{
		[FieldOffset(0)]
		public int SessionToken;

		[FieldOffset(8)]
		public long OperationId;

		[FieldOffset(16)]
		public int Result;

		[FieldOffset(20)]
		public int Error;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroMagicDice.DiceGameOperationFinished__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroMagicDice.DiceGameOperationFinished__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FDiceGameOperationFinished()
	{
	}

	public FDiceGameOperationFinished(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FDiceGameOperationFinished(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<int, long, int, int>) ?? ((Action<int, long, int, int>)Delegate.CreateDelegate(typeof(Action<int, long, int, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<int, long, int, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<int, long, int, int> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(int SessionToken, long OperationId, int Result, int Error)
	{
		__FDiceGameOperationFinished_DelegateParams* ptr = (__FDiceGameOperationFinished_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->SessionToken = SessionToken;
		ptr->OperationId = OperationId;
		ptr->Result = Result;
		ptr->Error = Error;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, long, int, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FDiceGameOperationFinished_DelegateParams*)__Parameters)->SessionToken, ((__FDiceGameOperationFinished_DelegateParams*)__Parameters)->OperationId, ((__FDiceGameOperationFinished_DelegateParams*)__Parameters)->Result, ((__FDiceGameOperationFinished_DelegateParams*)__Parameters)->Error);
	}
}
