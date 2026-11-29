using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FGetCurrentTemperatureDataDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	private ref struct __FGetCurrentTemperatureDataDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public bool bResult;

		[FieldOffset(4)]
		public float CurrentTemperature;

		[FieldOffset(8)]
		public float TempBudget;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroPerformance.GetCurrentTemperatureDataDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroPerformance.GetCurrentTemperatureDataDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FGetCurrentTemperatureDataDelegate()
	{
	}

	public FGetCurrentTemperatureDataDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGetCurrentTemperatureDataDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<bool, float, float>) ?? ((Action<bool, float, float>)Delegate.CreateDelegate(typeof(Action<bool, float, float>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<bool, float, float> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(bool bResult, float CurrentTemperature, float TempBudget)
	{
		__FGetCurrentTemperatureDataDelegate_DelegateParams* ptr = (__FGetCurrentTemperatureDataDelegate_DelegateParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->bResult = bResult;
		ptr->CurrentTemperature = CurrentTemperature;
		ptr->TempBudget = TempBudget;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, float, float>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FGetCurrentTemperatureDataDelegate_DelegateParams*)__Parameters)->bResult, ((__FGetCurrentTemperatureDataDelegate_DelegateParams*)__Parameters)->CurrentTemperature, ((__FGetCurrentTemperatureDataDelegate_DelegateParams*)__Parameters)->TempBudget);
	}
}
