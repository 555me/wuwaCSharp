#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Script;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIEventSystem")]
[UnrealStructLayout(608, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 608)]
public class ULGUIEventSystem : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIEventSystem";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnConnectionChanged;

	private FOnControllerConnectionChanged? _OnConnectionChanged;

	internal static int __PropertyOffset_bRayEventEnable;

	internal static int __PropertyOffset_HighlightWhenMouseMoveOut;

	internal static int __PropertyOffset_pointerEventDataMap;

	private TMap<int, ULGUIPointerEventData>? _pointerEventDataMap;

	internal static int __PropertyOffset_FindDefaultNavigationDelegate;

	private FLGUIFindDefaultNavigationDelegate? _FindDefaultNavigationDelegate;

	internal static int __PropertyOffset_TryFindNavigationDelegate;

	private FLGUITryFindNavigationDelegate? _TryFindNavigationDelegate;

	internal static int __PropertyOffset_defaultInputType;

	internal static int __PropertyOffset_eventFireTypeForNavigation;

	internal static int __PropertyOffset_navigateInputInterval;

	internal static int __PropertyOffset_navigateInputIntervalForFirstTime;

	internal static int __PropertyOffset_selectedComponent;

	internal static int __PropertyOffset_navigationComponent;

	internal static int __PropertyOffset_preSelectedComponent;

	internal static int __PropertyOffset_OnScrollTriggeredDelegate;

	private FLGUIOnScrollTriggeredDelegate? _OnScrollTriggeredDelegate;

	public FOnControllerConnectionChanged OnConnectionChanged
	{
		get
		{
			FastCheckIsValid();
			return _OnConnectionChanged ?? (_OnConnectionChanged = new FOnControllerConnectionChanged(NativePtr + __PropertyOffset_OnConnectionChanged, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnConnectionChanged, value?.NativePtr ?? 0);
		}
	}

	public unsafe bool bRayEventEnable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRayEventEnable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRayEventEnable) = value;
		}
	}

	public unsafe bool HighlightWhenMouseMoveOut
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_HighlightWhenMouseMoveOut);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_HighlightWhenMouseMoveOut) = value;
		}
	}

	public TMap<int, ULGUIPointerEventData> pointerEventDataMap
	{
		get
		{
			FastCheckIsValid();
			return _pointerEventDataMap ?? (_pointerEventDataMap = new TMap<int, ULGUIPointerEventData>(NativePtr + __PropertyOffset_pointerEventDataMap, this));
		}
		set
		{
			pointerEventDataMap.CopyAssign(value);
		}
	}

	public FLGUIFindDefaultNavigationDelegate FindDefaultNavigationDelegate
	{
		get
		{
			FastCheckIsValid();
			return _FindDefaultNavigationDelegate ?? (_FindDefaultNavigationDelegate = new FLGUIFindDefaultNavigationDelegate(NativePtr + __PropertyOffset_FindDefaultNavigationDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_FindDefaultNavigationDelegate, value?.NativePtr ?? 0);
		}
	}

	public FLGUITryFindNavigationDelegate TryFindNavigationDelegate
	{
		get
		{
			FastCheckIsValid();
			return _TryFindNavigationDelegate ?? (_TryFindNavigationDelegate = new FLGUITryFindNavigationDelegate(NativePtr + __PropertyOffset_TryFindNavigationDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_TryFindNavigationDelegate, value?.NativePtr ?? 0);
		}
	}

	public unsafe ELGUIPointerInputType defaultInputType
	{
		get
		{
			return *(ELGUIPointerInputType*)(NativePtr + __PropertyOffset_defaultInputType);
		}
		set
		{
			*(ELGUIPointerInputType*)(NativePtr + __PropertyOffset_defaultInputType) = value;
		}
	}

	public unsafe ELGUIEventFireType eventFireTypeForNavigation
	{
		get
		{
			return *(ELGUIEventFireType*)(NativePtr + __PropertyOffset_eventFireTypeForNavigation);
		}
		set
		{
			*(ELGUIEventFireType*)(NativePtr + __PropertyOffset_eventFireTypeForNavigation) = value;
		}
	}

	public unsafe float navigateInputInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_navigateInputInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_navigateInputInterval) = value;
		}
	}

	public unsafe float navigateInputIntervalForFirstTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_navigateInputIntervalForFirstTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_navigateInputIntervalForFirstTime) = value;
		}
	}

	public unsafe USceneComponent? selectedComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_selectedComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_selectedComponent), value);
		}
	}

	public unsafe USceneComponent? navigationComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_navigationComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_navigationComponent), value);
		}
	}

	public unsafe USceneComponent? preSelectedComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_preSelectedComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_preSelectedComponent), value);
		}
	}

	public FLGUIOnScrollTriggeredDelegate OnScrollTriggeredDelegate
	{
		get
		{
			FastCheckIsValid();
			return _OnScrollTriggeredDelegate ?? (_OnScrollTriggeredDelegate = new FLGUIOnScrollTriggeredDelegate(NativePtr + __PropertyOffset_OnScrollTriggeredDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnScrollTriggeredDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUIEventSystem()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUIEventSystem(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnRegisterPointerEnterExitEvent()
	{
		__UnRegisterPointerEnterExitEvent_Internal(NativePtr);
	}

	public void UnregisterHitEvent(in FLGUIDelegateHandleWrapper? InHandle)
	{
		__UnregisterHitEvent_Internal(NativePtr, (InHandle ?? new FLGUIDelegateHandleWrapper()).NativePtr);
	}

	public void UnregisterGlobalListener(in FLGUIDelegateHandleWrapper? InHandle)
	{
		__UnregisterGlobalListener_Internal(NativePtr, (InHandle ?? new FLGUIDelegateHandleWrapper()).NativePtr);
	}

	public void SetSelectComponentWithDefault(USceneComponent? InSelectComp)
	{
		__SetSelectComponentWithDefault_Internal(NativePtr, InSelectComp?.NativePtr ?? IntPtr.Zero);
	}

	public void SetSelectComponent(USceneComponent? InSelectComp, ULGUIBaseEventData? eventData, ELGUIEventFireType eventFireType)
	{
		__SetSelectComponent_Internal(NativePtr, InSelectComp?.NativePtr ?? IntPtr.Zero, eventData?.NativePtr ?? IntPtr.Zero, eventFireType);
	}

	public void SetRaycastEnable(bool enable, bool clearEvent = false)
	{
		__SetRaycastEnable_Internal(NativePtr, enable, clearEvent);
	}

	public void RegisterPointerEnterExitEvent(in FLGUIPointerEnterExit_DynamicDelegate? PointerEnterExitDelegate)
	{
		__RegisterPointerEnterExitEvent_Internal(NativePtr, PointerEnterExitDelegate?.NativePtr ?? 0);
	}

	public FLGUIDelegateHandleWrapper RegisterHitEvent(in FLGUIHitDynamicDelegate? InDelegate)
	{
		return new FLGUIDelegateHandleWrapper(__RegisterHitEvent_Internal(NativePtr, InDelegate?.NativePtr ?? 0), null);
	}

	public FLGUIDelegateHandleWrapper RegisterGlobalListener(in FLGUIBaseEventDynamicDelegate? InDelegate)
	{
		return new FLGUIDelegateHandleWrapper(__RegisterGlobalListener_Internal(NativePtr, InDelegate?.NativePtr ?? 0), null);
	}

	public USceneComponent? Navigate(ELGUINavigationDirection direction, UUISelectableComponent? Selectable = null)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USceneComponent>(__Navigate_Internal(NativePtr, direction, Selectable?.NativePtr ?? IntPtr.Zero));
	}

	public bool IsRaycastEnable()
	{
		return __IsRaycastEnable_Internal(NativePtr);
	}

	public bool IsNavigationActive()
	{
		return __IsNavigationActive_Internal(NativePtr);
	}

	public void InputTrigger(bool inTriggerPress, EMouseButtonType inMouseButtonType = EMouseButtonType.Left)
	{
		__InputTrigger_Internal(NativePtr, inTriggerPress, inMouseButtonType);
	}

	public unsafe void InputScroll(in float inAxisValue)
	{
		fixed (float* ptr = &inAxisValue)
		{
			void* ptr2 = ptr;
			__InputScroll_Internal(NativePtr, in inAxisValue);
		}
	}

	public void InputNavigationUp()
	{
		__InputNavigationUp_Internal(NativePtr);
	}

	public void InputNavigationRight()
	{
		__InputNavigationRight_Internal(NativePtr);
	}

	public void InputNavigationPrev()
	{
		__InputNavigationPrev_Internal(NativePtr);
	}

	public void InputNavigationNext()
	{
		__InputNavigationNext_Internal(NativePtr);
	}

	public void InputNavigationLeft()
	{
		__InputNavigationLeft_Internal(NativePtr);
	}

	public void InputNavigationEnd()
	{
		__InputNavigationEnd_Internal(NativePtr);
	}

	public void InputNavigationDown()
	{
		__InputNavigationDown_Internal(NativePtr);
	}

	public void InputNavigationBegin()
	{
		__InputNavigationBegin_Internal(NativePtr);
	}

	public static ULGUIEventSystem? GetLGUIEventSystemInstance(UObject? WorldContextObject)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIEventSystem>(__GetLGUIEventSystemInstance_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero));
	}

	public USceneComponent? GetCurrentSelectedComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USceneComponent>(__GetCurrentSelectedComponent_Internal(NativePtr));
	}

	public ULGUIBaseInputModule? GetCurrentInputModule()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIBaseInputModule>(__GetCurrentInputModule_Internal(NativePtr));
	}

	public void ClearEvent()
	{
		__ClearEvent_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnRegisterPointerEnterExitEvent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterHitEvent_Internal(nint @this, nint InHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterGlobalListener_Internal(nint @this, nint InHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSelectComponentWithDefault_Internal(nint @this, nint InSelectComp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSelectComponent_Internal(nint @this, nint InSelectComp, nint eventData, ELGUIEventFireType eventFireType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetRaycastEnable_Internal(nint @this, bool enable, bool clearEvent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterPointerEnterExitEvent_Internal(nint @this, nint PointerEnterExitDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RegisterHitEvent_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RegisterGlobalListener_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __Navigate_Internal(nint @this, ELGUINavigationDirection direction, nint Selectable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsRaycastEnable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsNavigationActive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputTrigger_Internal(nint @this, bool inTriggerPress, EMouseButtonType inMouseButtonType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputScroll_Internal(nint @this, in float inAxisValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputNavigationUp_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputNavigationRight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputNavigationPrev_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputNavigationNext_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputNavigationLeft_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputNavigationEnd_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputNavigationDown_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputNavigationBegin_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetLGUIEventSystemInstance_Internal(nint WorldContextObject);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCurrentSelectedComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCurrentInputModule_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearEvent_Internal(nint @this);

	static ULGUIEventSystem()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIEventSystem");
	}

	protected ULGUIEventSystem(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
