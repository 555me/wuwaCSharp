using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUIButtonAudioWithStateDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FLGUIButtonAudioWithStateDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public EButtonAudioStateTransferType StateTransfer;

		[FieldOffset(8)]
		public FString EventName;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUIButtonAudioWithStateDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUIButtonAudioWithStateDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUIButtonAudioWithStateDelegate()
	{
	}

	public FLGUIButtonAudioWithStateDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUIButtonAudioWithStateDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<EButtonAudioStateTransferType, string>) ?? ((Action<EButtonAudioStateTransferType, string>)Delegate.CreateDelegate(typeof(Action<EButtonAudioStateTransferType, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<EButtonAudioStateTransferType, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(EButtonAudioStateTransferType StateTransfer, string EventName)
	{
		__FLGUIButtonAudioWithStateDelegate_DelegateParams* ptr = (__FLGUIButtonAudioWithStateDelegate_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->StateTransfer = StateTransfer;
		FString.CopyFrom(&ptr->EventName, EventName);
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<EButtonAudioStateTransferType, string>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: FString.ToString(&((__FLGUIButtonAudioWithStateDelegate_DelegateParams*)__Parameters)->EventName), arg1: ((__FLGUIButtonAudioWithStateDelegate_DelegateParams*)__Parameters)->StateTransfer);
	}
}
