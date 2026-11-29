using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnHoldScoreUpdated : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnHoldScoreUpdated_DelegateParams
	{
		[FieldOffset(0)]
		public int ScoreGained;

		[FieldOffset(4)]
		public int CurrentBeat;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroRhythmGame.OnHoldScoreUpdated__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroRhythmGame.OnHoldScoreUpdated__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnHoldScoreUpdated()
	{
	}

	public FOnHoldScoreUpdated(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnHoldScoreUpdated(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<int, int>) ?? ((Action<int, int>)Delegate.CreateDelegate(typeof(Action<int, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<int, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<int, int> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(int ScoreGained, int CurrentBeat)
	{
		__FOnHoldScoreUpdated_DelegateParams* ptr = (__FOnHoldScoreUpdated_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->ScoreGained = ScoreGained;
		ptr->CurrentBeat = CurrentBeat;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnHoldScoreUpdated_DelegateParams*)__Parameters)->ScoreGained, ((__FOnHoldScoreUpdated_DelegateParams*)__Parameters)->CurrentBeat);
	}
}
