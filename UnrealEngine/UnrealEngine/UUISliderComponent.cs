#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UISliderComponent")]
[UnrealStructLayout(1320, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1320)]
public class UUISliderComponent : UUISelectableComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UISliderComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Value;

	internal static int __PropertyOffset_MinValue;

	internal static int __PropertyOffset_MaxValue;

	internal static int __PropertyOffset_WholeNumbers;

	internal static int __PropertyOffset_FillActor;

	internal static int __PropertyOffset_HandleActor;

	internal static int __PropertyOffset_OnValueChangeCb;

	private FLGUISliderDynamicDelegate? _OnValueChangeCb;

	internal static int __PropertyOffset_OnEndDragCb;

	private FLGUISliderEndDragDelegate? _OnEndDragCb;

	internal static int __PropertyOffset_OnPointUpCallBack;

	private FLGUISliderPointUpDelegateOneParams? _OnPointUpCallBack;

	internal static int __PropertyOffset_DragBeginAudioEvent;

	internal static int __PropertyOffset_DragEndAudioEvent;

	internal static int __PropertyOffset_DraggingAudioEvent;

	internal static int __PropertyOffset_DraggingAudioEventInterval;

	internal static int __PropertyOffset_Fill;

	internal static int __PropertyOffset_FillArea;

	internal static int __PropertyOffset_Handle;

	internal static int __PropertyOffset_HandleArea;

	public unsafe float Value
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Value);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Value) = value;
		}
	}

	public unsafe float MinValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MinValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MinValue) = value;
		}
	}

	public unsafe float MaxValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_MaxValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_MaxValue) = value;
		}
	}

	public unsafe bool WholeNumbers
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_WholeNumbers);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_WholeNumbers) = value;
		}
	}

	public unsafe TWeakObjectPtr<AUIBaseActor> FillActor
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_FillActor);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_FillActor) = value;
		}
	}

	public unsafe TWeakObjectPtr<AUIBaseActor> HandleActor
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_HandleActor);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_HandleActor) = value;
		}
	}

	public FLGUISliderDynamicDelegate OnValueChangeCb
	{
		get
		{
			FastCheckIsValid();
			return _OnValueChangeCb ?? (_OnValueChangeCb = new FLGUISliderDynamicDelegate(NativePtr + __PropertyOffset_OnValueChangeCb, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnValueChangeCb, value?.NativePtr ?? 0);
		}
	}

	public FLGUISliderEndDragDelegate OnEndDragCb
	{
		get
		{
			FastCheckIsValid();
			return _OnEndDragCb ?? (_OnEndDragCb = new FLGUISliderEndDragDelegate(NativePtr + __PropertyOffset_OnEndDragCb, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnEndDragCb, value?.NativePtr ?? 0);
		}
	}

	public FLGUISliderPointUpDelegateOneParams OnPointUpCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointUpCallBack ?? (_OnPointUpCallBack = new FLGUISliderPointUpDelegateOneParams(NativePtr + __PropertyOffset_OnPointUpCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointUpCallBack, value?.NativePtr ?? 0);
		}
	}

	public unsafe UAkAudioEvent? DragBeginAudioEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(NativePtr + __PropertyOffset_DragBeginAudioEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DragBeginAudioEvent), value);
		}
	}

	public unsafe UAkAudioEvent? DragEndAudioEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(NativePtr + __PropertyOffset_DragEndAudioEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DragEndAudioEvent), value);
		}
	}

	public unsafe UAkAudioEvent? DraggingAudioEvent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UAkAudioEvent>((void**)(NativePtr + __PropertyOffset_DraggingAudioEvent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_DraggingAudioEvent), value);
		}
	}

	public unsafe float DraggingAudioEventInterval
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_DraggingAudioEventInterval);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_DraggingAudioEventInterval) = value;
		}
	}

	public unsafe TWeakObjectPtr<UUIItem> Fill
	{
		get
		{
			return *(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_Fill);
		}
		set
		{
			*(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_Fill) = value;
		}
	}

	public unsafe TWeakObjectPtr<UUIItem> FillArea
	{
		get
		{
			return *(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_FillArea);
		}
		set
		{
			*(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_FillArea) = value;
		}
	}

	public unsafe TWeakObjectPtr<UUIItem> Handle
	{
		get
		{
			return *(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_Handle);
		}
		set
		{
			*(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_Handle) = value;
		}
	}

	public unsafe TWeakObjectPtr<UUIItem> HandleArea
	{
		get
		{
			return *(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_HandleArea);
		}
		set
		{
			*(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_HandleArea) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUISliderComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUISliderComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnregisterSlideEvent(in FLGUIDelegateHandleWrapper? InDelegateHandle)
	{
		__UnregisterSlideEvent_Internal(NativePtr, (InDelegateHandle ?? new FLGUIDelegateHandleWrapper()).NativePtr);
	}

	public void SetValueWithAudio(float InValue, bool FireEvent = true)
	{
		__SetValueWithAudio_Internal(NativePtr, InValue, FireEvent);
	}

	public void SetValue(float InValue, bool FireEvent = true)
	{
		__SetValue_Internal(NativePtr, InValue, FireEvent);
	}

	public void SetProgressIncrement(float incrementValue, bool needRound = true, bool NeedAudio = false)
	{
		__SetProgressIncrement_Internal(NativePtr, incrementValue, needRound, NeedAudio);
	}

	public void SetMinValue(float InMinValue, bool KeepRelativeValue, bool FireEvent = true)
	{
		__SetMinValue_Internal(NativePtr, InMinValue, KeepRelativeValue, FireEvent);
	}

	public void SetMaxValue(float InMaxValue, bool KeepRelativeValue, bool FireEvent = true)
	{
		__SetMaxValue_Internal(NativePtr, InMaxValue, KeepRelativeValue, FireEvent);
	}

	public FLGUIDelegateHandleWrapper RegisterSlideEvent(in FLGUISliderDynamicDelegate? InDelegate)
	{
		return new FLGUIDelegateHandleWrapper(__RegisterSlideEvent_Internal(NativePtr, InDelegate?.NativePtr ?? 0), null);
	}

	public float GetValue()
	{
		return __GetValue_Internal(NativePtr);
	}

	public float GetMinValue()
	{
		return __GetMinValue_Internal(NativePtr);
	}

	public float GetMaxValue()
	{
		return __GetMaxValue_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterSlideEvent_Internal(nint @this, nint InDelegateHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetValueWithAudio_Internal(nint @this, float InValue, bool FireEvent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetValue_Internal(nint @this, float InValue, bool FireEvent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetProgressIncrement_Internal(nint @this, float incrementValue, bool needRound, bool NeedAudio);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMinValue_Internal(nint @this, float InMinValue, bool KeepRelativeValue, bool FireEvent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaxValue_Internal(nint @this, float InMaxValue, bool KeepRelativeValue, bool FireEvent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RegisterSlideEvent_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetValue_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMinValue_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMaxValue_Internal(nint @this);

	static UUISliderComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UISliderComponent");
	}

	protected UUISliderComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
