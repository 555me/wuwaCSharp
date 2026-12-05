using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroInput.BasePlayerController")]
[UnrealStructLayout(2168, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2168)]
public class ABasePlayerController : APlayerController, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceivePreProcessInput_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;

		[FieldOffset(4)]
		public bool bGamePaused;
	}

	[StructLayout(LayoutKind.Explicit, Size = 8)]
	protected ref struct __ReceivePostProcessInput_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaTime;

		[FieldOffset(4)]
		public bool bGamePaused;
	}

	public new const string __ObjectPath = "/Script/KuroInput.BasePlayerController";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ABasePlayerController()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ABasePlayerController(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void StopKuroForceFeedback(UKuroForceFeedbackEffect? ForceFeedbackEffect, FName Tag)
	{
		__StopKuroForceFeedback_Internal(NativePtr, ForceFeedbackEffect?.NativePtr ?? IntPtr.Zero, Tag);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetUseSonyGamepadState(bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetUseGamepadState(bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetKuroForceFeedbackConfig(EGlobalKuroForceFeedbackType FeedbackConfig, int GlobalFeedbackCoef);

	public virtual void ReceiveSetupInputComponent()
	{
		__ReceiveSetupInputComponent_Internal(NativePtr);
	}

	public virtual void ReceivePreProcessInput(float DeltaTime, bool bGamePaused)
	{
		__ReceivePreProcessInput_Internal(NativePtr, DeltaTime, bGamePaused);
	}

	public virtual void ReceivePostProcessInput(float DeltaTime, bool bGamePaused)
	{
		__ReceivePostProcessInput_Internal(NativePtr, DeltaTime, bGamePaused);
	}

	public virtual void ReceiveOnDeviceChanged()
	{
		__ReceiveOnDeviceChanged_Internal(NativePtr);
	}

	public void PlayKuroForceFeedback(UKuroForceFeedbackEffect? ForceFeedbackEffect, FName Tag, bool bLooping, bool bIgnoreTimeDilation, bool bPlayWhilePaused)
	{
		__PlayKuroForceFeedback_Internal(NativePtr, ForceFeedbackEffect?.NativePtr ?? IntPtr.Zero, Tag, bLooping, bIgnoreTimeDilation, bPlayWhilePaused);
	}

	public virtual void OnReceivedPlayer()
	{
		__OnReceivedPlayer_Internal(NativePtr);
	}

	public void FlushPressedKeys()
	{
		__FlushPressedKeys_Internal(NativePtr);
	}

	public void ClearTouchBindings()
	{
		__ClearTouchBindings_Internal(NativePtr);
	}

	public void ClearKeyBindings()
	{
		__ClearKeyBindings_Internal(NativePtr);
	}

	public void ClearAxisBindings()
	{
		__ClearAxisBindings_Internal(NativePtr);
	}

	public void ClearActionBindings()
	{
		__ClearActionBindings_Internal(NativePtr);
	}

	public unsafe void AddTouchBinding(EInputEvent KeyEvent, UObject? Object, in FName FuncName)
	{
		fixed (FName* ptr = &FuncName)
		{
			void* ptr2 = ptr;
			__AddTouchBinding_Internal(NativePtr, KeyEvent, Object?.NativePtr ?? IntPtr.Zero, in FuncName);
		}
	}

	public unsafe void AddKeyBinding(in FInputChord? Chord, EInputEvent KeyEvent, UObject? Object, in FName FuncName)
	{
		fixed (FName* ptr = &FuncName)
		{
			void* ptr2 = ptr;
			__AddKeyBinding_Internal(NativePtr, (Chord ?? new FInputChord()).NativePtr, KeyEvent, Object?.NativePtr ?? IntPtr.Zero, in FuncName);
		}
	}

	public unsafe void AddAxisBinding(in FName AxisName, UObject? Object, in FName FuncName)
	{
		fixed (FName* ptr = &AxisName)
		{
			void* ptr2 = ptr;
			fixed (FName* ptr3 = &FuncName)
			{
				void* ptr4 = ptr3;
				__AddAxisBinding_Internal(NativePtr, in AxisName, Object?.NativePtr ?? IntPtr.Zero, in FuncName);
			}
		}
	}

	public unsafe void AddActionBinding(in FName ActionName, EInputEvent KeyEvent, UObject? Object, in FName FuncName)
	{
		fixed (FName* ptr = &ActionName)
		{
			void* ptr2 = ptr;
			fixed (FName* ptr3 = &FuncName)
			{
				void* ptr4 = ptr3;
				__AddActionBinding_Internal(NativePtr, in ActionName, KeyEvent, Object?.NativePtr ?? IntPtr.Zero, in FuncName);
			}
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopKuroForceFeedback_Internal(nint @this, nint ForceFeedbackEffect, FName Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveSetupInputComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceivePreProcessInput_Internal(nint @this, float DeltaTime, bool bGamePaused);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceivePostProcessInput_Internal(nint @this, float DeltaTime, bool bGamePaused);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveOnDeviceChanged_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PlayKuroForceFeedback_Internal(nint @this, nint ForceFeedbackEffect, FName Tag, bool bLooping, bool bIgnoreTimeDilation, bool bPlayWhilePaused);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnReceivedPlayer_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __FlushPressedKeys_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearTouchBindings_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearKeyBindings_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearAxisBindings_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearActionBindings_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddTouchBinding_Internal(nint @this, TEnumAsByte<EInputEvent> KeyEvent, nint Object, in FName FuncName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddKeyBinding_Internal(nint @this, nint Chord, TEnumAsByte<EInputEvent> KeyEvent, nint Object, in FName FuncName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddAxisBinding_Internal(nint @this, in FName AxisName, nint Object, in FName FuncName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddActionBinding_Internal(nint @this, in FName ActionName, TEnumAsByte<EInputEvent> KeyEvent, nint Object, in FName FuncName);

	static ABasePlayerController()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroInput.BasePlayerController");
	}

	protected ABasePlayerController(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
