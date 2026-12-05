using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIInteractionGroup")]
[UnrealStructLayout(216, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 216)]
public class UUIInteractionGroup : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIInteractionGroup";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bInteractable;

	internal static int __PropertyOffset_bIgnoreParentGroup;

	internal static int __PropertyOffset_bGroupEnabled;

	internal static int __PropertyOffset_CacheUIItem;

	public unsafe bool bInteractable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInteractable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInteractable) = value;
		}
	}

	public unsafe bool bIgnoreParentGroup
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bIgnoreParentGroup);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bIgnoreParentGroup) = value;
		}
	}

	public unsafe bool bGroupEnabled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bGroupEnabled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bGroupEnabled) = value;
		}
	}

	public unsafe UUIItem? CacheUIItem
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UUIItem>((void**)(NativePtr + __PropertyOffset_CacheUIItem));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CacheUIItem), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIInteractionGroup()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIInteractionGroup(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetInteractable(bool value)
	{
		__SetInteractable_Internal(NativePtr, value);
	}

	public void SetIgnoreParentGroup(bool value)
	{
		__SetIgnoreParentGroup_Internal(NativePtr, value);
	}

	public bool IsGroupEnabled()
	{
		return __IsGroupEnabled_Internal(NativePtr);
	}

	public bool GetInteractable()
	{
		return __GetInteractable_Internal(NativePtr);
	}

	public bool GetIgnoreParentGroup()
	{
		return __GetIgnoreParentGroup_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetInteractable_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIgnoreParentGroup_Internal(nint @this, bool value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsGroupEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetInteractable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetIgnoreParentGroup_Internal(nint @this);

	static UUIInteractionGroup()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIInteractionGroup");
	}

	protected UUIInteractionGroup(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
