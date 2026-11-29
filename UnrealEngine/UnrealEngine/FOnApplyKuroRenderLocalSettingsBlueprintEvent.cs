using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnApplyKuroRenderLocalSettingsBlueprintEvent : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	private ref struct __FOnApplyKuroRenderLocalSettingsBlueprintEvent_DelegateParams
	{
		[FieldOffset(0)]
		public int LocalIndex;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroRenderingRuntimeBPPlugin.OnApplyKuroRenderLocalSettingsBlueprintEvent__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroRenderingRuntimeBPPlugin.OnApplyKuroRenderLocalSettingsBlueprintEvent__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnApplyKuroRenderLocalSettingsBlueprintEvent()
	{
	}

	public FOnApplyKuroRenderLocalSettingsBlueprintEvent(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnApplyKuroRenderLocalSettingsBlueprintEvent(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<int>) ?? ((Action<int>)Delegate.CreateDelegate(typeof(Action<int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<int> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(int LocalIndex)
	{
		__FOnApplyKuroRenderLocalSettingsBlueprintEvent_DelegateParams* ptr = (__FOnApplyKuroRenderLocalSettingsBlueprintEvent_DelegateParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->LocalIndex = LocalIndex;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnApplyKuroRenderLocalSettingsBlueprintEvent_DelegateParams*)__Parameters)->LocalIndex);
	}
}
