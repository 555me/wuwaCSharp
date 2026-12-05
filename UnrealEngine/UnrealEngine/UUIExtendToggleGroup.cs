#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIExtendToggleGroup")]
[UnrealStructLayout(272, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 272)]
public class UUIExtendToggleGroup : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIExtendToggleGroup";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_OnToggleGroupActivationChanged;

	private FOnToggleGroupActivationChanged? _OnToggleGroupActivationChanged;

	internal static int __PropertyOffset_bGroupToggleOnSelect;

	internal static int __PropertyOffset_ToggleCollection;

	private TArray<TWeakObjectPtr<UUIExtendToggle>>? _ToggleCollection;

	internal static int __PropertyOffset_bAllowNoneSelect;

	internal static int __PropertyOffset_bEnable;

	public FOnToggleGroupActivationChanged OnToggleGroupActivationChanged
	{
		get
		{
			FastCheckIsValid();
			return _OnToggleGroupActivationChanged ?? (_OnToggleGroupActivationChanged = new FOnToggleGroupActivationChanged(NativePtr + __PropertyOffset_OnToggleGroupActivationChanged, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnToggleGroupActivationChanged, value?.NativePtr ?? 0);
		}
	}

	public unsafe bool bGroupToggleOnSelect
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bGroupToggleOnSelect);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bGroupToggleOnSelect) = value;
		}
	}

	public TArray<TWeakObjectPtr<UUIExtendToggle>> ToggleCollection
	{
		get
		{
			FastCheckIsValid();
			return _ToggleCollection ?? (_ToggleCollection = new TArray<TWeakObjectPtr<UUIExtendToggle>>(NativePtr + __PropertyOffset_ToggleCollection, this));
		}
		set
		{
			ToggleCollection.CopyAssign(value);
		}
	}

	public unsafe bool bAllowNoneSelect
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAllowNoneSelect);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAllowNoneSelect) = value;
		}
	}

	public unsafe bool bEnable
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bEnable);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bEnable) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIExtendToggleGroup()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIExtendToggleGroup(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnBindOnExtendToggleGroupActive();

	public void SetGroupEnable(bool bInEnable)
	{
		__SetGroupEnable_Internal(NativePtr, bInEnable);
	}

	public void SetAllowNoneSelect(bool bAllowNoneSelection)
	{
		__SetAllowNoneSelect_Internal(NativePtr, bAllowNoneSelection);
	}

	public UUIExtendToggle? GetCurSelection()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIExtendToggle>(__GetCurSelection_Internal(NativePtr));
	}

	public bool GetAllowNoneSelect()
	{
		return __GetAllowNoneSelect_Internal(NativePtr);
	}

	public static void BindOnExtendToggleGroupActive(in FUIExtendToggleGroupActive? Delegate)
	{
		__BindOnExtendToggleGroupActive_Internal(Delegate?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGroupEnable_Internal(nint @this, bool bInEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAllowNoneSelect_Internal(nint @this, bool bAllowNoneSelection);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCurSelection_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetAllowNoneSelect_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __BindOnExtendToggleGroupActive_Internal(nint Delegate);

	static UUIExtendToggleGroup()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIExtendToggleGroup");
	}

	protected UUIExtendToggleGroup(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
