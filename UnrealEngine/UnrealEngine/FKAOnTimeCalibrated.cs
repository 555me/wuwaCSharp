using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FKAOnTimeCalibrated : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	private ref struct __FKAOnTimeCalibrated_DelegateParams
	{
		[FieldOffset(0)]
		public int Index;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KRDataAnalyticsPlugin.KAOnTimeCalibrated__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KRDataAnalyticsPlugin.KAOnTimeCalibrated__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKAOnTimeCalibrated()
	{
	}

	public FKAOnTimeCalibrated(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKAOnTimeCalibrated(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<int>) ?? ((Action<int>)Delegate.CreateDelegate(typeof(Action<int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(int Index)
	{
		__FKAOnTimeCalibrated_DelegateParams* ptr = (__FKAOnTimeCalibrated_DelegateParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Index = Index;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FKAOnTimeCalibrated_DelegateParams*)__Parameters)->Index);
	}
}
