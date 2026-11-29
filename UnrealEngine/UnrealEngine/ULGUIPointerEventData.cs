#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.LGUIPointerEventData")]
[UnrealStructLayout(512, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 512)]
public class ULGUIPointerEventData : ULGUIBaseEventData, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.LGUIPointerEventData";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_inputType;

	internal static int __PropertyOffset_pointerID;

	internal static int __PropertyOffset_pointerPosition;

	internal static int __PropertyOffset_currentComponent_DEPRECATED;

	internal static int __PropertyOffset_enterComponent;

	internal static int __PropertyOffset_enterComponentStack;

	private TArray<USceneComponent>? _enterComponentStack;

	internal static int __PropertyOffset_hoverComponentArray;

	private TArray<USceneComponent>? _hoverComponentArray;

	internal static int __PropertyOffset_worldPoint;

	internal static int __PropertyOffset_worldNormal;

	internal static int __PropertyOffset_faceIndex;

	internal static int __PropertyOffset_elementIndex;

	internal static int __PropertyOffset_Item;

	internal static int __PropertyOffset_moveDelta_DEPRECATED;

	internal static int __PropertyOffset_cumulativeMoveDelta_DEPRECATED;

	internal static int __PropertyOffset_scrollAxisValue;

	internal static int __PropertyOffset_rayOrigin;

	internal static int __PropertyOffset_rayDirection;

	internal static int __PropertyOffset_raycaster;

	internal static int __PropertyOffset_mouseButtonType;

	internal static int __PropertyOffset_pressComponent;

	internal static int __PropertyOffset_pressWorldPoint;

	internal static int __PropertyOffset_pressWorldNormal;

	internal static int __PropertyOffset_pressDistance;

	internal static int __PropertyOffset_pressRayOrigin;

	internal static int __PropertyOffset_pressRayDirection;

	internal static int __PropertyOffset_pressWorldToLocalTransform;

	internal static int __PropertyOffset_pressRaycaster;

	internal static int __PropertyOffset_clickTime;

	internal static int __PropertyOffset_pressTime;

	internal static int __PropertyOffset_prevMousePos;

	internal static int __PropertyOffset_isDragging;

	internal static int __PropertyOffset_dragComponent;

	internal static int __PropertyOffset_dragRayOrigin_DEPRECATED;

	internal static int __PropertyOffset_dragRayDirection_DEPRECATED;

	internal static int __PropertyOffset_nowIsTriggerPressed;

	internal static int __PropertyOffset_dragDropTriggered;

	public unsafe ELGUIPointerInputType inputType
	{
		get
		{
			return *(ELGUIPointerInputType*)(NativePtr + __PropertyOffset_inputType);
		}
		set
		{
			*(ELGUIPointerInputType*)(NativePtr + __PropertyOffset_inputType) = value;
		}
	}

	public unsafe int pointerID
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_pointerID);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_pointerID) = value;
		}
	}

	public unsafe FVector pointerPosition
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_pointerPosition);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_pointerPosition) = value;
		}
	}

	public unsafe USceneComponent? currentComponent_DEPRECATED
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_currentComponent_DEPRECATED));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_currentComponent_DEPRECATED), value);
		}
	}

	public unsafe USceneComponent? enterComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_enterComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_enterComponent), value);
		}
	}

	public TArray<USceneComponent> enterComponentStack
	{
		get
		{
			FastCheckIsValid();
			return _enterComponentStack ?? (_enterComponentStack = new TArray<USceneComponent>(NativePtr + __PropertyOffset_enterComponentStack, this));
		}
		set
		{
			enterComponentStack.CopyAssign(value);
		}
	}

	public TArray<USceneComponent> hoverComponentArray
	{
		get
		{
			FastCheckIsValid();
			return _hoverComponentArray ?? (_hoverComponentArray = new TArray<USceneComponent>(NativePtr + __PropertyOffset_hoverComponentArray, this));
		}
		set
		{
			hoverComponentArray.CopyAssign(value);
		}
	}

	public unsafe FVector worldPoint
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_worldPoint);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_worldPoint) = value;
		}
	}

	public unsafe FVector worldNormal
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_worldNormal);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_worldNormal) = value;
		}
	}

	public unsafe int faceIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_faceIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_faceIndex) = value;
		}
	}

	public unsafe byte elementIndex
	{
		get
		{
			return *(byte*)(NativePtr + __PropertyOffset_elementIndex);
		}
		set
		{
			*(byte*)(NativePtr + __PropertyOffset_elementIndex) = value;
		}
	}

	public unsafe int Item
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Item);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Item) = value;
		}
	}

	public unsafe FVector moveDelta_DEPRECATED
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_moveDelta_DEPRECATED);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_moveDelta_DEPRECATED) = value;
		}
	}

	public unsafe FVector cumulativeMoveDelta_DEPRECATED
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_cumulativeMoveDelta_DEPRECATED);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_cumulativeMoveDelta_DEPRECATED) = value;
		}
	}

	public unsafe float scrollAxisValue
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_scrollAxisValue);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_scrollAxisValue) = value;
		}
	}

	public unsafe FVector rayOrigin
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_rayOrigin);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_rayOrigin) = value;
		}
	}

	public unsafe FVector rayDirection
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_rayDirection);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_rayDirection) = value;
		}
	}

	public unsafe ULGUIBaseRaycaster? raycaster
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUIBaseRaycaster>((void**)(NativePtr + __PropertyOffset_raycaster));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_raycaster), value);
		}
	}

	public unsafe EMouseButtonType mouseButtonType
	{
		get
		{
			return *(EMouseButtonType*)(NativePtr + __PropertyOffset_mouseButtonType);
		}
		set
		{
			*(EMouseButtonType*)(NativePtr + __PropertyOffset_mouseButtonType) = value;
		}
	}

	public unsafe USceneComponent? pressComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_pressComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_pressComponent), value);
		}
	}

	public unsafe FVector pressWorldPoint
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_pressWorldPoint);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_pressWorldPoint) = value;
		}
	}

	public unsafe FVector pressWorldNormal
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_pressWorldNormal);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_pressWorldNormal) = value;
		}
	}

	public unsafe float pressDistance
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_pressDistance);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_pressDistance) = value;
		}
	}

	public unsafe FVector pressRayOrigin
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_pressRayOrigin);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_pressRayOrigin) = value;
		}
	}

	public unsafe FVector pressRayDirection
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_pressRayDirection);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_pressRayDirection) = value;
		}
	}

	public unsafe FTransform pressWorldToLocalTransform
	{
		get
		{
			return *(FTransform*)(NativePtr + __PropertyOffset_pressWorldToLocalTransform);
		}
		set
		{
			*(FTransform*)(NativePtr + __PropertyOffset_pressWorldToLocalTransform) = value;
		}
	}

	public unsafe ULGUIBaseRaycaster? pressRaycaster
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<ULGUIBaseRaycaster>((void**)(NativePtr + __PropertyOffset_pressRaycaster));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_pressRaycaster), value);
		}
	}

	public unsafe float clickTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_clickTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_clickTime) = value;
		}
	}

	public unsafe float pressTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_pressTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_pressTime) = value;
		}
	}

	public unsafe FVector2D prevMousePos
	{
		get
		{
			return *(FVector2D*)(NativePtr + __PropertyOffset_prevMousePos);
		}
		set
		{
			*(FVector2D*)(NativePtr + __PropertyOffset_prevMousePos) = value;
		}
	}

	public unsafe bool isDragging
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_isDragging);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_isDragging) = value;
		}
	}

	public unsafe USceneComponent? dragComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USceneComponent>((void**)(NativePtr + __PropertyOffset_dragComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_dragComponent), value);
		}
	}

	public unsafe FVector dragRayOrigin_DEPRECATED
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_dragRayOrigin_DEPRECATED);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_dragRayOrigin_DEPRECATED) = value;
		}
	}

	public unsafe FVector dragRayDirection_DEPRECATED
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_dragRayDirection_DEPRECATED);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_dragRayDirection_DEPRECATED) = value;
		}
	}

	public unsafe bool nowIsTriggerPressed
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_nowIsTriggerPressed);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_nowIsTriggerPressed) = value;
		}
	}

	public unsafe bool dragDropTriggered
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_dragDropTriggered);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_dragDropTriggered) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULGUIPointerEventData()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULGUIPointerEventData(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public FVector GetWorldPointSpherical()
	{
		return __GetWorldPointSpherical_Internal(NativePtr);
	}

	public FVector GetWorldPointInPlane()
	{
		return __GetWorldPointInPlane_Internal(NativePtr);
	}

	public FVector GetLocalPointInPlane()
	{
		return __GetLocalPointInPlane_Internal(NativePtr);
	}

	public FVector GetDragRayOrigin()
	{
		return __GetDragRayOrigin_Internal(NativePtr);
	}

	public FVector GetDragRayDirection()
	{
		return __GetDragRayDirection_Internal(NativePtr);
	}

	public FVector GetCumulativeMoveDelta()
	{
		return __GetCumulativeMoveDelta_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetWorldPointSpherical_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetWorldPointInPlane_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetLocalPointInPlane_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetDragRayOrigin_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetDragRayDirection_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetCumulativeMoveDelta_Internal(nint @this);

	static ULGUIPointerEventData()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.LGUIPointerEventData");
	}

	protected ULGUIPointerEventData(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
