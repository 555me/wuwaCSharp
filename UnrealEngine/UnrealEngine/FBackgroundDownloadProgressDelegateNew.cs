using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FBackgroundDownloadProgressDelegateNew : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FBackgroundDownloadProgressDelegateNew_DelegateParams
	{
		[FieldOffset(0)]
		public int RequestIndex;

		[FieldOffset(8)]
		public long SavedSize;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroBackgroundDownload.BackgroundDownloadProgressDelegateNew__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroBackgroundDownload.BackgroundDownloadProgressDelegateNew__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FBackgroundDownloadProgressDelegateNew()
	{
	}

	public FBackgroundDownloadProgressDelegateNew(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FBackgroundDownloadProgressDelegateNew(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<int, long>) ?? ((Action<int, long>)Delegate.CreateDelegate(typeof(Action<int, long>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<int, long> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<int, long> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(int RequestIndex, long SavedSize)
	{
		__FBackgroundDownloadProgressDelegateNew_DelegateParams* ptr = (__FBackgroundDownloadProgressDelegateNew_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->RequestIndex = RequestIndex;
		ptr->SavedSize = SavedSize;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		((target as Action<int, long>) ?? throw new ArgumentException(target?.GetType().ToString()))(((__FBackgroundDownloadProgressDelegateNew_DelegateParams*)__Parameters)->RequestIndex, ((__FBackgroundDownloadProgressDelegateNew_DelegateParams*)__Parameters)->SavedSize);
	}
}
