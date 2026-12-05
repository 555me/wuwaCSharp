using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.PoseableMeshComponent")]
[UnrealStructLayout(3072, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 3072)]
public class UPoseableMeshComponent : USkinnedMeshComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.PoseableMeshComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UPoseableMeshComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UPoseableMeshComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void ResetBoneTransformByName(FName BoneName)
	{
		__ResetBoneTransformByName_Internal(NativePtr, BoneName);
	}

	public void CopyPoseFromSkeletalComponent(USkeletalMeshComponent? InComponentToCopy)
	{
		__CopyPoseFromSkeletalComponent_Internal(NativePtr, InComponentToCopy?.NativePtr ?? IntPtr.Zero);
	}

	public void CopyPoseFromOtherPoseableComponent(UPoseableMeshComponent? InComponentToCopy)
	{
		__CopyPoseFromOtherPoseableComponent_Internal(NativePtr, InComponentToCopy?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetBoneTransformByName_Internal(nint @this, FName BoneName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CopyPoseFromSkeletalComponent_Internal(nint @this, nint InComponentToCopy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CopyPoseFromOtherPoseableComponent_Internal(nint @this, nint InComponentToCopy);

	static UPoseableMeshComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.PoseableMeshComponent");
	}

	protected UPoseableMeshComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
