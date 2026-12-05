using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Utils;

namespace UnrealEngine;

public sealed class FKuroDownloadComplete : FScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	private ref struct __FKuroDownloadComplete_DelegateParams
	{
		[FieldOffset(0)]
		public byte DownloadState;

		[FieldOffset(4)]
		public int HttpState;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroHotPatch.KuroDownloadComplete__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroHotPatch.KuroDownloadComplete__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FKuroDownloadComplete()
	{
	}

	public FKuroDownloadComplete(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FKuroDownloadComplete(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Bind((Callback as Action<byte, int>) ?? ((Action<byte, int>)Delegate.CreateDelegate(typeof(Action<byte, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Bind(Action<byte, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Bind(Callback, RegisterId);
	}

	[SkipLocalsInit]
	public unsafe void Execute(byte DownloadState, int HttpState)
	{
		__FKuroDownloadComplete_DelegateParams* ptr = (__FKuroDownloadComplete_DelegateParams*)(((long)stackalloc byte[23] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->DownloadState = DownloadState;
		ptr->HttpState = HttpState;
		ExecuteInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<byte, int>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FKuroDownloadComplete_DelegateParams*)__Parameters)->DownloadState, ((__FKuroDownloadComplete_DelegateParams*)__Parameters)->HttpState);
	}
}
