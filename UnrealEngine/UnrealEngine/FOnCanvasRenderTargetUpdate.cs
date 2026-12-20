using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnCanvasRenderTargetUpdate : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnCanvasRenderTargetUpdate_DelegateParams
	{
		[FieldOffset(0)]
		public nint Canvas;

		[FieldOffset(8)]
		public int Width;

		[FieldOffset(12)]
		public int Height;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/Engine.OnCanvasRenderTargetUpdate__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/Engine.OnCanvasRenderTargetUpdate__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnCanvasRenderTargetUpdate()
	{
	}

	public FOnCanvasRenderTargetUpdate(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnCanvasRenderTargetUpdate(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as Action<UCanvas, int, int>) ?? ((Action<UCanvas, int, int>)Delegate.CreateDelegate(typeof(Action<UCanvas, int, int>), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(Action<UCanvas?, int, int> Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(Action<UCanvas?, int, int> Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(UCanvas? Canvas, int Width, int Height)
	{
		__FOnCanvasRenderTargetUpdate_DelegateParams* ptr = (__FOnCanvasRenderTargetUpdate_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Canvas = Canvas?.NativePtr ?? IntPtr.Zero;
		ptr->Width = Width;
		ptr->Height = Height;
		BroadcastInternal(ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		Action<UCanvas, int, int> obj = (target as Action<UCanvas, int, int>) ?? throw new ArgumentException(target?.GetType().ToString());
		UCanvas orCreateUObjectByNativePointer = BuiltinUtils.GetOrCreateUObjectByNativePointer<UCanvas>(((__FOnCanvasRenderTargetUpdate_DelegateParams*)__Parameters)->Canvas);
		obj(orCreateUObjectByNativePointer, ((__FOnCanvasRenderTargetUpdate_DelegateParams*)__Parameters)->Width, ((__FOnCanvasRenderTargetUpdate_DelegateParams*)__Parameters)->Height);
	}
}
