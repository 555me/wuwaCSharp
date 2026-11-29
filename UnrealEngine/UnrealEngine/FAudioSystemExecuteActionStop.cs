using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FAudioSystemExecuteActionStop : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FAudioSystemExecuteActionStop_DelegateParams
	{
		[FieldOffset(0)]
		public int EventHandle;

		[FieldOffset(4)]
		public float FadeOutTime;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.AudioSystemExecuteActionStop__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.AudioSystemExecuteActionStop__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FAudioSystemExecuteActionStop()
	{
	}

	public FAudioSystemExecuteActionStop(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FAudioSystemExecuteActionStop(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int, float>) ?? ((Action<int, float>)Delegate.CreateDelegate(typeof(Action<int, float>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int, float> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int EventHandle, float FadeOutTime)
	{
		__FAudioSystemExecuteActionStop_DelegateParams* ptr = (__FAudioSystemExecuteActionStop_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->EventHandle = EventHandle;
		ptr->FadeOutTime = FadeOutTime;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, float>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FAudioSystemExecuteActionStop_DelegateParams*)__Parameters)->EventHandle, ((__FAudioSystemExecuteActionStop_DelegateParams*)__Parameters)->FadeOutTime);
	}
}
