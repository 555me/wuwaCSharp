using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FDiceGameOperationMilestone : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FDiceGameOperationMilestone_DelegateParams
	{
		[FieldOffset(0)]
		public int SessionToken;

		[FieldOffset(8)]
		public long OperationId;

		[FieldOffset(16)]
		public int Milestone;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroMagicDice.DiceGameOperationMilestone__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroMagicDice.DiceGameOperationMilestone__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FDiceGameOperationMilestone()
	{
	}

	public FDiceGameOperationMilestone(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FDiceGameOperationMilestone(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<int, long, int>) ?? ((Action<int, long, int>)Delegate.CreateDelegate(typeof(Action<int, long, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<int, long, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<int, long, int> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(int SessionToken, long OperationId, int Milestone)
	{
		__FDiceGameOperationMilestone_DelegateParams* ptr = (__FDiceGameOperationMilestone_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->SessionToken = SessionToken;
		ptr->OperationId = OperationId;
		ptr->Milestone = Milestone;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, long, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FDiceGameOperationMilestone_DelegateParams*)__Parameters)->SessionToken, ((__FDiceGameOperationMilestone_DelegateParams*)__Parameters)->OperationId, ((__FDiceGameOperationMilestone_DelegateParams*)__Parameters)->Milestone);
	}
}
