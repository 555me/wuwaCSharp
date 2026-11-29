using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.StaticMeshActor")]
[UnrealStructLayout(1056, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1056)]
public class AStaticMeshActor : AActor, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/Engine.StaticMeshActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_StaticMeshComponent;

	internal static int __PropertyOffset_bStaticMeshReplicateMovement;

	internal static int __PropertyOffset_bHideLogicallyOnBeginPlay;

	internal static byte __PropertyMask_bHideLogicallyOnBeginPlay;

	public unsafe UStaticMeshComponent? StaticMeshComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(NativePtr + __PropertyOffset_StaticMeshComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_StaticMeshComponent), value);
		}
	}

	public unsafe bool bStaticMeshReplicateMovement
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bStaticMeshReplicateMovement);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bStaticMeshReplicateMovement) = value;
		}
	}

	public unsafe bool bHideLogicallyOnBeginPlay
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bHideLogicallyOnBeginPlay) & __PropertyMask_bHideLogicallyOnBeginPlay) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bHideLogicallyOnBeginPlay) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bHideLogicallyOnBeginPlay) & ~__PropertyMask_bHideLogicallyOnBeginPlay) | (value ? __PropertyMask_bHideLogicallyOnBeginPlay : 0));
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AStaticMeshActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AStaticMeshActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetMobility(EComponentMobility InMobility)
	{
		__SetMobility_Internal(NativePtr, InMobility);
	}

	public void SetLogicallyShow(ECollisionEnabled Type)
	{
		__SetLogicallyShow_Internal(NativePtr, Type);
	}

	public void SetLogicallyHidden()
	{
		__SetLogicallyHidden_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMobility_Internal(nint @this, TEnumAsByte<EComponentMobility> InMobility);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLogicallyShow_Internal(nint @this, TEnumAsByte<ECollisionEnabled> Type);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetLogicallyHidden_Internal(nint @this);

	static AStaticMeshActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.StaticMeshActor");
	}

	protected AStaticMeshActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
