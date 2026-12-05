using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnSystemPausedDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnSystemPausedDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public nint NiagaraComponent;

		[FieldOffset(8)]
		public bool IsPaused;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.OnSystemPausedDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.OnSystemPausedDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnSystemPausedDelegate()
	{
	}

	public FOnSystemPausedDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnSystemPausedDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<UNiagaraComponent, bool>) ?? ((Action<UNiagaraComponent, bool>)Delegate.CreateDelegate(typeof(Action<UNiagaraComponent, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<UNiagaraComponent?, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(UNiagaraComponent? NiagaraComponent, bool IsPaused)
	{
		__FOnSystemPausedDelegate_DelegateParams* ptr = (__FOnSystemPausedDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->NiagaraComponent = NiagaraComponent?.NativePtr ?? IntPtr.Zero;
		ptr->IsPaused = IsPaused;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UNiagaraComponent, bool> obj = (target as Action<UNiagaraComponent, bool>) ?? throw new ArgumentException(target?.GetType().ToString());
		UNiagaraComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UNiagaraComponent>(((__FOnSystemPausedDelegate_DelegateParams*)__Parameters)->NiagaraComponent);
		obj(orCreateUObjectByNativePointer, ((__FOnSystemPausedDelegate_DelegateParams*)__Parameters)->IsPaused);
	}
}
