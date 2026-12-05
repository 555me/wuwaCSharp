using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FSDKExternalWriteAchievementsDelegate : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FSDKExternalWriteAchievementsDelegate_DelegateParams
	{
		[FieldOffset(0)]
		public bool result;

		[FieldOffset(8)]
		public byte data;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSDK.SDKExternalWriteAchievementsDelegate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSDK.SDKExternalWriteAchievementsDelegate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSDKExternalWriteAchievementsDelegate()
	{
	}

	public FSDKExternalWriteAchievementsDelegate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSDKExternalWriteAchievementsDelegate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<bool, TArray<string>>) ?? ((Action<bool, TArray<string>>)Delegate.CreateDelegate(typeof(Action<bool, TArray<string>>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<bool, TArray<string>> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<bool, TArray<string>> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(bool result, TArray<string>? data)
	{
		__FSDKExternalWriteAchievementsDelegate_DelegateParams* ptr = (__FSDKExternalWriteAchievementsDelegate_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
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
		((target as Action<bool, TArray<string>>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: new TArray<string>((nint)(&((__FSDKExternalWriteAchievementsDelegate_DelegateParams*)__Parameters)->data), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg1: ((__FSDKExternalWriteAchievementsDelegate_DelegateParams*)__Parameters)->result);
	}
}
