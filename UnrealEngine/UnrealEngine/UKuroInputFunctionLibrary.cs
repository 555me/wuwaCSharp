using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroInput.KuroInputFunctionLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroInputFunctionLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroInput.KuroInputFunctionLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroInputFunctionLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroInputFunctionLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void TryUseHighPrecisionMouseMovement(APlayerController? InPlayerController, bool bUse)
	{
		__TryUseHighPrecisionMouseMovement_Internal(InPlayerController?.NativePtr ?? IntPtr.Zero, bUse);
	}

	public unsafe static FInputModeReply SetUIOnlyInputMode(APlayerController? InPlayerController, string Reason, bool bLockMouseToViewport = false)
	{
		FString Reason2 = FString.AllocTemp(Reason);
		FInputModeReply result = new FInputModeReply(__SetUIOnlyInputMode_Internal(InPlayerController?.NativePtr ?? IntPtr.Zero, in Reason2, bLockMouseToViewport), null);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	public unsafe static FInputModeReply SetGameOnlyInputMode(APlayerController? InPlayerController, string Reason)
	{
		FString Reason2 = FString.AllocTemp(Reason);
		FInputModeReply result = new FInputModeReply(__SetGameOnlyInputMode_Internal(InPlayerController?.NativePtr ?? IntPtr.Zero, in Reason2), null);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	public unsafe static FInputModeReply SetGameAndUIInputMode(APlayerController? InPlayerController, string Reason, bool bLockMouseToViewport = false, bool bHideCursorDuringCapture = false)
	{
		FString Reason2 = FString.AllocTemp(Reason);
		FInputModeReply result = new FInputModeReply(__SetGameAndUIInputMode_Internal(InPlayerController?.NativePtr ?? IntPtr.Zero, in Reason2, bLockMouseToViewport, bHideCursorDuringCapture), null);
		FString.NativeDestruct(&Reason2);
		return result;
	}

	public static void ResetInputMode(APlayerController? InPlayerController)
	{
		__ResetInputMode_Internal(InPlayerController?.NativePtr ?? IntPtr.Zero);
	}

	public static void ReplyInputMode(APlayerController? InPlayerController, FInputModeReply? InputModeReply)
	{
		__ReplyInputMode_Internal(InPlayerController?.NativePtr ?? IntPtr.Zero, (InputModeReply ?? new FInputModeReply()).NativePtr);
	}

	public static bool HasInputModeReply(FInputModeReply? InputModeReply)
	{
		return __HasInputModeReply_Internal((InputModeReply ?? new FInputModeReply()).NativePtr);
	}

	public static void ClearTouchBindings(APlayerController? PlayerController)
	{
		__ClearTouchBindings_Internal(PlayerController?.NativePtr ?? IntPtr.Zero);
	}

	public static void ClearKeyBindings(APlayerController? PlayerController)
	{
		__ClearKeyBindings_Internal(PlayerController?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearInputModeReply();

	public static void ClearAxisBindings(APlayerController? PlayerController)
	{
		__ClearAxisBindings_Internal(PlayerController?.NativePtr ?? IntPtr.Zero);
	}

	public static void ClearActionBindings(APlayerController? PlayerController)
	{
		__ClearActionBindings_Internal(PlayerController?.NativePtr ?? IntPtr.Zero);
	}

	public static void ApplyInputMode(APlayerController? InPlayerController)
	{
		__ApplyInputMode_Internal(InPlayerController?.NativePtr ?? IntPtr.Zero);
	}

	public unsafe static void AddTouchBinding(APlayerController? PlayerController, EInputEvent KeyEvent, UObject? Object, in FName FuncName)
	{
		fixed (FName* ptr = &FuncName)
		{
			void* ptr2 = ptr;
			__AddTouchBinding_Internal(PlayerController?.NativePtr ?? IntPtr.Zero, KeyEvent, Object?.NativePtr ?? IntPtr.Zero, in FuncName);
		}
	}

	public unsafe static void AddKeyBinding(APlayerController? PlayerController, in FInputChord? Chord, EInputEvent KeyEvent, UObject? Object, in FName FuncName)
	{
		fixed (FName* ptr = &FuncName)
		{
			void* ptr2 = ptr;
			__AddKeyBinding_Internal(PlayerController?.NativePtr ?? IntPtr.Zero, (Chord ?? new FInputChord()).NativePtr, KeyEvent, Object?.NativePtr ?? IntPtr.Zero, in FuncName);
		}
	}

	public unsafe static void AddAxisBinding(APlayerController? PlayerController, in FName AxisName, UObject? Object, in FName FuncName)
	{
		fixed (FName* ptr = &AxisName)
		{
			void* ptr2 = ptr;
			fixed (FName* ptr3 = &FuncName)
			{
				void* ptr4 = ptr3;
				__AddAxisBinding_Internal(PlayerController?.NativePtr ?? IntPtr.Zero, in AxisName, Object?.NativePtr ?? IntPtr.Zero, in FuncName);
			}
		}
	}

	public unsafe static void AddActionBinding(APlayerController? PlayerController, in FName ActionName, EInputEvent KeyEvent, UObject? Object, in FName FuncName)
	{
		fixed (FName* ptr = &ActionName)
		{
			void* ptr2 = ptr;
			fixed (FName* ptr3 = &FuncName)
			{
				void* ptr4 = ptr3;
				__AddActionBinding_Internal(PlayerController?.NativePtr ?? IntPtr.Zero, in ActionName, KeyEvent, Object?.NativePtr ?? IntPtr.Zero, in FuncName);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __TryUseHighPrecisionMouseMovement_Internal(nint InPlayerController, bool bUse);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SetUIOnlyInputMode_Internal(nint InPlayerController, in FString Reason, bool bLockMouseToViewport);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SetGameOnlyInputMode_Internal(nint InPlayerController, in FString Reason);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SetGameAndUIInputMode_Internal(nint InPlayerController, in FString Reason, bool bLockMouseToViewport, bool bHideCursorDuringCapture);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetInputMode_Internal(nint InPlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReplyInputMode_Internal(nint InPlayerController, nint InputModeReply);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasInputModeReply_Internal(nint InputModeReply);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearTouchBindings_Internal(nint PlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearKeyBindings_Internal(nint PlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearAxisBindings_Internal(nint PlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearActionBindings_Internal(nint PlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ApplyInputMode_Internal(nint InPlayerController);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddTouchBinding_Internal(nint PlayerController, TEnumAsByte<EInputEvent> KeyEvent, nint Object, in FName FuncName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddKeyBinding_Internal(nint PlayerController, nint Chord, TEnumAsByte<EInputEvent> KeyEvent, nint Object, in FName FuncName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddAxisBinding_Internal(nint PlayerController, in FName AxisName, nint Object, in FName FuncName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddActionBinding_Internal(nint PlayerController, in FName ActionName, TEnumAsByte<EInputEvent> KeyEvent, nint Object, in FName FuncName);

	static UKuroInputFunctionLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroInput.KuroInputFunctionLibrary");
	}

	protected UKuroInputFunctionLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
