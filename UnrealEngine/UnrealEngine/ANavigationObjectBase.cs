using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.NavigationObjectBase")]
[UnrealStructLayout(1080, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1080)]
public abstract class ANavigationObjectBase : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.NavigationObjectBase";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CapsuleComponent;

	internal static int __PropertyOffset_GoodSprite;

	internal static int __PropertyOffset_BadSprite;

	internal static int __PropertyOffset_bIsPIEPlayerStart;

	internal static byte __PropertyMask_bIsPIEPlayerStart;

	public unsafe UCapsuleComponent? CapsuleComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UCapsuleComponent>((void**)(NativePtr + __PropertyOffset_CapsuleComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CapsuleComponent), value);
		}
	}

	public unsafe UBillboardComponent? GoodSprite
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBillboardComponent>((void**)(NativePtr + __PropertyOffset_GoodSprite));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_GoodSprite), value);
		}
	}

	public unsafe UBillboardComponent? BadSprite
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBillboardComponent>((void**)(NativePtr + __PropertyOffset_BadSprite));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BadSprite), value);
		}
	}

	public unsafe bool bIsPIEPlayerStart
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsPIEPlayerStart) & __PropertyMask_bIsPIEPlayerStart) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsPIEPlayerStart) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsPIEPlayerStart) & ~__PropertyMask_bIsPIEPlayerStart) | (value ? __PropertyMask_bIsPIEPlayerStart : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static ANavigationObjectBase()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.NavigationObjectBase");
	}

	protected ANavigationObjectBase()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected ANavigationObjectBase(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
