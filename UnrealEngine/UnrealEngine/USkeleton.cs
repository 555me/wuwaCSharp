#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.Skeleton")]
[UnrealStructLayout(1296, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1296)]
public class USkeleton : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.Skeleton";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_RefLocalPoses_DEPRECATED;

	private TArray<FTransform>? _RefLocalPoses_DEPRECATED;

	internal static int __PropertyOffset_VirtualBoneGuid;

	internal static int __PropertyOffset_SlotGroups;

	private TArray<FAnimSlotGroup>? _SlotGroups;

	internal static int __PropertyOffset_bAllBoneInheritScaleXYZ;

	public TArray<FTransform> RefLocalPoses_DEPRECATED
	{
		get
		{
			FastCheckIsValid();
			return _RefLocalPoses_DEPRECATED ?? (_RefLocalPoses_DEPRECATED = new TArray<FTransform>(NativePtr + __PropertyOffset_RefLocalPoses_DEPRECATED, this));
		}
		set
		{
			RefLocalPoses_DEPRECATED.CopyAssign(value);
		}
	}

	public unsafe FGuid VirtualBoneGuid
	{
		get
		{
			return *(FGuid*)(NativePtr + __PropertyOffset_VirtualBoneGuid);
		}
		set
		{
			*(FGuid*)(NativePtr + __PropertyOffset_VirtualBoneGuid) = value;
		}
	}

	public TArray<FAnimSlotGroup> SlotGroups
	{
		get
		{
			FastCheckIsValid();
			return _SlotGroups ?? (_SlotGroups = new TArray<FAnimSlotGroup>(NativePtr + __PropertyOffset_SlotGroups, this));
		}
		set
		{
			SlotGroups.CopyAssign(value);
		}
	}

	public unsafe bool bAllBoneInheritScaleXYZ
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bAllBoneInheritScaleXYZ);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bAllBoneInheritScaleXYZ) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public USkeleton()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public USkeleton(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	static USkeleton()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.Skeleton");
	}

	protected USkeleton(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
