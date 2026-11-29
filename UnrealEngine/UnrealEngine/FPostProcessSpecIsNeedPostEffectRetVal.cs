using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FPostProcessSpecIsNeedPostEffectRetVal : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FPostProcessSpecIsNeedPostEffectRetVal_DelegateParams
	{
		[FieldOffset(0)]
		public int EntityId;

		[FieldOffset(4)]
		public bool VisibleForProtoPlayer;

		[FieldOffset(5)]
		public bool __Result;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.PostProcessSpecIsNeedPostEffectRetVal__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.PostProcessSpecIsNeedPostEffectRetVal__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FPostProcessSpecIsNeedPostEffectRetVal()
	{
	}

	public FPostProcessSpecIsNeedPostEffectRetVal(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FPostProcessSpecIsNeedPostEffectRetVal(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Func<int, bool, bool>) ?? ((Func<int, bool, bool>)Delegate.CreateDelegate(typeof(Func<int, bool, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Func<int, bool, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe bool Execute(int EntityId, bool VisibleForProtoPlayer)
	{
		__FPostProcessSpecIsNeedPostEffectRetVal_DelegateParams* ptr = (__FPostProcessSpecIsNeedPostEffectRetVal_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->EntityId = EntityId;
		ptr->VisibleForProtoPlayer = VisibleForProtoPlayer;
		ExecuteInternal(ptr);
		return ptr->__Result;
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		bool _Result = ((target as Func<int, bool, bool>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FPostProcessSpecIsNeedPostEffectRetVal_DelegateParams*)__Parameters)->EntityId, ((__FPostProcessSpecIsNeedPostEffectRetVal_DelegateParams*)__Parameters)->VisibleForProtoPlayer);
		((__FPostProcessSpecIsNeedPostEffectRetVal_DelegateParams*)__Parameters)->__Result = _Result;
	}
}
