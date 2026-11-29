using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIExtendToggleAudioWithStateDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FLGUIExtendToggleAudioWithStateDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public EToggleAudioTransitionState State;

		[FieldOffset(8)]
		public FString EventName;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIExtendToggleAudioWithStateDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIExtendToggleAudioWithStateDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIExtendToggleAudioWithStateDelegate()
	{
	}

	public FLGUIExtendToggleAudioWithStateDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIExtendToggleAudioWithStateDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<EToggleAudioTransitionState, string>) ?? ((Action<EToggleAudioTransitionState, string>)Delegate.CreateDelegate(typeof(Action<EToggleAudioTransitionState, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<EToggleAudioTransitionState, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(EToggleAudioTransitionState State, string EventName)
	{
		__FLGUIExtendToggleAudioWithStateDelegate_DelegateParams* ptr = (__FLGUIExtendToggleAudioWithStateDelegate_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->State = State;
		FString.CopyFrom(&ptr->EventName, EventName);
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<EToggleAudioTransitionState, string>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: FString.ToString(&((__FLGUIExtendToggleAudioWithStateDelegate_DelegateParams*)__Parameters)->EventName), arg1: ((__FLGUIExtendToggleAudioWithStateDelegate_DelegateParams*)__Parameters)->State);
	}
}
