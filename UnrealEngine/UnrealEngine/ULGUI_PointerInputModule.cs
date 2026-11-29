using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUI_PointerInputModule")]
[UnrealStructLayout(296, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 296)]
public abstract class ULGUI_PointerInputModule : ULGUIBaseInputModule, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUI_PointerInputModule";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_eventSystem;

	public unsafe ULGUIEventSystem? eventSystem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUIEventSystem>((void**)(NativePtr + __PropertyOffset_eventSystem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_eventSystem), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void UpdateNavigation(USceneComponent? NewSelectable)
	{
		__UpdateNavigation_Internal(NativePtr, NewSelectable?.NativePtr ?? IntPtr.Zero);
	}

	public void UnregisterInputChangeEvent(FLGUIDelegateHandleWrapper? delegateHandle)
	{
		__UnregisterInputChangeEvent_Internal(NativePtr, (delegateHandle ?? new FLGUIDelegateHandleWrapper()).NativePtr);
	}

	public void SwitchToNavigationInputType()
	{
		__SwitchToNavigationInputType_Internal(NativePtr);
	}

	public void SetCurrentInputKeyType(EInputKeyType InputKeyType)
	{
		__SetCurrentInputKeyType_Internal(NativePtr, InputKeyType);
	}

	public void SetClickThreshold(float Value)
	{
		__SetClickThreshold_Internal(NativePtr, Value);
	}

	public FLGUIDelegateHandleWrapper RegisterInputChangeEvent(in FLGUIPointerInputChange_DynamicDelegate? pointerInputChange)
	{
		return new FLGUIDelegateHandleWrapper(__RegisterInputChangeEvent_Internal(NativePtr, pointerInputChange?.NativePtr ?? 0), null);
	}

	public bool IsPointerEventDataLineTrace(ULGUIPointerEventData? InPointerEventData)
	{
		return __IsPointerEventDataLineTrace_Internal(NativePtr, InPointerEventData?.NativePtr ?? IntPtr.Zero);
	}

	public void InputTriggerForNavigation(bool triggerPress)
	{
		__InputTriggerForNavigation_Internal(NativePtr, triggerPress);
	}

	public void InputNavigation(ELGUINavigationDirection direction, bool pressOrRelease)
	{
		__InputNavigation_Internal(NativePtr, direction, pressOrRelease);
	}

	public ULGUIPointerEventData? GetPointerEventData(int PointerId, bool CreateIfNotExist = false)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<ULGUIPointerEventData>(__GetPointerEventData_Internal(NativePtr, PointerId, CreateIfNotExist));
	}

	public UUIItem? GetNowHitComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIItem>(__GetNowHitComponent_Internal(NativePtr));
	}

	public EInputKeyType GetCurrentInputKeyType()
	{
		return __GetCurrentInputKeyType_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateNavigation_Internal(nint @this, nint NewSelectable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterInputChangeEvent_Internal(nint @this, nint delegateHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SwitchToNavigationInputType_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCurrentInputKeyType_Internal(nint @this, EInputKeyType InputKeyType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetClickThreshold_Internal(nint @this, float Value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RegisterInputChangeEvent_Internal(nint @this, nint pointerInputChange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsPointerEventDataLineTrace_Internal(nint @this, nint InPointerEventData);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputTriggerForNavigation_Internal(nint @this, bool triggerPress);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InputNavigation_Internal(nint @this, ELGUINavigationDirection direction, bool pressOrRelease);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetPointerEventData_Internal(nint @this, int PointerId, bool CreateIfNotExist);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetNowHitComponent_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern EInputKeyType __GetCurrentInputKeyType_Internal(nint @this);

	static ULGUI_PointerInputModule()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUI_PointerInputModule");
	}

	protected ULGUI_PointerInputModule()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ULGUI_PointerInputModule(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
