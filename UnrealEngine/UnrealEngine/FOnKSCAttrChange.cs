using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FOnKSCAttrChange : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FOnKSCAttrChange_DelegateParams
	{
		[FieldOffset(0)]
		public EKSC_AttrType AttrType;

		[FieldOffset(4)]
		public int Value;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroSimpleCombat.OnKSCAttrChange__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroSimpleCombat.OnKSCAttrChange__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnKSCAttrChange()
	{
	}

	public FOnKSCAttrChange(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnKSCAttrChange(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<EKSC_AttrType, int>) ?? ((Action<EKSC_AttrType, int>)Delegate.CreateDelegate(typeof(Action<EKSC_AttrType, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<EKSC_AttrType, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(EKSC_AttrType AttrType, int Value)
	{
		__FOnKSCAttrChange_DelegateParams* ptr = (__FOnKSCAttrChange_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->AttrType = AttrType;
		ptr->Value = Value;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<EKSC_AttrType, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FOnKSCAttrChange_DelegateParams*)__Parameters)->AttrType, ((__FOnKSCAttrChange_DelegateParams*)__Parameters)->Value);
	}
}
