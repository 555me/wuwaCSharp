using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnKSCBuffChange : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnKSCBuffChange_DelegateParams
	{
		[FieldOffset(0)]
		public nint BuffDa;

		[FieldOffset(8)]
		public int Count;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSimpleCombat.OnKSCBuffChange__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSimpleCombat.OnKSCBuffChange__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnKSCBuffChange()
	{
	}

	public FOnKSCBuffChange(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnKSCBuffChange(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UKSC_DA_Buff, int>) ?? ((Action<UKSC_DA_Buff, int>)Delegate.CreateDelegate(typeof(Action<UKSC_DA_Buff, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UKSC_DA_Buff?, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<UKSC_DA_Buff?, int> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UKSC_DA_Buff? BuffDa, int Count)
	{
		__FOnKSCBuffChange_DelegateParams* ptr = (__FOnKSCBuffChange_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->BuffDa = BuffDa?.NativePtr ?? IntPtr.Zero;
		ptr->Count = Count;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UKSC_DA_Buff, int> obj = (target as Action<UKSC_DA_Buff, int>) ?? throw new ArgumentException(target?.GetType().ToString());
		UKSC_DA_Buff orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UKSC_DA_Buff>(((__FOnKSCBuffChange_DelegateParams*)__Parameters)->BuffDa);
		obj(orCreateUObjectByNativePointer, ((__FOnKSCBuffChange_DelegateParams*)__Parameters)->Count);
	}
}
