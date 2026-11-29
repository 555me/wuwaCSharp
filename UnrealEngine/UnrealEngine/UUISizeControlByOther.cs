using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UISizeControlByOther")]
[UnrealStructLayout(440, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 440)]
public class UUISizeControlByOther : UUILayoutBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UISizeControlByOther";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TargetActor;

	internal static int __PropertyOffset_ControlWidth;

	internal static int __PropertyOffset_ControlHeight;

	internal static int __PropertyOffset_UseWidthRange;

	internal static int __PropertyOffset_UseHeightRange;

	internal static int __PropertyOffset_MaxWidth;

	internal static int __PropertyOffset_MinWidth;

	internal static int __PropertyOffset_MaxHeight;

	internal static int __PropertyOffset_MinHeight;

	internal static int __PropertyOffset_AdditionalWidth;

	internal static int __PropertyOffset_AdditionalHeight;

	internal static int __PropertyOffset_bSizeZeroWhenNotActive;

	internal static int __PropertyOffset_TargetUIItem;

	public unsafe TWeakObjectPtr<AUIBaseActor> TargetActor
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_TargetActor);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_TargetActor) = value;
		}
	}

	public unsafe bool ControlWidth
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ControlWidth);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ControlWidth) = value;
		}
	}

	public unsafe bool ControlHeight
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_ControlHeight);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_ControlHeight) = value;
		}
	}

	public unsafe bool UseWidthRange
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseWidthRange);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseWidthRange) = value;
		}
	}

	public unsafe bool UseHeightRange
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_UseHeightRange);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_UseHeightRange) = value;
		}
	}

	public unsafe int MaxWidth
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxWidth);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxWidth) = value;
		}
	}

	public unsafe int MinWidth
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MinWidth);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MinWidth) = value;
		}
	}

	public unsafe int MaxHeight
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MaxHeight);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MaxHeight) = value;
		}
	}

	public unsafe int MinHeight
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_MinHeight);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_MinHeight) = value;
		}
	}

	public unsafe float AdditionalWidth
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AdditionalWidth);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AdditionalWidth) = value;
		}
	}

	public unsafe float AdditionalHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_AdditionalHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_AdditionalHeight) = value;
		}
	}

	public unsafe bool bSizeZeroWhenNotActive
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bSizeZeroWhenNotActive);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bSizeZeroWhenNotActive) = value;
		}
	}

	public unsafe TWeakObjectPtr<UUIItem> TargetUIItem
	{
		get
		{
			return *(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_TargetUIItem);
		}
		set
		{
			*(TWeakObjectPtr<UUIItem>*)(NativePtr + __PropertyOffset_TargetUIItem) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUISizeControlByOther()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUISizeControlByOther(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetTargetActor(AUIBaseActor? NewTargetActor)
	{
		__SetTargetActor_Internal(NativePtr, NewTargetActor?.NativePtr ?? IntPtr.Zero);
	}

	public void SetControlWidth(bool value)
	{
		__SetControlWidth_Internal(NativePtr, value);
	}

	public void SetControlHeight(bool value)
	{
		__SetControlHeight_Internal(NativePtr, value);
	}

	public void SetAdditionalWidth(float value)
	{
		__SetAdditionalWidth_Internal(NativePtr, value);
	}

	public void SetAdditionalHeight(float value)
	{
		__SetAdditionalHeight_Internal(NativePtr, value);
	}

	public AUIBaseActor? GetTargetActor()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AUIBaseActor>(__GetTargetActor_Internal(NativePtr));
	}

	public bool GetControlWidth()
	{
		return __GetControlWidth_Internal(NativePtr);
	}

	public bool GetControlHeight()
	{
		return __GetControlHeight_Internal(NativePtr);
	}

	public float GetAdditionalWidth()
	{
		return __GetAdditionalWidth_Internal(NativePtr);
	}

	public float GetAdditionalHeight()
	{
		return __GetAdditionalHeight_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTargetActor_Internal(nint @this, nint NewTargetActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetControlWidth_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetControlHeight_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAdditionalWidth_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAdditionalHeight_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetTargetActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetControlWidth_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetControlHeight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAdditionalWidth_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetAdditionalHeight_Internal(nint @this);

	static UUISizeControlByOther()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UISizeControlByOther");
	}

	protected UUISizeControlByOther(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
