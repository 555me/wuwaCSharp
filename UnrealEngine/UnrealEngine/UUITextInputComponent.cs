#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UITextInputComponent")]
[UnrealStructLayout(1808, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1808)]
public class UUITextInputComponent : UUISelectableComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UITextInputComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TextActor;

	internal static int __PropertyOffset_Text;

	internal static int __PropertyOffset_PasswordChar;

	internal static int __PropertyOffset_bAllowMultiLine;

	internal static int __PropertyOffset_PlaceHolderActor;

	internal static int __PropertyOffset_CaretBlinkRate;

	internal static int __PropertyOffset_CaretWidth;

	internal static int __PropertyOffset_IsShowDefaultText;

	internal static int __PropertyOffset_CaretColor;

	internal static int __PropertyOffset_SelectionColor;

	internal static int __PropertyOffset_IgnoreKeys;

	private TArray<FKey>? _IgnoreKeys;

	internal static int __PropertyOffset_OnCheckTextInputDelegate;

	private FCheckTextInputDelegate? _OnCheckTextInputDelegate;

	internal static int __PropertyOffset_MaxInput;

	internal static int __PropertyOffset_PlayerController;

	internal static int __PropertyOffset_CaretObject;

	internal static int __PropertyOffset_SelectionMaskObjectArray;

	private TArray<TWeakObjectPtr<UUISprite>>? _SelectionMaskObjectArray;

	internal static int __PropertyOffset_OnTextChange;

	private FLGUITextInputDynamicDelegate? _OnTextChange;

	internal static int __PropertyOffset_OnTextSubmit;

	private FLGUITextInputDynamicDelegate? _OnTextSubmit;

	internal static int __PropertyOffset_OnTextClip;

	private FLGUITextInputDynamicDelegate? _OnTextClip;

	internal static int __PropertyOffset_OnInputActivateDelegate;

	private FLGUIInputActivateDynamicDelegate? _OnInputActivateDelegate;

	public unsafe TWeakObjectPtr<AUITextActor> TextActor
	{
		get
		{
			return *(TWeakObjectPtr<AUITextActor>*)(NativePtr + __PropertyOffset_TextActor);
		}
		set
		{
			*(TWeakObjectPtr<AUITextActor>*)(NativePtr + __PropertyOffset_TextActor) = value;
		}
	}

	public unsafe string Text
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_Text));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_Text), value);
		}
	}

	public unsafe string PasswordChar
	{
		get
		{
			return FString.ToString((void*)(NativePtr + __PropertyOffset_PasswordChar));
		}
		set
		{
			FString.CopyFrom((void*)(NativePtr + __PropertyOffset_PasswordChar), value);
		}
	}

	public unsafe bool bAllowMultiLine
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAllowMultiLine);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAllowMultiLine) = value;
		}
	}

	public unsafe TWeakObjectPtr<AUIBaseActor> PlaceHolderActor
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_PlaceHolderActor);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_PlaceHolderActor) = value;
		}
	}

	public unsafe float CaretBlinkRate
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CaretBlinkRate);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CaretBlinkRate) = value;
		}
	}

	public unsafe float CaretWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CaretWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CaretWidth) = value;
		}
	}

	public unsafe bool IsShowDefaultText
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsShowDefaultText);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsShowDefaultText) = value;
		}
	}

	public unsafe FColor CaretColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_CaretColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_CaretColor) = value;
		}
	}

	public unsafe FColor SelectionColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_SelectionColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_SelectionColor) = value;
		}
	}

	public TArray<FKey> IgnoreKeys
	{
		get
		{
			FastCheckIsValid();
			return _IgnoreKeys ?? (_IgnoreKeys = new TArray<FKey>(NativePtr + __PropertyOffset_IgnoreKeys, this));
		}
		set
		{
			IgnoreKeys.CopyAssign(value);
		}
	}

	public FCheckTextInputDelegate OnCheckTextInputDelegate
	{
		get
		{
			FastCheckIsValid();
			return _OnCheckTextInputDelegate ?? (_OnCheckTextInputDelegate = new FCheckTextInputDelegate(NativePtr + __PropertyOffset_OnCheckTextInputDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnCheckTextInputDelegate, value?.NativePtr ?? 0);
		}
	}

	public unsafe uint MaxInput
	{
		get
		{
			return *(uint*)(NativePtr + __PropertyOffset_MaxInput);
		}
		set
		{
			*(uint*)(NativePtr + __PropertyOffset_MaxInput) = value;
		}
	}

	public unsafe APlayerController? PlayerController
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<APlayerController>((void**)(NativePtr + __PropertyOffset_PlayerController));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PlayerController), value);
		}
	}

	public unsafe TWeakObjectPtr<UUISprite> CaretObject
	{
		get
		{
			return *(TWeakObjectPtr<UUISprite>*)(NativePtr + __PropertyOffset_CaretObject);
		}
		set
		{
			*(TWeakObjectPtr<UUISprite>*)(NativePtr + __PropertyOffset_CaretObject) = value;
		}
	}

	public TArray<TWeakObjectPtr<UUISprite>> SelectionMaskObjectArray
	{
		get
		{
			FastCheckIsValid();
			return _SelectionMaskObjectArray ?? (_SelectionMaskObjectArray = new TArray<TWeakObjectPtr<UUISprite>>(NativePtr + __PropertyOffset_SelectionMaskObjectArray, this));
		}
		set
		{
			SelectionMaskObjectArray.CopyAssign(value);
		}
	}

	public FLGUITextInputDynamicDelegate OnTextChange
	{
		get
		{
			FastCheckIsValid();
			return _OnTextChange ?? (_OnTextChange = new FLGUITextInputDynamicDelegate(NativePtr + __PropertyOffset_OnTextChange, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnTextChange, value?.NativePtr ?? 0);
		}
	}

	public FLGUITextInputDynamicDelegate OnTextSubmit
	{
		get
		{
			FastCheckIsValid();
			return _OnTextSubmit ?? (_OnTextSubmit = new FLGUITextInputDynamicDelegate(NativePtr + __PropertyOffset_OnTextSubmit, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnTextSubmit, value?.NativePtr ?? 0);
		}
	}

	public FLGUITextInputDynamicDelegate OnTextClip
	{
		get
		{
			FastCheckIsValid();
			return _OnTextClip ?? (_OnTextClip = new FLGUITextInputDynamicDelegate(NativePtr + __PropertyOffset_OnTextClip, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnTextClip, value?.NativePtr ?? 0);
		}
	}

	public FLGUIInputActivateDynamicDelegate OnInputActivateDelegate
	{
		get
		{
			FastCheckIsValid();
			return _OnInputActivateDelegate ?? (_OnInputActivateDelegate = new FLGUIInputActivateDynamicDelegate(NativePtr + __PropertyOffset_OnInputActivateDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnInputActivateDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUITextInputComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUITextInputComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnregisterValueChangeEvent(in FLGUIDelegateHandleWrapper? InDelegateHandle)
	{
		__UnregisterValueChangeEvent_Internal(NativePtr, (InDelegateHandle ?? new FLGUIDelegateHandleWrapper()).NativePtr);
	}

	public void UnregisterSubmitEvent(in FLGUIDelegateHandleWrapper? InDelegateHandle)
	{
		__UnregisterSubmitEvent_Internal(NativePtr, (InDelegateHandle ?? new FLGUIDelegateHandleWrapper()).NativePtr);
	}

	public void UnregisterInputActivateEvent(in FLGUIDelegateHandleWrapper? InDelegateHandle)
	{
		__UnregisterInputActivateEvent_Internal(NativePtr, (InDelegateHandle ?? new FLGUIDelegateHandleWrapper()).NativePtr);
	}

	public unsafe void SetText(string InText, bool InFireEvent = false)
	{
		FString InText2 = FString.AllocTemp(InText);
		__SetText_Internal(NativePtr, in InText2, InFireEvent);
		FString.NativeDestruct(&InText2);
	}

	public static void SetShowKeyboardDelegate(in FLGUIShowVirtualKeyboard? InDelegate)
	{
		__SetShowKeyboardDelegate_Internal(InDelegate?.NativePtr ?? 0);
	}

	public void SetCustomInputTypeFunction(in FLGUITextInputCustomInputTypeDynamicDelegate? InFunction)
	{
		__SetCustomInputTypeFunction_Internal(NativePtr, InFunction?.NativePtr ?? 0);
	}

	public FLGUIDelegateHandleWrapper RegisterValueChangeEvent(in FLGUITextInputDynamicDelegate? InDelegate)
	{
		return new FLGUIDelegateHandleWrapper(__RegisterValueChangeEvent_Internal(NativePtr, InDelegate?.NativePtr ?? 0), null);
	}

	public FLGUIDelegateHandleWrapper RegisterSubmitEvent(in FLGUITextInputDynamicDelegate? InDelegate)
	{
		return new FLGUIDelegateHandleWrapper(__RegisterSubmitEvent_Internal(NativePtr, InDelegate?.NativePtr ?? 0), null);
	}

	public FLGUIDelegateHandleWrapper RegisterInputActivateEvent(in FLGUIInputActivateDynamicDelegate? InDelegate)
	{
		return new FLGUIDelegateHandleWrapper(__RegisterInputActivateEvent_Internal(NativePtr, InDelegate?.NativePtr ?? 0), null);
	}

	public bool IsInputActive()
	{
		return __IsInputActive_Internal(NativePtr);
	}

	public UUIText? GetTextComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIText>(__GetTextComponent_Internal(NativePtr));
	}

	public unsafe string GetText()
	{
		return FString.ToStringAndDeleteNativePtr(__GetText_Internal(NativePtr));
	}

	public void DeactivateInputText()
	{
		__DeactivateInputText_Internal(NativePtr);
	}

	public void ClearCustomInputTypeEvent()
	{
		__ClearCustomInputTypeEvent_Internal(NativePtr);
	}

	public void ActivateInputText()
	{
		__ActivateInputText_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterValueChangeEvent_Internal(nint @this, nint InDelegateHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterSubmitEvent_Internal(nint @this, nint InDelegateHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterInputActivateEvent_Internal(nint @this, nint InDelegateHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetText_Internal(nint @this, in FString InText, bool InFireEvent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetShowKeyboardDelegate_Internal(nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCustomInputTypeFunction_Internal(nint @this, nint InFunction);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RegisterValueChangeEvent_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RegisterSubmitEvent_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RegisterInputActivateEvent_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsInputActive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTextComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetText_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __DeactivateInputText_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearCustomInputTypeEvent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ActivateInputText_Internal(nint @this);

	static UUITextInputComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UITextInputComponent");
	}

	protected UUITextInputComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
