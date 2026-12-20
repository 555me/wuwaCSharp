using System;
using System.Runtime.CompilerServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameBudget.KuroGameBudgetAllocatorCSharpInterface")]
[UnrealStructLayout(48, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 48)]
public class UKuroGameBudgetAllocatorCSharpInterface : UObject, IUnrealUObject, IUnrealObject
{
	public new const string __ObjectPath = "/Script/KuroGameBudget.KuroGameBudgetAllocatorCSharpInterface";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public UKuroGameBudgetAllocatorCSharpInterface()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public UKuroGameBudgetAllocatorCSharpInterface(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public unsafe static void UpdatePerformanceActor(in FName GroupName, uint Token, AActor? Actor)
	{
		fixed (FName* ptr = &GroupName)
		{
			void* ptr2 = ptr;
			__UpdatePerformanceActor_Internal(in GroupName, Token, Actor?.NativePtr ?? IntPtr.Zero);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UpdateMinUpdateFIFOBudgetTime(float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UpdateBucketGuarantee(int BucketId, float GuaranteeMs);

	public unsafe static void UpdateActor(in FName GroupName, uint Token, AActor? Actor)
	{
		fixed (FName* ptr = &GroupName)
		{
			void* ptr2 = ptr;
			__UpdateActor_Internal(in GroupName, Token, Actor?.NativePtr ?? IntPtr.Zero);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnregisterFunction(uint Token);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void UnregisterBucket(int BucketId);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void TickOutside(float DeltaSeconds);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetUseWasRecentlyPassVisibilityTest(in FName GroupTag, uint Token, bool InUseWasRecentlyPassVisibilityTest);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetUsePerformanceActorCalculateBounds(in FName GroupName, uint Token, bool UseBoundsCalculateDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetUseBoundsCalculateDistance(in FName GroupName, uint Token, bool UseBoundsCalculateDistance);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetUpdateCompensateEnable(bool Enabled);

	public static void SetTickIntervalDetailScreenRadiusConfig(ref FGameBudgetAllocatorGroupConfig? Config, EGameBudgetAllocatorGlobalMode GlobalMode, EGameBudgetAllocatorActorMode ActorModel, float TickReductionStartScreenRatio, float TickReductionIntervalScreenRatio)
	{
		__SetTickIntervalDetailScreenRadiusConfig_Internal((Config ?? new FGameBudgetAllocatorGroupConfig()).NativePtr, GlobalMode, ActorModel, TickReductionStartScreenRatio, TickReductionIntervalScreenRatio);
	}

	public static void SetTickIntervalDetailConfig(ref FGameBudgetAllocatorGroupConfig? Config, EGameBudgetAllocatorGlobalMode GlobalMode, EGameBudgetAllocatorActorMode ActorModel, uint MaxTickInterval, uint TickReductionStartSize, uint TickReductionIntervalSize)
	{
		__SetTickIntervalDetailConfig_Internal((Config ?? new FGameBudgetAllocatorGroupConfig()).NativePtr, GlobalMode, ActorModel, MaxTickInterval, TickReductionStartSize, TickReductionIntervalSize);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetPauseFrame(ulong Frame);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetMaximumFrameRate(uint MaxFPS);

	public unsafe static void SetGroupConfig(in FName GroupName, in FGameBudgetAllocatorGroupConfig? GroupConfig)
	{
		fixed (FName* ptr = &GroupName)
		{
			void* ptr2 = ptr;
			__SetGroupConfig_Internal(in GroupName, (GroupConfig ?? new FGameBudgetAllocatorGroupConfig()).NativePtr);
		}
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetGlobalMode(EGameBudgetAllocatorGlobalMode GlobalMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetGlobalCavernMode(EActorCavernMode GlobalMode);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetDisableAssistantCenterActor(bool InValue);

	public static void SetDefaultTickIntervalDetailScreenRadiusConfig(ref FGameBudgetAllocatorGroupConfig? Config, float TickReductionStartScreenRatio, float TickReductionIntervalScreenRatio)
	{
		__SetDefaultTickIntervalDetailScreenRadiusConfig_Internal((Config ?? new FGameBudgetAllocatorGroupConfig()).NativePtr, TickReductionStartScreenRatio, TickReductionIntervalScreenRatio);
	}

	public static void SetDefaultTickIntervalDetailConfig(ref FGameBudgetAllocatorGroupConfig? Config, uint MaxTickInterval, uint TickReductionStartSize, uint TickReductionIntervalSize)
	{
		__SetDefaultTickIntervalDetailConfig_Internal((Config ?? new FGameBudgetAllocatorGroupConfig()).NativePtr, MaxTickInterval, TickReductionStartSize, TickReductionIntervalSize);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetConstantTick(in FName GroupTag, uint Token, bool InConstantTick, bool InReduceWhenInvisible);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetCenterActorLocationOffset(in FVectorDouble Offset);

	public static void SetCenterActor(AActor? Actor)
	{
		__SetCenterActor_Internal(Actor?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetBudgetTime(float Time);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void SetActorCavernMode(in FName GroupName, uint Token, EActorCavernMode NewActorCavernMode);

	public static void RemoveAssistantActor(AActor? AssistantActor)
	{
		__RemoveAssistantActor_Internal(AssistantActor?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RegisterOnceTaskDefaultGroup(in FName GroupID, int Priority, int MaxWaitFrame);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void RegisterOnceTaskCustomGroup(in FName GroupId, int Priority);

	public static int RegisterBucket(int Order, float FirstPhaseBudgetMs, float GuaranteeMs, in FGameBudgetBucketOnceConsumeDelegate? Consume)
	{
		return __RegisterBucket_Internal(Order, FirstPhaseBudgetMs, GuaranteeMs, Consume?.NativePtr ?? 0);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void MarkActorInFighting(in FName GroupName, uint Token, bool IsInFighting);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool IsEnvironmentValid();

	public static void InitializeEnvironment(UWorld? World, bool OnlyCSharpEnvironment)
	{
		__InitializeEnvironment_Internal(World?.NativePtr ?? IntPtr.Zero, OnlyCSharpEnvironment);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern bool GetLastFrameWorkSample(ref float IntervalMs, ref float WorkMs);

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern float GetLastFrameGameThreadConsumeTime();

	public unsafe static string GetGameBudgetDebugString(uint Token)
	{
		return FString.ToStringAndDeleteNativePtr(__GetGameBudgetDebugString_Internal(Token));
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void EnableBucketOnceBackend();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void DestroyEnvironment();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void ClearAssistantActors();

	[MethodImpl(MethodImplOptions.InternalCall)]
	public static extern void AfterTickOutside(float DeltaSeconds);

	public static void AddAssistantActor(AActor? AssistantActor)
	{
		__AddAssistantActor_Internal(AssistantActor?.NativePtr ?? IntPtr.Zero);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdatePerformanceActor_Internal(in FName GroupName, uint Token, nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateActor_Internal(in FName GroupName, uint Token, nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTickIntervalDetailScreenRadiusConfig_Internal(nint Config, EGameBudgetAllocatorGlobalMode GlobalMode, EGameBudgetAllocatorActorMode ActorModel, float TickReductionStartScreenRatio, float TickReductionIntervalScreenRatio);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetTickIntervalDetailConfig_Internal(nint Config, EGameBudgetAllocatorGlobalMode GlobalMode, EGameBudgetAllocatorActorMode ActorModel, uint MaxTickInterval, uint TickReductionStartSize, uint TickReductionIntervalSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetGroupConfig_Internal(in FName GroupName, nint GroupConfig);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDefaultTickIntervalDetailScreenRadiusConfig_Internal(nint Config, float TickReductionStartScreenRatio, float TickReductionIntervalScreenRatio);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetDefaultTickIntervalDetailConfig_Internal(nint Config, uint MaxTickInterval, uint TickReductionStartSize, uint TickReductionIntervalSize);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCenterActor_Internal(nint Actor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RemoveAssistantActor_Internal(nint AssistantActor);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern int __RegisterBucket_Internal(int Order, float FirstPhaseBudgetMs, float GuaranteeMs, nint Consume);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __InitializeEnvironment_Internal(nint World, bool OnlyCSharpEnvironment);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private unsafe static extern FString* __GetGameBudgetDebugString_Internal(uint Token);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AddAssistantActor_Internal(nint AssistantActor);

	static UKuroGameBudgetAllocatorCSharpInterface()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameBudget.KuroGameBudgetAllocatorCSharpInterface");
	}

	protected UKuroGameBudgetAllocatorCSharpInterface(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
