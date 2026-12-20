#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.CanvasRenderTarget2D")]
[UnrealStructLayout(4736, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 4736)]
public class UCanvasRenderTarget2D : UTextureRenderTarget2D, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __ReceiveUpdate_FunctionParams
	{
		[FieldOffset(0)]
		public nint Canvas;

		[FieldOffset(8)]
		public int Width;

		[FieldOffset(12)]
		public int Height;
	}

	public new const string __ObjectPath = "/Script/Engine.CanvasRenderTarget2D";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnCanvasRenderTargetUpdate;

	private FOnCanvasRenderTargetUpdate? _OnCanvasRenderTargetUpdate;

	internal static int __PropertyOffset_World;

	internal static int __PropertyOffset_bShouldClearRenderTargetOnReceiveUpdate;

	public FOnCanvasRenderTargetUpdate OnCanvasRenderTargetUpdate
	{
		get
		{
			FastCheckIsValid();
			return _OnCanvasRenderTargetUpdate ?? (_OnCanvasRenderTargetUpdate = new FOnCanvasRenderTargetUpdate(NativePtr + __PropertyOffset_OnCanvasRenderTargetUpdate, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnCanvasRenderTargetUpdate, value?.NativePtr ?? 0);
		}
	}

	public unsafe TWeakObjectPtr<UWorld> World
	{
		get
		{
			return *(TWeakObjectPtr<UWorld>*)(NativePtr + __PropertyOffset_World);
		}
		set
		{
			*(TWeakObjectPtr<UWorld>*)(NativePtr + __PropertyOffset_World) = value;
		}
	}

	public unsafe bool bShouldClearRenderTargetOnReceiveUpdate
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bShouldClearRenderTargetOnReceiveUpdate);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bShouldClearRenderTargetOnReceiveUpdate) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCanvasRenderTarget2D()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCanvasRenderTarget2D(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateResource()
	{
		__UpdateResource_Internal(NativePtr);
	}

	public virtual void ReceiveUpdate(UCanvas? Canvas, int Width, int Height)
	{
		__ReceiveUpdate_Internal(NativePtr, Canvas?.NativePtr ?? IntPtr.Zero, Width, Height);
	}

	public unsafe void GetSize(ref int Width, ref int Height)
	{
		fixed (int* ptr = &Width)
		{
			void* ptr2 = ptr;
			fixed (int* ptr3 = &Height)
			{
				void* ptr4 = ptr3;
				__GetSize_Internal(NativePtr, ref Width, ref Height);
			}
		}
	}

	public static UCanvasRenderTarget2D? CreateCanvasRenderTarget2D(UObject? WorldContextObject, TSubclassOf<UCanvasRenderTarget2D> CanvasRenderTarget2DClass, int Width = 1024, int Height = 1024)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UCanvasRenderTarget2D>(__CreateCanvasRenderTarget2D_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, CanvasRenderTarget2DClass._NativePtr, Width, Height));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateResource_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveUpdate_Internal(nint @this, nint Canvas, int Width, int Height);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetSize_Internal(nint @this, ref int Width, ref int Height);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __CreateCanvasRenderTarget2D_Internal(nint WorldContextObject, nint CanvasRenderTarget2DClass, int Width, int Height);

	static UCanvasRenderTarget2D()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.CanvasRenderTarget2D");
	}

	protected UCanvasRenderTarget2D(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
