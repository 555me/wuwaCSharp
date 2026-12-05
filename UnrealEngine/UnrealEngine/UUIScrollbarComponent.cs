using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIScrollbarComponent")]
[UnrealStructLayout(1160, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1160)]
public class UUIScrollbarComponent : UUISelectableComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIScrollbarComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Value;

	internal static int __PropertyOffset_Size;

	internal static int __PropertyOffset_HandleActor;

	internal static int __PropertyOffset_Handle;

	internal static int __PropertyOffset_HandleArea;

	internal static int __PropertyOffset_ScrollViewBackgroundActor;

	internal static int __PropertyOffset_ScrollViewBackgroundComponent;

	internal static int __PropertyOffset_MainScrollbar;

	internal static int __PropertyOffset_ViewId;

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

	public unsafe float Size
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Size);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Size) = value;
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

	public unsafe TWeakObjectPtr<AActor> ScrollViewBackgroundActor
	{
		get
		{
			return *(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_ScrollViewBackgroundActor);
		}
		set
		{
			*(TWeakObjectPtr<AActor>*)(NativePtr + __PropertyOffset_ScrollViewBackgroundActor) = value;
		}
	}

	public unsafe TWeakObjectPtr<UUIItem> ScrollViewBackgroundComponent
	{
		get
		{
			return *(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_ScrollViewBackgroundComponent);
		}
		set
		{
			*(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_ScrollViewBackgroundComponent) = value;
		}
	}

	public unsafe bool MainScrollbar
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_MainScrollbar);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_MainScrollbar) = value;
		}
	}

	public unsafe int ViewId
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_ViewId);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_ViewId) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIScrollbarComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIScrollbarComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnregisterSlideEvent(in FLGUIDelegateHandleWrapper? InDelegateHandle)
	{
		__UnregisterSlideEvent_Internal(NativePtr, (InDelegateHandle ?? new FLGUIDelegateHandleWrapper()).NativePtr);
	}

	public void SetValueAndSize(float InValue, float InSize, bool FireEvent = true)
	{
		__SetValueAndSize_Internal(NativePtr, InValue, InSize, FireEvent);
	}

	public void SetValue(float InValue, bool FireEvent = true)
	{
		__SetValue_Internal(NativePtr, InValue, FireEvent);
	}

	public void SetSize(float InSize)
	{
		__SetSize_Internal(NativePtr, InSize);
	}

	public static void SetScrollbarDelegate(in FLGUIScrollbarDelegate? Delegate)
	{
		__SetScrollbarDelegate_Internal(Delegate?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ResetScrollbarDelegate();

	public FLGUIDelegateHandleWrapper RegisterSlideEvent(in FLGUIScrollbarDynamicDelegate? InDelegate)
	{
		return new FLGUIDelegateHandleWrapper(__RegisterSlideEvent_Internal(NativePtr, InDelegate?.NativePtr ?? 0), null);
	}

	public float GetValue()
	{
		return __GetValue_Internal(NativePtr);
	}

	public float GetSize()
	{
		return __GetSize_Internal(NativePtr);
	}

	public void ChangeSchedule(ELGUINavigationDirection InDirection)
	{
		__ChangeSchedule_Internal(NativePtr, InDirection);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterSlideEvent_Internal(nint @this, nint InDelegateHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetValueAndSize_Internal(nint @this, float InValue, float InSize, bool FireEvent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetValue_Internal(nint @this, float InValue, bool FireEvent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSize_Internal(nint @this, float InSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetScrollbarDelegate_Internal(nint Delegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RegisterSlideEvent_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetValue_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSize_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ChangeSchedule_Internal(nint @this, ELGUINavigationDirection InDirection);

	static UUIScrollbarComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIScrollbarComponent");
	}

	protected UUIScrollbarComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
