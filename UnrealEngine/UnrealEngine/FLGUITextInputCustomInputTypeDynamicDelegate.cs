using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FLGUITextInputCustomInputTypeDynamicDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FLGUITextInputCustomInputTypeDynamicDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public FString InString;

		[FieldOffset(16)]
		public bool __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.LGUITextInputCustomInputTypeDynamicDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.LGUITextInputCustomInputTypeDynamicDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FLGUITextInputCustomInputTypeDynamicDelegate()
	{
	}

	public FLGUITextInputCustomInputTypeDynamicDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FLGUITextInputCustomInputTypeDynamicDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<string, bool>) ?? ((Func<string, bool>)Delegate.CreateDelegate(typeof(Func<string, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<string, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe bool Execute(string InString)
	{
		__FLGUITextInputCustomInputTypeDynamicDelegate_DelegateParams* ptr = (__FLGUITextInputCustomInputTypeDynamicDelegate_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		FString.CopyFrom(&ptr->InString, InString);
		ExecuteInternal(ptr);
		bool _Result = ptr->__Result;
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
		return _Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Func<string, bool> obj = (target as Func<string, bool>) ?? throw new ArgumentException(target?.GetType().ToString());
		string arg = FString.ToString(&((__FLGUITextInputCustomInputTypeDynamicDelegate_DelegateParams*)__Parameters)->InString);
		bool _Result = obj(arg);
		((__FLGUITextInputCustomInputTypeDynamicDelegate_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
