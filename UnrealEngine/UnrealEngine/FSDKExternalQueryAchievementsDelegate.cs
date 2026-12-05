using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FSDKExternalQueryAchievementsDelegate : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FSDKExternalQueryAchievementsDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public bool result;

		[FieldOffset(8)]
		public byte data;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSDK.SDKExternalQueryAchievementsDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSDK.SDKExternalQueryAchievementsDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSDKExternalQueryAchievementsDelegate()
	{
	}

	public FSDKExternalQueryAchievementsDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSDKExternalQueryAchievementsDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<bool, TArray<FAchievementStruct>>) ?? ((Action<bool, TArray<FAchievementStruct>>)Delegate.CreateDelegate(typeof(Action<bool, TArray<FAchievementStruct>>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<bool, TArray<FAchievementStruct>> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<bool, TArray<FAchievementStruct>> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(bool result, TArray<FAchievementStruct>? data)
	{
		__FSDKExternalQueryAchievementsDelegate_DelegateParams* ptr = (__FSDKExternalQueryAchievementsDelegate_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->result = result;
		data?.CopyTo((nint)(&ptr->data));
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<bool, TArray<FAchievementStruct>>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: new TArray<FAchievementStruct>((nint)(&((__FSDKExternalQueryAchievementsDelegate_DelegateParams*)__Parameters)->data), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg1: ((__FSDKExternalQueryAchievementsDelegate_DelegateParams*)__Parameters)->result);
	}
}
