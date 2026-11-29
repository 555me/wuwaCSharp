using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;

namespace UnrealEngine;

public sealed class FOnGameWindowCloseButtonClickedDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public const string __ObjectPath = "/Script/UMG.WidgetBlueprintLibrary:OnGameWindowCloseButtonClickedDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (UWidgetBlueprintLibrary.__OnGameWindowCloseButtonClickedDelegate__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			UWidgetBlueprintLibrary.__OnGameWindowCloseButtonClickedDelegate__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/UMG.WidgetBlueprintLibrary:OnGameWindowCloseButtonClickedDelegate__DelegateSignature");
		}
		return UWidgetBlueprintLibrary.__OnGameWindowCloseButtonClickedDelegate__DelegateSignature_NativeFunctionPtr;
	}

	public FOnGameWindowCloseButtonClickedDelegate()
	{
	}

	public FOnGameWindowCloseButtonClickedDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnGameWindowCloseButtonClickedDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action) ?? ((Action)Delegate.CreateDelegate(typeof(Action), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute()
	{
		ExecuteInternal(null);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action) ?? throw new ArgumentException(target?.GetType().ToString()))();
	}
}
