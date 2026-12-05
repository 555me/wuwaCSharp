using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FKuroBinPatchComplete : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FKuroBinPatchComplete_DelegateParams
	{
		[FieldOffset(0)]
		public int ResultCode;

		[FieldOffset(8)]
		public byte SucFiles;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroHotPatch.KuroBinPatchComplete__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroHotPatch.KuroBinPatchComplete__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroBinPatchComplete()
	{
	}

	public FKuroBinPatchComplete(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroBinPatchComplete(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<int, TArray<string>>) ?? ((Action<int, TArray<string>>)Delegate.CreateDelegate(typeof(Action<int, TArray<string>>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<int, TArray<string>> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<int, TArray<string>> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(int ResultCode, TArray<string>? SucFiles)
	{
		__FKuroBinPatchComplete_DelegateParams* ptr = (__FKuroBinPatchComplete_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->ResultCode = ResultCode;
		SucFiles?.CopyTo((nint)(&ptr->SucFiles));
		BroadcastInternal(ptr);
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, TArray<string>>) ?? throw new ArgumentException(target?.GetType().ToString()))(arg2: new TArray<string>((nint)(&((__FKuroBinPatchComplete_DelegateParams*)__Parameters)->SucFiles), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true), arg1: ((__FKuroBinPatchComplete_DelegateParams*)__Parameters)->ResultCode);
	}
}
