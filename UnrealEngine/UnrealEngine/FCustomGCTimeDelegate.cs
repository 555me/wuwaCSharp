using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FCustomGCTimeDelegate : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FCustomGCTimeDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public float MBFree;

		[FieldOffset(4)]
		public float ExtraDevelopmentMemorySize;

		[FieldOffset(8)]
		public int NumObjects;

		[FieldOffset(12)]
		public float __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroUtility.CustomGCTimeDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroUtility.CustomGCTimeDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FCustomGCTimeDelegate()
	{
	}

	public FCustomGCTimeDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FCustomGCTimeDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<float, float, int, float>) ?? ((Func<float, float, int, float>)Delegate.CreateDelegate(typeof(Func<float, float, int, float>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<float, float, int, float> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe float Execute(float MBFree, float ExtraDevelopmentMemorySize, int NumObjects)
	{
		__FCustomGCTimeDelegate_DelegateParams* ptr = (__FCustomGCTimeDelegate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->MBFree = MBFree;
		ptr->ExtraDevelopmentMemorySize = ExtraDevelopmentMemorySize;
		ptr->NumObjects = NumObjects;
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		float _Result = ((target as Func<float, float, int, float>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FCustomGCTimeDelegate_DelegateParams*)__Parameters)->MBFree, ((__FCustomGCTimeDelegate_DelegateParams*)__Parameters)->ExtraDevelopmentMemorySize, ((__FCustomGCTimeDelegate_DelegateParams*)__Parameters)->NumObjects);
		((__FCustomGCTimeDelegate_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
