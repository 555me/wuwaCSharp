using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroUtility.KuroTickManager")]
[UnrealStructLayout(176, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 176)]
public class UKuroTickManager : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroUtility.KuroTickManager";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroTickManager()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroTickManager(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetTickFunctionCompletionCallbackInMainThread(ETickingGroup TickingGroup, int Priority)
	{
		__SetTickFunctionCompletionCallbackInMainThread_Internal(NativePtr, TickingGroup, Priority);
	}

	public void SetSkeletalMeshProxyTickFunction(ETickingGroup TickingGroup, USkeletalMeshComponent? SkeletalComp, int Priority = 0)
	{
		__SetSkeletalMeshProxyTickFunction_Internal(NativePtr, TickingGroup, SkeletalComp?.NativePtr ?? IntPtr.Zero, Priority);
	}

	public void SetSkeletalMeshComponentPrerequisite(ETickingGroup TickingGroup, int Priority, USkeletalMeshComponent? SkeletalComp)
	{
		__SetSkeletalMeshComponentPrerequisite_Internal(NativePtr, TickingGroup, Priority, SkeletalComp?.NativePtr ?? IntPtr.Zero);
	}

	public void SetGamePrerequisiteTickFunction(ETickingGroup TickingGroup, int Priority)
	{
		__SetGamePrerequisiteTickFunction_Internal(NativePtr, TickingGroup, Priority);
	}

	public void SetCharacterMovementProxyTickFunction(ETickingGroup TickingGroup, UCharacterMovementComponent? MoveComp, int Priority = 0)
	{
		__SetCharacterMovementProxyTickFunction_Internal(NativePtr, TickingGroup, MoveComp?.NativePtr ?? IntPtr.Zero, Priority);
	}

	public bool RemoveTick(ETickingGroup TickingGroup)
	{
		return __RemoveTick_Internal(NativePtr, TickingGroup);
	}

	public void RemovePrerequisiteActorComponent(ETickingGroup TickingGroup, UActorComponent? ActorComp, int Priority = 0)
	{
		__RemovePrerequisiteActorComponent_Internal(NativePtr, TickingGroup, ActorComp?.NativePtr ?? IntPtr.Zero, Priority);
	}

	public void RemovePrerequisiteActor(ETickingGroup TickingGroup, AActor? Actor, int Priority = 0)
	{
		__RemovePrerequisiteActor_Internal(NativePtr, TickingGroup, Actor?.NativePtr ?? IntPtr.Zero, Priority);
	}

	public void ClearTick()
	{
		__ClearTick_Internal(NativePtr);
	}

	public void CleanSkeletalMeshProxyTickFunction(USkeletalMeshComponent? SkeletalComp)
	{
		__CleanSkeletalMeshProxyTickFunction_Internal(NativePtr, SkeletalComp?.NativePtr ?? IntPtr.Zero);
	}

	public void CleanCharacterMovementProxyTickFunction(UCharacterMovementComponent? MoveComp)
	{
		__CleanCharacterMovementProxyTickFunction_Internal(NativePtr, MoveComp?.NativePtr ?? IntPtr.Zero);
	}

	public bool AddTick(ETickingGroup TickingGroup, FTickHandler? TickHandler, int Priority = 0)
	{
		return __AddTick_Internal(NativePtr, TickingGroup, TickHandler?.NativePtr ?? 0, Priority);
	}

	public void AddPrerequisiteActorComponent(ETickingGroup TickingGroup, UActorComponent? ActorComp, int Priority = 0)
	{
		__AddPrerequisiteActorComponent_Internal(NativePtr, TickingGroup, ActorComp?.NativePtr ?? IntPtr.Zero, Priority);
	}

	public void AddPrerequisiteActor(ETickingGroup TickingGroup, AActor? Actor, int Priority = 0)
	{
		__AddPrerequisiteActor_Internal(NativePtr, TickingGroup, Actor?.NativePtr ?? IntPtr.Zero, Priority);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTickFunctionCompletionCallbackInMainThread_Internal(nint @this, TEnumAsByte<ETickingGroup> TickingGroup, int Priority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSkeletalMeshProxyTickFunction_Internal(nint @this, TEnumAsByte<ETickingGroup> TickingGroup, nint SkeletalComp, int Priority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetSkeletalMeshComponentPrerequisite_Internal(nint @this, TEnumAsByte<ETickingGroup> TickingGroup, int Priority, nint SkeletalComp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGamePrerequisiteTickFunction_Internal(nint @this, TEnumAsByte<ETickingGroup> TickingGroup, int Priority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCharacterMovementProxyTickFunction_Internal(nint @this, TEnumAsByte<ETickingGroup> TickingGroup, nint MoveComp, int Priority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RemoveTick_Internal(nint @this, TEnumAsByte<ETickingGroup> TickingGroup);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemovePrerequisiteActorComponent_Internal(nint @this, TEnumAsByte<ETickingGroup> TickingGroup, nint ActorComp, int Priority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemovePrerequisiteActor_Internal(nint @this, TEnumAsByte<ETickingGroup> TickingGroup, nint Actor, int Priority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ClearTick_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CleanSkeletalMeshProxyTickFunction_Internal(nint @this, nint SkeletalComp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __CleanCharacterMovementProxyTickFunction_Internal(nint @this, nint MoveComp);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __AddTick_Internal(nint @this, TEnumAsByte<ETickingGroup> TickingGroup, nint TickHandler, int Priority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddPrerequisiteActorComponent_Internal(nint @this, TEnumAsByte<ETickingGroup> TickingGroup, nint ActorComp, int Priority);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddPrerequisiteActor_Internal(nint @this, TEnumAsByte<ETickingGroup> TickingGroup, nint Actor, int Priority);

	static UKuroTickManager()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroUtility.KuroTickManager");
	}

	protected UKuroTickManager(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
