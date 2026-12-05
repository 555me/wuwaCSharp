using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FKuroDownloadProgress : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FKuroDownloadProgress_DelegateParams
	{
		[FieldOffset(0)]
		public long ThisTimeReceiveSize;

		[FieldOffset(8)]
		public long ReceivedSize;

		[FieldOffset(16)]
		public long SavedSize;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroHotPatch.KuroDownloadProgress__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroHotPatch.KuroDownloadProgress__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroDownloadProgress()
	{
	}

	public FKuroDownloadProgress(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroDownloadProgress(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<long, long, long>) ?? ((Action<long, long, long>)Delegate.CreateDelegate(typeof(Action<long, long, long>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<long, long, long> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(long ThisTimeReceiveSize, long ReceivedSize, long SavedSize)
	{
		__FKuroDownloadProgress_DelegateParams* ptr = (__FKuroDownloadProgress_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->ThisTimeReceiveSize = ThisTimeReceiveSize;
		ptr->ReceivedSize = ReceivedSize;
		ptr->SavedSize = SavedSize;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<long, long, long>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FKuroDownloadProgress_DelegateParams*)__Parameters)->ThisTimeReceiveSize, ((__FKuroDownloadProgress_DelegateParams*)__Parameters)->ReceivedSize, ((__FKuroDownloadProgress_DelegateParams*)__Parameters)->SavedSize);
	}
}
