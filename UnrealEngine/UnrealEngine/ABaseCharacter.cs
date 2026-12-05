using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGAS.BaseCharacter")]
[UnrealStructLayout(2016, 16, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 2016)]
public class ABaseCharacter : ACharacter, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGAS.BaseCharacter";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_CachedActorLocation;

	internal static int __PropertyOffset_CachedActorRotation;

	internal static int __PropertyOffset_CachedActorQuat;

	internal static int __PropertyOffset_CachedActorScale;

	internal static int __PropertyOffset_CachedActorTransform;

	internal static int __PropertyOffset_CachedActorUp;

	internal static int __PropertyOffset_CachedActorForward;

	internal static int __PropertyOffset_CachedActorVelocity;

	internal static int __PropertyOffset_EntityIdInternal;

	internal static int __PropertyOffset_bInitializeAttributes;

	internal static int __PropertyOffset_AttributeSet;

	internal static int __PropertyOffset_AbilitySystemComponent;

	public unsafe FVectorDouble CachedActorLocation
	{
		get
		{
			return *(FVectorDouble*)(NativePtr + __PropertyOffset_CachedActorLocation);
		}
		set
		{
			*(FVectorDouble*)(NativePtr + __PropertyOffset_CachedActorLocation) = value;
		}
	}

	public unsafe FRotator CachedActorRotation
	{
		get
		{
			return *(FRotator*)(NativePtr + __PropertyOffset_CachedActorRotation);
		}
		set
		{
			*(FRotator*)(NativePtr + __PropertyOffset_CachedActorRotation) = value;
		}
	}

	public unsafe FQuat CachedActorQuat
	{
		get
		{
			return *(FQuat*)(NativePtr + __PropertyOffset_CachedActorQuat);
		}
		set
		{
			*(FQuat*)(NativePtr + __PropertyOffset_CachedActorQuat) = value;
		}
	}

	public unsafe FVector CachedActorScale
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_CachedActorScale);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_CachedActorScale) = value;
		}
	}

	public unsafe FTransformDouble CachedActorTransform
	{
		get
		{
			return *(FTransformDouble*)(NativePtr + __PropertyOffset_CachedActorTransform);
		}
		set
		{
			*(FTransformDouble*)(NativePtr + __PropertyOffset_CachedActorTransform) = value;
		}
	}

	public unsafe FVector CachedActorUp
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_CachedActorUp);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_CachedActorUp) = value;
		}
	}

	public unsafe FVector CachedActorForward
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_CachedActorForward);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_CachedActorForward) = value;
		}
	}

	public unsafe FVector CachedActorVelocity
	{
		get
		{
			return *(FVector*)(NativePtr + __PropertyOffset_CachedActorVelocity);
		}
		set
		{
			*(FVector*)(NativePtr + __PropertyOffset_CachedActorVelocity) = value;
		}
	}

	public unsafe int EntityIdInternal
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_EntityIdInternal);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_EntityIdInternal) = value;
		}
	}

	public unsafe bool bInitializeAttributes
	{
		get
		{
			return *(bool*)(NativePtr + __PropertyOffset_bInitializeAttributes);
		}
		set
		{
			*(bool*)(NativePtr + __PropertyOffset_bInitializeAttributes) = value;
		}
	}

	public unsafe UBaseAttributeSet? AttributeSet
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBaseAttributeSet>((void**)(NativePtr + __PropertyOffset_AttributeSet));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AttributeSet), value);
		}
	}

	public unsafe UBaseAbilitySystemComponent? AbilitySystemComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBaseAbilitySystemComponent>((void**)(NativePtr + __PropertyOffset_AbilitySystemComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_AbilitySystemComponent), value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public ABaseCharacter()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public ABaseCharacter(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe bool SetActorTransformExceptSkelMesh(in FTransformDouble NewTransform, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport, bool bIgnoreOverlap)
	{
		ref FTransformDouble reference = ref *(FTransformDouble*)(((long)stackalloc byte[79] + 15L) & -16);
		reference = NewTransform;
		return __SetActorTransformExceptSkelMesh_Internal(NativePtr, in reference, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport, bIgnoreOverlap);
	}

	public bool SetActorLocationAndRotationExceptSkelMesh(in FVectorDouble NewLocation, in FRotator NewRotation, bool bSweep, ref FHitResult? SweepHitResult, bool bTeleport, bool bIgnoreOverlap)
	{
		return __SetActorLocationAndRotationExceptSkelMesh_Internal(NativePtr, in NewLocation, in NewRotation, bSweep, (SweepHitResult ?? new FHitResult()).NativePtr, bTeleport, bIgnoreOverlap);
	}

	public void RefreshCachedVelocity()
	{
		__RefreshCachedVelocity_Internal(NativePtr);
	}

	public void RefreshCachedTransform()
	{
		__RefreshCachedTransform_Internal(NativePtr);
	}

	public void PreInit()
	{
		__PreInit_Internal(NativePtr);
	}

	public void InitializeAttributeSet()
	{
		__InitializeAttributeSet_Internal(NativePtr);
	}

	public void CreateAttribute()
	{
		__CreateAttribute_Internal(NativePtr);
	}

	public bool ContainsTag(FGameplayTag TagToCheck)
	{
		return __ContainsTag_Internal(NativePtr, TagToCheck);
	}

	public bool ContainsAnyTag(FGameplayTagContainer? TagToCheck)
	{
		return __ContainsAnyTag_Internal(NativePtr, (TagToCheck ?? new FGameplayTagContainer()).NativePtr);
	}

	public bool ContainsAllTag(FGameplayTagContainer? TagToCheck)
	{
		return __ContainsAllTag_Internal(NativePtr, (TagToCheck ?? new FGameplayTagContainer()).NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetActorTransformExceptSkelMesh_Internal(nint @this, in FTransformDouble NewTransform, bool bSweep, nint SweepHitResult, bool bTeleport, bool bIgnoreOverlap);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __SetActorLocationAndRotationExceptSkelMesh_Internal(nint @this, in FVectorDouble NewLocation, in FRotator NewRotation, bool bSweep, nint SweepHitResult, bool bTeleport, bool bIgnoreOverlap);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshCachedVelocity_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RefreshCachedTransform_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PreInit_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitializeAttributeSet_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CreateAttribute_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ContainsTag_Internal(nint @this, FGameplayTag TagToCheck);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ContainsAnyTag_Internal(nint @this, nint TagToCheck);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ContainsAllTag_Internal(nint @this, nint TagToCheck);

	static ABaseCharacter()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGAS.BaseCharacter");
	}

	protected ABaseCharacter(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
