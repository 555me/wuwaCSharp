using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnTakeScreenshotCompressed : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnTakeScreenshotCompressed_ScriptDelegate(in TArray<byte>? CompressedBitMap);

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	private ref struct __FOnTakeScreenshotCompressed_DelegateParams
	{
		[FieldOffset(0)]
		public byte CompressedBitMap;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameScreenshot.OnTakeScreenshotCompressed__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameScreenshot.OnTakeScreenshotCompressed__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnTakeScreenshotCompressed()
	{
	}

	public FOnTakeScreenshotCompressed(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnTakeScreenshotCompressed(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as FOnTakeScreenshotCompressed_ScriptDelegate) ?? ((FOnTakeScreenshotCompressed_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnTakeScreenshotCompressed_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(FOnTakeScreenshotCompressed_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(FOnTakeScreenshotCompressed_ScriptDelegate Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(in TArray<byte>? CompressedBitMap)
	{
		__FOnTakeScreenshotCompressed_DelegateParams* ptr = (__FOnTakeScreenshotCompressed_DelegateParams*)(((long)stackalloc byte[31] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		TArray<byte>? obj = CompressedBitMap;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->CompressedBitMap));
		}
		BroadcastInternal(ptr);
		CompressedBitMap?.MoveAssign((nint)(&ptr->CompressedBitMap));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FOnTakeScreenshotCompressed_ScriptDelegate obj = (target as FOnTakeScreenshotCompressed_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<byte> CompressedBitMap = new TArray<byte>((nint)(&((__FOnTakeScreenshotCompressed_DelegateParams*)__Parameters)->CompressedBitMap), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(in CompressedBitMap);
		CompressedBitMap?.CopyTo((nint)(&((__FOnTakeScreenshotCompressed_DelegateParams*)__Parameters)->CompressedBitMap));
	}
}
