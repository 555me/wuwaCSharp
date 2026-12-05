using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnCharacterShadowConfigChanged : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	private ref struct __FOnCharacterShadowConfigChanged_DelegateParams
	{
		[FieldOffset(0)]
		public FName CVarName;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.OnCharacterShadowConfigChanged__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroRenderingRuntimeBPPlugin.OnCharacterShadowConfigChanged__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnCharacterShadowConfigChanged()
	{
	}

	public FOnCharacterShadowConfigChanged(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnCharacterShadowConfigChanged(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FName>) ?? ((Action<FName>)Delegate.CreateDelegate(typeof(Action<FName>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FName> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(FName CVarName)
	{
		__FOnCharacterShadowConfigChanged_DelegateParams* ptr = (__FOnCharacterShadowConfigChanged_DelegateParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->CVarName = CVarName;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<FName>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnCharacterShadowConfigChanged_DelegateParams*)__Parameters)->CVarName);
	}
}
