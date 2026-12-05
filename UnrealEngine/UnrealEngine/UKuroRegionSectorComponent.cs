using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroComponent.KuroRegionSectorComponent")]
[UnrealStructLayout(592, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 592)]
public class UKuroRegionSectorComponent : UKuroRegionShapeComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroComponent.KuroRegionSectorComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_Radius;

	internal static int __PropertyOffset_Angle;

	internal static int __PropertyOffset_HalfHeight;

	public unsafe float Radius
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Radius);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Radius) = value;
		}
	}

	public unsafe float Angle
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_Angle);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_Angle) = value;
		}
	}

	public unsafe float HalfHeight
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_HalfHeight);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_HalfHeight) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroRegionSectorComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroRegionSectorComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UKuroRegionSectorComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroComponent.KuroRegionSectorComponent");
	}

	protected UKuroRegionSectorComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
