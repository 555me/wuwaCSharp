using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace AkiClient.Game.Aki.Render.RuntimeBP.Interaction;

[UnrealObjectPath("/Game/Aki/Render/RuntimeBP/Interaction/BP_NiagaraFishSchool.BP_NiagaraFishSchool_C")]
[UnrealStructLayout(/*Could not decode attribute arguments.*/)]
public class BP_NiagaraFishSchool_C : AKuroNiagaraFishSchool, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 80)]
	protected ref struct __DeferFishStartupForBudget_FunctionParams
	{
		[FieldOffset(0)]
		public bool CheckOffscreen;
	}

	[StructLayout(LayoutKind.Explicit, Size = 23)]
	protected ref struct __CanReviewFishBudgetSleep_FunctionParams
	{
		[FieldOffset(0)]
		public bool CanReview;
	}

	[StructLayout(LayoutKind.Explicit, Size = 96)]
	protected ref struct __MatchesFishOrbitProjection_FunctionParams
	{
		[FieldOffset(0)]
		public FTransform PathPose;

		[FieldOffset(48)]
		public FVector Center;

		[FieldOffset(60)]
		public float Margin;

		[FieldOffset(64)]
		public bool Matches;
	}

	[StructLayout(LayoutKind.Explicit, Size = 32)]
	protected ref struct __ShouldKeepFishBatchSlot_FunctionParams
	{
		[FieldOffset(0)]
		public bool KeepSlot;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __HasFishBudgetComponents_FunctionParams
	{
		[FieldOffset(0)]
		public bool Ready;
	}

	[StructLayout(LayoutKind.Explicit, Size = 7)]
	protected ref struct __ShouldDeferFishBudgetComponents_FunctionParams
	{
		[FieldOffset(0)]
		public bool Defer;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __TryStaggerFishStartup_FunctionParams
	{
		[FieldOffset(0)]
		public bool WakeNow;
	}

	[StructLayout(LayoutKind.Explicit, Size = 176)]
	protected ref struct __ResolveFishStartupDelayFrames_FunctionParams
	{
		[FieldOffset(0)]
		public int DelayFrames;
	}

	[StructLayout(LayoutKind.Explicit, Size = 88)]
	protected ref struct __PrepareFishStartup_FunctionParams
	{
		[FieldOffset(0)]
		public bool CheckOffscreen;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __SetFishStartupDelay_FunctionParams
	{
		[FieldOffset(0)]
		public float NewDelay;
	}

	[StructLayout(LayoutKind.Explicit, Size = 56)]
	protected ref struct __SetFishBudgetGroupEnabled_FunctionParams
	{
		[FieldOffset(0)]
		public bool bEnabled;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __SyncOrbitGameplayTag_FunctionParams
	{
		[FieldOffset(0)]
		public bool bOrbit;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __SyncIdleGameplayTag_FunctionParams
	{
		[FieldOffset(0)]
		public bool bIdle;
	}

	[StructLayout(LayoutKind.Explicit, Size = 64)]
	protected ref struct __SyncFollowGameplayTag_FunctionParams
	{
		[FieldOffset(0)]
		public bool bFollowing;
	}

	[StructLayout(LayoutKind.Explicit, Size = 2)]
	protected ref struct __HandleSchoolBehaviorChanged_FunctionParams
	{
		[FieldOffset(0)]
		public EKuroNiagaraFishSchoolBehavior OldBehavior;

		[FieldOffset(1)]
		public EKuroNiagaraFishSchoolBehavior NewBehavior;
	}

	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __ReceiveEndPlay_FunctionParams
	{
		[FieldOffset(0)]
		public TEnumAsByte<EEndPlayReason> EndPlayReason;
	}

	public const string __ObjectPath = "/Game/Aki/Render/RuntimeBP/Interaction/BP_NiagaraFishSchool.BP_NiagaraFishSchool_C";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_BudgetVisibilityProxy;

	internal static int __PropertyOffset_OrbitPath;

	internal static int __PropertyOffset_FollowTagEntityId;

	internal static int __PropertyOffset_bFollowTagEnding;

	internal static int __PropertyOffset_FollowGameplayTag;

	internal static int __PropertyOffset_IdleTagEntityId;

	internal static int __PropertyOffset_bIdleTagEnding;

	internal static int __PropertyOffset_IdleGameplayTag;

	internal static int __PropertyOffset_OrbitTagEntityId;

	internal static int __PropertyOffset_bOrbitTagEnding;

	internal static int __PropertyOffset_OrbitGameplayTag;

	internal static int __PropertyOffset_PreviousIdleEntityId;

	internal static int __PropertyOffset_PreviousOrbitEntityId;

	internal static int __PropertyOffset_bFishBudgetManaged;

	internal static int __PropertyOffset_bFishBudgetPaused;

	internal static int __PropertyOffset_FishBudgetProxyPadding;

	internal static int __PropertyOffset_bEnableFishBudgetTickSuspension;

	internal static int __PropertyOffset_bFishBudgetOrbitBoundsValid;

	internal static int __PropertyOffset_FishBudgetOrbitExtentAboutIdle;

	internal static int __PropertyOffset_BudgetOrbitLoopKeySpan;

	internal static int __PropertyOffset_FishBudgetOrbitCachedPoints;

	private TArray<FSplinePoint>? _FishBudgetOrbitCachedPoints;

	internal static int __PropertyOffset_bFishBudgetOrbitCachedClosed;

	internal static int __PropertyOffset_FishBudgetOrbitCachedLoopKeySpan;

	internal static int __PropertyOffset_bFishBudgetOrbitLocalCacheValid;

	internal static int __PropertyOffset_FishBudgetOrbitLocalMin;

	internal static int __PropertyOffset_FishBudgetOrbitLocalMax;

	internal static int __PropertyOffset_FishBudgetNextProxyRefreshTime;

	internal static int __PropertyOffset_FishBudgetLastProxyActorTransform;

	internal static int __PropertyOffset_FishBudgetLastProxyIdleTransform;

	internal static int __PropertyOffset_FishBudgetLastProxyOrbitPath;

	internal static int __PropertyOffset_bFishPopulationReleased;

	internal static int __PropertyOffset_bFishApplyingBudgetFade;

	internal static int __PropertyOffset_FishWeatherFadeWeight;

	internal static int __PropertyOffset_FishReleasedConfiguredCount;

	internal static int __PropertyOffset_FishBudgetSleepEligibleTime;

	internal static int __PropertyOffset_FishBudgetSleepEligibleFrame;

	internal static int __PropertyOffset_bFishBudgetLifecycleBlocked;

	internal static int __PropertyOffset_bFishStartupWeatherPending;

	internal static int __PropertyOffset_FishStartupSavedDelay;

	internal static int __PropertyOffset_bFishStartupStaggerEligible;

	internal static int __PropertyOffset_FishStartupWakeFrame;

	internal static int __PropertyOffset_FishBudgetProjectedSplineTransform;

	internal static int __PropertyOffset_FishBudgetProjectedIdleLocation;

	internal static int __PropertyOffset_FishBudgetProjectedPadding;

	private static nint __DeferFishStartupForBudget_NativeFunctionPtr;

	private static nint __CancelFishBudgetSleepCheck_NativeFunctionPtr;

	private static nint __FinishFishBudgetSleepCheck_NativeFunctionPtr;

	private static nint __CheckFishBudgetSleep_NativeFunctionPtr;

	private static nint __ScheduleFishBudgetSleep_NativeFunctionPtr;

	private static nint __CanReviewFishBudgetSleep_NativeFunctionPtr;

	private static nint __MatchesFishOrbitProjection_NativeFunctionPtr;

	private static nint __ShouldKeepFishBatchSlot_NativeFunctionPtr;

	private static nint __HasFishBudgetComponents_NativeFunctionPtr;

	private static nint __ShouldDeferFishBudgetComponents_NativeFunctionPtr;

	private static nint __CheckFishStartupStagger_NativeFunctionPtr;

	private static nint __TryStaggerFishStartup_NativeFunctionPtr;

	private static nint __CancelFishStartupStagger_NativeFunctionPtr;

	private static nint __ResolveFishStartupDelayFrames_NativeFunctionPtr;

	private static nint __PrepareFishStartup_NativeFunctionPtr;

	private static nint __RestoreFishStartupDelay_NativeFunctionPtr;

	private static nint __HoldFishStartupDelay_NativeFunctionPtr;

	private static nint __VerifyFishStartupWeather_NativeFunctionPtr;

	private static nint __SetFishStartupDelay_NativeFunctionPtr;

	private static nint __SetFishBudgetGroupEnabled_NativeFunctionPtr;

	private static nint __ApplyFishBudgetShutdown_NativeFunctionPtr;

	private static nint __EnsureFishBudgetComponents_NativeFunctionPtr;

	private static nint __ConfigureFishPopulationTimers_NativeFunctionPtr;

	private static nint __CheckReleasedFishFollow_NativeFunctionPtr;

	private static nint __WakeFishPopulation_NativeFunctionPtr;

	private static nint __ReleaseFishPopulation_NativeFunctionPtr;

	private static nint __UpdateFishBudgetOrbitBounds_NativeFunctionPtr;

	private static nint __InitializeFishBudgetState_NativeFunctionPtr;

	private static nint __RefreshFishBudgetState_NativeFunctionPtr;

	private static nint __UpdateFishBudgetVisibilityProxy_NativeFunctionPtr;

	private static nint __RefreshFishGameplayTags_NativeFunctionPtr;

	private static nint __SyncOrbitGameplayTag_NativeFunctionPtr;

	private static nint __ClearOrbitGameplayTag_NativeFunctionPtr;

	private static nint __ClearIdleGameplayTag_NativeFunctionPtr;

	private static nint __SyncIdleGameplayTag_NativeFunctionPtr;

	private static nint __SyncFollowGameplayTag_NativeFunctionPtr;

	private static nint __ClearFollowGameplayTag_NativeFunctionPtr;

	private static nint __ReceiveBeginPlay_NativeFunctionPtr;

	private static nint __HandleSchoolBehaviorChanged_NativeFunctionPtr;

	private static nint __ReceiveEndPlay_NativeFunctionPtr;

	private static nint __HandleFishBudgetVisible_NativeFunctionPtr;

	private static nint __HandleFishBudgetRegistered_NativeFunctionPtr;

	private static nint __HandleFishBudgetInvalidated_NativeFunctionPtr;

	private static nint __HandleFishWeatherRegistrationFailure_NativeFunctionPtr;

	private static nint __HandleFishBudgetInvisible_NativeFunctionPtr;

	public unsafe UStaticMeshComponent? BudgetVisibilityProxy
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<UStaticMeshComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BudgetVisibilityProxy));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_BudgetVisibilityProxy), (IUnrealUObject)(object)value);
		}
	}

	public unsafe USplineComponent? OrbitPath
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OrbitPath));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_OrbitPath), (IUnrealUObject)(object)value);
		}
	}

	public unsafe int FollowTagEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowTagEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowTagEntityId) = value;
		}
	}

	public unsafe bool bFollowTagEnding
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFollowTagEnding);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFollowTagEnding) = value;
		}
	}

	public unsafe FGameplayTag FollowGameplayTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowGameplayTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FollowGameplayTag), value);
		}
	}

	public unsafe int IdleTagEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleTagEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleTagEntityId) = value;
		}
	}

	public unsafe bool bIdleTagEnding
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bIdleTagEnding);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bIdleTagEnding) = value;
		}
	}

	public unsafe FGameplayTag IdleGameplayTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleGameplayTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_IdleGameplayTag), value);
		}
	}

	public unsafe int OrbitTagEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_OrbitTagEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_OrbitTagEntityId) = value;
		}
	}

	public unsafe bool bOrbitTagEnding
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bOrbitTagEnding);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bOrbitTagEnding) = value;
		}
	}

	public unsafe FGameplayTag OrbitGameplayTag
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FGameplayTag>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OrbitGameplayTag));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_OrbitGameplayTag), value);
		}
	}

	public unsafe int PreviousIdleEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PreviousIdleEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PreviousIdleEntityId) = value;
		}
	}

	public unsafe int PreviousOrbitEntityId
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PreviousOrbitEntityId);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_PreviousOrbitEntityId) = value;
		}
	}

	public unsafe bool bFishBudgetManaged
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishBudgetManaged);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishBudgetManaged) = value;
		}
	}

	public unsafe bool bFishBudgetPaused
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishBudgetPaused);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishBudgetPaused) = value;
		}
	}

	public unsafe float FishBudgetProxyPadding
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetProxyPadding);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetProxyPadding) = value;
		}
	}

	public unsafe bool bEnableFishBudgetTickSuspension
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableFishBudgetTickSuspension);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bEnableFishBudgetTickSuspension) = value;
		}
	}

	public unsafe bool bFishBudgetOrbitBoundsValid
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishBudgetOrbitBoundsValid);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishBudgetOrbitBoundsValid) = value;
		}
	}

	public unsafe FVector FishBudgetOrbitExtentAboutIdle
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetOrbitExtentAboutIdle));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetOrbitExtentAboutIdle), value);
		}
	}

	public unsafe float BudgetOrbitLoopKeySpan
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BudgetOrbitLoopKeySpan);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_BudgetOrbitLoopKeySpan) = value;
		}
	}

	public TArray<FSplinePoint> FishBudgetOrbitCachedPoints
	{
		get
		{
			((UnrealObject)this).FastCheckIsValid();
			return _FishBudgetOrbitCachedPoints ?? (_FishBudgetOrbitCachedPoints = new TArray<FSplinePoint>(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetOrbitCachedPoints, (UnrealObject)(object)this));
		}
		set
		{
			TArrayExtensions.CopyAssign<FSplinePoint>(FishBudgetOrbitCachedPoints, value);
		}
	}

	public unsafe bool bFishBudgetOrbitCachedClosed
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishBudgetOrbitCachedClosed);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishBudgetOrbitCachedClosed) = value;
		}
	}

	public unsafe float FishBudgetOrbitCachedLoopKeySpan
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetOrbitCachedLoopKeySpan);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetOrbitCachedLoopKeySpan) = value;
		}
	}

	public unsafe bool bFishBudgetOrbitLocalCacheValid
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishBudgetOrbitLocalCacheValid);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishBudgetOrbitLocalCacheValid) = value;
		}
	}

	public unsafe FVector FishBudgetOrbitLocalMin
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetOrbitLocalMin));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetOrbitLocalMin), value);
		}
	}

	public unsafe FVector FishBudgetOrbitLocalMax
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetOrbitLocalMax));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetOrbitLocalMax), value);
		}
	}

	public unsafe float FishBudgetNextProxyRefreshTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetNextProxyRefreshTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetNextProxyRefreshTime) = value;
		}
	}

	public unsafe FTransform FishBudgetLastProxyActorTransform
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetLastProxyActorTransform));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetLastProxyActorTransform), value);
		}
	}

	public unsafe FTransform FishBudgetLastProxyIdleTransform
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetLastProxyIdleTransform));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetLastProxyIdleTransform), value);
		}
	}

	public unsafe USplineComponent? FishBudgetLastProxyOrbitPath
	{
		get
		{
			return BuiltinUtils.ObjectPropertyGetter<USplineComponent>((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetLastProxyOrbitPath));
		}
		set
		{
			BuiltinUtils.ObjectPropertySetter((void**)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetLastProxyOrbitPath), (IUnrealUObject)(object)value);
		}
	}

	public unsafe bool bFishPopulationReleased
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishPopulationReleased);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishPopulationReleased) = value;
		}
	}

	public unsafe bool bFishApplyingBudgetFade
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishApplyingBudgetFade);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishApplyingBudgetFade) = value;
		}
	}

	public unsafe float FishWeatherFadeWeight
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishWeatherFadeWeight);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishWeatherFadeWeight) = value;
		}
	}

	public unsafe int FishReleasedConfiguredCount
	{
		get
		{
			return *(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishReleasedConfiguredCount);
		}
		set
		{
			*(int*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishReleasedConfiguredCount) = value;
		}
	}

	public unsafe float FishBudgetSleepEligibleTime
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetSleepEligibleTime);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetSleepEligibleTime) = value;
		}
	}

	public unsafe long FishBudgetSleepEligibleFrame
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetSleepEligibleFrame);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetSleepEligibleFrame) = value;
		}
	}

	public unsafe bool bFishBudgetLifecycleBlocked
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishBudgetLifecycleBlocked);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishBudgetLifecycleBlocked) = value;
		}
	}

	public unsafe bool bFishStartupWeatherPending
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishStartupWeatherPending);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishStartupWeatherPending) = value;
		}
	}

	public unsafe float FishStartupSavedDelay
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishStartupSavedDelay);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishStartupSavedDelay) = value;
		}
	}

	public unsafe bool bFishStartupStaggerEligible
	{
		get
		{
			return *(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishStartupStaggerEligible);
		}
		set
		{
			*(bool*)(((UnrealObject)this).NativePtr + __PropertyOffset_bFishStartupStaggerEligible) = value;
		}
	}

	public unsafe long FishStartupWakeFrame
	{
		get
		{
			return *(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishStartupWakeFrame);
		}
		set
		{
			*(long*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishStartupWakeFrame) = value;
		}
	}

	public unsafe FTransform FishBudgetProjectedSplineTransform
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FTransform>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetProjectedSplineTransform));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetProjectedSplineTransform), value);
		}
	}

	public unsafe FVector FishBudgetProjectedIdleLocation
	{
		get
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			return Unsafe.Read<FVector>((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetProjectedIdleLocation));
		}
		set
		{
			//IL_000d: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			Unsafe.Write((void*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetProjectedIdleLocation), value);
		}
	}

	public unsafe float FishBudgetProjectedPadding
	{
		get
		{
			return *(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetProjectedPadding);
		}
		set
		{
			*(float*)(((UnrealObject)this).NativePtr + __PropertyOffset_FishBudgetProjectedPadding) = value;
		}
	}

	public static UClassStackOnlyPtr StaticClass()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (_ClassPtr == IntPtr.Zero)
		{
			UObjectGlobals.StaticLoadClass((UnrealUObject)null, "/Game/Aki/Render/RuntimeBP/Interaction/BP_NiagaraFishSchool.BP_NiagaraFishSchool_C");
		}
		return UClassStackOnlyPtr.op_Implicit(_ClassPtr);
	}

	public BP_NiagaraFishSchool_C()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)null, default(FName), (EObjectFlags)0))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
	}

	public BP_NiagaraFishSchool_C(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = (EObjectFlags)0)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), (UnrealObject)(object)Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}

	[SkipLocalsInit]
	public unsafe virtual void DeferFishStartupForBudget(bool CheckOffscreen)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__DeferFishStartupForBudget_FunctionParams* ptr = (__DeferFishStartupForBudget_FunctionParams*)(((long)stackalloc byte[95] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__DeferFishStartupForBudget_NativeFunctionPtr), (void*)ptr, 1);
		ptr->CheckOffscreen = CheckOffscreen;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __DeferFishStartupForBudget_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void CancelFishBudgetSleepCheck()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CancelFishBudgetSleepCheck_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void FinishFishBudgetSleepCheck()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __FinishFishBudgetSleepCheck_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CheckFishBudgetSleep()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CheckFishBudgetSleep_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ScheduleFishBudgetSleep()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ScheduleFishBudgetSleep_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CanReviewFishBudgetSleep(ref bool CanReview)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__CanReviewFishBudgetSleep_FunctionParams* ptr = (__CanReviewFishBudgetSleep_FunctionParams*)(((long)stackalloc byte[38] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__CanReviewFishBudgetSleep_NativeFunctionPtr), (void*)ptr, 1);
		ptr->CanReview = CanReview;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CanReviewFishBudgetSleep_NativeFunctionPtr, (void*)ptr);
		CanReview = ptr->CanReview;
	}

	[SkipLocalsInit]
	public unsafe virtual void MatchesFishOrbitProjection(FTransform PathPose, FVector Center, float Margin, ref bool Matches)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__MatchesFishOrbitProjection_FunctionParams* ptr = (__MatchesFishOrbitProjection_FunctionParams*)(((long)stackalloc byte[111] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__MatchesFishOrbitProjection_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->PathPose, PathPose);
		Unsafe.Write(&ptr->Center, Center);
		ptr->Margin = Margin;
		ptr->Matches = Matches;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __MatchesFishOrbitProjection_NativeFunctionPtr, (void*)ptr);
		Matches = ptr->Matches;
	}

	[SkipLocalsInit]
	public unsafe virtual void ShouldKeepFishBatchSlot(ref bool KeepSlot)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ShouldKeepFishBatchSlot_FunctionParams* ptr = (__ShouldKeepFishBatchSlot_FunctionParams*)(((long)stackalloc byte[47] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ShouldKeepFishBatchSlot_NativeFunctionPtr), (void*)ptr, 1);
		ptr->KeepSlot = KeepSlot;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ShouldKeepFishBatchSlot_NativeFunctionPtr, (void*)ptr);
		KeepSlot = ptr->KeepSlot;
	}

	[SkipLocalsInit]
	public unsafe virtual void HasFishBudgetComponents(ref bool Ready)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__HasFishBudgetComponents_FunctionParams* ptr = (__HasFishBudgetComponents_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HasFishBudgetComponents_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Ready = Ready;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HasFishBudgetComponents_NativeFunctionPtr, (void*)ptr);
		Ready = ptr->Ready;
	}

	[SkipLocalsInit]
	public unsafe virtual void ShouldDeferFishBudgetComponents(ref bool Defer)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__ShouldDeferFishBudgetComponents_FunctionParams* ptr = (__ShouldDeferFishBudgetComponents_FunctionParams*)(((long)stackalloc byte[22] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ShouldDeferFishBudgetComponents_NativeFunctionPtr), (void*)ptr, 1);
		ptr->Defer = Defer;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ShouldDeferFishBudgetComponents_NativeFunctionPtr, (void*)ptr);
		Defer = ptr->Defer;
	}

	[SkipLocalsInit]
	public unsafe virtual void CheckFishStartupStagger()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CheckFishStartupStagger_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void TryStaggerFishStartup(ref bool WakeNow)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__TryStaggerFishStartup_FunctionParams* ptr = (__TryStaggerFishStartup_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__TryStaggerFishStartup_NativeFunctionPtr), (void*)ptr, 1);
		ptr->WakeNow = WakeNow;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __TryStaggerFishStartup_NativeFunctionPtr, (void*)ptr);
		WakeNow = ptr->WakeNow;
	}

	[SkipLocalsInit]
	public unsafe virtual void CancelFishStartupStagger()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CancelFishStartupStagger_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ResolveFishStartupDelayFrames(ref int DelayFrames)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		__ResolveFishStartupDelayFrames_FunctionParams* ptr = (__ResolveFishStartupDelayFrames_FunctionParams*)(((long)stackalloc byte[191] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ResolveFishStartupDelayFrames_NativeFunctionPtr), (void*)ptr, 1);
		ptr->DelayFrames = DelayFrames;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ResolveFishStartupDelayFrames_NativeFunctionPtr, (void*)ptr);
		DelayFrames = ptr->DelayFrames;
	}

	[SkipLocalsInit]
	public unsafe virtual void PrepareFishStartup(ref bool CheckOffscreen)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__PrepareFishStartup_FunctionParams* ptr = (__PrepareFishStartup_FunctionParams*)(((long)stackalloc byte[103] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__PrepareFishStartup_NativeFunctionPtr), (void*)ptr, 1);
		ptr->CheckOffscreen = CheckOffscreen;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __PrepareFishStartup_NativeFunctionPtr, (void*)ptr);
		CheckOffscreen = ptr->CheckOffscreen;
	}

	[SkipLocalsInit]
	public unsafe virtual void RestoreFishStartupDelay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RestoreFishStartupDelay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void HoldFishStartupDelay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HoldFishStartupDelay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void VerifyFishStartupWeather()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __VerifyFishStartupWeather_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetFishStartupDelay(float NewDelay)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetFishStartupDelay_FunctionParams* ptr = (__SetFishStartupDelay_FunctionParams*)(((long)stackalloc byte[19] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetFishStartupDelay_NativeFunctionPtr), (void*)ptr, 1);
		ptr->NewDelay = NewDelay;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetFishStartupDelay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SetFishBudgetGroupEnabled(bool bEnabled)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SetFishBudgetGroupEnabled_FunctionParams* ptr = (__SetFishBudgetGroupEnabled_FunctionParams*)(((long)stackalloc byte[71] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SetFishBudgetGroupEnabled_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bEnabled = bEnabled;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SetFishBudgetGroupEnabled_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ApplyFishBudgetShutdown()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ApplyFishBudgetShutdown_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void EnsureFishBudgetComponents()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __EnsureFishBudgetComponents_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ConfigureFishPopulationTimers()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ConfigureFishPopulationTimers_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void CheckReleasedFishFollow()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __CheckReleasedFishFollow_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void WakeFishPopulation()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __WakeFishPopulation_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ReleaseFishPopulation()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReleaseFishPopulation_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateFishBudgetOrbitBounds()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateFishBudgetOrbitBounds_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void InitializeFishBudgetState()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __InitializeFishBudgetState_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void RefreshFishBudgetState()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RefreshFishBudgetState_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void UpdateFishBudgetVisibilityProxy()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __UpdateFishBudgetVisibilityProxy_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void RefreshFishGameplayTags()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __RefreshFishGameplayTags_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SyncOrbitGameplayTag(bool bOrbit)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SyncOrbitGameplayTag_FunctionParams* ptr = (__SyncOrbitGameplayTag_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SyncOrbitGameplayTag_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bOrbit = bOrbit;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SyncOrbitGameplayTag_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ClearOrbitGameplayTag()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearOrbitGameplayTag_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void ClearIdleGameplayTag()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearIdleGameplayTag_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void SyncIdleGameplayTag(bool bIdle)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SyncIdleGameplayTag_FunctionParams* ptr = (__SyncIdleGameplayTag_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SyncIdleGameplayTag_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bIdle = bIdle;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SyncIdleGameplayTag_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void SyncFollowGameplayTag(bool bFollowing)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		__SyncFollowGameplayTag_FunctionParams* ptr = (__SyncFollowGameplayTag_FunctionParams*)(((long)stackalloc byte[79] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__SyncFollowGameplayTag_NativeFunctionPtr), (void*)ptr, 1);
		ptr->bFollowing = bFollowing;
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __SyncFollowGameplayTag_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void ClearFollowGameplayTag()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ClearFollowGameplayTag_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveBeginPlay()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveBeginPlay_Implementation()
	{
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveBeginPlay_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void HandleSchoolBehaviorChanged(EKuroNiagaraFishSchoolBehavior OldBehavior, EKuroNiagaraFishSchoolBehavior NewBehavior)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		__HandleSchoolBehaviorChanged_FunctionParams* ptr = (__HandleSchoolBehaviorChanged_FunctionParams*)(((long)stackalloc byte[17] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__HandleSchoolBehaviorChanged_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->OldBehavior, OldBehavior);
		Unsafe.Write(&ptr->NewBehavior, NewBehavior);
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HandleSchoolBehaviorChanged_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe override void ReceiveEndPlay(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	protected unsafe virtual void ReceiveEndPlay_Implementation(EEndPlayReason EndPlayReason)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		__ReceiveEndPlay_FunctionParams* ptr = (__ReceiveEndPlay_FunctionParams*)(((long)stackalloc byte[16] + 15L) & -16);
		UnrealReflectionUtils.InitializeStruct(UScriptStructStackOnlyPtr.op_Implicit(__ReceiveEndPlay_NativeFunctionPtr), (void*)ptr, 1);
		Unsafe.Write(&ptr->EndPlayReason, TEnumAsByte<EEndPlayReason>.op_Implicit(EndPlayReason));
		UnrealReflectionUtils.CallUFunction(((UnrealObject)this).NativePtr, __ReceiveEndPlay_NativeFunctionPtr, (void*)ptr);
	}

	[SkipLocalsInit]
	public unsafe virtual void HandleFishBudgetVisible()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HandleFishBudgetVisible_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void HandleFishBudgetRegistered()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HandleFishBudgetRegistered_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void HandleFishBudgetInvalidated()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HandleFishBudgetInvalidated_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void HandleFishWeatherRegistrationFailure()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HandleFishWeatherRegistrationFailure_NativeFunctionPtr, (void*)null);
	}

	[SkipLocalsInit]
	public unsafe virtual void HandleFishBudgetInvisible()
	{
		UnrealReflectionUtils.CallVirtualUFunction(((UnrealObject)this).NativePtr, __HandleFishBudgetInvisible_NativeFunctionPtr, (void*)null);
	}

	protected BP_NiagaraFishSchool_C(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
