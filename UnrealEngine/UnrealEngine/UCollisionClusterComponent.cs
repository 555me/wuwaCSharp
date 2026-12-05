#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroCollision.CollisionClusterComponent")]
[UnrealStructLayout(1920, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1920)]
public class UCollisionClusterComponent : UPrimitiveComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroCollision.CollisionClusterComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_StaticMeshPathNames;

	private TArray<FSoftObjectPath>? _StaticMeshPathNames;

	internal static int __PropertyOffset_PhysicalMaterials;

	private TArray<UPhysicalMaterial>? _PhysicalMaterials;

	internal static int __PropertyOffset_BodySetups;

	private TArray<UBodySetup>? _BodySetups;

	internal static int __PropertyOffset_StandaloneBodySetups;

	private TArray<UBodySetup>? _StandaloneBodySetups;

	internal static int __PropertyOffset_BodySetupComplexPhysicalMaterialNums;

	private TArray<int>? _BodySetupComplexPhysicalMaterialNums;

	internal static int __PropertyOffset_RelativeBounds;

	public TArray<FSoftObjectPath> StaticMeshPathNames
	{
		get
		{
			FastCheckIsValid();
			return _StaticMeshPathNames ?? (_StaticMeshPathNames = new TArray<FSoftObjectPath>(NativePtr + __PropertyOffset_StaticMeshPathNames, this));
		}
		set
		{
			StaticMeshPathNames.CopyAssign(value);
		}
	}

	public TArray<UPhysicalMaterial> PhysicalMaterials
	{
		get
		{
			FastCheckIsValid();
			return _PhysicalMaterials ?? (_PhysicalMaterials = new TArray<UPhysicalMaterial>(NativePtr + __PropertyOffset_PhysicalMaterials, this));
		}
		set
		{
			PhysicalMaterials.CopyAssign(value);
		}
	}

	public TArray<UBodySetup> BodySetups
	{
		get
		{
			FastCheckIsValid();
			return _BodySetups ?? (_BodySetups = new TArray<UBodySetup>(NativePtr + __PropertyOffset_BodySetups, this));
		}
		set
		{
			BodySetups.CopyAssign(value);
		}
	}

	public TArray<UBodySetup> StandaloneBodySetups
	{
		get
		{
			FastCheckIsValid();
			return _StandaloneBodySetups ?? (_StandaloneBodySetups = new TArray<UBodySetup>(NativePtr + __PropertyOffset_StandaloneBodySetups, this));
		}
		set
		{
			StandaloneBodySetups.CopyAssign(value);
		}
	}

	public TArray<int> BodySetupComplexPhysicalMaterialNums
	{
		get
		{
			FastCheckIsValid();
			return _BodySetupComplexPhysicalMaterialNums ?? (_BodySetupComplexPhysicalMaterialNums = new TArray<int>(NativePtr + __PropertyOffset_BodySetupComplexPhysicalMaterialNums, this));
		}
		set
		{
			BodySetupComplexPhysicalMaterialNums.CopyAssign(value);
		}
	}

	public unsafe FBoxSphereBounds RelativeBounds
	{
		get
		{
			return *(FBoxSphereBounds*)(NativePtr + __PropertyOffset_RelativeBounds);
		}
		set
		{
			*(FBoxSphereBounds*)(NativePtr + __PropertyOffset_RelativeBounds) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UCollisionClusterComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UCollisionClusterComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UCollisionClusterComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroCollision.CollisionClusterComponent");
	}

	protected UCollisionClusterComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
