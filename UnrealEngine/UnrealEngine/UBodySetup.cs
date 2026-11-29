#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.BodySetup")]
[UnrealStructLayout(800, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 800)]
public class UBodySetup : UBodySetupCore, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.BodySetup";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bAlwaysFullAnimWeight_DEPRECATED;

	internal static byte __PropertyMask_bAlwaysFullAnimWeight_DEPRECATED;

	internal static int __PropertyOffset_bConsiderForBounds;

	internal static byte __PropertyMask_bConsiderForBounds;

	internal static int __PropertyOffset_bMeshCollideAll;

	internal static byte __PropertyMask_bMeshCollideAll;

	internal static int __PropertyOffset_bDoubleSidedGeometry;

	internal static byte __PropertyMask_bDoubleSidedGeometry;

	internal static int __PropertyOffset_bGenerateNonMirroredCollision;

	internal static byte __PropertyMask_bGenerateNonMirroredCollision;

	internal static int __PropertyOffset_bSharedCookedData;

	internal static byte __PropertyMask_bSharedCookedData;

	internal static int __PropertyOffset_bGenerateMirroredCollision;

	internal static byte __PropertyMask_bGenerateMirroredCollision;

	internal static int __PropertyOffset_bSupportUVsAndFaceRemap;

	internal static byte __PropertyMask_bSupportUVsAndFaceRemap;

	internal static int __PropertyOffset_PhysMaterial;

	internal static int __PropertyOffset_DefaultInstance;

	private FBodyInstance? _DefaultInstance;

	internal static int __PropertyOffset_BuildScale3D;

	public unsafe bool bAlwaysFullAnimWeight_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAlwaysFullAnimWeight_DEPRECATED) & __PropertyMask_bAlwaysFullAnimWeight_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAlwaysFullAnimWeight_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAlwaysFullAnimWeight_DEPRECATED) & ~__PropertyMask_bAlwaysFullAnimWeight_DEPRECATED) | (value ? __PropertyMask_bAlwaysFullAnimWeight_DEPRECATED : 0));
		}
	}

	public unsafe bool bConsiderForBounds
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bConsiderForBounds) & __PropertyMask_bConsiderForBounds) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bConsiderForBounds) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bConsiderForBounds) & ~__PropertyMask_bConsiderForBounds) | (value ? __PropertyMask_bConsiderForBounds : 0));
		}
	}

	public unsafe bool bMeshCollideAll
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bMeshCollideAll) & __PropertyMask_bMeshCollideAll) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bMeshCollideAll) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bMeshCollideAll) & ~__PropertyMask_bMeshCollideAll) | (value ? __PropertyMask_bMeshCollideAll : 0));
		}
	}

	public unsafe bool bDoubleSidedGeometry
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bDoubleSidedGeometry) & __PropertyMask_bDoubleSidedGeometry) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bDoubleSidedGeometry) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bDoubleSidedGeometry) & ~__PropertyMask_bDoubleSidedGeometry) | (value ? __PropertyMask_bDoubleSidedGeometry : 0));
		}
	}

	public unsafe bool bGenerateNonMirroredCollision
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGenerateNonMirroredCollision) & __PropertyMask_bGenerateNonMirroredCollision) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGenerateNonMirroredCollision) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGenerateNonMirroredCollision) & ~__PropertyMask_bGenerateNonMirroredCollision) | (value ? __PropertyMask_bGenerateNonMirroredCollision : 0));
		}
	}

	public unsafe bool bSharedCookedData
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSharedCookedData) & __PropertyMask_bSharedCookedData) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSharedCookedData) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSharedCookedData) & ~__PropertyMask_bSharedCookedData) | (value ? __PropertyMask_bSharedCookedData : 0));
		}
	}

	public unsafe bool bGenerateMirroredCollision
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bGenerateMirroredCollision) & __PropertyMask_bGenerateMirroredCollision) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bGenerateMirroredCollision) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bGenerateMirroredCollision) & ~__PropertyMask_bGenerateMirroredCollision) | (value ? __PropertyMask_bGenerateMirroredCollision : 0));
		}
	}

	public unsafe bool bSupportUVsAndFaceRemap
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSupportUVsAndFaceRemap) & __PropertyMask_bSupportUVsAndFaceRemap) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSupportUVsAndFaceRemap) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSupportUVsAndFaceRemap) & ~__PropertyMask_bSupportUVsAndFaceRemap) | (value ? __PropertyMask_bSupportUVsAndFaceRemap : 0));
		}
	}

	public unsafe UPhysicalMaterial? PhysMaterial
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPhysicalMaterial>((void**)(NativePtr + __PropertyOffset_PhysMaterial));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_PhysMaterial), value);
		}
	}

	public FBodyInstance DefaultInstance
	{
		get
		{
			FastCheckIsValid();
			return _DefaultInstance ?? (_DefaultInstance = new FBodyInstance(NativePtr + __PropertyOffset_DefaultInstance, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FBodyInstance.StaticStruct(), NativePtr + __PropertyOffset_DefaultInstance, value.NativePtr);
		}
	}

	public unsafe FVector BuildScale3D
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_BuildScale3D);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_BuildScale3D) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UBodySetup()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UBodySetup(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static UBodySetup()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.BodySetup");
	}

	protected UBodySetup(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
