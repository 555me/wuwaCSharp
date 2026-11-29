using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnBulletModifyBuff : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FOnBulletModifyBuff_DelegateParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(8)]
		public long BuffId;

		[FieldOffset(16)]
		public bool bAdd;
	}

	public const string __ObjectPath = "/Script/KuroBulletCore.BulletWorld:OnBulletModifyBuff__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (UBulletWorld.__OnBulletModifyBuff__DelegateSignature_NativeFunctionPtr == IntPtr.Zero)
		{
			UBulletWorld.__OnBulletModifyBuff__DelegateSignature_NativeFunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroBulletCore.BulletWorld:OnBulletModifyBuff__DelegateSignature");
		}
		return UBulletWorld.__OnBulletModifyBuff__DelegateSignature_NativeFunctionPtr;
	}

	public FOnBulletModifyBuff()
	{
	}

	public FOnBulletModifyBuff(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnBulletModifyBuff(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<int, long, bool>) ?? ((Action<int, long, bool>)Delegate.CreateDelegate(typeof(Action<int, long, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<int, long, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<int, long, bool> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(int EntityId, long BuffId, bool bAdd)
	{
		__FOnBulletModifyBuff_DelegateParams* ptr = (__FOnBulletModifyBuff_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->EntityId = EntityId;
		ptr->BuffId = BuffId;
		ptr->bAdd = bAdd;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, long, bool>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnBulletModifyBuff_DelegateParams*)__Parameters)->EntityId, ((__FOnBulletModifyBuff_DelegateParams*)__Parameters)->BuffId, ((__FOnBulletModifyBuff_DelegateParams*)__Parameters)->bAdd);
	}
}
