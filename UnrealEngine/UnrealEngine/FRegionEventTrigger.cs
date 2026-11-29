using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FRegionEventTrigger : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FRegionEventTrigger_DelegateParams
	{
		[FieldOffset(0)]
		public bool IsInRegion;

		[FieldOffset(8)]
		public nint Target;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroComponent.RegionEventTrigger__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroComponent.RegionEventTrigger__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FRegionEventTrigger()
	{
	}

	public FRegionEventTrigger(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FRegionEventTrigger(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<bool, AActor>) ?? ((Action<bool, AActor>)Delegate.CreateDelegate(typeof(Action<bool, AActor>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<bool, AActor?> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<bool, AActor?> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(bool IsInRegion, AActor? Target)
	{
		__FRegionEventTrigger_DelegateParams* ptr = (__FRegionEventTrigger_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->IsInRegion = IsInRegion;
		ptr->Target = Target?.NativePtr ?? IntPtr.Zero;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, AActor>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(((__FRegionEventTrigger_DelegateParams*)__Parameters)->Target), arg1: ((__FRegionEventTrigger_DelegateParams*)__Parameters)->IsInRegion);
	}
}
