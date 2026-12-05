using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnKSCAllAttrChange : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 12)]
	private ref struct __FOnKSCAllAttrChange_DelegateParams
	{
		[FieldOffset(0)]
		public EKSC_AttrType AttrType;

		[FieldOffset(4)]
		public int OldValue;

		[FieldOffset(8)]
		public int NewValue;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSimpleCombat.OnKSCAllAttrChange__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSimpleCombat.OnKSCAllAttrChange__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnKSCAllAttrChange()
	{
	}

	public FOnKSCAllAttrChange(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnKSCAllAttrChange(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<EKSC_AttrType, int, int>) ?? ((Action<EKSC_AttrType, int, int>)Delegate.CreateDelegate(typeof(Action<EKSC_AttrType, int, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<EKSC_AttrType, int, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(EKSC_AttrType AttrType, int OldValue, int NewValue)
	{
		__FOnKSCAllAttrChange_DelegateParams* ptr = (__FOnKSCAllAttrChange_DelegateParams*)(((long)stackalloc byte[27] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->AttrType = AttrType;
		ptr->OldValue = OldValue;
		ptr->NewValue = NewValue;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<EKSC_AttrType, int, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnKSCAllAttrChange_DelegateParams*)__Parameters)->AttrType, ((__FOnKSCAllAttrChange_DelegateParams*)__Parameters)->OldValue, ((__FOnKSCAllAttrChange_DelegateParams*)__Parameters)->NewValue);
	}
}
