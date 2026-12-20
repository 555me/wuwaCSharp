#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIDropdownComponent")]
[UnrealStructLayout(1304, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1304)]
public class UUIDropdownComponent : UUISelectableComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIDropdownComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ListRoot;

	internal static int __PropertyOffset_CaptionText;

	internal static int __PropertyOffset_SecondCaptionText;

	internal static int __PropertyOffset_VerticalOverlap;

	internal static int __PropertyOffset_Value;

	internal static int __PropertyOffset_Options;

	private TArray<FUIDropdownOptionData>? _Options;

	internal static int __PropertyOffset_OnSelectChange;

	private FUIDropdownComponentDynamicDelegate? _OnSelectChange;

	internal static int __PropertyOffset_OnPanelActiveChange;

	private FUIDropdownComponentShowHideDynamicDelegate? _OnPanelActiveChange;

	public unsafe TWeakObjectPtr<AUIBaseActor> ListRoot
	{
		get
		{
			return *(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_ListRoot);
		}
		set
		{
			*(TWeakObjectPtr<AUIBaseActor>*)(NativePtr + __PropertyOffset_ListRoot) = value;
		}
	}

	public unsafe TWeakObjectPtr<AUITextActor> CaptionText
	{
		get
		{
			return *(TWeakObjectPtr<AUITextActor>*)(NativePtr + __PropertyOffset_CaptionText);
		}
		set
		{
			*(TWeakObjectPtr<AUITextActor>*)(NativePtr + __PropertyOffset_CaptionText) = value;
		}
	}

	public unsafe TWeakObjectPtr<AUITextActor> SecondCaptionText
	{
		get
		{
			return *(TWeakObjectPtr<AUITextActor>*)(NativePtr + __PropertyOffset_SecondCaptionText);
		}
		set
		{
			*(TWeakObjectPtr<AUITextActor>*)(NativePtr + __PropertyOffset_SecondCaptionText) = value;
		}
	}

	public unsafe bool VerticalOverlap
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_VerticalOverlap);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_VerticalOverlap) = value;
		}
	}

	public unsafe int Value
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_Value);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_Value) = value;
		}
	}

	public TArray<FUIDropdownOptionData> Options
	{
		get
		{
			FastCheckIsValid();
			return _Options ?? (_Options = new TArray<FUIDropdownOptionData>(NativePtr + __PropertyOffset_Options, this));
		}
		set
		{
			Options.CopyAssign(value);
		}
	}

	public FUIDropdownComponentDynamicDelegate OnSelectChange
	{
		get
		{
			FastCheckIsValid();
			return _OnSelectChange ?? (_OnSelectChange = new FUIDropdownComponentDynamicDelegate(NativePtr + __PropertyOffset_OnSelectChange, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnSelectChange, value?.NativePtr ?? 0);
		}
	}

	public FUIDropdownComponentShowHideDynamicDelegate OnPanelActiveChange
	{
		get
		{
			FastCheckIsValid();
			return _OnPanelActiveChange ?? (_OnPanelActiveChange = new FUIDropdownComponentShowHideDynamicDelegate(NativePtr + __PropertyOffset_OnPanelActiveChange, this));
		}
		set
		{
			FScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnPanelActiveChange, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIDropdownComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIDropdownComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UnregisterSelectionChangeEvent(in FLGUIDelegateHandleWrapper? InDelegateHandle)
	{
		__UnregisterSelectionChangeEvent_Internal(NativePtr, (InDelegateHandle ?? new FLGUIDelegateHandleWrapper()).NativePtr);
	}

	public void UnbindAllToggleDelegate()
	{
		__UnbindAllToggleDelegate_Internal(NativePtr);
	}

	public void Show()
	{
		__Show_Internal(NativePtr);
	}

	public void SetVerticalOverlap(bool newValue)
	{
		__SetVerticalOverlap_Internal(NativePtr, newValue);
	}

	public void SetValue(int newValue, bool fireEvent = true)
	{
		__SetValue_Internal(NativePtr, newValue, fireEvent);
	}

	public void SetOptions(in TArray<FUIDropdownOptionData>? InOptions)
	{
		__SetOptions_Internal(NativePtr, (InOptions ?? new TArray<FUIDropdownOptionData>()).NativePtr);
	}

	public void SetMaxHeight(float newValue)
	{
		__SetMaxHeight_Internal(NativePtr, newValue);
	}

	public FLGUIDelegateHandleWrapper RegisterSelectionChangeEvent(in FUIDropdownComponentDynamicDelegate? InDelegate)
	{
		return new FLGUIDelegateHandleWrapper(__RegisterSelectionChangeEvent_Internal(NativePtr, InDelegate?.NativePtr ?? 0), null);
	}

	public void MarkRecreateList()
	{
		__MarkRecreateList_Internal(NativePtr);
	}

	public void Hide()
	{
		__Hide_Internal(NativePtr);
	}

	public bool GetVerticalOverlap()
	{
		return __GetVerticalOverlap_Internal(NativePtr);
	}

	public int GetValue()
	{
		return __GetValue_Internal(NativePtr);
	}

	public TArray<FUIDropdownOptionData> GetOptions()
	{
		return new TArray<FUIDropdownOptionData>(__GetOptions_Internal(NativePtr), null);
	}

	public FUIDropdownOptionData GetOption(int index)
	{
		return new FUIDropdownOptionData(__GetOption_Internal(NativePtr, index), null);
	}

	public float GetMaxHeight()
	{
		return __GetMaxHeight_Internal(NativePtr);
	}

	public FUIDropdownOptionData GetCurrentOption()
	{
		return new FUIDropdownOptionData(__GetCurrentOption_Internal(NativePtr), null);
	}

	public void AddOptions(in TArray<FUIDropdownOptionData>? InOptions)
	{
		__AddOptions_Internal(NativePtr, (InOptions ?? new TArray<FUIDropdownOptionData>()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterSelectionChangeEvent_Internal(nint @this, nint InDelegateHandle);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnbindAllToggleDelegate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Show_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetVerticalOverlap_Internal(nint @this, bool newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetValue_Internal(nint @this, int newValue, bool fireEvent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOptions_Internal(nint @this, nint InOptions);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMaxHeight_Internal(nint @this, float newValue);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __RegisterSelectionChangeEvent_Internal(nint @this, nint InDelegate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MarkRecreateList_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Hide_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetVerticalOverlap_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetValue_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetOptions_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetOption_Internal(nint @this, int index);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetMaxHeight_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCurrentOption_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddOptions_Internal(nint @this, nint InOptions);

	static UUIDropdownComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIDropdownComponent");
	}

	protected UUIDropdownComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
