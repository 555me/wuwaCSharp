using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FEffectHandleGetEntityModelConfigIdRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FEffectHandleGetEntityModelConfigIdRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(4)]
		public int __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.EffectHandleGetEntityModelConfigIdRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.EffectHandleGetEntityModelConfigIdRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FEffectHandleGetEntityModelConfigIdRetVal()
	{
	}

	public FEffectHandleGetEntityModelConfigIdRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FEffectHandleGetEntityModelConfigIdRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<int, int>) ?? ((Func<int, int>)Delegate.CreateDelegate(typeof(Func<int, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<int, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe int Execute(int EntityId)
	{
		__FEffectHandleGetEntityModelConfigIdRetVal_DelegateParams* ptr = (__FEffectHandleGetEntityModelConfigIdRetVal_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->EntityId = EntityId;
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		int _Result = ((target as Func<int, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FEffectHandleGetEntityModelConfigIdRetVal_DelegateParams*)__Parameters)->EntityId);
		((__FEffectHandleGetEntityModelConfigIdRetVal_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
