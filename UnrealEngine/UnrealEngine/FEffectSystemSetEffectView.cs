using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FEffectSystemSetEffectView : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FEffectSystemSetEffectView_DelegateParams
	{
		[FieldOffset(0)]
		public nint Actor;

		[FieldOffset(8)]
		public int EffectId;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.EffectSystemSetEffectView__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.EffectSystemSetEffectView__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FEffectSystemSetEffectView()
	{
	}

	public FEffectSystemSetEffectView(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FEffectSystemSetEffectView(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<AActor, int>) ?? ((Action<AActor, int>)Delegate.CreateDelegate(typeof(Action<AActor, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<AActor?, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(AActor? Actor, int EffectId)
	{
		__FEffectSystemSetEffectView_DelegateParams* ptr = (__FEffectSystemSetEffectView_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Actor = Actor?.NativePtr ?? IntPtr.Zero;
		ptr->EffectId = EffectId;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<AActor, int> obj = (target as Action<AActor, int>) ?? throw new ArgumentException(target?.GetType().ToString());
		AActor orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FEffectSystemSetEffectView_DelegateParams*)__Parameters)->Actor);
		obj(orCreateUObjectByNativePointer, ((__FEffectSystemSetEffectView_DelegateParams*)__Parameters)->EffectId);
	}
}
