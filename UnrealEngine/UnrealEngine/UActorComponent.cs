#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/Engine.ActorComponent")]
[UnrealStructLayout(200, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 200)]
public abstract class UActorComponent : UObject, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __ReceiveTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	public new const string __ObjectPath = "/Script/Engine.ActorComponent";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_PrimaryComponentTick;

	private FActorComponentTickFunction? _PrimaryComponentTick;

	internal static int __PropertyOffset_ComponentTags;

	private TArray<FName>? _ComponentTags;

	internal static int __PropertyOffset_UCSSerializationIndex;

	internal static int __PropertyOffset_bNetAddressable;

	internal static byte __PropertyMask_bNetAddressable;

	internal static int __PropertyOffset_bReplicates;

	internal static byte __PropertyMask_bReplicates;

	internal static int __PropertyOffset_bAutoActivate;

	internal static byte __PropertyMask_bAutoActivate;

	internal static int __PropertyOffset_bIsActive;

	internal static byte __PropertyMask_bIsActive;

	internal static int __PropertyOffset_bEditableWhenInherited;

	internal static byte __PropertyMask_bEditableWhenInherited;

	internal static int __PropertyOffset_bCanEverAffectNavigation;

	internal static byte __PropertyMask_bCanEverAffectNavigation;

	internal static int __PropertyOffset_bIsEditorOnly;

	internal static byte __PropertyMask_bIsEditorOnly;

	internal static int __PropertyOffset_bEnableCreatePhysicsStateDebugLog;

	internal static byte __PropertyMask_bEnableCreatePhysicsStateDebugLog;

	internal static int __PropertyOffset_bEnableAutoPhysicsSplit;

	internal static byte __PropertyMask_bEnableAutoPhysicsSplit;

	internal static int __PropertyOffset_CreationMethod;

	internal static int __PropertyOffset_OnComponentActivated;

	private FActorComponentActivatedSignature? _OnComponentActivated;

	internal static int __PropertyOffset_OnComponentDeactivated;

	private FActorComponentDeactivateSignature? _OnComponentDeactivated;

	public FActorComponentTickFunction PrimaryComponentTick
	{
		get
		{
			FastCheckIsValid();
			return _PrimaryComponentTick ?? (_PrimaryComponentTick = new FActorComponentTickFunction(NativePtr + __PropertyOffset_PrimaryComponentTick, this));
		}
		set
		{
			UnrealReflectionUtils.CopyNativeStruct(FActorComponentTickFunction.StaticStruct(), NativePtr + __PropertyOffset_PrimaryComponentTick, value.NativePtr);
		}
	}

	public TArray<FName> ComponentTags
	{
		get
		{
			FastCheckIsValid();
			return _ComponentTags ?? (_ComponentTags = new TArray<FName>(NativePtr + __PropertyOffset_ComponentTags, this));
		}
		set
		{
			ComponentTags.CopyAssign(value);
		}
	}

	public unsafe int UCSSerializationIndex
	{
		get
		{
			return *(int*)(NativePtr + __PropertyOffset_UCSSerializationIndex);
		}
		set
		{
			*(int*)(NativePtr + __PropertyOffset_UCSSerializationIndex) = value;
		}
	}

	public unsafe bool bNetAddressable
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bNetAddressable) & __PropertyMask_bNetAddressable) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bNetAddressable) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bNetAddressable) & ~__PropertyMask_bNetAddressable) | (value ? __PropertyMask_bNetAddressable : 0));
		}
	}

	public unsafe bool bReplicates
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bReplicates) & __PropertyMask_bReplicates) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bReplicates) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bReplicates) & ~__PropertyMask_bReplicates) | (value ? __PropertyMask_bReplicates : 0));
		}
	}

	public unsafe bool bAutoActivate
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAutoActivate) & __PropertyMask_bAutoActivate) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAutoActivate) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAutoActivate) & ~__PropertyMask_bAutoActivate) | (value ? __PropertyMask_bAutoActivate : 0));
		}
	}

	public unsafe bool bIsActive
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsActive) & __PropertyMask_bIsActive) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsActive) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsActive) & ~__PropertyMask_bIsActive) | (value ? __PropertyMask_bIsActive : 0));
		}
	}

	public unsafe bool bEditableWhenInherited
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEditableWhenInherited) & __PropertyMask_bEditableWhenInherited) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEditableWhenInherited) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEditableWhenInherited) & ~__PropertyMask_bEditableWhenInherited) | (value ? __PropertyMask_bEditableWhenInherited : 0));
		}
	}

	public unsafe bool bCanEverAffectNavigation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bCanEverAffectNavigation) & __PropertyMask_bCanEverAffectNavigation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bCanEverAffectNavigation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bCanEverAffectNavigation) & ~__PropertyMask_bCanEverAffectNavigation) | (value ? __PropertyMask_bCanEverAffectNavigation : 0));
		}
	}

	public unsafe bool bIsEditorOnly
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bIsEditorOnly) & __PropertyMask_bIsEditorOnly) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bIsEditorOnly) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bIsEditorOnly) & ~__PropertyMask_bIsEditorOnly) | (value ? __PropertyMask_bIsEditorOnly : 0));
		}
	}

	public unsafe bool bEnableCreatePhysicsStateDebugLog
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableCreatePhysicsStateDebugLog) & __PropertyMask_bEnableCreatePhysicsStateDebugLog) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableCreatePhysicsStateDebugLog) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableCreatePhysicsStateDebugLog) & ~__PropertyMask_bEnableCreatePhysicsStateDebugLog) | (value ? __PropertyMask_bEnableCreatePhysicsStateDebugLog : 0));
		}
	}

	public unsafe bool bEnableAutoPhysicsSplit
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bEnableAutoPhysicsSplit) & __PropertyMask_bEnableAutoPhysicsSplit) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bEnableAutoPhysicsSplit) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bEnableAutoPhysicsSplit) & ~__PropertyMask_bEnableAutoPhysicsSplit) | (value ? __PropertyMask_bEnableAutoPhysicsSplit : 0));
		}
	}

	public unsafe EComponentCreationMethod CreationMethod
	{
		get
		{
			return *(EComponentCreationMethod*)(NativePtr + __PropertyOffset_CreationMethod);
		}
		set
		{
			*(EComponentCreationMethod*)(NativePtr + __PropertyOffset_CreationMethod) = value;
		}
	}

	public FActorComponentActivatedSignature OnComponentActivated
	{
		get
		{
			FastCheckIsValid();
			return _OnComponentActivated ?? (_OnComponentActivated = new FActorComponentActivatedSignature(NativePtr + __PropertyOffset_OnComponentActivated, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnComponentActivated, value?.NativePtr ?? 0);
		}
	}

	public FActorComponentDeactivateSignature OnComponentDeactivated
	{
		get
		{
			FastCheckIsValid();
			return _OnComponentDeactivated ?? (_OnComponentDeactivated = new FActorComponentDeactivateSignature(NativePtr + __PropertyOffset_OnComponentDeactivated, this));
		}
		set
		{
			FMulticastScriptDelegate.NativeCopy(NativePtr + __PropertyOffset_OnComponentDeactivated, value?.NativePtr ?? 0);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public void ToggleActive()
	{
		__ToggleActive_Internal(NativePtr);
	}

	public void SetTickGroup(ETickingGroup NewTickGroup)
	{
		__SetTickGroup_Internal(NativePtr, NewTickGroup);
	}

	public void SetTickableWhenPaused(bool bTickableWhenPaused)
	{
		__SetTickableWhenPaused_Internal(NativePtr, bTickableWhenPaused);
	}

	public void SetKuroOnlyTickOutside(bool OnlyTickOutside)
	{
		__SetKuroOnlyTickOutside_Internal(NativePtr, OnlyTickOutside);
	}

	public void SetIsReplicated(bool ShouldReplicate)
	{
		__SetIsReplicated_Internal(NativePtr, ShouldReplicate);
	}

	public void SetComponentTickIntervalAndCooldown(float TickInterval)
	{
		__SetComponentTickIntervalAndCooldown_Internal(NativePtr, TickInterval);
	}

	public void SetComponentTickInterval(float TickInterval)
	{
		__SetComponentTickInterval_Internal(NativePtr, TickInterval);
	}

	public void SetComponentTickEnabled(bool bEnabled)
	{
		__SetComponentTickEnabled_Internal(NativePtr, bEnabled);
	}

	public void SetAutoActivate(bool bNewAutoActivate)
	{
		__SetAutoActivate_Internal(NativePtr, bNewAutoActivate);
	}

	public void SetActive(bool bNewActive, bool bReset = false)
	{
		__SetActive_Internal(NativePtr, bNewActive, bReset);
	}

	public void RemoveTickPrerequisiteComponent(UActorComponent? PrerequisiteComponent)
	{
		__RemoveTickPrerequisiteComponent_Internal(NativePtr, PrerequisiteComponent?.NativePtr ?? IntPtr.Zero);
	}

	public void RemoveTickPrerequisiteActor(AActor? PrerequisiteActor)
	{
		__RemoveTickPrerequisiteActor_Internal(NativePtr, PrerequisiteActor?.NativePtr ?? IntPtr.Zero);
	}

	public virtual void ReceiveTick(float DeltaSeconds)
	{
		__ReceiveTick_Internal(NativePtr, DeltaSeconds);
	}

	public virtual void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		__ReceiveEndPlay_Internal(NativePtr, EndPlayReason);
	}

	public virtual void ReceiveBeginPlay()
	{
		__ReceiveBeginPlay_Internal(NativePtr);
	}

	public void OnRep_IsActive()
	{
		__OnRep_IsActive_Internal(NativePtr);
	}

	public void KuroTickComponentOutside(float DeltaSeconds)
	{
		__KuroTickComponentOutside_Internal(NativePtr, DeltaSeconds);
	}

	public void KuroDestroyPhysicsState()
	{
		__KuroDestroyPhysicsState_Internal(NativePtr);
	}

	public void KuroCreatePhysicsState(bool bAllowDeferral = false)
	{
		__KuroCreatePhysicsState_Internal(NativePtr, bAllowDeferral);
	}

	public void K2_DestroyComponent(UObject? Object)
	{
		__K2_DestroyComponent_Internal(NativePtr, Object?.NativePtr ?? IntPtr.Zero);
	}

	public bool IsOwnerPermanentActorAndNotBeingDestroyed()
	{
		return __IsOwnerPermanentActorAndNotBeingDestroyed_Internal(NativePtr);
	}

	public bool IsComponentTickEnabled()
	{
		return __IsComponentTickEnabled_Internal(NativePtr);
	}

	public bool IsBeingDestroyed()
	{
		return __IsBeingDestroyed_Internal(NativePtr);
	}

	public bool IsActive()
	{
		return __IsActive_Internal(NativePtr);
	}

	public AActor? GetOwner()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetOwner_Internal(NativePtr));
	}

	public float GetComponentTickInterval()
	{
		return __GetComponentTickInterval_Internal(NativePtr);
	}

	public void Deactivate()
	{
		__Deactivate_Internal(NativePtr);
	}

	public bool ComponentHasTag(FName Tag)
	{
		return __ComponentHasTag_Internal(NativePtr, Tag);
	}

	public void AddTickPrerequisiteComponent(UActorComponent? PrerequisiteComponent)
	{
		__AddTickPrerequisiteComponent_Internal(NativePtr, PrerequisiteComponent?.NativePtr ?? IntPtr.Zero);
	}

	public void AddTickPrerequisiteActor(AActor? PrerequisiteActor)
	{
		__AddTickPrerequisiteActor_Internal(NativePtr, PrerequisiteActor?.NativePtr ?? IntPtr.Zero);
	}

	public void Activate(bool bReset = false)
	{
		__Activate_Internal(NativePtr, bReset);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ToggleActive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTickGroup_Internal(nint @this, TEnumAsByte<ETickingGroup> NewTickGroup);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTickableWhenPaused_Internal(nint @this, bool bTickableWhenPaused);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetKuroOnlyTickOutside_Internal(nint @this, bool OnlyTickOutside);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetIsReplicated_Internal(nint @this, bool ShouldReplicate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetComponentTickIntervalAndCooldown_Internal(nint @this, float TickInterval);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetComponentTickInterval_Internal(nint @this, float TickInterval);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetComponentTickEnabled_Internal(nint @this, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetAutoActivate_Internal(nint @this, bool bNewAutoActivate);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetActive_Internal(nint @this, bool bNewActive, bool bReset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveTickPrerequisiteComponent_Internal(nint @this, nint PrerequisiteComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveTickPrerequisiteActor_Internal(nint @this, nint PrerequisiteActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveTick_Internal(nint @this, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveEndPlay_Internal(nint @this, TEnumAsByte<EEndPlayReason> EndPlayReason);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ReceiveBeginPlay_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnRep_IsActive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroTickComponentOutside_Internal(nint @this, float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroDestroyPhysicsState_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __KuroCreatePhysicsState_Internal(nint @this, bool bAllowDeferral);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_DestroyComponent_Internal(nint @this, nint Object);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsOwnerPermanentActorAndNotBeingDestroyed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsComponentTickEnabled_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsBeingDestroyed_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __IsActive_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetOwner_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern float __GetComponentTickInterval_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Deactivate_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __ComponentHasTag_Internal(nint @this, FName Tag);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddTickPrerequisiteComponent_Internal(nint @this, nint PrerequisiteComponent);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddTickPrerequisiteActor_Internal(nint @this, nint PrerequisiteActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __Activate_Internal(nint @this, bool bReset);

	static UActorComponent()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/Engine.ActorComponent");
	}

	protected UActorComponent()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	protected UActorComponent(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
