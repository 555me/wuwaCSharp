using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FTagUpdated : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 20)]
	private ref struct __FTagUpdated_DelegateParams
	{
		[FieldOffset(0)]
		public FGameplayTag Tag;

		[FieldOffset(12)]
		public bool TagExists;

		[FieldOffset(16)]
		public int CountDelta;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/GameplayAbilities.TagUpdated__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/GameplayAbilities.TagUpdated__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FTagUpdated()
	{
	}

	public FTagUpdated(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FTagUpdated(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<FGameplayTag, bool, int>) ?? ((Action<FGameplayTag, bool, int>)Delegate.CreateDelegate(typeof(Action<FGameplayTag, bool, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<FGameplayTag, bool, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<FGameplayTag, bool, int> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(in FGameplayTag Tag, bool TagExists, int CountDelta)
	{
		__FTagUpdated_DelegateParams* ptr = (__FTagUpdated_DelegateParams*)(((long)stackalloc byte[35] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Tag = Tag;
		ptr->TagExists = TagExists;
		ptr->CountDelta = CountDelta;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<FGameplayTag, bool, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FTagUpdated_DelegateParams*)__Parameters)->Tag, ((__FTagUpdated_DelegateParams*)__Parameters)->TagExists, ((__FTagUpdated_DelegateParams*)__Parameters)->CountDelta);
	}
}
