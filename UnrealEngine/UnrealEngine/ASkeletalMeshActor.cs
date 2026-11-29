#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.SkeletalMeshActor")]
[UnrealStructLayout(1208, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1208)]
public class ASkeletalMeshActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.SkeletalMeshActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bShouldDoAnimNotifies;

	internal static byte __PropertyMask_bShouldDoAnimNotifies;

	internal static int __PropertyOffset_bWakeOnLevelStart_DEPRECATED;

	internal static byte __PropertyMask_bWakeOnLevelStart_DEPRECATED;

	internal static int __PropertyOffset_SkeletalMeshComponent;

	internal static int __PropertyOffset_MeshTextComponent;

	internal static int __PropertyOffset_ReplicatedMesh;

	internal static int __PropertyOffset_ReplicatedPhysAsset;

	internal static int __PropertyOffset_ReplicatedMaterial0;

	internal static int __PropertyOffset_ReplicatedMaterial1;

	internal static int __PropertyOffset_bShowLODText;

	internal static int __PropertyOffset_MorphTargetPreviewItems;

	private TArray<FMorphTargetPreviewItem>? _MorphTargetPreviewItems;

	public unsafe bool bShouldDoAnimNotifies
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bShouldDoAnimNotifies) & __PropertyMask_bShouldDoAnimNotifies) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bShouldDoAnimNotifies) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bShouldDoAnimNotifies) & ~__PropertyMask_bShouldDoAnimNotifies) | (value ? __PropertyMask_bShouldDoAnimNotifies : 0));
		}
	}

	public unsafe bool bWakeOnLevelStart_DEPRECATED
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bWakeOnLevelStart_DEPRECATED) & __PropertyMask_bWakeOnLevelStart_DEPRECATED) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bWakeOnLevelStart_DEPRECATED) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bWakeOnLevelStart_DEPRECATED) & ~__PropertyMask_bWakeOnLevelStart_DEPRECATED) | (value ? __PropertyMask_bWakeOnLevelStart_DEPRECATED : 0));
		}
	}

	public unsafe USkeletalMeshComponent? SkeletalMeshComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMeshComponent>((void**)(NativePtr + __PropertyOffset_SkeletalMeshComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_SkeletalMeshComponent), value);
		}
	}

	public unsafe UTextRenderComponent? MeshTextComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UTextRenderComponent>((void**)(NativePtr + __PropertyOffset_MeshTextComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_MeshTextComponent), value);
		}
	}

	public unsafe USkeletalMesh? ReplicatedMesh
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USkeletalMesh>((void**)(NativePtr + __PropertyOffset_ReplicatedMesh));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ReplicatedMesh), value);
		}
	}

	public unsafe UPhysicsAsset? ReplicatedPhysAsset
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UPhysicsAsset>((void**)(NativePtr + __PropertyOffset_ReplicatedPhysAsset));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ReplicatedPhysAsset), value);
		}
	}

	public unsafe UMaterialInterface? ReplicatedMaterial0
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_ReplicatedMaterial0));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ReplicatedMaterial0), value);
		}
	}

	public unsafe UMaterialInterface? ReplicatedMaterial1
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UMaterialInterface>((void**)(NativePtr + __PropertyOffset_ReplicatedMaterial1));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_ReplicatedMaterial1), value);
		}
	}

	public unsafe bool bShowLODText
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bShowLODText);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bShowLODText) = value;
		}
	}

	public TArray<FMorphTargetPreviewItem> MorphTargetPreviewItems
	{
		get
		{
			FastCheckIsValid();
			return _MorphTargetPreviewItems ?? (_MorphTargetPreviewItems = new TArray<FMorphTargetPreviewItem>(NativePtr + __PropertyOffset_MorphTargetPreviewItems, this));
		}
		set
		{
			MorphTargetPreviewItems.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ASkeletalMeshActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ASkeletalMeshActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void PreviewMorphTargets()
	{
		__PreviewMorphTargets_Internal(NativePtr);
	}

	public void OnRep_ReplicatedPhysAsset()
	{
		__OnRep_ReplicatedPhysAsset_Internal(NativePtr);
	}

	public void OnRep_ReplicatedMesh()
	{
		__OnRep_ReplicatedMesh_Internal(NativePtr);
	}

	public void OnRep_ReplicatedMaterial1()
	{
		__OnRep_ReplicatedMaterial1_Internal(NativePtr);
	}

	public void OnRep_ReplicatedMaterial0()
	{
		__OnRep_ReplicatedMaterial0_Internal(NativePtr);
	}

	public USkeletalMeshComponent? GetSkeletalMeshComponent()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<USkeletalMeshComponent>(__GetSkeletalMeshComponent_Internal(NativePtr));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PreviewMorphTargets_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_ReplicatedPhysAsset_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_ReplicatedMesh_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_ReplicatedMaterial1_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_ReplicatedMaterial0_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetSkeletalMeshComponent_Internal(nint @this);

	static ASkeletalMeshActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.SkeletalMeshActor");
	}

	protected ASkeletalMeshActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
