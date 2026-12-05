using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealStructLayout(16, 8, UnrealReflectionPropertyTypeCode.MulticastDelegate)]
public sealed class FOnTakeScreenshotCaptured : FMulticastScriptDelegate, IUnrealDelegateProxy, IUnrealObject
{
	public delegate void FOnTakeScreenshotCaptured_ScriptDelegate(int Width, int Height, in TArray<FColor>? Colors);

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	private ref struct __FOnTakeScreenshotCaptured_DelegateParams
	{
		[FieldOffset(0)]
		public int Width;

		[FieldOffset(4)]
		public int Height;

		[FieldOffset(8)]
		public byte Colors;
	}

	internal static nint _FunctionPtr;

	public const string __ObjectPath = "/Script/KuroGameScreenshot.OnTakeScreenshotCaptured__DelegateSignature";

	private static int RegisterId;

	public static UFunctionStackOnlyPtr StaticFunction()
	{
		return StaticFunctionPtr();
	}

	private static nint StaticFunctionPtr()
	{
		if (_FunctionPtr == IntPtr.Zero)
		{
			_FunctionPtr = UObjectGlobals.StaticLoadDelegateFunctionChecked(null, "/Script/KuroGameScreenshot.OnTakeScreenshotCaptured__DelegateSignature");
		}
		return _FunctionPtr;
	}

	public FOnTakeScreenshotCaptured()
	{
	}

	public FOnTakeScreenshotCaptured(nint NativePtr, UnrealObject? MemoryOwner)
		: base(NativePtr, MemoryOwner)
	{
	}

	public FOnTakeScreenshotCaptured(nint NativePtr, bool bWithMoveAssign, bool bWithCopyAssignIfCannotMove)
		: base(NativePtr, bWithMoveAssign, bWithCopyAssignIfCannotMove)
	{
	}

	public override void DynamicBind(Delegate Callback)
	{
		Add((Callback as FOnTakeScreenshotCaptured_ScriptDelegate) ?? ((FOnTakeScreenshotCaptured_ScriptDelegate)Delegate.CreateDelegate(typeof(FOnTakeScreenshotCaptured_ScriptDelegate), Callback.Target, Callback.Method)));
	}

	public unsafe void Add(FOnTakeScreenshotCaptured_ScriptDelegate Callback)
	{
		if (RegisterId == 0)
		{
			RegisterId = UnrealScriptDelegate.RegisterDelegate(OnScriptCallback);
		}
		Add(Callback, RegisterId);
	}

	public void Remove(FOnTakeScreenshotCaptured_ScriptDelegate Callback)
	{
		Remove((Delegate)Callback);
	}

	[SkipLocalsInit]
	public unsafe void Broadcast(int Width, int Height, in TArray<FColor>? Colors)
	{
		__FOnTakeScreenshotCaptured_DelegateParams* ptr = (__FOnTakeScreenshotCaptured_DelegateParams*)(((long)stackalloc byte[39] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(StaticFunctionPtr(), ptr);
		ptr->Width = Width;
		ptr->Height = Height;
		TArray<FColor>? obj = Colors;
		if (obj != null)
		{
			obj.MoveTo((nint)(&ptr->Colors));
		}
		BroadcastInternal(ptr);
		Colors?.MoveAssign((nint)(&ptr->Colors));
		UnrealReflectionUtils.DestroyStruct(_FunctionPtr, ptr);
	}

	[SkipLocalsInit]
	private unsafe static void OnScriptCallback(nint __Handle, byte* __Parameters)
	{
		object target = GCHandle.FromIntPtr(__Handle).Target;
		FOnTakeScreenshotCaptured_ScriptDelegate obj = (target as FOnTakeScreenshotCaptured_ScriptDelegate) ?? throw new ArgumentException(target?.GetType().ToString());
		TArray<FColor> Colors = new TArray<FColor>((nint)(&((__FOnTakeScreenshotCaptured_DelegateParams*)__Parameters)->Colors), bWithMoveAssign: true, bWithCopyAssignIfCannotMove: true);
		obj(((__FOnTakeScreenshotCaptured_DelegateParams*)__Parameters)->Width, ((__FOnTakeScreenshotCaptured_DelegateParams*)__Parameters)->Height, in Colors);
		Colors?.CopyTo((nint)(&((__FOnTakeScreenshotCaptured_DelegateParams*)__Parameters)->Colors));
	}
}
