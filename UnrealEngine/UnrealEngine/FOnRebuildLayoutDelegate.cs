using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnRebuildLayoutDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnRebuildLayoutDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public nint Layout;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/LGUI.OnRebuildLayoutDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/LGUI.OnRebuildLayoutDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnRebuildLayoutDelegate()
	{
	}

	public FOnRebuildLayoutDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnRebuildLayoutDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<UUILayoutBase>) ?? ((Action<UUILayoutBase>)Delegate.CreateDelegate(typeof(Action<UUILayoutBase>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<UUILayoutBase?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(UUILayoutBase? Layout)
	{
		__FOnRebuildLayoutDelegate_DelegateParams* ptr = (__FOnRebuildLayoutDelegate_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Layout = Layout?.NativePtr ?? IntPtr.Zero;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UUILayoutBase> obj = (target as Action<UUILayoutBase>) ?? throw new ArgumentException(target?.GetType().ToString());
		UUILayoutBase orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UUILayoutBase>(((__FOnRebuildLayoutDelegate_DelegateParams*)__Parameters)->Layout);
		obj(orCreateUObjectByNativePointer);
	}
}
