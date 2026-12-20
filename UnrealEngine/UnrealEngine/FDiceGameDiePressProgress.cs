using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FDiceGameDiePressProgress : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FDiceGameDiePressProgress_DelegateParams
	{
		[FieldOffset(0)]
		public long IncId;

		[FieldOffset(8)]
		public float Progress;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroMagicDice.DiceGameDiePressProgress__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroMagicDice.DiceGameDiePressProgress__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FDiceGameDiePressProgress()
	{
	}

	public FDiceGameDiePressProgress(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FDiceGameDiePressProgress(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<long, float>) ?? ((Action<long, float>)Delegate.CreateDelegate(typeof(Action<long, float>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<long, float> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<long, float> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(long IncId, float Progress)
	{
		__FDiceGameDiePressProgress_DelegateParams* ptr = (__FDiceGameDiePressProgress_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->IncId = IncId;
		ptr->Progress = Progress;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<long, float>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FDiceGameDiePressProgress_DelegateParams*)__Parameters)->IncId, ((__FDiceGameDiePressProgress_DelegateParams*)__Parameters)->Progress);
	}
}
