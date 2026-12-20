using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Common;
using CSharpScript.Core.GameBudgetAllocator;
using CSharpScript.Core.Net;
using CSharpScript.Typing;
using UnrealEngine;
using UnrealEngine.Service;

[ConsoleVariableBool(/*Could not decode attribute arguments.*/)]
public class GameBudgetInterfaceController : Singleton
{
	public static Action<Action<bool>> SubscribeBattleStateChangedHook;

	public static Action<Action<bool>> UnsubscribeBattleStateChangedHook;

	public static Func<Entity, Nullable> CenterRoleOffsetHook;

	[StaticVariableRuleIgnore]
	public static readonly bool IsOpen;

	private readonly Dictionary<IGameBudgetManagedObject, uint> ObjectTokenDic = new Dictionary<IGameBudgetManagedObject, uint>();

	private readonly Dictionary<FName, IGameBudgetOnceTaskGroup> OnceTaskGroupDic = new Dictionary<FName, IGameBudgetOnceTaskGroup>();

	private static bool? OnceBucketsStartupChoice;

	private readonly HashSet<BucketOnceConsumerBase> OnceBucketConsumers = new HashSet<BucketOnceConsumerBase>();

	private FrameLoadGate? OnceLoadGate;

	private ulong? LoadingExitFrame;

	private JitBucketOnceProvider? JitBucket;

	private NetBucketOnceProvider? NetBucket;

	private SharedOnceTaskGroup? NetOnceTasks;

	public readonly FName TsGlobalFifoTaskGroupName = new FName("TsGlobalFifoTaskGroup");

	public readonly ESignificanceGroup TsGlobalFifoTaskSignificanceGroup = (ESignificanceGroup)2;

	private AActor? CenterRoleInternal;

	private float? CacheUpdateMinUpdateFifoBudgetTime;

	public bool IsInPlot;

	public bool IsInFight;

	private bool IsPerformanceLimitMode;

	private EGameBudgetAllocatorGlobalMode CurrentGlobalModeInternal;

	private IGameBudgetTimeEstimation GameBudgetTimeEstimation = new GameBudgetTimeEstimationFramesOffset();

	private Vector? CenterOffsetInternal;

	private GameBudgetModeBase CurrentModel;

	public AActor? SequenceCamera;

	private GameBudgetModeBase NoneMode;

	private static GameBudgetInterfaceController? _instance;

	public bool UseOnceBuckets { get; private set; }

	public bool IsOnceLoading { get; private set; }

	public int OnceTargetFps { get; private set; } = 60;

	public bool AllowOptionalOnceWork => OnceLoadGate?.AllowOptionalWork ?? true;

	private bool AllowHighLoadForAllOnceBuckets
	{
		get
		{
			foreach (BucketOnceConsumerBase onceBucketConsumer in OnceBucketConsumers)
			{
				if (!onceBucketConsumer.AllowHighLoad)
				{
					return false;
				}
			}
			return true;
		}
	}

	public AActor? CenterRole => CenterRoleInternal;

	public EGameBudgetAllocatorGlobalMode CurrentGlobalMode
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return CurrentGlobalModeInternal;
		}
	}

	public float? MinUpdateFifoBudgetTime => CacheUpdateMinUpdateFifoBudgetTime;

	public EGameBudgetMode BudgetMode => CurrentModel.Mode;

	public static GameBudgetInterfaceController Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new GameBudgetInterfaceController();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	protected override bool OnInit()
	{
		SubscribeBattleStateChangedHook?.Invoke(BattleStateChanged);
		NoneMode = new GameBudgetModeBase("EGameBudgetMode.None", EGameBudgetMode.None);
		CurrentModel = NoneMode;
		EnterGameBudgetMode(CurrentModel);
		return ((Singleton)this).OnInit();
	}

	private void EnterGameBudgetMode(GameBudgetModeBase model)
	{
		if (PerfSight.Instance.IsEnable)
		{
			FKuroPerfSightHelper.BeginExtTag(model.GameBudgetModeName);
		}
		model.OnEnterMode();
	}

	private void ExitGameBudgetMode(GameBudgetModeBase model)
	{
		if (PerfSight.Instance.IsEnable)
		{
			FKuroPerfSightHelper.EndExtTag(model.GameBudgetModeName);
		}
		model.OnExitMode();
	}

	protected override bool OnClear()
	{
		ClearOnceBuckets();
		UnsubscribeBattleStateChangedHook?.Invoke(BattleStateChanged);
		SequenceCamera = null;
		ExitGameBudgetMode(CurrentModel);
		return ((Singleton)this).OnClear();
	}

	public void InitializeEnvironment(UWorld world)
	{
		UseOnceBuckets = InitializeOnceStartupChoice();
		UKuroGameBudgetAllocatorCSharpInterface.InitializeEnvironment(world, true);
		UKuroGameBudgetAllocatorCSharpInterface.SetUpdateCompensateEnable(false);
		if (CacheUpdateMinUpdateFifoBudgetTime.HasValue)
		{
			UKuroGameBudgetAllocatorCSharpInterface.UpdateMinUpdateFIFOBudgetTime(CacheUpdateMinUpdateFifoBudgetTime.Value);
		}
		GameBudgetTimeEstimation.Initialize();
		if (UseOnceBuckets)
		{
			InitializeOnceBuckets();
		}
		else
		{
			Log.Instance.Info((ELogModule)23, (ELogAuthor)37, "[OnceBuckets] 启动 Legacy Once", default(ReadOnlySpan<(string, object)>));
		}
	}

	public static bool IsEnvironmentValid()
	{
		return UKuroGameBudgetAllocatorCSharpInterface.IsEnvironmentValid();
	}

	public void SetMaximumFrameRate(int fps)
	{
		UKuroGameBudgetAllocatorCSharpInterface.SetMaximumFrameRate((fps > 0) ? ((uint)fps) : 0u);
		OnceTargetFps = ((fps > 0) ? fps : 60);
		GameBudgetTimeEstimation.SetMaximumFrameRate(fps);
	}

	public static void UpdateMinUpdateFifoBudgetTime(float time)
	{
		Instance.CacheUpdateMinUpdateFifoBudgetTime = time;
		if (IsEnvironmentValid())
		{
			UKuroGameBudgetAllocatorCSharpInterface.UpdateMinUpdateFIFOBudgetTime(time);
		}
	}

	public static void UpdateBudgetTime(float delta)
	{
		Instance.GameBudgetTimeEstimation.UpdateBudgetTime(delta);
	}

	public uint RegisterTick(FName groupTag, ESignificanceGroup significanceGroup, IGameBudgetManagedObject obj, AActor? actor, bool afterTick = true, bool onEnabledChange = true, bool wasRecentlyRenderedOnScreenChange = true, bool locationProxyFunction = true)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (ObjectTokenDic.TryGetValue(obj, out var value))
		{
			Log.Instance.Warn((ELogModule)23, (ELogAuthor)25, "Object has already added!", default(ReadOnlySpan<(string, object)>));
			return value;
		}
		GCHandle gCHandle = obj.GetGCHandle();
		if (!gCHandle.IsAllocated)
		{
			return 0u;
		}
		nint actorPtr = IntPtr.Zero;
		if (actor != null)
		{
			actorPtr = ((UnrealObject)actor).NativePtr;
		}
		uint num = FKuroGameBudgetAllocatorCSharpInterface.RegisterFunction(GCHandle.ToIntPtr(gCHandle), in groupTag, significanceGroup, actorPtr, afterTick && obj.HasScheduledAfterTick, onEnabledChange && obj.HasOnEnabledChange, wasRecentlyRenderedOnScreenChange && obj.HasOnWasRecentlyRenderedOnScreenChange, locationProxyFunction && obj.HasLocationProxyFunction);
		ObjectTokenDic[obj] = num;
		return num;
	}

	public void UnregisterTick(IGameBudgetManagedObject obj)
	{
		if (ObjectTokenDic.TryGetValue(obj, out var value))
		{
			ObjectTokenDic.Remove(obj);
			UKuroGameBudgetAllocatorCSharpInterface.UnregisterFunction(value);
		}
		else
		{
			Log.Instance.Warn((ELogModule)23, (ELogAuthor)25, "Not found error!", default(ReadOnlySpan<(string, object)>));
		}
	}

	public void UpdateRegisterActor(FName groupName, uint token, AActor actor)
	{
		UKuroGameBudgetAllocatorCSharpInterface.UpdateActor(ref groupName, token, actor);
	}

	public void RegisterOnceTaskDefaultGroup(FName groupId, int priority, int maxWaitFrame)
	{
		UKuroGameBudgetAllocatorCSharpInterface.RegisterOnceTaskDefaultGroup(ref groupId, priority, maxWaitFrame);
	}

	public void RegisterOnceTaskCustomGroup(IGameBudgetOnceTaskGroup groupObject)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		OnceTaskGroupDic.Add(groupObject.GroupId, groupObject);
		FName groupId = groupObject.GroupId;
		UKuroGameBudgetAllocatorCSharpInterface.RegisterOnceTaskCustomGroup(ref groupId, groupObject.Priority);
	}

	public IGameBudgetOnceTaskGroup? GetOnceTaskGroupById(FName GroupId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (OnceTaskGroupDic.TryGetValue(GroupId, out IGameBudgetOnceTaskGroup value))
		{
			return value;
		}
		return null;
	}

	public Vector? GetCenterOffset()
	{
		return CenterOffsetInternal;
	}

	public void SetUseBoundsCalculateDistance(FName groupName, uint token, bool useBoundsCalculateDistance)
	{
		UKuroGameBudgetAllocatorCSharpInterface.SetUseBoundsCalculateDistance(ref groupName, token, useBoundsCalculateDistance);
	}

	public void SetUsePerformanceActorCalculateBounds(FName groupName, uint token, bool usePerformanceActorCalculateBounds)
	{
		UKuroGameBudgetAllocatorCSharpInterface.SetUsePerformanceActorCalculateBounds(ref groupName, token, usePerformanceActorCalculateBounds);
	}

	public void SetConstantTick(FName groupName, uint token, bool value, string reason, bool reduceWhenInvisible = true)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("GroupName", groupName);
		buffer[1] = ("Token", token);
		buffer[2] = ("Value", value);
		buffer[3] = ("Reason", reason);
		buffer[4] = ("ReduceWhenInvisible", reduceWhenInvisible);
		instance.Info((ELogModule)23, (ELogAuthor)37, "[GameBudget]设置对象恒定高频Tick", buffer);
		UKuroGameBudgetAllocatorCSharpInterface.SetConstantTick(ref groupName, token, value, reduceWhenInvisible);
	}

	public void SetPerformanceLimitMode(bool isPerformanceLimitMode)
	{
		IsPerformanceLimitMode = isPerformanceLimitMode;
		RefreshGlobalMode();
	}

	public void SetPlotMode(bool isInPlot)
	{
		IsInPlot = isInPlot;
		RefreshGlobalMode();
	}

	public void TryUpdateCenterRoleOffset(Entity entity)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = CenterRoleOffsetHook?.Invoke(entity);
		if (val.HasValue)
		{
			SetCenterActorLocationOffset(val.Value);
		}
	}

	private void BattleStateChanged(bool isInFight)
	{
		IsInFight = isInFight;
		if (IsInFight && IsInPlot)
		{
			IsInPlot = false;
			Log.Instance.Error((ELogModule)23, (ELogAuthor)37, "[GameBudget]进入战斗时时间预算管理仍然处于剧情模式", default(ReadOnlySpan<(string, object)>));
		}
		RefreshGlobalMode();
	}

	private void RefreshGlobalMode()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		UKuroGameBudgetAllocatorCSharpInterface.SetGlobalMode(CurrentGlobalModeInternal = (EGameBudgetAllocatorGlobalMode)(IsInPlot ? 2 : ((IsInFight && !IsPerformanceLimitMode) ? 1 : 0)));
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("IsInPlot", IsInPlot);
		buffer[1] = ("IsInFight", IsInFight);
		buffer[2] = ("IsPerformanceLimitMode", IsPerformanceLimitMode);
		instance.Info((ELogModule)23, (ELogAuthor)37, "[GameBudget]RefreshGlobalMode", buffer);
	}

	private void SetModel(GameBudgetModeBase model)
	{
		if (CurrentModel != model)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("NewModel", model);
			buffer[1] = ("OldModel", CurrentModel);
			instance.Info((ELogModule)23, (ELogAuthor)37, "[GameBudget]时间预算管理模式更改", buffer);
			ExitGameBudgetMode(CurrentModel);
			CurrentModel = model;
			EnterGameBudgetMode(model);
		}
	}

	public void OnBudgetModelChange(GameBudgetModeBase newModel)
	{
		SetModel(newModel);
	}

	public void OnChangeCenterRole(AActor? centerActor, Nullable offset)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (centerActor != null)
		{
			SetCenterRole(centerActor);
		}
		if (offset.HasValue)
		{
			SetCenterActorLocationOffset(offset.Value);
		}
	}

	public void SetCenterActorLocationOffset(FVectorDouble offset)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		CenterOffsetInternal = Vector.Create((IVector?)(object)offset);
		UKuroGameBudgetAllocatorCSharpInterface.SetCenterActorLocationOffset(ref offset);
	}

	public void SetCenterRole(AActor? roleActor)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		if (roleActor != null && CenterRoleInternal != roleActor)
		{
			UKuroGameBudgetAllocatorCSharpInterface.SetCenterActor(roleActor);
			CenterRoleInternal = roleActor;
			SetCenterActorLocationOffset(Vector.ZeroVectorDouble);
		}
	}

	public static bool InitializeOnceStartupChoice()
	{
		bool valueOrDefault = OnceBucketsStartupChoice == true;
		if (!OnceBucketsStartupChoice.HasValue)
		{
			valueOrDefault = Get_cs_GameBudget_UseOnceBuckets();
			OnceBucketsStartupChoice = valueOrDefault;
		}
		return OnceBucketsStartupChoice.Value;
	}

	private void InitializeOnceBuckets()
	{
		UKuroGameBudgetAllocatorCSharpInterface.EnableBucketOnceBackend();
		OnceLoadGate = new FrameLoadGate();
		ApplyOnceLoadMode(LoadModeManager.Instance.GetLoadMode());
		LoadModeManager.Instance.LoadModeApplied += ApplyOnceLoadMode;
		if (JitProfile.IsWaitingExternalPump)
		{
			JitBucket = new JitBucketOnceProvider(this);
		}
		Log.Instance.Info((ELogModule)23, (ELogAuthor)37, "[OnceBuckets] 启动三桶 Once", default(ReadOnlySpan<(string, object)>));
	}

	private void ApplyOnceLoadMode(ELoadMode mode)
	{
		bool flag = mode == ELoadMode.Loading;
		if (IsOnceLoading && !flag)
		{
			OnceLoadGate?.Reset();
			LoadingExitFrame = (ulong)UKismetSystemLibrary.GetFrameCount();
		}
		IsOnceLoading = flag;
		JitBucket?.UpdateLoading(flag);
	}

	internal void UpdateOnceBucketPolicy()
	{
		if (!UseOnceBuckets)
		{
			return;
		}
		float intervalMs = 0f;
		float workMs = 0f;
		bool lastFrameWorkSample = UKuroGameBudgetAllocatorCSharpInterface.GetLastFrameWorkSample(ref intervalMs, ref workMs);
		bool flag = IsOnceLoading;
		if (!flag)
		{
			ulong? loadingExitFrame = LoadingExitFrame;
			if (loadingExitFrame.HasValue)
			{
				ulong valueOrDefault = loadingExitFrame.GetValueOrDefault();
				flag = (ulong)UKismetSystemLibrary.GetFrameCount() <= valueOrDefault + 1;
				if (!flag)
				{
					LoadingExitFrame = null;
				}
			}
		}
		OnceLoadGate.Update(flag, OnceTargetFps, lastFrameWorkSample, intervalMs, workMs, AllowHighLoadForAllOnceBuckets);
		NetBucket?.PrepareFrame(lastFrameWorkSample, intervalMs, workMs);
	}

	internal bool UpdateOptionalOnceAllowance()
	{
		if (IsOnceLoading || AllowOptionalOnceWork)
		{
			return true;
		}
		OnceLoadGate?.ApplyBucketAllowance(AllowHighLoadForAllOnceBuckets);
		return AllowOptionalOnceWork;
	}

	internal void RegisterOnceBucketConsumer(BucketOnceConsumerBase consumer)
	{
		OnceBucketConsumers.Add(consumer);
	}

	internal void UnregisterOnceBucketConsumer(BucketOnceConsumerBase consumer)
	{
		OnceBucketConsumers.Remove(consumer);
	}

	internal void RegisterNetOnceTasks(Net net)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		UnregisterNetOnceTasks();
		SharedOnceTaskGroup sharedOnceTaskGroup = (NetOnceTasks = new SharedOnceTaskGroup(() => net.RunnableOnceCallbackCount, net.ConsumeCacheQueue, 3, 2));
		if (UseOnceBuckets)
		{
			NetBucket = new NetBucketOnceProvider(this, sharedOnceTaskGroup);
		}
		else
		{
			RegisterOnceTaskCustomGroup(new NetGameBudgetOnceTaskGroup(new FName("NetOnceTaskGroup"), 100, sharedOnceTaskGroup.IsEmpty, sharedOnceTaskGroup.Consume));
		}
	}

	internal void UnregisterNetOnceTasks()
	{
		NetBucket?.Dispose();
		NetBucket = null;
		NetOnceTasks?.SetSecondarySource(null, null);
		NetOnceTasks = null;
	}

	public void UpdateOnceModeInputs(bool highSpeedActive)
	{
		NetBucket?.UpdateHighSpeed(highSpeedActive);
	}

	public void StopOnceEntityPolicy()
	{
		NetBucket?.StopEntityPolicy();
		NetOnceTasks?.SetSecondarySource(null, null);
	}

	private void ClearOnceBuckets()
	{
		if (UseOnceBuckets)
		{
			LoadModeManager.Instance.LoadModeApplied -= ApplyOnceLoadMode;
			JitBucket?.Dispose();
			JitBucket = null;
		}
		UnregisterNetOnceTasks();
		OnceBucketConsumers.Clear();
		OnceLoadGate = null;
		LoadingExitFrame = null;
		UseOnceBuckets = false;
		IsOnceLoading = false;
		OnceTargetFps = 60;
	}

	public void StartOnceEntityPolicy(Func<NetOnceBudgetClass> query, Func<int> getSecondaryPendingCount, Action consumeSecondary)
	{
		if (NetOnceTasks == null)
		{
			Log.Instance.Error((ELogModule)23, (ELogAuthor)37, "[OnceBuckets] Net Once 任务组尚未注册", default(ReadOnlySpan<(string, object)>));
			return;
		}
		NetOnceTasks.SetSecondarySource(getSecondaryPendingCount, consumeSecondary);
		NetBucket?.StartEntityPolicy(query);
	}

	public static void CreateStaticDefaultValue()
	{
		OnCreateStaticDefaultValue();
	}

	public static void ResetStaticDefaultValue()
	{
		GameBudgetInterfaceController? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
		OnResetStaticDefaultValue();
	}

	private static void OnCreateStaticDefaultValue()
	{
	}

	private static void OnResetStaticDefaultValue()
	{
		SubscribeBattleStateChangedHook = null;
		UnsubscribeBattleStateChangedHook = null;
		CenterRoleOffsetHook = null;
		OnceBucketsStartupChoice = null;
	}

	static GameBudgetInterfaceController()
	{
		IsOpen = true;
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static bool Get_cs_GameBudget_UseOnceBuckets()
	{
		return IConsoleManager.GetConsoleBoolVariable("cs.GameBudget.UseOnceBuckets");
	}

	public static bool Set_cs_GameBudget_UseOnceBuckets(bool Value, EConsoleVariableFlags Flags = (EConsoleVariableFlags)134217728u)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return IConsoleManager.SetConsoleVariable("cs.GameBudget.UseOnceBuckets", Value, Flags);
	}

	public GameBudgetInterfaceController()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
	}
}
