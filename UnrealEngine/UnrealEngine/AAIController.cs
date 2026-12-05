using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/AIModule.AIController")]
[UnrealStructLayout(1312, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1312)]
public class AAIController : AController, IUnrealUObject, IUnrealObject, IGameplayTaskOwnerInterface, IUnrealNativeInterface, IUnrealInterface
{
	internal static int __InterfaceOffset_IGameplayTaskOwnerInterface;

	public new const string __ObjectPath = "/Script/AIModule.AIController";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_bStartAILogicOnPossess;

	internal static byte __PropertyMask_bStartAILogicOnPossess;

	internal static int __PropertyOffset_bStopAILogicOnUnposses;

	internal static byte __PropertyMask_bStopAILogicOnUnposses;

	internal static int __PropertyOffset_bLOSflag;

	internal static byte __PropertyMask_bLOSflag;

	internal static int __PropertyOffset_bSkipExtraLOSChecks;

	internal static byte __PropertyMask_bSkipExtraLOSChecks;

	internal static int __PropertyOffset_bAllowStrafe;

	internal static byte __PropertyMask_bAllowStrafe;

	internal static int __PropertyOffset_bWantsPlayerState;

	internal static byte __PropertyMask_bWantsPlayerState;

	internal static int __PropertyOffset_bSetControlRotationFromPawnOrientation;

	internal static byte __PropertyMask_bSetControlRotationFromPawnOrientation;

	internal static int __PropertyOffset_BrainComponent;

	internal static int __PropertyOffset_CachedGameplayTasksComponent;

	internal static int __PropertyOffset_DefaultNavigationFilterClass;

	public unsafe bool bStartAILogicOnPossess
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bStartAILogicOnPossess) & __PropertyMask_bStartAILogicOnPossess) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bStartAILogicOnPossess) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bStartAILogicOnPossess) & ~__PropertyMask_bStartAILogicOnPossess) | (value ? __PropertyMask_bStartAILogicOnPossess : 0));
		}
	}

	public unsafe bool bStopAILogicOnUnposses
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bStopAILogicOnUnposses) & __PropertyMask_bStopAILogicOnUnposses) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bStopAILogicOnUnposses) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bStopAILogicOnUnposses) & ~__PropertyMask_bStopAILogicOnUnposses) | (value ? __PropertyMask_bStopAILogicOnUnposses : 0));
		}
	}

	public unsafe bool bLOSflag
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bLOSflag) & __PropertyMask_bLOSflag) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bLOSflag) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bLOSflag) & ~__PropertyMask_bLOSflag) | (value ? __PropertyMask_bLOSflag : 0));
		}
	}

	public unsafe bool bSkipExtraLOSChecks
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSkipExtraLOSChecks) & __PropertyMask_bSkipExtraLOSChecks) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSkipExtraLOSChecks) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSkipExtraLOSChecks) & ~__PropertyMask_bSkipExtraLOSChecks) | (value ? __PropertyMask_bSkipExtraLOSChecks : 0));
		}
	}

	public unsafe bool bAllowStrafe
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bAllowStrafe) & __PropertyMask_bAllowStrafe) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bAllowStrafe) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bAllowStrafe) & ~__PropertyMask_bAllowStrafe) | (value ? __PropertyMask_bAllowStrafe : 0));
		}
	}

	public unsafe bool bWantsPlayerState
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bWantsPlayerState) & __PropertyMask_bWantsPlayerState) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bWantsPlayerState) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bWantsPlayerState) & ~__PropertyMask_bWantsPlayerState) | (value ? __PropertyMask_bWantsPlayerState : 0));
		}
	}

	public unsafe bool bSetControlRotationFromPawnOrientation
	{
		get
		{
			return (*(byte*)(NativePtr + __PropertyOffset_bSetControlRotationFromPawnOrientation) & __PropertyMask_bSetControlRotationFromPawnOrientation) != 0;
		}
		set
		{
			*(byte*)(_NativePtr + __PropertyOffset_bSetControlRotationFromPawnOrientation) = (byte)((*(byte*)(NativePtr + __PropertyOffset_bSetControlRotationFromPawnOrientation) & ~__PropertyMask_bSetControlRotationFromPawnOrientation) | (value ? __PropertyMask_bSetControlRotationFromPawnOrientation : 0));
		}
	}

	public unsafe UBrainComponent? BrainComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UBrainComponent>((void**)(NativePtr + __PropertyOffset_BrainComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_BrainComponent), value);
		}
	}

	public unsafe UGameplayTasksComponent? CachedGameplayTasksComponent
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UGameplayTasksComponent>((void**)(NativePtr + __PropertyOffset_CachedGameplayTasksComponent));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(NativePtr + __PropertyOffset_CachedGameplayTasksComponent), value);
		}
	}

	public unsafe TSubclassOf<UNavigationQueryFilter> DefaultNavigationFilterClass
	{
		get
		{
			return *(TSubclassOf<UNavigationQueryFilter>*)(NativePtr + __PropertyOffset_DefaultNavigationFilterClass);
		}
		set
		{
			*(TSubclassOf<UNavigationQueryFilter>*)(NativePtr + __PropertyOffset_DefaultNavigationFilterClass) = value;
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	int IGameplayTaskOwnerInterface.InterfaceOffset()
	{
		return __InterfaceOffset_IGameplayTaskOwnerInterface;
	}

	public AAIController()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AAIController(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void SetMoveBlockDetection(bool bEnable)
	{
		__SetMoveBlockDetection_Internal(NativePtr, bEnable);
	}

	public bool RunBehaviorTree(UBehaviorTree? BTAsset)
	{
		return __RunBehaviorTree_Internal(NativePtr, BTAsset?.NativePtr ?? IntPtr.Zero);
	}

	public void K2_SetFocus(AActor? NewFocus)
	{
		__K2_SetFocus_Internal(NativePtr, NewFocus?.NativePtr ?? IntPtr.Zero);
	}

	public void K2_SetFocalPoint(FVector FP)
	{
		__K2_SetFocalPoint_Internal(NativePtr, FP);
	}

	public void K2_ClearFocus()
	{
		__K2_ClearFocus_Internal(NativePtr);
	}

	public bool HasPartialPath()
	{
		return __HasPartialPath_Internal(NativePtr);
	}

	public FVector GetImmediateMoveDestination()
	{
		return __GetImmediateMoveDestination_Internal(NativePtr);
	}

	public AActor? GetFocusActor()
	{
		return BuiltinUtils.GetOrCreateUObjectByNativePointer<AActor>(__GetFocusActor_Internal(NativePtr));
	}

	public FVector GetFocalPointOnActor(AActor? Actor)
	{
		return __GetFocalPointOnActor_Internal(NativePtr, Actor?.NativePtr ?? IntPtr.Zero);
	}

	public FVector GetFocalPoint()
	{
		return __GetFocalPoint_Internal(NativePtr);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetMoveBlockDetection_Internal(nint @this, bool bEnable);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __RunBehaviorTree_Internal(nint @this, nint BTAsset);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_SetFocus_Internal(nint @this, nint NewFocus);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_SetFocalPoint_Internal(nint @this, FVector FP);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __K2_ClearFocus_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern bool __HasPartialPath_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetImmediateMoveDestination_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern nint __GetFocusActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetFocalPointOnActor_Internal(nint @this, nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVector __GetFocalPoint_Internal(nint @this);

	static AAIController()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/AIModule.AIController");
	}

	protected AAIController(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
