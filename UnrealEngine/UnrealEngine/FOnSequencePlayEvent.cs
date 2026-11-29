using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnSequencePlayEvent : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 32)]
	private ref struct __FOnSequencePlayEvent_DelegateParams
	{
		[FieldOffset(0)]
		public FString sequenceName;

		[FieldOffset(16)]
		public FString eventName;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.OnSequencePlayEvent__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.OnSequencePlayEvent__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnSequencePlayEvent()
	{
	}

	public FOnSequencePlayEvent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnSequencePlayEvent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<string, string>) ?? ((Action<string, string>)Delegate.CreateDelegate(typeof(Action<string, string>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<string, string> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(string sequenceName, string eventName)
	{
		__FOnSequencePlayEvent_DelegateParams* ptr = (__FOnSequencePlayEvent_DelegateParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->sequenceName, sequenceName);
		FString.CopyFrom(&ptr->eventName, eventName);
		ExecuteInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<string, string> obj = (target as Action<string, string>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FOnSequencePlayEvent_DelegateParams*)__Parameters)->sequenceName);
		string arg2 = FString.ToString(&((__FOnSequencePlayEvent_DelegateParams*)__Parameters)->eventName);
		obj(arg, arg2);
	}
}
