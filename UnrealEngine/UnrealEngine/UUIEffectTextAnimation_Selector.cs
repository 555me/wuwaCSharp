using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIEffectTextAnimation_Selector")]
[UnrealStructLayout(56, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 56)]
public abstract class UUIEffectTextAnimation_Selector : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIEffectTextAnimation_Selector";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_offset;

	public unsafe float offset
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_offset);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_offset) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetOffset(float value)
	{
		__SetOffset_Internal(NativePtr, value);
	}

	public float GetOffset()
	{
		return __GetOffset_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetOffset_Internal(nint @this, float value);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetOffset_Internal(nint @this);

	static UUIEffectTextAnimation_Selector()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIEffectTextAnimation_Selector");
	}

	protected UUIEffectTextAnimation_Selector()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UUIEffectTextAnimation_Selector(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
