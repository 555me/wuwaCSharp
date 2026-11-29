using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIEffectTextAnimation")]
[UnrealStructLayout(304, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 304)]
public class UUIEffectTextAnimation : UUIGeometryModifierBase, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIEffectTextAnimation";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_selector;

	internal static int __PropertyOffset_textTargetObject;

	public unsafe UUIEffectTextAnimation_Selector? selector
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UUIEffectTextAnimation_Selector>((void**)(NativePtr + __PropertyOffset_selector));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_selector), value);
		}
	}

	public unsafe UUIItem? textTargetObject
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UUIItem>((void**)(NativePtr + __PropertyOffset_textTargetObject));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_textTargetObject), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UUIEffectTextAnimation()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UUIEffectTextAnimation(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetSelectorOffset(float value)
	{
		__SetSelectorOffset_Internal(NativePtr, value);
	}

	public void SetSelector(UUIEffectTextAnimation_Selector? value)
	{
		__SetSelector_Internal(NativePtr, value?.NativePtr ?? IntPtr.Zero);
	}

	public float GetSelectorOffset()
	{
		return __GetSelectorOffset_Internal(NativePtr);
	}

	public UUIEffectTextAnimation_Selector? GetSelector()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UUIEffectTextAnimation_Selector>(__GetSelector_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSelectorOffset_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSelector_Internal(nint @this, nint value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetSelectorOffset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSelector_Internal(nint @this);

	static UUIEffectTextAnimation()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIEffectTextAnimation");
	}

	protected UUIEffectTextAnimation(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
