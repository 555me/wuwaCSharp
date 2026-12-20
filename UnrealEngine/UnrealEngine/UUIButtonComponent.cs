#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIButtonComponent")]
[UnrealStructLayout(1688, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1688)]
public class UUIButtonComponent : UUISelectableComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIButtonComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bAllowChangeCursorStyleWhenEnter;

	internal static int __PropertyOffset_OnClickCallBack;

	private FLGUIButtonDynamicDelegate? _OnClickCallBack;

	internal static int __PropertyOffset_OnPointDownCallBack;

	private FLGUIButtonDynamicDelegate? _OnPointDownCallBack;

	internal static int __PropertyOffset_OnPointUpCallBack;

	private FLGUIButtonDynamicDelegate? _OnPointUpCallBack;

	internal static int __PropertyOffset_OnPointCancelCallBack;

	private FLGUIButtonDynamicDelegate? _OnPointCancelCallBack;

	internal static int __PropertyOffset_OnPointEnterCallBack;

	private FLGUIButtonDynamicDelegate? _OnPointEnterCallBack;

	internal static int __PropertyOffset_OnPointExitCallBack;

	private FLGUIButtonDynamicDelegate? _OnPointExitCallBack;

	internal static int __PropertyOffset_OnPointerBeginDragCallBack;

	private FLGUIButtonDynamicDelegateOneParams? _OnPointerBeginDragCallBack;

	internal static int __PropertyOffset_OnPointerDragCallBack;

	private FLGUIButtonDynamicDelegateOneParams? _OnPointerDragCallBack;

	internal static int __PropertyOffset_OnPointerEndDragCallBack;

	private FLGUIButtonDynamicDelegateOneParams? _OnPointerEndDragCallBack;

	internal static int __PropertyOffset_AkAudioEvent;

	private FSoftObjectPath? _AkAudioEvent;

	internal static int __PropertyOffset_OnPostAudioEvent;

	private FLGUIButtonAudioDelegate? _OnPostAudioEvent;

	internal static int __PropertyOffset_AudioConfig;

	private TMap<EButtonAudioStateTransferType, FSoftObjectPath>? _AudioConfig;

	internal static int __PropertyOffset_LongPressAudioEvent;

	private FSoftObjectPath? _LongPressAudioEvent;

	internal static int __PropertyOffset_OnPostAudioStateEvent;

	private FLGUIButtonAudioWithStateDelegate? _OnPostAudioStateEvent;

	public unsafe bool bAllowChangeCursorStyleWhenEnter
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAllowChangeCursorStyleWhenEnter);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAllowChangeCursorStyleWhenEnter) = value;
		}
	}

	public FLGUIButtonDynamicDelegate OnClickCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnClickCallBack ?? (_OnClickCallBack = new FLGUIButtonDynamicDelegate(NativePtr + __PropertyOffset_OnClickCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnClickCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIButtonDynamicDelegate OnPointDownCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointDownCallBack ?? (_OnPointDownCallBack = new FLGUIButtonDynamicDelegate(NativePtr + __PropertyOffset_OnPointDownCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointDownCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIButtonDynamicDelegate OnPointUpCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointUpCallBack ?? (_OnPointUpCallBack = new FLGUIButtonDynamicDelegate(NativePtr + __PropertyOffset_OnPointUpCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointUpCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIButtonDynamicDelegate OnPointCancelCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointCancelCallBack ?? (_OnPointCancelCallBack = new FLGUIButtonDynamicDelegate(NativePtr + __PropertyOffset_OnPointCancelCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointCancelCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIButtonDynamicDelegate OnPointEnterCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointEnterCallBack ?? (_OnPointEnterCallBack = new FLGUIButtonDynamicDelegate(NativePtr + __PropertyOffset_OnPointEnterCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointEnterCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIButtonDynamicDelegate OnPointExitCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointExitCallBack ?? (_OnPointExitCallBack = new FLGUIButtonDynamicDelegate(NativePtr + __PropertyOffset_OnPointExitCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointExitCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIButtonDynamicDelegateOneParams OnPointerBeginDragCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointerBeginDragCallBack ?? (_OnPointerBeginDragCallBack = new FLGUIButtonDynamicDelegateOneParams(NativePtr + __PropertyOffset_OnPointerBeginDragCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointerBeginDragCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIButtonDynamicDelegateOneParams OnPointerDragCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointerDragCallBack ?? (_OnPointerDragCallBack = new FLGUIButtonDynamicDelegateOneParams(NativePtr + __PropertyOffset_OnPointerDragCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointerDragCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIButtonDynamicDelegateOneParams OnPointerEndDragCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointerEndDragCallBack ?? (_OnPointerEndDragCallBack = new FLGUIButtonDynamicDelegateOneParams(NativePtr + __PropertyOffset_OnPointerEndDragCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointerEndDragCallBack, value?.NativePtr ?? 0);
		}
	}

	public FSoftObjectPath AkAudioEvent
	{
		get
		{
			FastCheckIsValid();
			return _AkAudioEvent ?? (_AkAudioEvent = new FSoftObjectPath(NativePtr + __PropertyOffset_AkAudioEvent, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), NativePtr + __PropertyOffset_AkAudioEvent, value.NativePtr);
		}
	}

	public FLGUIButtonAudioDelegate OnPostAudioEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnPostAudioEvent ?? (_OnPostAudioEvent = new FLGUIButtonAudioDelegate(NativePtr + __PropertyOffset_OnPostAudioEvent, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPostAudioEvent, value?.NativePtr ?? 0);
		}
	}

	public TMap<EButtonAudioStateTransferType, FSoftObjectPath> AudioConfig
	{
		get
		{
			FastCheckIsValid();
			return _AudioConfig ?? (_AudioConfig = new TMap<EButtonAudioStateTransferType, FSoftObjectPath>(NativePtr + __PropertyOffset_AudioConfig, this));
		}
		set
		{
			AudioConfig.CopyAssign(value);
		}
	}

	public FSoftObjectPath LongPressAudioEvent
	{
		get
		{
			FastCheckIsValid();
			return _LongPressAudioEvent ?? (_LongPressAudioEvent = new FSoftObjectPath(NativePtr + __PropertyOffset_LongPressAudioEvent, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FSoftObjectPath.StaticStruct(), NativePtr + __PropertyOffset_LongPressAudioEvent, value.NativePtr);
		}
	}

	public FLGUIButtonAudioWithStateDelegate OnPostAudioStateEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnPostAudioStateEvent ?? (_OnPostAudioStateEvent = new FLGUIButtonAudioWithStateDelegate(NativePtr + __PropertyOffset_OnPostAudioStateEvent, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPostAudioStateEvent, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIButtonComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIButtonComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnregisterClickEvent(in FLGUIDelegateHandleWrapper? InDelegateHandle)
	{
		__UnregisterClickEvent_Internal(NativePtr, (InDelegateHandle ?? new FLGUIDelegateHandleWrapper()).NativePtr);
	}

	public FLGUIDelegateHandleWrapper RegisterClickEvent(in FLGUIButtonDynamicDelegate? InDelegate)
	{
		return new FLGUIDelegateHandleWrapper(__RegisterClickEvent_Internal(NativePtr, InDelegate?.NativePtr ?? 0), null);
	}

	public bool OnPointerDown_Implementation(ULGUIPointerEventData? eventData)
	{
		return __OnPointerDown_Implementation_Internal(NativePtr, eventData?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterClickEvent_Internal(nint @this, nint InDelegateHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RegisterClickEvent_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __OnPointerDown_Implementation_Internal(nint @this, nint eventData);

	static UUIButtonComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIButtonComponent");
	}

	protected UUIButtonComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
