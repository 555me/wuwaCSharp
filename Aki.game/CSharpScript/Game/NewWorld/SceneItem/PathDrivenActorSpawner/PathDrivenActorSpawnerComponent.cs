using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.ElementalCasket;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Interface;
using CSharpScript.Game.World.Controller;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public class PathDrivenActorSpawnerComponent : EntityComponent, IDynamicDetectableActorSource
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CPrepareTracksAsync_003Ed__36 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public PathDrivenActorSpawnerComponent _003C_003E4__this;

		public int? ownerPbDataId;

		public IReadOnlyList<int> splineEntityIds;

		public bool allowClosedLoopTrack;

		public bool isFollowSplineDir;

		private Awaiter<PathDrivenTrackRuntimeSet?> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0084: Unknown result type (might be due to invalid IL or missing references)
			//IL_0089: Unknown result type (might be due to invalid IL or missing references)
			//IL_0091: Unknown result type (might be due to invalid IL or missing references)
			//IL_0046: Unknown result type (might be due to invalid IL or missing references)
			//IL_004b: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0069: Unknown result type (might be due to invalid IL or missing references)
			//IL_006b: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PathDrivenActorSpawnerComponent pathDrivenActorSpawnerComponent = _003C_003E4__this;
			try
			{
				PathDrivenTrackRuntimeSet pathDrivenTrackRuntimeSet;
				if (num != 0)
				{
					pathDrivenTrackRuntimeSet = null;
				}
				try
				{
					Awaiter<PathDrivenTrackRuntimeSet> val;
					if (num != 0)
					{
						val = pathDrivenActorSpawnerComponent.TrackRuntimeBuilder.BuildTrackSetAsync(((ObjectBase)((EntityComponent)pathDrivenActorSpawnerComponent).Entity).Id, ownerPbDataId, splineEntityIds, allowClosedLoopTrack, isFollowSplineDir, pathDrivenActorSpawnerComponent.IsChainMode).GetAwaiter();
						if (!val.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<PathDrivenTrackRuntimeSet>, _003CPrepareTracksAsync_003Ed__36>(ref val, ref this);
							return;
						}
					}
					else
					{
						val = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					pathDrivenTrackRuntimeSet = val.GetResult();
				}
				catch
				{
					Log.Instance.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorSpawnerComponent] 构建轨道时异常", new ReadOnlySpan<(string, object)>(("PbDataId", (object)ownerPbDataId)));
					if (pathDrivenActorSpawnerComponent.State == EPathDrivenActorSpawnerState.PreparingTracks)
					{
						pathDrivenActorSpawnerComponent.DesiredRunning = false;
						pathDrivenActorSpawnerComponent.EnterState(EPathDrivenActorSpawnerState.Idle);
					}
					goto end_IL_000e;
				}
				if (pathDrivenTrackRuntimeSet == null)
				{
					if (pathDrivenActorSpawnerComponent.State == EPathDrivenActorSpawnerState.PreparingTracks)
					{
						pathDrivenActorSpawnerComponent.DesiredRunning = false;
						pathDrivenActorSpawnerComponent.EnterState(EPathDrivenActorSpawnerState.Idle);
					}
				}
				else
				{
					if (pathDrivenActorSpawnerComponent.State != EPathDrivenActorSpawnerState.PreparingTracks)
					{
						goto IL_0159;
					}
					Entity entity = ((EntityComponent)pathDrivenActorSpawnerComponent).Entity;
					if (entity == null || !((ObjectBase)entity).Valid || !pathDrivenActorSpawnerComponent.DesiredRunning)
					{
						goto IL_0159;
					}
					SceneItemStateComponent? stateComp = pathDrivenActorSpawnerComponent.StateComp;
					if (stateComp == null || !stateComp.IsInState(SceneItemStateComponent.ESceneItemState.Active))
					{
						goto IL_0159;
					}
					pathDrivenActorSpawnerComponent.TrackRuntimeSet = pathDrivenTrackRuntimeSet;
					pathDrivenActorSpawnerComponent.TryStartRunning();
				}
				goto end_IL_000e;
				IL_0159:
				pathDrivenTrackRuntimeSet.Release();
				if (pathDrivenActorSpawnerComponent.State == EPathDrivenActorSpawnerState.PreparingTracks)
				{
					pathDrivenActorSpawnerComponent.EnterState(EPathDrivenActorSpawnerState.Idle);
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private SceneItemStateComponent? StateComp;

	private PathDrivenActorSpawnerComponent? Config;

	private IIntervalSplineSpawn? SpawnRule;

	private string? ActorClassPath;

	private UClass? ActorClass;

	private bool IsWaterBoxTransportClass;

	private bool IsExplosiveBarrelClass;

	private bool IsChainMode;

	private int ActorClassLoadHandle = -1;

	private int ActorClassLoadToken;

	private bool DesiredRunning;

	private EPathDrivenActorSpawnerState State;

	private bool IsOwnerConstantTickEnabled;

	private bool IsPreMoveTickRegistered;

	private PathDrivenTrackRuntimeSet? TrackRuntimeSet;

	private readonly PathDrivenTrackRuntimeBuilder TrackRuntimeBuilder = new PathDrivenTrackRuntimeBuilder();

	private PathDrivenActorRuntimeController? RuntimeController;

	private HitInformation? LastEntityHitData;

	public override Type[] Dependencies => new Type[2]
	{
		typeof(CreatureDataComponent),
		typeof(SceneItemStateComponent)
	};

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedEnableInternal => true;

	public override bool NeedDisableInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		object param = args.GetP1<CreateEntityData>().GetParam<PathDrivenActorSpawnerComponent>();
		Config = (PathDrivenActorSpawnerComponent?)((param is PathDrivenActorSpawnerComponent) ? param : null);
		PathDrivenActorSpawnerComponent? config = Config;
		SpawnRule = ((config != null) ? config.SpawnRule : null);
		if (Config != null)
		{
			return SpawnRule != null;
		}
		return false;
	}

	protected override bool OnStart()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Invalid comparison between Unknown and I4
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		StateComp = ((EntityComponent)this).Entity.GetComponent<SceneItemStateComponent>();
		IIntervalSplineSpawn? spawnRule = SpawnRule;
		if (spawnRule == null || (int)((IPathDrivenActorSpawnBase)spawnRule).Type > 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", GetOwnerPbDataId());
			ref(string, object) reference = ref buffer[1];
			IIntervalSplineSpawn? spawnRule2 = SpawnRule;
			reference = ("SpawnType", (spawnRule2 != null) ? new Nullable(((IPathDrivenActorSpawnBase)spawnRule2).Type) : ((Nullable)null));
			instance.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorSpawnerComponent] 不支持的生成规则类型", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		IPathDrivenActorSplineMove moveMode = SpawnRule.MoveMode;
		if ((int)((IPathDrivenActorMoveBase)SpawnRule.MoveMode).Type != 0 || moveMode == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("PbDataId", GetOwnerPbDataId());
			buffer2[1] = ("MoveType", ((IPathDrivenActorMoveBase)SpawnRule.MoveMode).Type);
			instance2.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorSpawnerComponent] 当前仅支持样条运动模式", (ReadOnlySpan<(string, object)>)buffer2);
			return false;
		}
		IsChainMode = moveMode.IsChainedSpline == true;
		if (IsChainMode && moveMode.IsLoop == true)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("PbDataId", GetOwnerPbDataId());
			buffer3[1] = ("TrackCount", moveMode.SplineEntityIds.Count);
			instance3.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorSpawnerComponent] 链式轨道暂不支持闭环循环", (ReadOnlySpan<(string, object)>)buffer3);
			return false;
		}
		ActorClassPath = NormalizeActorClassPath(SpawnRule.ActorBlueprintPath);
		return !string.IsNullOrEmpty(ActorClassPath);
	}

	protected override void OnActivate()
	{
		EventSystem.Instance.AddWithTargetUseHoldKey<int, bool>(this, ((EntityComponent)this).Entity, EEventName.OnSceneItemStateChange, OnStateChange);
		TrySubscribeHitUnfreeze();
		SceneItemStateComponent? stateComp = StateComp;
		if (stateComp == null || !stateComp.IsInState(SceneItemStateComponent.ESceneItemState.Born))
		{
			OnStateChange();
		}
	}

	protected override void OnEnable()
	{
		TryRegisterPreMoveTick();
	}

	private void TrySubscribeHitUnfreeze()
	{
		bool flag = ((EntityComponent)this).Entity.GetComponent<SceneItemElementalDetectableComponent>() != null;
		if (HasStagnationHandleConfig() || flag)
		{
			EventSystem.Instance.AddWithTargetUseHoldKey<HitInformation>(this, ((EntityComponent)this).Entity, EEventName.OnSceneItemEntityHitAlways, OnEntityHitAlways);
			EventSystem.Instance.AddWithTargetUseHoldKey<BulletHitActorData>(this, ((EntityComponent)this).Entity, EEventName.OnSceneItemEntityHitByHitActorData, OnEntityHitByHitActorData);
			if (HasStagnationHandleConfig() && ((EntityComponent)this).Entity.GetComponent<SceneItemHitComponent>() == null)
			{
				Log.Instance.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorSpawnerComponent] 配置了凝滞初始处理但实体未配置HitComponent，击打解冻不会生效", new ReadOnlySpan<(string, object)>(("PbDataId", (object)GetOwnerPbDataId())));
			}
		}
	}

	protected override void OnTick(float delta)
	{
		if (State == EPathDrivenActorSpawnerState.Running)
		{
			float num = Math.Max(delta, 0f) * 0.001f;
			if (!(num <= 0f))
			{
				RuntimeController?.Tick(num);
			}
		}
	}

	protected override void OnDisable(string reason)
	{
		TryUnregisterPreMoveTick();
	}

	protected override bool OnEnd()
	{
		EventSystem.Instance.RemoveAllTargetUseKey(this);
		TryUnregisterPreMoveTick();
		StopAndClear("[PathDrivenActorSpawnerComponent] OnEnd");
		CancelActorClassLoad();
		return true;
	}

	protected override bool OnClear()
	{
		TryUnregisterPreMoveTick();
		StopAndClear("[PathDrivenActorSpawnerComponent] OnClear");
		CancelActorClassLoad();
		Config = null;
		SpawnRule = null;
		ActorClassPath = null;
		ActorClass = null;
		IsWaterBoxTransportClass = false;
		IsExplosiveBarrelClass = false;
		IsChainMode = false;
		StateComp = null;
		LastEntityHitData = null;
		return true;
	}

	private void OnPreMoveTick(float delta)
	{
		if (State == EPathDrivenActorSpawnerState.Running)
		{
			float num = Math.Max(delta, 0f) * 0.001f;
			if (!(num <= 0f))
			{
				RuntimeController?.TickMoveComponents(num);
			}
		}
	}

	private void OnStateChange(int _1 = 0, bool _2 = false)
	{
		SceneItemStateComponent? stateComp = StateComp;
		if (stateComp != null && stateComp.IsInState(SceneItemStateComponent.ESceneItemState.Active))
		{
			RequestStart();
		}
		else
		{
			RequestStop("[PathDrivenActorSpawnerComponent] StateInactive");
		}
	}

	private void OnEntityHitAlways(HitInformation hitData)
	{
		LastEntityHitData = hitData;
	}

	private void OnEntityHitByHitActorData(BulletHitActorData hitActorData)
	{
		HitInformation lastEntityHitData = LastEntityHitData;
		LastEntityHitData = null;
		AActor actor = hitActorData.Actor;
		if (lastEntityHitData == null || actor == null || !((UnrealObject)actor).IsValid())
		{
			return;
		}
		int? num = Global.BaseCharacter?.GetEntityIdNoBlueprint();
		if (num.HasValue)
		{
			Entity attacker = lastEntityHitData.Attacker;
			if (!((attacker != null) ? (((ObjectBase)attacker).Id != num) : num.HasValue))
			{
				RuntimeController?.UnmarkActorStagnated(actor, 3);
			}
		}
	}

	private void RequestStart()
	{
		DesiredRunning = true;
		if (State == EPathDrivenActorSpawnerState.Running)
		{
			TryEnableOwnerConstantTick();
		}
		else
		{
			TryStartRunning();
		}
	}

	private void TryStartRunning()
	{
		if (!DesiredRunning)
		{
			return;
		}
		SceneItemStateComponent? stateComp = StateComp;
		if (stateComp == null || !stateComp.IsInState(SceneItemStateComponent.ESceneItemState.Active))
		{
			return;
		}
		UClass? actorClass = ActorClass;
		if (actorClass == null || !((UnrealObject)actorClass).IsValid())
		{
			EnterState(EPathDrivenActorSpawnerState.LoadingActorClass);
			TryLoadActorClassAsync();
			return;
		}
		if (TrackRuntimeSet == null || TrackRuntimeSet.TrackList.Count <= 0)
		{
			StartPrepareTracks();
			return;
		}
		TryCreateRuntimeController();
		if (RuntimeController == null)
		{
			DesiredRunning = false;
			EnterState(EPathDrivenActorSpawnerState.Idle);
		}
		else
		{
			EnterState(EPathDrivenActorSpawnerState.Running);
			RuntimeController.SpawnBatch();
		}
	}

	private void StartPrepareTracks()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (State != EPathDrivenActorSpawnerState.PreparingTracks && SpawnRule != null)
		{
			IPathDrivenActorSplineMove moveMode = SpawnRule.MoveMode;
			if (moveMode != null)
			{
				ReleaseTrackSet();
				EnterState(EPathDrivenActorSpawnerState.PreparingTracks);
				int? ownerPbDataId = GetOwnerPbDataId();
				IReadOnlyList<int> splineEntityIds = moveMode.SplineEntityIds;
				bool valueOrDefault = moveMode.IsLoop == true;
				bool isFollowSplineDir = moveMode.IsFollowSplineDir ?? true;
				PrepareTracksAsync(ownerPbDataId, splineEntityIds, valueOrDefault, isFollowSplineDir);
			}
		}
	}

	[AsyncStateMachine(typeof(_003CPrepareTracksAsync_003Ed__36))]
	private UniTask PrepareTracksAsync(int? ownerPbDataId, IReadOnlyList<int> splineEntityIds, bool allowClosedLoopTrack, bool isFollowSplineDir)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		_003CPrepareTracksAsync_003Ed__36 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.ownerPbDataId = ownerPbDataId;
		obj.splineEntityIds = splineEntityIds;
		obj.allowClosedLoopTrack = allowClosedLoopTrack;
		obj.isFollowSplineDir = isFollowSplineDir;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CPrepareTracksAsync_003Ed__36>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void RequestStop(string reason)
	{
		if (DesiredRunning || State != EPathDrivenActorSpawnerState.Idle || TrackRuntimeSet != null || RuntimeController != null)
		{
			StopAndClear(reason);
		}
	}

	private void StopAndClear(string reason)
	{
		DesiredRunning = false;
		EnterState(EPathDrivenActorSpawnerState.Idle);
		RuntimeController?.ClearAllActors(reason);
		RuntimeController = null;
		TrackRuntimeBuilder.CancelBuild();
		ReleaseTrackSet();
	}

	private void EnterState(EPathDrivenActorSpawnerState state)
	{
		State = state;
		if (state == EPathDrivenActorSpawnerState.Running)
		{
			TryEnableOwnerConstantTick();
		}
		else
		{
			TryDisableOwnerConstantTick();
		}
	}

	private void ReleaseTrackSet()
	{
		TrackRuntimeSet?.Release();
		TrackRuntimeSet = null;
	}

	private void TryCreateRuntimeController()
	{
		if (RuntimeController == null)
		{
			UClass? actorClass = ActorClass;
			if (actorClass != null && ((UnrealObject)actorClass).IsValid() && SpawnRule != null && TrackRuntimeSet != null && TrackRuntimeSet.TrackList.Count > 0)
			{
				RuntimeController = new PathDrivenActorRuntimeController(((EntityComponent)this).Entity, GetOwnerPbDataId(), ActorClass, SpawnRule, TrackRuntimeSet.TrackList, ShouldUsePreMoveTick(), IsChainMode);
			}
		}
	}

	public bool IsRunning()
	{
		return RuntimeController?.IsRunning ?? false;
	}

	public bool IsBatchSpawned()
	{
		return RuntimeController?.IsBatchSpawned ?? false;
	}

	public List<AActor> GetDetectableActors()
	{
		return RuntimeController?.GetActiveActors() ?? new List<AActor>();
	}

	public void OnActorsEnterField(IReadOnlyList<AActor> actors)
	{
		foreach (AActor actor in actors)
		{
			RuntimeController?.MarkActorStagnated(actor, EStagnationSource.ElementalField);
		}
	}

	public void OnActorsLeaveField(IReadOnlyList<AActor> actors)
	{
		foreach (AActor actor in actors)
		{
			RuntimeController?.UnmarkActorStagnated(actor, 2);
		}
	}

	private void TryEnableOwnerConstantTick()
	{
		if (!IsOwnerConstantTickEnabled && IsExplosiveBarrelClass)
		{
			TsGameBudgetGroupConfig gameBudgetConfig = ((EntityComponent)this).Entity.GameBudgetConfig;
			uint gameBudgetManagedToken = ((EntityComponent)this).Entity.GameBudgetManagedToken;
			if (gameBudgetConfig != null && gameBudgetManagedToken != 0)
			{
				UKuroGameBudgetAllocatorCSharpInterface.SetConstantTick(ref gameBudgetConfig.GroupName, gameBudgetManagedToken, true, false);
				IsOwnerConstantTickEnabled = true;
			}
		}
	}

	private void TryDisableOwnerConstantTick()
	{
		if (IsOwnerConstantTickEnabled)
		{
			TsGameBudgetGroupConfig gameBudgetConfig = ((EntityComponent)this).Entity.GameBudgetConfig;
			uint gameBudgetManagedToken = ((EntityComponent)this).Entity.GameBudgetManagedToken;
			if (gameBudgetConfig != null && gameBudgetManagedToken != 0)
			{
				UKuroGameBudgetAllocatorCSharpInterface.SetConstantTick(ref gameBudgetConfig.GroupName, gameBudgetManagedToken, false, false);
			}
			IsOwnerConstantTickEnabled = false;
		}
	}

	private void TryRegisterPreMoveTick()
	{
		if (!IsPreMoveTickRegistered && ((EntityComponent)this).Active && ShouldUsePreMoveTick())
		{
			ComponentForceTickController.Instance.RegisterPreMoveTick((EntityComponent)(object)this, OnPreMoveTick);
			IsPreMoveTickRegistered = true;
		}
	}

	private void TryUnregisterPreMoveTick()
	{
		if (IsPreMoveTickRegistered)
		{
			ComponentForceTickController.Instance.UnregisterPreMoveTick((EntityComponent)(object)this);
			IsPreMoveTickRegistered = false;
		}
	}

	private bool ShouldUsePreMoveTick()
	{
		return IsWaterBoxTransportClass;
	}

	private string? NormalizeActorClassPath(string? actorBlueprintPath)
	{
		if (string.IsNullOrEmpty(actorBlueprintPath))
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorSpawnerComponent] ActorBlueprintPath为空", new ReadOnlySpan<(string, object)>(("PbDataId", (object)GetOwnerPbDataId())));
			return null;
		}
		string text = actorBlueprintPath;
		if (!text.EndsWith("_C"))
		{
			text += "_C";
		}
		return text;
	}

	private void TryLoadActorClassAsync()
	{
		UClass? actorClass = ActorClass;
		if ((actorClass != null && ((UnrealObject)actorClass).IsValid()) || string.IsNullOrEmpty(ActorClassPath) || ActorClassLoadHandle != -1)
		{
			return;
		}
		int loadToken = ++ActorClassLoadToken;
		int num = ResourceSystem.Instance.LoadAsync<UClass>(ActorClassPath, (Action<UClass, string>)((UClass? result, string _) =>
		{
			//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
			//IL_019d: Unknown result type (might be due to invalid IL or missing references)
			//IL_01a3: Expected Obj, but got Unknown
			//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
			//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
			if (loadToken == ActorClassLoadToken)
			{
				ActorClassLoadHandle = -1;
				Entity entity = ((EntityComponent)this).Entity;
				if (entity != null && ((ObjectBase)entity).Valid)
				{
					if (result == null || !((UnrealObject)result).IsValid())
					{
						Log instance2 = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
						buffer2[0] = ("PbDataId", GetOwnerPbDataId());
						ref(string, object) reference2 = ref buffer2[1];
						IIntervalSplineSpawn? spawnRule2 = SpawnRule;
						reference2 = ("ActorBlueprintPath", (spawnRule2 != null) ? spawnRule2.ActorBlueprintPath : null);
						instance2.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorSpawnerComponent] Actor类异步加载失败", (ReadOnlySpan<(string, object)>)buffer2);
						DesiredRunning = false;
						EnterState(EPathDrivenActorSpawnerState.Idle);
					}
					else
					{
						UObject defaultObject = UKuroStaticLibrary.GetDefaultObject(result.ClassStackOnlyPtr);
						if (!(defaultObject is AActor))
						{
							Log instance3 = Log.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
							buffer3[0] = ("PbDataId", GetOwnerPbDataId());
							ref(string, object) reference3 = ref buffer3[1];
							IIntervalSplineSpawn? spawnRule3 = SpawnRule;
							reference3 = ("ActorBlueprintPath", (spawnRule3 != null) ? spawnRule3.ActorBlueprintPath : null);
							instance3.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorSpawnerComponent] 异步加载结果不是Actor类", (ReadOnlySpan<(string, object)>)buffer3);
							DesiredRunning = false;
							EnterState(EPathDrivenActorSpawnerState.Idle);
						}
						else
						{
							ActorClass = result;
							AActor val = (AActor)defaultObject;
							IsWaterBoxTransportClass = val.ActorHasTag(FNameUtil.GetDynamicFName("PathDrivenBehavior.WaterBoxTransport").Value);
							IsExplosiveBarrelClass = val.ActorHasTag(FNameUtil.GetDynamicFName("PathDrivenBehavior.ExplosiveBarrel").Value);
							TryRegisterPreMoveTick();
							if (State == EPathDrivenActorSpawnerState.Running)
							{
								TryEnableOwnerConstantTick();
							}
							if (DesiredRunning)
							{
								SceneItemStateComponent? stateComp = StateComp;
								if (stateComp != null && stateComp.IsInState(SceneItemStateComponent.ESceneItemState.Active))
								{
									TryStartRunning();
								}
							}
						}
					}
				}
			}
		}), 100, "js_undefined");
		if (num == -1)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", GetOwnerPbDataId());
			ref(string, object) reference = ref buffer[1];
			IIntervalSplineSpawn? spawnRule = SpawnRule;
			reference = ("ActorBlueprintPath", (spawnRule != null) ? spawnRule.ActorBlueprintPath : null);
			instance.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorSpawnerComponent] Actor类异步加载请求失败", (ReadOnlySpan<(string, object)>)buffer);
			DesiredRunning = false;
			EnterState(EPathDrivenActorSpawnerState.Idle);
		}
		else
		{
			ActorClassLoadHandle = num;
		}
	}

	private void CancelActorClassLoad()
	{
		if (ActorClassLoadHandle != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(ActorClassLoadHandle);
			ActorClassLoadHandle = -1;
		}
		ActorClassLoadToken++;
		DesiredRunning = false;
	}

	private int? GetOwnerPbDataId()
	{
		return ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId();
	}

	private bool HasStagnationHandleConfig()
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		IIntervalSplineSpawn? spawnRule = SpawnRule;
		IPathDrivenActorInitialSpawnConfig val = ((spawnRule != null) ? spawnRule.InitialSpawnConfig : null);
		if (val == null || !val.EnableInitialSpawn || val.InitialSpawnHandles == null)
		{
			return false;
		}
		foreach (IPathDrivenActorInitialSpawnHandle initialSpawnHandle in val.InitialSpawnHandles)
		{
			if ((int)initialSpawnHandle.HandleType == 0)
			{
				return true;
			}
		}
		return false;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		PathDrivenActorSpawnerComponent pathDrivenActorSpawnerComponent = (PathDrivenActorSpawnerComponent)(object)componentTemplate;
		if (pathDrivenActorSpawnerComponent.StateComp == null)
		{
			StateComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)StateComp), "StateComp"))
		{
			return false;
		}
		if (pathDrivenActorSpawnerComponent.Config == null)
		{
			Config = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)Config), "Config"))
		{
			return false;
		}
		if (pathDrivenActorSpawnerComponent.SpawnRule == null)
		{
			SpawnRule = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SpawnRule), "SpawnRule"))
		{
			return false;
		}
		ActorClassPath = pathDrivenActorSpawnerComponent.ActorClassPath;
		if (pathDrivenActorSpawnerComponent.ActorClass == null)
		{
			ActorClass = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorClass), "ActorClass"))
		{
			return false;
		}
		IsWaterBoxTransportClass = pathDrivenActorSpawnerComponent.IsWaterBoxTransportClass;
		IsExplosiveBarrelClass = pathDrivenActorSpawnerComponent.IsExplosiveBarrelClass;
		IsChainMode = pathDrivenActorSpawnerComponent.IsChainMode;
		ActorClassLoadHandle = pathDrivenActorSpawnerComponent.ActorClassLoadHandle;
		ActorClassLoadToken = pathDrivenActorSpawnerComponent.ActorClassLoadToken;
		DesiredRunning = pathDrivenActorSpawnerComponent.DesiredRunning;
		State = pathDrivenActorSpawnerComponent.State;
		IsOwnerConstantTickEnabled = pathDrivenActorSpawnerComponent.IsOwnerConstantTickEnabled;
		IsPreMoveTickRegistered = pathDrivenActorSpawnerComponent.IsPreMoveTickRegistered;
		if (pathDrivenActorSpawnerComponent.TrackRuntimeSet == null)
		{
			TrackRuntimeSet = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TrackRuntimeSet), "TrackRuntimeSet"))
		{
			return false;
		}
		if (pathDrivenActorSpawnerComponent.TrackRuntimeBuilder != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)TrackRuntimeBuilder), "TrackRuntimeBuilder"))
		{
			return false;
		}
		if (pathDrivenActorSpawnerComponent.RuntimeController == null)
		{
			RuntimeController = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RuntimeController), "RuntimeController"))
		{
			return false;
		}
		if (pathDrivenActorSpawnerComponent.LastEntityHitData == null)
		{
			LastEntityHitData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)LastEntityHitData), "LastEntityHitData"))
		{
			return false;
		}
		return true;
	}
}
