using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FKuroRunMapTickDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	private ref struct __FKuroRunMapTickDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public float X;

		[FieldOffset(4)]
		public float Y;

		[FieldOffset(8)]
		public float Z;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.KuroRunMapTickDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.KuroRunMapTickDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroRunMapTickDelegate()
	{
	}

	public FKuroRunMapTickDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroRunMapTickDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<float, float, float>) ?? ((Action<float, float, float>)Delegate.CreateDelegate(typeof(Action<float, float, float>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<float, float, float> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(float X, float Y, float Z)
	{
		__FKuroRunMapTickDelegate_DelegateParams* ptr = (__FKuroRunMapTickDelegate_DelegateParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->X = X;
		ptr->Y = Y;
		ptr->Z = Z;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<float, float, float>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FKuroRunMapTickDelegate_DelegateParams*)__Parameters)->X, ((__FKuroRunMapTickDelegate_DelegateParams*)__Parameters)->Y, ((__FKuroRunMapTickDelegate_DelegateParams*)__Parameters)->Z);
	}
}
