using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.ShapeComponent")]
[UnrealStructLayout(1584, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1584)]
public abstract class UShapeComponent : UPrimitiveComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.ShapeComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_ShapeBodySetup;

	internal static int __PropertyOffset_ShapeColor;

	internal static int __PropertyOffset_bDrawOnlyIfSelected;

	internal static byte __PropertyMask_bDrawOnlyIfSelected;

	internal static int __PropertyOffset_bShouldCollideWhenPlacing;

	internal static byte __PropertyMask_bShouldCollideWhenPlacing;

	internal static int __PropertyOffset_bDynamicObstacle;

	internal static byte __PropertyMask_bDynamicObstacle;

	public unsafe UBodySetup? ShapeBodySetup
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBodySetup>((void**)(NativePtr + __PropertyOffset_ShapeBodySetup));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ShapeBodySetup), value);
		}
	}

	public unsafe FColor ShapeColor
	{
		get
		{
			return *(FColor*)(NativePtr + __PropertyOffset_ShapeColor);
		}
		set
		{
			*(FColor*)(NativePtr + __PropertyOffset_ShapeColor) = value;
		}
	}

	public unsafe bool bDrawOnlyIfSelected
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDrawOnlyIfSelected) & __PropertyMask_bDrawOnlyIfSelected) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDrawOnlyIfSelected) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDrawOnlyIfSelected) & ~__PropertyMask_bDrawOnlyIfSelected) | (value ? __PropertyMask_bDrawOnlyIfSelected : 0));
		}
	}

	public unsafe bool bShouldCollideWhenPlacing
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShouldCollideWhenPlacing) & __PropertyMask_bShouldCollideWhenPlacing) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShouldCollideWhenPlacing) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShouldCollideWhenPlacing) & ~__PropertyMask_bShouldCollideWhenPlacing) | (value ? __PropertyMask_bShouldCollideWhenPlacing : 0));
		}
	}

	public unsafe bool bDynamicObstacle
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDynamicObstacle) & __PropertyMask_bDynamicObstacle) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDynamicObstacle) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDynamicObstacle) & ~__PropertyMask_bDynamicObstacle) | (value ? __PropertyMask_bDynamicObstacle : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	static UShapeComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.ShapeComponent");
	}

	protected UShapeComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UShapeComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
