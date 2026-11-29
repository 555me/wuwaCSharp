#define SHARPHEREAL_NATIVE_PTR_ASSERT_ENABLED
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnrealEngine.Interface;
using UnrealEngine.Service;
using UnrealEngine.Utils;

namespace UnrealEngine;

[UnrealObjectPath("/Script/KuroGameBudget.KuroGameBudgetBlueprintActor")]
[UnrealStructLayout(1424, 8, UnrealReflectionPropertyTypeCode.UnrealObject, PropertiesSize = 1424)]
public class AKuroGameBudgetBlueprintActor : AActor, IUnrealUObject, IUnrealObject
{
	[StructLayout(LayoutKind.Explicit, Size = 1)]
	protected ref struct __OnEnvInteractChanged_FunctionParams
	{
		[FieldOffset(0)]
		public bool bEnableEnvInteract;
	}

	[StructLayout(LayoutKind.Explicit, Size = 16)]
	protected ref struct __OnApplyWorldOffset_FunctionParams
	{
		[FieldOffset(0)]
		public FVector InWorldOffset;

		[FieldOffset(12)]
		public bool bWorldShift;
	}

	[StructLayout(LayoutKind.Explicit, Size = 24)]
	protected ref struct __K2_GetGameBudgetLocationProxy_FunctionParams
	{
		[FieldOffset(0)]
		public FVectorDouble __Result;
	}

	[StructLayout(LayoutKind.Explicit, Size = 4)]
	protected ref struct __AfterTick_FunctionParams
	{
		[FieldOffset(0)]
		public float DeltaSeconds;
	}

	public new const string __ObjectPath = "/Script/KuroGameBudget.KuroGameBudgetBlueprintActor";

	private static nint _ClassPtr;

	private static nint _ClassDefaultObjectPtr;

	internal static int __PropertyOffset_TickActorComponents;

	private TSet<UActorComponent>? _TickActorComponents;

	public TSet<UActorComponent> TickActorComponents
	{
		get
		{
			FastCheckIsValid();
			return _TickActorComponents ?? (_TickActorComponents = new TSet<UActorComponent>(NativePtr + __PropertyOffset_TickActorComponents, this));
		}
		set
		{
			TickActorComponents.CopyAssign(value);
		}
	}

	public new static UClassStackOnlyPtr StaticClass()
	{
		return _ClassPtr;
	}

	public AKuroGameBudgetBlueprintActor()
		: this(BuiltinUtils.AllocNativeUObject(StaticClass()))
	{
	}

	public AKuroGameBudgetBlueprintActor(UnrealUObject Outer, string? Name = null, EObjectFlags ObjectFlags = EObjectFlags.RF_NoFlags)
		: this(BuiltinUtils.AllocNativeUObject(StaticClass(), Outer, (Name != null) ? new FName(Name) : default(FName), ObjectFlags))
	{
	}

	public void UpdateSimpleCustomPlayerRangeDistance(float EnterRange, float LeaveRange)
	{
		__UpdateSimpleCustomPlayerRangeDistance_Internal(NativePtr, EnterRange, LeaveRange);
	}

	public void UpdateOverrideBoundsFromSet(TSet<AActor>? InActors)
	{
		__UpdateOverrideBoundsFromSet_Internal(NativePtr, (InActors ?? new TSet<AActor>()).NativeSetPtr);
	}

	public void UpdateOverrideBounds(TArray<AActor>? InActors)
	{
		__UpdateOverrideBounds_Internal(NativePtr, (InActors ?? new TArray<AActor>()).NativePtr);
	}

	public void UpdateCustomPlayerRangeDistance(FName RangeName, float EnterRange, float LeaveRange)
	{
		__UpdateCustomPlayerRangeDistance_Internal(NativePtr, RangeName, EnterRange, LeaveRange);
	}

	public void UnregisterCustomPlayerRangeEvent(FName RangeName)
	{
		__UnregisterCustomPlayerRangeEvent_Internal(NativePtr, RangeName);
	}

	public void SetCustomPlayerRangeEnabled(bool bEnabled)
	{
		__SetCustomPlayerRangeEnabled_Internal(NativePtr, bEnabled);
	}

	public void ResumeGameBudget()
	{
		__ResumeGameBudget_Internal(NativePtr);
	}

	public void RegisterOnceTickWithPaused()
	{
		__RegisterOnceTickWithPaused_Internal(NativePtr);
	}

	public void RegisterCustomPlayerRangeEvent(FName RangeName, FCustomPlayerRangeEnterEvent? OnEnter, FCustomPlayerRangeLeaveEvent? OnLeave)
	{
		__RegisterCustomPlayerRangeEvent_Internal(NativePtr, RangeName, OnEnter?.NativePtr ?? 0, OnLeave?.NativePtr ?? 0);
	}

	public void PauseGameBudget()
	{
		__PauseGameBudget_Internal(NativePtr);
	}

	public void OverrideUseWasRecentlyPassVisibilityTest(bool bUseWasRecentlyPassVisibilityTest)
	{
		__OverrideUseWasRecentlyPassVisibilityTest_Internal(NativePtr, bUseWasRecentlyPassVisibilityTest);
	}

	public void OverrideTickWithPaused(bool bTickWithPaused)
	{
		__OverrideTickWithPaused_Internal(NativePtr, bTickWithPaused);
	}

	public void OverrideLocationProxy(bool bInOverrideLocationProxy)
	{
		__OverrideLocationProxy_Internal(NativePtr, bInOverrideLocationProxy);
	}

	public void OverrideGameBudgetGroupType(EGameBudgetBlueprintGroup InOverrideGroupType)
	{
		__OverrideGameBudgetGroupType_Internal(NativePtr, InOverrideGroupType);
	}

	public virtual void OnVisible()
	{
		__OnVisible_Internal(NativePtr);
	}

	public virtual void OnLogicEnable()
	{
		__OnLogicEnable_Internal(NativePtr);
	}

	public virtual void OnLogicDisable()
	{
		__OnLogicDisable_Internal(NativePtr);
	}

	public virtual void OnInvisible()
	{
		__OnInvisible_Internal(NativePtr);
	}

	public virtual void OnEnvInteractChanged(bool bEnableEnvInteract)
	{
		__OnEnvInteractChanged_Internal(NativePtr, bEnableEnvInteract);
	}

	public virtual void OnCustomPlayerRangeLeave()
	{
		__OnCustomPlayerRangeLeave_Internal(NativePtr);
	}

	public virtual void OnCustomPlayerRangeEnter()
	{
		__OnCustomPlayerRangeEnter_Internal(NativePtr);
	}

	public virtual void OnApplyWorldOffset(in FVector InWorldOffset, bool bWorldShift)
	{
		__OnApplyWorldOffset_Internal(NativePtr, in InWorldOffset, bWorldShift);
	}

	public void MarkSpecialBlueprintActor()
	{
		__MarkSpecialBlueprintActor_Internal(NativePtr);
	}

	public void ManualUnregisterTick()
	{
		__ManualUnregisterTick_Internal(NativePtr);
	}

	public void ManualRegisterTick()
	{
		__ManualRegisterTick_Internal(NativePtr);
	}

	public virtual FVectorDouble K2_GetGameBudgetLocationProxy()
	{
		return __K2_GetGameBudgetLocationProxy_Internal(NativePtr);
	}

	protected virtual FVectorDouble K2_GetGameBudgetLocationProxy_Implementation()
	{
		return __K2_GetGameBudgetLocationProxy_Implementation_Internal(NativePtr);
	}

	public virtual void AfterTick(float DeltaSeconds)
	{
		__AfterTick_Internal(NativePtr, DeltaSeconds);
	}

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateSimpleCustomPlayerRangeDistance_Internal(nint @this, float EnterRange, float LeaveRange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateOverrideBoundsFromSet_Internal(nint @this, nint InActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateOverrideBounds_Internal(nint @this, nint InActors);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UpdateCustomPlayerRangeDistance_Internal(nint @this, FName RangeName, float EnterRange, float LeaveRange);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __UnregisterCustomPlayerRangeEvent_Internal(nint @this, FName RangeName);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __SetCustomPlayerRangeEnabled_Internal(nint @this, bool bEnabled);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ResumeGameBudget_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterOnceTickWithPaused_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __RegisterCustomPlayerRangeEvent_Internal(nint @this, FName RangeName, nint OnEnter, nint OnLeave);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __PauseGameBudget_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OverrideUseWasRecentlyPassVisibilityTest_Internal(nint @this, bool bUseWasRecentlyPassVisibilityTest);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OverrideTickWithPaused_Internal(nint @this, bool bTickWithPaused);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OverrideLocationProxy_Internal(nint @this, bool bInOverrideLocationProxy);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OverrideGameBudgetGroupType_Internal(nint @this, EGameBudgetBlueprintGroup InOverrideGroupType);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnVisible_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnLogicEnable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnLogicDisable_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnInvisible_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnEnvInteractChanged_Internal(nint @this, bool bEnableEnvInteract);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnCustomPlayerRangeLeave_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnCustomPlayerRangeEnter_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __OnApplyWorldOffset_Internal(nint @this, in FVector InWorldOffset, bool bWorldShift);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __MarkSpecialBlueprintActor_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ManualUnregisterTick_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __ManualRegisterTick_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __K2_GetGameBudgetLocationProxy_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern FVectorDouble __K2_GetGameBudgetLocationProxy_Implementation_Internal(nint @this);

	[MethodImpl(MethodImplOptions.InternalCall)]
	private static extern void __AfterTick_Internal(nint @this, float DeltaSeconds);

	static AKuroGameBudgetBlueprintActor()
	{
		UObjectGlobals.StaticLoadClass(null, "/Script/KuroGameBudget.KuroGameBudgetBlueprintActor");
	}

	protected AKuroGameBudgetBlueprintActor(nint NativeObjectPtr)
		: base(NativeObjectPtr)
	{
	}
}
