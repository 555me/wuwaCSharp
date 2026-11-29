using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.AIBlueprintHelperLibrary")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UAIBlueprintHelperLibrary : UBlueprintFunctionLibrary, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/AIModule.AIBlueprintHelperLibrary";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UAIBlueprintHelperLibrary()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UAIBlueprintHelperLibrary(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public static void UnlockAIResourcesWithAnimation(UAnimInstance? AnimInstance, bool bUnlockMovement, bool UnlockAILogic)
	{
		__UnlockAIResourcesWithAnimation_Internal(AnimInstance?.NativePtr ?? IntPtr.Zero, bUnlockMovement, UnlockAILogic);
	}

	public static APawn? SpawnAIFromClass(UObject? WorldContextObject, TSubclassOf<APawn> PawnClass, UBehaviorTree? BehaviorTree, FVector Location, FRotator Rotation = default(FRotator), bool bNoCollisionFail = false, AActor? Owner = null)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<APawn>(__SpawnAIFromClass_Internal(WorldContextObject?.NativePtr ?? IntPtr.Zero, PawnClass._NativePtr, BehaviorTree?.NativePtr ?? IntPtr.Zero, Location, Rotation, bNoCollisionFail, Owner?.NativePtr ?? IntPtr.Zero));
	}

	public static void SimpleMoveToLocation(AController? Controller, in FVector Goal)
	{
		__SimpleMoveToLocation_Internal(Controller?.NativePtr ?? IntPtr.Zero, in Goal);
	}

	public static void SimpleMoveToActor(AController? Controller, AActor? Goal)
	{
		__SimpleMoveToActor_Internal(Controller?.NativePtr ?? IntPtr.Zero, Goal?.NativePtr ?? IntPtr.Zero);
	}

	public static void SendAIMessage(APawn? Target, FName Message, UObject? MessageSource, bool bSuccess = true)
	{
		__SendAIMessage_Internal(Target?.NativePtr ?? IntPtr.Zero, Message, MessageSource?.NativePtr ?? IntPtr.Zero, bSuccess);
	}

	public static void LockAIResourcesWithAnimation(UAnimInstance? AnimInstance, bool bLockMovement, bool LockAILogic)
	{
		__LockAIResourcesWithAnimation_Internal(AnimInstance?.NativePtr ?? IntPtr.Zero, bLockMovement, LockAILogic);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsValidAIRotation(FRotator Rotation);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsValidAILocation(FVector Location);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsValidAIDirection(FVector DirectionVector);

	public static int GetNextNavLinkIndex(AController? Controller)
	{
		return __GetNextNavLinkIndex_Internal(Controller?.NativePtr ?? IntPtr.Zero);
	}

	public static TArray<FVector> GetCurrentPathPoints(AController? Controller)
	{
		return new TArray<FVector>(__GetCurrentPathPoints_Internal(Controller?.NativePtr ?? IntPtr.Zero), null);
	}

	public static int GetCurrentPathIndex(AController? Controller)
	{
		return __GetCurrentPathIndex_Internal(Controller?.NativePtr ?? IntPtr.Zero);
	}

	public static UNavigationPath? GetCurrentPath(AController? Controller)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<UNavigationPath>(__GetCurrentPath_Internal(Controller?.NativePtr ?? IntPtr.Zero));
	}

	public static AAIController? GetAIController(AActor? ControlledActor)
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AAIController>(__GetAIController_Internal(ControlledActor?.NativePtr ?? IntPtr.Zero));
	}

	public static void D_SimpleMoveToLocation(AController? Controller, in FVectorDouble Goal)
	{
		__D_SimpleMoveToLocation_Internal(Controller?.NativePtr ?? IntPtr.Zero, in Goal);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnlockAIResourcesWithAnimation_Internal(nint AnimInstance, bool bUnlockMovement, bool UnlockAILogic);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __SpawnAIFromClass_Internal(nint WorldContextObject, nint PawnClass, nint BehaviorTree, FVector Location, FRotator Rotation, bool bNoCollisionFail, nint Owner);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SimpleMoveToLocation_Internal(nint Controller, in FVector Goal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SimpleMoveToActor_Internal(nint Controller, nint Goal);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SendAIMessage_Internal(nint Target, FName Message, nint MessageSource, bool bSuccess);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __LockAIResourcesWithAnimation_Internal(nint AnimInstance, bool bLockMovement, bool LockAILogic);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetNextNavLinkIndex_Internal(nint Controller);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCurrentPathPoints_Internal(nint Controller);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __GetCurrentPathIndex_Internal(nint Controller);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetCurrentPath_Internal(nint Controller);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetAIController_Internal(nint ControlledActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __D_SimpleMoveToLocation_Internal(nint Controller, in FVectorDouble Goal);

	static UAIBlueprintHelperLibrary()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AIModule.AIBlueprintHelperLibrary");
	}

	protected UAIBlueprintHelperLibrary(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
