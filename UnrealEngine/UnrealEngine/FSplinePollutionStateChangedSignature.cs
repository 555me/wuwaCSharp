using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FSplinePollutionStateChangedSignature : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FSplinePollutionStateChangedSignature_DelegateParams
	{
		[FieldOffset(0)]
		public int SplinePbDataId;

		[FieldOffset(4)]
		public bool bAllPolluted;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameplay.SplinePollutionStateChangedSignature__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameplay.SplinePollutionStateChangedSignature__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FSplinePollutionStateChangedSignature()
	{
	}

	public FSplinePollutionStateChangedSignature(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FSplinePollutionStateChangedSignature(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<int, bool>) ?? ((Action<int, bool>)Delegate.CreateDelegate(typeof(Action<int, bool>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<int, bool> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<int, bool> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(int SplinePbDataId, bool bAllPolluted)
	{
		__FSplinePollutionStateChangedSignature_DelegateParams* ptr = (__FSplinePollutionStateChangedSignature_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->SplinePbDataId = SplinePbDataId;
		ptr->bAllPolluted = bAllPolluted;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, bool>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FSplinePollutionStateChangedSignature_DelegateParams*)__Parameters)->SplinePbDataId, ((__FSplinePollutionStateChangedSignature_DelegateParams*)__Parameters)->bAllPolluted);
	}
}
