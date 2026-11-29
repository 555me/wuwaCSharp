using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnSystemInstancePaused : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnSystemInstancePaused_DelegateParams
	{
		[FieldOffset(0)]
		public nint PSystem;

		[FieldOffset(8)]
		public bool IsPaused;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Niagara.OnSystemInstancePaused__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Niagara.OnSystemInstancePaused__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnSystemInstancePaused()
	{
	}

	public FOnSystemInstancePaused(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnSystemInstancePaused(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UNiagaraComponent, bool>) ?? ((Action<UNiagaraComponent, bool>)Delegate.CreateDelegate(typeof(Action<UNiagaraComponent, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UNiagaraComponent?, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<UNiagaraComponent?, bool> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UNiagaraComponent? PSystem, bool IsPaused)
	{
		__FOnSystemInstancePaused_DelegateParams* ptr = (__FOnSystemInstancePaused_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->PSystem = PSystem?.NativePtr ?? IntPtr.Zero;
		ptr->IsPaused = IsPaused;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UNiagaraComponent, bool> obj = (target as Action<UNiagaraComponent, bool>) ?? throw new ArgumentException(target?.GetType().ToString());
		UNiagaraComponent orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UNiagaraComponent>(((__FOnSystemInstancePaused_DelegateParams*)__Parameters)->PSystem);
		obj(orCreateUObjectByNativePointer, ((__FOnSystemInstancePaused_DelegateParams*)__Parameters)->IsPaused);
	}
}
