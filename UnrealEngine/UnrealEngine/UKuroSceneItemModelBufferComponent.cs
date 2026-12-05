using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroComponent.KuroSceneItemModelBufferComponent")]
[UnrealStructLayout(544, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 544)]
public class UKuroSceneItemModelBufferComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroComponent.KuroSceneItemModelBufferComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BufferTimeLength;

	internal static int __PropertyOffset_BufferNowTime;

	public unsafe float BufferTimeLength
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BufferTimeLength);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BufferTimeLength) = value;
		}
	}

	public unsafe float BufferNowTime
	{
		get
		{
			return *(float*)(NativePtr + __PropertyOffset_BufferNowTime);
		}
		set
		{
			*(float*)(NativePtr + __PropertyOffset_BufferNowTime) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroSceneItemModelBufferComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroSceneItemModelBufferComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void StopModelBuffer()
	{
		__StopModelBuffer_Internal(NativePtr);
	}

	public void SetUpMeshComponent(USkeletalMeshComponent? InMeshComponent)
	{
		__SetUpMeshComponent_Internal(NativePtr, InMeshComponent?.NativePtr ?? IntPtr.Zero);
	}

	public bool SetActorTransformExceptSkeletalMesh(in FVectorDouble NewLocation, in FRotator NewRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport, bool bIgnoreOverlap)
	{
		return __SetActorTransformExceptSkeletalMesh_Internal(NativePtr, in NewLocation, in NewRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport, bIgnoreOverlap);
	}

	public void ResetModelQuat()
	{
		__ResetModelQuat_Internal(NativePtr);
	}

	public void ResetModelLocation()
	{
		__ResetModelLocation_Internal(NativePtr);
	}

	public unsafe void GetTransformOffsetInWorld(FTransform Child, FTransform Parent)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = Child;
		ref FTransform reference2 = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference2 = Parent;
		__GetTransformOffsetInWorld_Internal(NativePtr, in reference, in reference2);
	}

	public unsafe void D_GetTransformOffsetInWorld(FTransformDouble Child, FTransformDouble Parent, ref FTransformDouble Out)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Child;
		ref FTransformDouble reference2 = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference2 = Parent;
		ref FTransformDouble reference3 = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference3 = Out;
		__D_GetTransformOffsetInWorld_Internal(NativePtr, in reference, in reference2, ref reference3);
		Out = reference3;
	}

	public unsafe void AddModelQuat(FQuat Quat, bool LockCenter)
	{
		ref FQuat reference = ref *(FQuat*)(((long)stackalloc byte[31] + 15L) & -16);
		reference = Quat;
		__AddModelQuat_Internal(NativePtr, in reference, LockCenter);
	}

	public void AddModelLocation(FVector Offset)
	{
		__AddModelLocation_Internal(NativePtr, Offset);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __StopModelBuffer_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetUpMeshComponent_Internal(nint @this, nint InMeshComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetActorTransformExceptSkeletalMesh_Internal(nint @this, in FVectorDouble NewLocation, in FRotator NewRotation, bool bSweep, nint SweepHitResult, bool bTeleport, bool bIgnoreOverlap);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetModelQuat_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetModelLocation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetTransformOffsetInWorld_Internal(nint @this, in FTransform Child, in FTransform Parent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_GetTransformOffsetInWorld_Internal(nint @this, in FTransformDouble Child, in FTransformDouble Parent, ref FTransformDouble Out);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddModelQuat_Internal(nint @this, in FQuat Quat, bool LockCenter);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddModelLocation_Internal(nint @this, FVector Offset);

	static UKuroSceneItemModelBufferComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroComponent.KuroSceneItemModelBufferComponent");
	}

	protected UKuroSceneItemModelBufferComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
