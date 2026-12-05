using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/LGUI.UIGeometryModifierBase")]
[UnrealStructLayout(232, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 232)]
public abstract class UUIGeometryModifierBase : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/LGUI.UIGeometryModifierBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_executeOrder;

	internal static int __PropertyOffset_componentName;

	internal static int __PropertyOffset_bModifierEnabled;

	public unsafe int executeOrder
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_executeOrder);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_executeOrder) = value;
		}
	}

	public unsafe FName componentName
	{
		get
		{
			return *(FName*)(NativePtr + __PropertyOffset_componentName);
		}
		set
		{
			*(FName*)(NativePtr + __PropertyOffset_componentName) = value;
		}
	}

	public unsafe bool bModifierEnabled
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bModifierEnabled);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bModifierEnabled) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void SetModifierEnable(bool bNewEnabled)
	{
		__SetModifierEnable_Internal(NativePtr, bNewEnabled);
	}

	public bool GetModifierEnable()
	{
		return __GetModifierEnable_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetModifierEnable_Internal(nint @this, bool bNewEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __GetModifierEnable_Internal(nint @this);

	static UUIGeometryModifierBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/LGUI.UIGeometryModifierBase");
	}

	protected UUIGeometryModifierBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UUIGeometryModifierBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
