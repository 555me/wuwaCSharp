#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIToggleComponent")]
[UnrealStructLayout(1232, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1232)]
public class UUIToggleComponent : UUISelectableComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIToggleComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ToggleActor;

	internal static int __PropertyOffset_ToggleTransitionComp;

	internal static int __PropertyOffset_ToggleTransitionTweener;

	internal static int __PropertyOffset_OnAlpha;

	internal static int __PropertyOffset_OffAlpha;

	internal static int __PropertyOffset_OnColor;

	internal static int __PropertyOffset_OffColor;

	internal static int __PropertyOffset_ToggleDuration;

	internal static int __PropertyOffset_OnTransitionName;

	internal static int __PropertyOffset_OffTransitionName;

	internal static int __PropertyOffset_OnActor;

	internal static int __PropertyOffset_OffActor;

	internal static int __PropertyOffset_IsOn;

	internal static int __PropertyOffset_bToggleOnSelect;

	internal static int __PropertyOffset_UIToggleGroupActor;

	internal static int __PropertyOffset_OnToggleEvent;

	private FLGUIToggleDynamicDelegate? _OnToggleEvent;

	public unsafe TWeakObjectPtr<AUIBaseActor> ToggleActor
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_ToggleActor);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_ToggleActor) = value;
		}
	}

	public unsafe TWeakObjectPtr<UUISelectableTransitionComponent> ToggleTransitionComp
	{
		get
		{
			return *(TWeakObjectPtr<UUISelectableTransitionComponent>*)(NativePtr + __PropertyOffset_ToggleTransitionComp);
		}
		set
		{
			*(TWeakObjectPtr<UUISelectableTransitionComponent>*)(NativePtr + __PropertyOffset_ToggleTransitionComp) = value;
		}
	}

	public unsafe ULTweener? ToggleTransitionTweener
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULTweener>((void**)(NativePtr + __PropertyOffset_ToggleTransitionTweener));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ToggleTransitionTweener), value);
		}
	}

	public unsafe float OnAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OnAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OnAlpha) = value;
		}
	}

	public unsafe float OffAlpha
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_OffAlpha);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_OffAlpha) = value;
		}
	}

	public unsafe FColor OnColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_OnColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_OnColor) = value;
		}
	}

	public unsafe FColor OffColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_OffColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_OffColor) = value;
		}
	}

	public unsafe float ToggleDuration
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_ToggleDuration);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_ToggleDuration) = value;
		}
	}

	public unsafe FName OnTransitionName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_OnTransitionName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_OnTransitionName) = value;
		}
	}

	public unsafe FName OffTransitionName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_OffTransitionName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_OffTransitionName) = value;
		}
	}

	public unsafe TWeakObjectPtr<AUIBaseActor> OnActor
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_OnActor);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_OnActor) = value;
		}
	}

	public unsafe TWeakObjectPtr<AUIBaseActor> OffActor
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_OffActor);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_OffActor) = value;
		}
	}

	public unsafe bool IsOn
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_IsOn);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_IsOn) = value;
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

	public unsafe TWeakObjectPtr<AActor> UIToggleGroupActor
	{
		get
		{
			return *(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_UIToggleGroupActor);
		}
		set
		{
			*(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_UIToggleGroupActor) = value;
		}
	}

	public FLGUIToggleDynamicDelegate OnToggleEvent
	{
		get
		{
			FastCheckIsValid();
			return _OnToggleEvent ?? (_OnToggleEvent = new FLGUIToggleDynamicDelegate(NativePtr + __PropertyOffset_OnToggleEvent, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnToggleEvent, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIToggleComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIToggleComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnregisterToggleEvent(in FLGUIDelegateHandleWrapper? InDelegateHandle)
	{
		__UnregisterToggleEvent_Internal(NativePtr, (InDelegateHandle ?? new FLGUIDelegateHandleWrapper()).NativePtr);
	}

	public void SetValue(bool newValue, bool fireEvent = true)
	{
		__SetValue_Internal(NativePtr, newValue, fireEvent);
	}

	public void SetState(bool newState, bool fireEvent = true)
	{
		__SetState_Internal(NativePtr, newState, fireEvent);
	}

	public FLGUIDelegateHandleWrapper RegisterToggleEvent(in FLGUIToggleDynamicDelegate? InDelegate)
	{
		return new FLGUIDelegateHandleWrapper(__RegisterToggleEvent_Internal(NativePtr, InDelegate?.NativePtr ?? 0), null);
	}

	public bool GetValue()
	{
		return __GetValue_Internal(NativePtr);
	}

	public AActor? GetToggleGroupActor()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetToggleGroupActor_Internal(NativePtr));
	}

	public bool GetState()
	{
		return __GetState_Internal(NativePtr);
	}

	public int GetIndexInGroup()
	{
		return __GetIndexInGroup_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterToggleEvent_Internal(nint @this, nint InDelegateHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetValue_Internal(nint @this, bool newValue, bool fireEvent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetState_Internal(nint @this, bool newState, bool fireEvent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RegisterToggleEvent_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetValue_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetToggleGroupActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetIndexInGroup_Internal(nint @this);

	static UUIToggleComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIToggleComponent");
	}

	protected UUIToggleComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
