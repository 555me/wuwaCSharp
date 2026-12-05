#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIDraggableComponent")]
[UnrealStructLayout(768, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 768)]
public class UUIDraggableComponent : ULGUIBehaviour, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIDraggableComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnPointerDownCallBack;

	private FLGUIDraggableDynamicDelegate? _OnPointerDownCallBack;

	internal static int __PropertyOffset_OnPointerUpCallBack;

	private FLGUIDraggableDynamicDelegate? _OnPointerUpCallBack;

	internal static int __PropertyOffset_OnPointerCancelCallBack;

	private FLGUIDraggableDynamicDelegate? _OnPointerCancelCallBack;

	internal static int __PropertyOffset_OnPointerBeginDragCallBack;

	private FLGUIDraggableDynamicDelegate? _OnPointerBeginDragCallBack;

	internal static int __PropertyOffset_OnPointerDragCallBack;

	private FLGUIDraggableDynamicDelegate? _OnPointerDragCallBack;

	internal static int __PropertyOffset_OnPointerEndDragCallBack;

	private FLGUIDraggableDynamicDelegate? _OnPointerEndDragCallBack;

	internal static int __PropertyOffset_OnPointerScrollCallBack;

	private FLGUIDraggableDynamicDelegate? _OnPointerScrollCallBack;

	internal static int __PropertyOffset_OnUIDimensionsChangedCallBack;

	private FLGUIDraggableDynamicDelegateTwoParams? _OnUIDimensionsChangedCallBack;

	internal static int __PropertyOffset_NeedInterruptDelegate;

	private FLGUIDraggableNeedInterruptDelegate? _NeedInterruptDelegate;

	internal static int __PropertyOffset_bNeedInterrupt;

	internal static int __PropertyOffset_AllowEventBubbleUp;

	internal static int __PropertyOffset_NavigateToPrevDelegate;

	private FLGUIDraggableNavigateToPrevDelegate? _NavigateToPrevDelegate;

	internal static int __PropertyOffset_NavigateToNextDelegate;

	private FLGUIDraggableNavigateToNextDelegate? _NavigateToNextDelegate;

	private static nint __NotifyNavigateToPrev_NativeFunctionPtr;

	private static nint __NotifyNavigateToNext_NativeFunctionPtr;

	public FLGUIDraggableDynamicDelegate OnPointerDownCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointerDownCallBack ?? (_OnPointerDownCallBack = new FLGUIDraggableDynamicDelegate(NativePtr + __PropertyOffset_OnPointerDownCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointerDownCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIDraggableDynamicDelegate OnPointerUpCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointerUpCallBack ?? (_OnPointerUpCallBack = new FLGUIDraggableDynamicDelegate(NativePtr + __PropertyOffset_OnPointerUpCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointerUpCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIDraggableDynamicDelegate OnPointerCancelCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointerCancelCallBack ?? (_OnPointerCancelCallBack = new FLGUIDraggableDynamicDelegate(NativePtr + __PropertyOffset_OnPointerCancelCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointerCancelCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIDraggableDynamicDelegate OnPointerBeginDragCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointerBeginDragCallBack ?? (_OnPointerBeginDragCallBack = new FLGUIDraggableDynamicDelegate(NativePtr + __PropertyOffset_OnPointerBeginDragCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointerBeginDragCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIDraggableDynamicDelegate OnPointerDragCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointerDragCallBack ?? (_OnPointerDragCallBack = new FLGUIDraggableDynamicDelegate(NativePtr + __PropertyOffset_OnPointerDragCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointerDragCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIDraggableDynamicDelegate OnPointerEndDragCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointerEndDragCallBack ?? (_OnPointerEndDragCallBack = new FLGUIDraggableDynamicDelegate(NativePtr + __PropertyOffset_OnPointerEndDragCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointerEndDragCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIDraggableDynamicDelegate OnPointerScrollCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnPointerScrollCallBack ?? (_OnPointerScrollCallBack = new FLGUIDraggableDynamicDelegate(NativePtr + __PropertyOffset_OnPointerScrollCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPointerScrollCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIDraggableDynamicDelegateTwoParams OnUIDimensionsChangedCallBack
	{
		get
		{
			FastCheckIsValid();
			return _OnUIDimensionsChangedCallBack ?? (_OnUIDimensionsChangedCallBack = new FLGUIDraggableDynamicDelegateTwoParams(NativePtr + __PropertyOffset_OnUIDimensionsChangedCallBack, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnUIDimensionsChangedCallBack, value?.NativePtr ?? 0);
		}
	}

	public FLGUIDraggableNeedInterruptDelegate NeedInterruptDelegate
	{
		get
		{
			FastCheckIsValid();
			return _NeedInterruptDelegate ?? (_NeedInterruptDelegate = new FLGUIDraggableNeedInterruptDelegate(NativePtr + __PropertyOffset_NeedInterruptDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_NeedInterruptDelegate, value?.NativePtr ?? 0);
		}
	}

	public unsafe bool bNeedInterrupt
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bNeedInterrupt);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bNeedInterrupt) = value;
		}
	}

	public unsafe bool AllowEventBubbleUp
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_AllowEventBubbleUp);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_AllowEventBubbleUp) = value;
		}
	}

	public FLGUIDraggableNavigateToPrevDelegate NavigateToPrevDelegate
	{
		get
		{
			FastCheckIsValid();
			return _NavigateToPrevDelegate ?? (_NavigateToPrevDelegate = new FLGUIDraggableNavigateToPrevDelegate(NativePtr + __PropertyOffset_NavigateToPrevDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_NavigateToPrevDelegate, value?.NativePtr ?? 0);
		}
	}

	public FLGUIDraggableNavigateToNextDelegate NavigateToNextDelegate
	{
		get
		{
			FastCheckIsValid();
			return _NavigateToNextDelegate ?? (_NavigateToNextDelegate = new FLGUIDraggableNavigateToNextDelegate(NativePtr + __PropertyOffset_NavigateToNextDelegate, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_NavigateToNextDelegate, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIDraggableComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIDraggableComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[SkipLocalsInit]
	public unsafe void NotifyNavigateToPrev()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __NotifyNavigateToPrev_NativeFunctionPtr, null);
	}

	[SkipLocalsInit]
	public unsafe void NotifyNavigateToNext()
	{
		UnrealReflectionUtils.CallUFunction(NativePtr, __NotifyNavigateToNext_NativeFunctionPtr, null);
	}

	static UUIDraggableComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIDraggableComponent");
	}

	protected UUIDraggableComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
