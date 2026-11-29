using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FDiceGameBridgeDiePressProgress : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FDiceGameBridgeDiePressProgress_DelegateParams
	{
		[FieldOffset(0)]
		public long IncId;

		[FieldOffset(8)]
		public float Progress;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroMagicDice.DiceGameBridgeDiePressProgress__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroMagicDice.DiceGameBridgeDiePressProgress__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FDiceGameBridgeDiePressProgress()
	{
	}

	public FDiceGameBridgeDiePressProgress(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FDiceGameBridgeDiePressProgress(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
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
		__FDiceGameBridgeDiePressProgress_DelegateParams* ptr = (__FDiceGameBridgeDiePressProgress_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->IncId = IncId;
		ptr->Progress = Progress;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<long, float>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FDiceGameBridgeDiePressProgress_DelegateParams*)__Parameters)->IncId, ((__FDiceGameBridgeDiePressProgress_DelegateParams*)__Parameters)->Progress);
	}
}
