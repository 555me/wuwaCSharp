using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FGetTickedPerformanceReportAndAdviceDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 52)]
	private ref struct __FGetTickedPerformanceReportAndAdviceDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public FKuroPerformanceReport PerformanceReport;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroPerformance.GetTickedPerformanceReportAndAdviceDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroPerformance.GetTickedPerformanceReportAndAdviceDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FGetTickedPerformanceReportAndAdviceDelegate()
	{
	}

	public FGetTickedPerformanceReportAndAdviceDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FGetTickedPerformanceReportAndAdviceDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<FKuroPerformanceReport>) ?? ((Action<FKuroPerformanceReport>)Delegate.CreateDelegate(typeof(Action<FKuroPerformanceReport>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<FKuroPerformanceReport> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(FKuroPerformanceReport PerformanceReport)
	{
		__FGetTickedPerformanceReportAndAdviceDelegate_DelegateParams* ptr = (__FGetTickedPerformanceReportAndAdviceDelegate_DelegateParams*)(((long)stackalloc byte[67] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->PerformanceReport = PerformanceReport;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<FKuroPerformanceReport>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FGetTickedPerformanceReportAndAdviceDelegate_DelegateParams*)__Parameters)->PerformanceReport);
	}
}
