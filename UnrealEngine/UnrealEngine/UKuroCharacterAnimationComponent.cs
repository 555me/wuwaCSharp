using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroComponent.KuroCharacterAnimationComponent")]
[UnrealStructLayout(560, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 560)]
public class UKuroCharacterAnimationComponent : UActorComponent, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroComponent.KuroCharacterAnimationComponent";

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

	public UKuroCharacterAnimationComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroCharacterAnimationComponent(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void StopModelBuffer()
	{
		__StopModelBuffer_Internal(NativePtr);
	}

	public void SetOriginLocation(FVector Location)
	{
		__SetOriginLocation_Internal(NativePtr, Location);
	}

	public void ResetModelQuat()
	{
		__ResetModelQuat_Internal(NativePtr);
	}

	public void ResetModelLocation()
	{
		__ResetModelLocation_Internal(NativePtr);
	}

	public unsafe void GetTransformOffsetInWorld(FTransform Child, FTransform Parent, bool InUseLocalMode = false)
	{
		ref FTransform reference = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference = Child;
		ref FTransform reference2 = ref *(FTransform*)(((long)stackalloc byte[63] + 15L) & -16);
		reference2 = Parent;
		__GetTransformOffsetInWorld_Internal(NativePtr, in reference, in reference2, InUseLocalMode);
	}

	public unsafe void D_GetTransformOffsetInWorld(FTransformDouble Child, FTransformDouble Parent, bool InUseLocalMode = false)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = Child;
		ref FTransformDouble reference2 = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference2 = Parent;
		__D_GetTransformOffsetInWorld_Internal(NativePtr, in reference, in reference2, InUseLocalMode);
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
	private static extern void __SetOriginLocation_Internal(nint @this, FVector Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetModelQuat_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResetModelLocation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __GetTransformOffsetInWorld_Internal(nint @this, in FTransform Child, in FTransform Parent, bool InUseLocalMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_GetTransformOffsetInWorld_Internal(nint @this, in FTransformDouble Child, in FTransformDouble Parent, bool InUseLocalMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddModelQuat_Internal(nint @this, in FQuat Quat, bool LockCenter);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddModelLocation_Internal(nint @this, FVector Offset);

	static UKuroCharacterAnimationComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroComponent.KuroCharacterAnimationComponent");
	}

	protected UKuroCharacterAnimationComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
