#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Landscape.LandscapeHeightfieldCollisionComponent")]
[UnrealStructLayout(2560, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2560)]
public class ULandscapeHeightfieldCollisionComponent : UPrimitiveComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Landscape.LandscapeHeightfieldCollisionComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_SectionBaseX;

	internal static int __PropertyOffset_SectionBaseY;

	internal static int __PropertyOffset_CollisionSizeQuads;

	internal static int __PropertyOffset_CollisionScale;

	internal static int __PropertyOffset_SimpleCollisionSizeQuads;

	internal static int __PropertyOffset_CollisionQuadFlags;

	private TArray<byte>? _CollisionQuadFlags;

	internal static int __PropertyOffset_HeightfieldGuid;

	internal static int __PropertyOffset_CachedLocalBox;

	internal static int __PropertyOffset_CookedPhysicalMaterials;

	private TArray<UPhysicalMaterial>? _CookedPhysicalMaterials;

	internal static int __PropertyOffset_bRuntimeDisableCollision;

	public unsafe int SectionBaseX
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SectionBaseX);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SectionBaseX) = value;
		}
	}

	public unsafe int SectionBaseY
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SectionBaseY);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SectionBaseY) = value;
		}
	}

	public unsafe int CollisionSizeQuads
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_CollisionSizeQuads);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_CollisionSizeQuads) = value;
		}
	}

	public unsafe float CollisionScale
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_CollisionScale);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_CollisionScale) = value;
		}
	}

	public unsafe int SimpleCollisionSizeQuads
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_SimpleCollisionSizeQuads);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_SimpleCollisionSizeQuads) = value;
		}
	}

	public TArray<byte> CollisionQuadFlags
	{
		get
		{
			FastCheckIsValid();
			return _CollisionQuadFlags ?? (_CollisionQuadFlags = new TArray<byte>(NativePtr + __PropertyOffset_CollisionQuadFlags, this));
		}
		set
		{
			CollisionQuadFlags.CopyAssign(value);
		}
	}

	public unsafe FGuid HeightfieldGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_HeightfieldGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_HeightfieldGuid) = value;
		}
	}

	public unsafe FBox CachedLocalBox
	{
		get
		{
			return *(FBox*)(NativePtr + __PropertyOffset_CachedLocalBox);
		}
		set
		{
			*(FBox*)(NativePtr + __PropertyOffset_CachedLocalBox) = value;
		}
	}

	public TArray<UPhysicalMaterial> CookedPhysicalMaterials
	{
		get
		{
			FastCheckIsValid();
			return _CookedPhysicalMaterials ?? (_CookedPhysicalMaterials = new TArray<UPhysicalMaterial>(NativePtr + __PropertyOffset_CookedPhysicalMaterials, this));
		}
		set
		{
			CookedPhysicalMaterials.CopyAssign(value);
		}
	}

	public unsafe bool bRuntimeDisableCollision
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bRuntimeDisableCollision);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bRuntimeDisableCollision) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ULandscapeHeightfieldCollisionComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ULandscapeHeightfieldCollisionComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static ULandscapeHeightfieldCollisionComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Landscape.LandscapeHeightfieldCollisionComponent");
	}

	protected ULandscapeHeightfieldCollisionComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
