#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIExtendToggle")]
[UnrealStructLayout(2272, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2272)]
public class UUIExtendToggle : UUISelectableComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIExtendToggle";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnStateChange;

	private FOnToggleStateChange? _OnStateChange;

	internal static int __PropertyOffset_CanExecuteChange;

	private FCanExecuteChange? _CanExecuteChange;

	internal static int __PropertyOffset_OnHover;

	private FHoverEvent? _OnHover;

	internal static int __PropertyOffset_OnUnHover;

	private FHoverEvent? _OnUnHover;

	internal static int __PropertyOffset_OnUndeterminedClicked;

	private FOnUndeterminedClicked? _OnUndeterminedClicked;

	internal static int __PropertyOffset_OnPostAudioEvent;

	private FLGUIExtendToggleAudioDelegate? _OnPostAudioEvent;

	internal static int __PropertyOffset_AudioConfig;

	private TMap<EToggleAudioTransitionState, FSoftObjectPath>? _AudioConfig;

	internal static int __PropertyOffset_bIgnoreSelectedHover;

	internal static int __PropertyOffset_LongPressAudioEvent;

	private FSoftObjectPath? _LongPressAudioEvent;

	internal static int __PropertyOffset_OnPostAudioStateEvent;

	private FLGUIExtendToggleAudioWithStateDelegate? _OnPostAudioStateEvent;

	internal static int __PropertyOffset_OnPointEnterCallBack;

	private FLGUIExtendToggleDynamicDelegate? _OnPointEnterCallBack;

	internal static int __PropertyOffset_OnPointExitCallBack;

	private FLGUIExtendToggleDynamicDelegate? _OnPointExitCallBack;

	internal static int __PropertyOffset_OnPointDownCallBack;

	private FLGUIExtendToggleDynamicDelegate? _OnPointDownCallBack;

	internal static int __PropertyOffset_OnPointUpCallBack;

	private FLGUIExtendToggleDynamicDelegate? _OnPointUpCallBack;

	internal static int __PropertyOffset_OnPointUpCallBackWithEventData;

	private FLGUIExtendToggleWithEventDataDynamicDelegate? _OnPointUpCallBackWithEventData;

	internal static int __PropertyOffset_OnPointCancelCallBack;

	private FLGUIExtendToggleDynamicDelegate? _OnPointCancelCallBack;

	internal static int __PropertyOffset_OnPointerBeginDragCallBack;

	private FLGUIExtendToggleDynamicDelegateOneParams? _OnPointerBeginDragCallBack;

	internal static int __PropertyOffset_OnPointerDragCallBack;

	private FLGUIExtendToggleDynamicDelegateOneParams? _OnPointerDragCallBack;

	internal static int __PropertyOffset_OnPointerEndDragCallBack;

	private FLGUIExtendToggleDynamicDelegateOneParams? _OnPointerEndDragCallBack;

	internal static int __PropertyOffset_ToggleState;

	internal static int __PropertyOffset_ToggleGroupActor;

	internal static int __PropertyOffset_bToggleOnSelect;

	internal static int __PropertyOffset_bLockStateOnSelect;

	internal static int __PropertyOffset_bCheckToggleSelected;

	internal static int __PropertyOffset_StateSwitchAnimations;

	private TMap<EToggleStateSwitch, FToggleAnimationPlayInfo>? _StateSwitchAnimations;

	public FOnToggleStateChange OnStateChange
	{
		get
		{
			FastCheckIsValid();
			return _OnStateChange ?? (_OnStateChange = new FOnToggleStateChange(NativePtr + __PropertyOffset_OnStateChange, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnStateChange, value?.NativePtr ?? 0);
		}
	}

	public FCanExecuteChange CanExecuteChange
	{
		get
		{
			FastCheckIsValid();
			return _CanExecuteChange ?? (_CanExecuteChange = new FCanExecuteChange(NativePtr + __PropertyOffset_CanExecuteChange, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_CanExecuteChange, value?.NativePtr ?? 0);
		}
	}

	public FHoverEvent OnHover
	{
		get
		{
			FastCheckIsValid();
			return _OnHover ?? (_OnHover = new FHoverEvent(NativePtr + __PropertyOffset_OnHover, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnHover, value?.NativePtr ?? 0);
		}
	}

	public FHoverEvent OnUnHover
	{
		get
		{
			FastCheckIsValid();
			return _OnUnHover ?? (_OnUnHover = new FHoverEvent(NativePtr + __PropertyOffset_OnUnHover, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnUnHover, value?.NativePtr ?? 0);
		}
	}

	public FOnUndeterminedClicked OnUndeterminedClicked
	{
		get
		{
			FastCheckIsValid();
			return _OnUndeterminedClicked ?? (_OnUndeterminedClicked = new FOnUndeterminedClicked(NativePtr + __PropertyOffset_OnUndeterminedClicked, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnUndeterminedClicked, value?.NativePtr ?? 0);
		}
	}

	public FLGUIExtendToggleAudioDelegate OnPostAudioEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnPostAudioEvent ?? (_OnPostAudioEvent = new FLGUIExtendToggleAudioDelegate(NativePtr + __PropertyOffset_OnPostAudioEvent, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPostAudioEvent, value?.NativePtr ?? 0);
		}
	}

	public TMap<EToggleAudioTransitionState, FSoftObjectPath> AudioConfig
	{
		get
		{
			FastCheckIsValid();
			return _AudioConfig ?? (_AudioConfig = new TMap<EToggleAudioTransitionState, FSoftObjectPath>(NativePtr + __PropertyOffset_AudioConfig, this));
		}
		set
		{
			AudioConfig.CopyAssign(value);
		}
	}

	public unsafe bool bIgnoreSelectedHover
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreSelectedHover);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreSelectedHover) = value;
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

	public FLGUIExtendToggleAudioWithStateDelegate OnPostAudioStateEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnPostAudioStateEvent ?? (_OnPostAudioStateEvent = new FLGUIExtendToggleAudioWithStateDelegate(NativePtr + __PropertyOffset_OnPostAudioStateEvent, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPostAudioStateEvent, value?.NativePtr ?? 0);
		}
	}

	public FLGUIExtendToggleDynamicDelegate OnPointEnterCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointEnterCallBack ?? (_OnPointEnterCallBack = new FLGUIExtendToggleDynamicDelegate(NativePtr + __PropertyOffset_OnPointEnterCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointEnterCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIExtendToggleDynamicDelegate OnPointExitCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointExitCallBack ?? (_OnPointExitCallBack = new FLGUIExtendToggleDynamicDelegate(NativePtr + __PropertyOffset_OnPointExitCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointExitCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIExtendToggleDynamicDelegate OnPointDownCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointDownCallBack ?? (_OnPointDownCallBack = new FLGUIExtendToggleDynamicDelegate(NativePtr + __PropertyOffset_OnPointDownCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointDownCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIExtendToggleDynamicDelegate OnPointUpCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointUpCallBack ?? (_OnPointUpCallBack = new FLGUIExtendToggleDynamicDelegate(NativePtr + __PropertyOffset_OnPointUpCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointUpCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIExtendToggleWithEventDataDynamicDelegate OnPointUpCallBackWithEventData
	{
		get
		{
			FastCheckIsValid();
			return _OnPointUpCallBackWithEventData ?? (_OnPointUpCallBackWithEventData = new FLGUIExtendToggleWithEventDataDynamicDelegate(NativePtr + __PropertyOffset_OnPointUpCallBackWithEventData, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointUpCallBackWithEventData, value?.NativePtr ?? 0);
		}
	}

	public FLGUIExtendToggleDynamicDelegate OnPointCancelCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointCancelCallBack ?? (_OnPointCancelCallBack = new FLGUIExtendToggleDynamicDelegate(NativePtr + __PropertyOffset_OnPointCancelCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointCancelCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIExtendToggleDynamicDelegateOneParams OnPointerBeginDragCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointerBeginDragCallBack ?? (_OnPointerBeginDragCallBack = new FLGUIExtendToggleDynamicDelegateOneParams(NativePtr + __PropertyOffset_OnPointerBeginDragCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointerBeginDragCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIExtendToggleDynamicDelegateOneParams OnPointerDragCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointerDragCallBack ?? (_OnPointerDragCallBack = new FLGUIExtendToggleDynamicDelegateOneParams(NativePtr + __PropertyOffset_OnPointerDragCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointerDragCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIExtendToggleDynamicDelegateOneParams OnPointerEndDragCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointerEndDragCallBack ?? (_OnPointerEndDragCallBack = new FLGUIExtendToggleDynamicDelegateOneParams(NativePtr + __PropertyOffset_OnPointerEndDragCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointerEndDragCallBack, value?.NativePtr ?? 0);
		}
	}

	public unsafe EToggleState ToggleState
	{
		get
		{
			return *(EToggleState*)(NativePtr + __PropertyOffset_ToggleState);
		}
		set
		{
			*(EToggleState*)(NativePtr + __PropertyOffset_ToggleState) = value;
		}
	}

	public unsafe TWeakObjectPtr<AActor> ToggleGroupActor
	{
		get
		{
			return *(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_ToggleGroupActor);
		}
		set
		{
			*(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_ToggleGroupActor) = value;
		}
	}

	public unsafe bool bToggleOnSelect
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bToggleOnSelect);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bToggleOnSelect) = value;
		}
	}

	public unsafe bool bLockStateOnSelect
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bLockStateOnSelect);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bLockStateOnSelect) = value;
		}
	}

	public unsafe bool bCheckToggleSelected
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bCheckToggleSelected);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bCheckToggleSelected) = value;
		}
	}

	public TMap<EToggleStateSwitch, FToggleAnimationPlayInfo> StateSwitchAnimations
	{
		get
		{
			FastCheckIsValid();
			return _StateSwitchAnimations ?? (_StateSwitchAnimations = new TMap<EToggleStateSwitch, FToggleAnimationPlayInfo>(NativePtr + __PropertyOffset_StateSwitchAnimations, this));
		}
		set
		{
			StateSwitchAnimations.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIExtendToggle()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIExtendToggle(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetToggleStateForce(EToggleState State, bool bFireEvent = false, bool bIngnoreAnim = false, bool bJumpToLastFrame = false)
	{
		__SetToggleStateForce_Internal(NativePtr, State, bFireEvent, bIngnoreAnim, bJumpToLastFrame);
	}

	public EToggleChangeStateResult SetToggleState(EToggleState State, bool bFireEvent = false, bool bIngnoreAnim = false, bool bJumpToLastFrame = false)
	{
		return __SetToggleState_Internal(NativePtr, State, bFireEvent, bIngnoreAnim, bJumpToLastFrame);
	}

	public void SetToggleGroup(AActor? TogGroupActor)
	{
		__SetToggleGroup_Internal(NativePtr, TogGroupActor?.NativePtr ?? IntPtr.Zero);
	}

	public void SetAllTransitionsEnable(bool bIsEnable)
	{
		__SetAllTransitionsEnable_Internal(NativePtr, bIsEnable);
	}

	public EToggleState GetToggleState()
	{
		return __GetToggleState_Internal(NativePtr);
	}

	public UUIExtendToggleGroup? GetToggleGroup()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIExtendToggleGroup>(__GetToggleGroup_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToggleStateForce_Internal(nint @this, EToggleState State, bool bFireEvent, bool bIngnoreAnim, bool bJumpToLastFrame);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EToggleChangeStateResult __SetToggleState_Internal(nint @this, EToggleState State, bool bFireEvent, bool bIngnoreAnim, bool bJumpToLastFrame);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetToggleGroup_Internal(nint @this, nint TogGroupActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllTransitionsEnable_Internal(nint @this, bool bIsEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EToggleState __GetToggleState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetToggleGroup_Internal(nint @this);

	static UUIExtendToggle()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIExtendToggle");
	}

	protected UUIExtendToggle(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
