using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay.ElementalCasket;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public class PathDrivenActorRuntimeController
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CSwitchToNextTrack_003Ed__47 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public IPathDrivenActorRuntimeData runtimeData;

		public PathDrivenActorRuntimeController _003C_003E4__this;

		private int _003CnextTrackIndex_003E5__2;

		private IPathDrivenSplineRuntimeData _003CnextTrack_003E5__3;

		private SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam _003CmoveParam_003E5__4;

		private FTransformDouble _003CstartTransform_003E5__5;

		private bool _003CtrackSwitchWaitStarted_003E5__6;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0229: Unknown result type (might be due to invalid IL or missing references)
			//IL_022e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0236: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01c6: Unknown result type (might be due to invalid IL or missing references)
			//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
			//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
			//IL_020e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0210: Unknown result type (might be due to invalid IL or missing references)
			//IL_0119: Unknown result type (might be due to invalid IL or missing references)
			//IL_011e: Unknown result type (might be due to invalid IL or missing references)
			//IL_012e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0133: Unknown result type (might be due to invalid IL or missing references)
			//IL_0168: Unknown result type (might be due to invalid IL or missing references)
			//IL_016d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			PathDrivenActorRuntimeController pathDrivenActorRuntimeController = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_017e;
				}
				FTransformDouble fromTransform = default;
				if (!runtimeData.Finished)
				{
					AActor actor = runtimeData.Actor;
					if (actor != null && ((UnrealObject)actor).IsValid())
					{
						_003CnextTrackIndex_003E5__2 = runtimeData.CurrentTrackIndex + 1;
						_003CnextTrack_003E5__3 = ((_003CnextTrackIndex_003E5__2 < pathDrivenActorRuntimeController.TrackList.Count) ? pathDrivenActorRuntimeController.TrackList[_003CnextTrackIndex_003E5__2] : null);
						IPathDrivenSplineRuntimeData pathDrivenSplineRuntimeData = _003CnextTrack_003E5__3;
						if (pathDrivenSplineRuntimeData != null)
						{
							USplineComponent splineComponent = pathDrivenSplineRuntimeData.SplineComponent;
							if (((splineComponent != null) ? new bool?(((UnrealObject)splineComponent).IsValid()) : ((bool?)null)) == true)
							{
								_003CmoveParam_003E5__4 = pathDrivenActorRuntimeController.CloneMoveParam(_003CnextTrack_003E5__3.MoveParamTemplate);
								float num2 = ((_003CmoveParam_003E5__4.StartDis >= 0f) ? _003CmoveParam_003E5__4.StartDis : 0f);
								_003CstartTransform_003E5__5 = _003CnextTrack_003E5__3.SplineComponent.D_GetTransformAtDistanceAlongSpline(num2, (ESplineCoordinateSpace)1, false);
								fromTransform = runtimeData.Actor.D_GetTransform();
								IPathDrivenActorSplineMove moveMode = pathDrivenActorRuntimeController.SpawnRule.MoveMode;
								if (!(((moveMode != null) ? moveMode.IsFollowSplineDir : ((bool?)null)) ?? true))
								{
									ref FTransformDouble reference = ref _003CstartTransform_003E5__5;
									FQuat rotation = fromTransform.GetRotation();
									reference.SetRotation(ref rotation);
								}
								_003CtrackSwitchWaitStarted_003E5__6 = false;
								goto IL_017e;
							}
						}
						pathDrivenActorRuntimeController.RequestFinish(runtimeData, EPathDrivenActorFinishReason.ReachEnd);
					}
				}
				goto end_IL_000e;
				IL_017e:
				try
				{
					bool flag;
					Awaiter<bool> val2;
					if (num != 0)
					{
						if (runtimeData.Behavior == null)
						{
							ActorExtensions.D_K2_SetActorTransform(runtimeData.Actor, ref _003CstartTransform_003E5__5, false, (FHitResult)null, true);
							flag = true;
							goto IL_024e;
						}
						UniTask<bool> val = runtimeData.Behavior.OnTrackSwitched(runtimeData, fromTransform, _003CstartTransform_003E5__5);
						if (!UniTaskStatusExtensions.IsCompleted(val.Status))
						{
							_003CtrackSwitchWaitStarted_003E5__6 = pathDrivenActorRuntimeController.BeginTrackSwitchWait(runtimeData);
						}
						val2 = val.GetAwaiter();
						if (!val2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = val2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CSwitchToNextTrack_003Ed__47>(ref val2, ref this);
							return;
						}
					}
					else
					{
						val2 = _003C_003Eu__1;
						_003C_003Eu__1 = default;
						num = (_003C_003E1__state = -1);
					}
					flag = val2.GetResult();
					goto IL_024e;
					IL_024e:
					if (!runtimeData.Finished)
					{
						AActor actor2 = runtimeData.Actor;
						if (actor2 != null && ((UnrealObject)actor2).IsValid())
						{
							if (!flag)
							{
								Log instance = Log.Instance;
								_003C_003Ey__InlineArray2<(string, object)> buffer = default;
								buffer[0] = ("PbDataId", pathDrivenActorRuntimeController.OwnerPbDataId);
								buffer[1] = ("Error", "Behavior 返回 false");
								instance.Error((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorRuntimeController] 切轨行为失败，执行箱子切轨兜底", (ReadOnlySpan<(string, object)>)buffer);
								ActorExtensions.D_K2_SetActorTransform(runtimeData.Actor, ref _003CstartTransform_003E5__5, false, (FHitResult)null, true);
							}
							runtimeData.CurrentTrackIndex = _003CnextTrackIndex_003E5__2;
							if (!pathDrivenActorRuntimeController.IsRunning)
							{
								runtimeData.HasStartedMove = false;
								runtimeData.LaunchMoveParam = _003CmoveParam_003E5__4;
							}
							else
							{
								pathDrivenActorRuntimeController.StartActorMove(runtimeData, _003CmoveParam_003E5__4, _003CnextTrack_003E5__3.SplineEntityId);
							}
						}
					}
				}
				finally
				{
					if (num < 0 && _003CtrackSwitchWaitStarted_003E5__6)
					{
						pathDrivenActorRuntimeController.EndTrackSwitchWait(runtimeData);
					}
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CnextTrack_003E5__3 = null;
				_003CmoveParam_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CnextTrack_003E5__3 = null;
			_003CmoveParam_003E5__4 = null;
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

	private const float MIN_SPAWN_INTERVAL = 0.01f;

	private const int MAX_ACTIVE_ACTOR_COUNT = 50;

	private readonly Entity OwnerEntity;

	private readonly int? OwnerPbDataId;

	private readonly UClass ActorClass;

	private readonly IIntervalSplineSpawn SpawnRule;

	private readonly IReadOnlyList<IPathDrivenSplineRuntimeData> TrackList;

	private readonly bool UsePreMoveTick;

	private readonly bool IsChainMode;

	private float NextSpawnDelaySec;

	private int NextSplineIndex;

	private bool BatchSpawned;

	private readonly PathDrivenActorRuntimeContext RuntimeContext = new PathDrivenActorRuntimeContext();

	private int LastSyncedContextVersion;

	private bool AppliedRunning;

	private bool AppliedSpawnerStagnated;

	private readonly HashSet<AActor> AppliedStagnatedActors = new HashSet<AActor>();

	private bool SuppressActorListNotify;

	private readonly List<IPathDrivenActorRuntimeData> ActiveRuntimeDataList = new List<IPathDrivenActorRuntimeData>();

	private readonly List<IPathDrivenActorRuntimeData> TickableRuntimeDataList = new List<IPathDrivenActorRuntimeData>();

	private readonly List<IPathDrivenActorRuntimeData> PendingRecycleList = new List<IPathDrivenActorRuntimeData>();

	private readonly List<IPathDrivenActorRuntimeData> PendingTrackSwitchList = new List<IPathDrivenActorRuntimeData>();

	private readonly HashSet<IPathDrivenActorRuntimeData> TrackSwitchWaitingRuntimeDataSet = new HashSet<IPathDrivenActorRuntimeData>();

	private readonly PathDrivenActorAudio? Audio;

	private bool IsLoopMode
	{
		get
		{
			IPathDrivenActorSplineMove moveMode = SpawnRule.MoveMode;
			if (moveMode == null)
			{
				return false;
			}
			return moveMode.IsLoop == true;
		}
	}

	public bool IsBatchSpawned => BatchSpawned;

	public bool IsRunning
	{
		get
		{
			if (BatchSpawned && RuntimeContext.StagnationCount == 0)
			{
				return TrackSwitchWaitingRuntimeDataSet.Count == 0;
			}
			return false;
		}
	}

	public PathDrivenActorRuntimeController(Entity ownerEntity, int? ownerPbDataId, UClass actorClass, IIntervalSplineSpawn spawnRule, IReadOnlyList<IPathDrivenSplineRuntimeData> trackList, bool usePreMoveTick, bool isChainMode)
	{
		OwnerEntity = ownerEntity;
		OwnerPbDataId = ownerPbDataId;
		ActorClass = actorClass;
		SpawnRule = spawnRule;
		TrackList = trackList;
		UsePreMoveTick = usePreMoveTick;
		IsChainMode = isChainMode;
		IIntervalSplineSpawnAllActorAudio audioConfig = SpawnRule.AudioConfig;
		if (audioConfig != null)
		{
			Audio = new PathDrivenActorAudio((IIntervalSplineSpawnAudioConfigBase)(object)audioConfig, OwnerEntity, OwnerPbDataId);
		}
	}

	public void Tick(float deltaSeconds)
	{
		RecyclePendingActors();
		UpdateActiveActors();
		SyncStagnationFromContext();
		if (!(deltaSeconds <= 0f))
		{
			ProcessPendingTrackSwitches();
			TickActiveBehaviors(deltaSeconds);
			if (IsRunning)
			{
				Audio?.UpdatePositions(ActiveRuntimeDataList);
			}
			UpdateSpawn(deltaSeconds);
		}
	}

	public void TickMoveComponents(float deltaSeconds)
	{
		if (!IsRunning || deltaSeconds <= 0f)
		{
			return;
		}
		for (int num = ActiveRuntimeDataList.Count - 1; num >= 0; num--)
		{
			IPathDrivenActorRuntimeData pathDrivenActorRuntimeData = ActiveRuntimeDataList[num];
			if (ShouldTickMoveComponent(pathDrivenActorRuntimeData))
			{
				((UActorComponent)pathDrivenActorRuntimeData.MoveComponent).KuroTickComponentOutside(deltaSeconds);
			}
		}
	}

	private bool ShouldTickMoveComponent(IPathDrivenActorRuntimeData runtimeData)
	{
		if (UsePreMoveTick && runtimeData.HasStartedMove == true && !runtimeData.Finished && !runtimeData.PendingRecycle)
		{
			UKuroSceneItemMoveComponent moveComponent = runtimeData.MoveComponent;
			if (moveComponent == null)
			{
				return false;
			}
			return ((UnrealObject)moveComponent).IsValid();
		}
		return false;
	}

	public void ClearAllActors(string reason)
	{
		Audio?.Stop();
		TrackSwitchWaitingRuntimeDataSet.Clear();
		SuppressActorListNotify = true;
		for (int num = ActiveRuntimeDataList.Count - 1; num >= 0; num--)
		{
			CleanupActiveRuntimeData(ActiveRuntimeDataList[num], reason);
		}
		SuppressActorListNotify = false;
		PendingRecycleList.Clear();
		PendingTrackSwitchList.Clear();
		NextSpawnDelaySec = 0f;
		NextSplineIndex = 0;
		bool batchSpawned = BatchSpawned;
		BatchSpawned = false;
		RuntimeContext.Reset();
		LastSyncedContextVersion = RuntimeContext.Version;
		AppliedSpawnerStagnated = false;
		AppliedStagnatedActors.Clear();
		ApplyRunStateTransition();
		NotifyActorListChanged();
		if (batchSpawned)
		{
			NotifyBatchSpawnedChanged(isBatchSpawned: false);
		}
	}

	public List<AActor> GetActiveActors()
	{
		List<AActor> list = new List<AActor>();
		foreach (IPathDrivenActorRuntimeData activeRuntimeData in ActiveRuntimeDataList)
		{
			if (!activeRuntimeData.Finished)
			{
				AActor actor = activeRuntimeData.Actor;
				if (actor != null && ((UnrealObject)actor).IsValid())
				{
					list.Add(activeRuntimeData.Actor);
				}
			}
		}
		return list;
	}

	private void UpdateActiveActors()
	{
		for (int num = ActiveRuntimeDataList.Count - 1; num >= 0; num--)
		{
			IPathDrivenActorRuntimeData pathDrivenActorRuntimeData = ActiveRuntimeDataList[num];
			AActor actor = pathDrivenActorRuntimeData.Actor;
			if (actor == null || !((UnrealObject)actor).IsValid())
			{
				CleanupActiveRuntimeData(pathDrivenActorRuntimeData, "[PathDrivenActorSpawnerComponent] ActorInvalid");
			}
		}
	}

	private void TickActiveBehaviors(float deltaSeconds)
	{
		if (!IsRunning)
		{
			return;
		}
		foreach (IPathDrivenActorRuntimeData tickableRuntimeData in TickableRuntimeDataList)
		{
			if (!tickableRuntimeData.Finished)
			{
				AActor actor = tickableRuntimeData.Actor;
				if (actor != null && ((UnrealObject)actor).IsValid() && tickableRuntimeData.Behavior is IPathDrivenActorTickBehavior pathDrivenActorTickBehavior)
				{
					pathDrivenActorTickBehavior.Tick(tickableRuntimeData, deltaSeconds);
				}
			}
		}
	}

	private void UpdateSpawn(float deltaSeconds)
	{
		if (IsRunning && !IsLoopMode)
		{
			NextSpawnDelaySec -= deltaSeconds;
			if (!(NextSpawnDelaySec > 0f))
			{
				TrySpawnActor();
				NextSpawnDelaySec = GetNextSpawnDelaySec();
			}
		}
	}

	private void TrySpawnActor()
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		int valueOrDefault = SpawnRule.MaxActiveCount.GetValueOrDefault();
		int activeRuntimeCount = GetActiveRuntimeCount();
		if (activeRuntimeCount >= 50 || (valueOrDefault > 0 && activeRuntimeCount >= valueOrDefault))
		{
			return;
		}
		int num = SelectTrackIndex();
		IPathDrivenSplineRuntimeData pathDrivenSplineRuntimeData = ((num >= 0) ? TrackList[num] : null);
		if (pathDrivenSplineRuntimeData == null)
		{
			return;
		}
		SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam sceneItemSplineMoveAtConstantTimeParam = CloneMoveParam(pathDrivenSplineRuntimeData.MoveParamTemplate);
		float num2 = ((sceneItemSplineMoveAtConstantTimeParam.StartDis >= 0f) ? sceneItemSplineMoveAtConstantTimeParam.StartDis : 0f);
		FTransformDouble transform = pathDrivenSplineRuntimeData.SplineComponent.D_GetTransformAtDistanceAlongSpline(num2, (ESplineCoordinateSpace)1, false);
		ApplySpawnRotationByFollowDir(ref transform);
		IPathDrivenActorRuntimeData pathDrivenActorRuntimeData = CreateAndRegisterActor(transform, num);
		if (pathDrivenActorRuntimeData == null)
		{
			return;
		}
		RestoreBehaviorCollisionAfterSpawn(pathDrivenActorRuntimeData);
		if (!pathDrivenActorRuntimeData.Finished)
		{
			AActor actor = pathDrivenActorRuntimeData.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				StartActorMove(pathDrivenActorRuntimeData, sceneItemSplineMoveAtConstantTimeParam, pathDrivenSplineRuntimeData.SplineEntityId);
			}
		}
	}

	private void ApplySpawnRotationByFollowDir(ref FTransformDouble transform)
	{
		IPathDrivenActorSplineMove moveMode = SpawnRule.MoveMode;
		if (!(((moveMode != null) ? moveMode.IsFollowSplineDir : ((bool?)null)) ?? true))
		{
			transform.SetRotation(ref FQuat.Identity);
		}
	}

	private IPathDrivenActorRuntimeData? CreateAndRegisterActor(FTransformDouble startTransform, int trackIndex)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		AActor val = ActorSystem.Instance.Get<AActor>(ActorClass.ClassStackOnlyPtr, startTransform, (AActor)null, true);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", OwnerPbDataId);
			buffer[1] = ("ActorBlueprintPath", SpawnRule.ActorBlueprintPath);
			instance.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorSpawnerComponent] 创建Actor失败", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		val.SetActorTickEnabled(false);
		val.SetActorHiddenInGame(true);
		UKuroSceneItemMoveComponent orAddMoveComponent = GetOrAddMoveComponent(val);
		if (orAddMoveComponent == null || !((UnrealObject)orAddMoveComponent).IsValid())
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("PbDataId", OwnerPbDataId);
			buffer2[1] = ("ActorBlueprintPath", SpawnRule.ActorBlueprintPath);
			instance2.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorSpawnerComponent] Actor缺少KuroSceneItemMoveComponent", (ReadOnlySpan<(string, object)>)buffer2);
			ActorSystem.Instance.Put("[PathDrivenActorSpawnerComponent] InvalidMoveComponent", val, (TClearFunction)null);
			return null;
		}
		PathDrivenActorRuntimeData runtimeData = new PathDrivenActorRuntimeData
		{
			OwnerEntity = OwnerEntity,
			Actor = val,
			MoveComponent = orAddMoveComponent,
			Finished = false,
			PendingRecycle = false,
			CurrentTrackIndex = trackIndex,
			RequestFinish = (EPathDrivenActorFinishReason _) =>
			{
			},
			OnMoveStoppedHandler = () =>
			{
			}
		};
		runtimeData.RequestFinish = (EPathDrivenActorFinishReason reason) =>
		{
			RequestFinish(runtimeData, reason);
		};
		runtimeData.OnMoveStoppedHandler = () =>
		{
			AActor actor = runtimeData.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				if (IsChainMode && runtimeData.CurrentTrackIndex + 1 < TrackList.Count)
				{
					MarkPendingTrackSwitch(runtimeData);
				}
				else
				{
					runtimeData.RequestFinish(EPathDrivenActorFinishReason.ReachEnd);
				}
			}
		};
		runtimeData.Behavior = PathDrivenActorBehaviorRegistry.CreatePathDrivenActorBehavior(val, OwnerPbDataId);
		if (runtimeData.Behavior != null && !runtimeData.Behavior.Initialize(runtimeData))
		{
			CleanupBehavior(runtimeData);
			orAddMoveComponent.StopAllMove(false, false);
			((UActorComponent)orAddMoveComponent).SetKuroOnlyTickOutside(false);
			ActorSystem.Instance.Put("[PathDrivenActorSpawnerComponent] InitBehaviorFailed", val, (TClearFunction)null);
			return null;
		}
		ApplyMoveTickControl(runtimeData);
		PrepareBehaviorCollisionBeforeSpawn(runtimeData);
		RegisterActiveRuntimeData(runtimeData);
		ActorExtensions.D_K2_SetActorTransform(val, ref startTransform, false, (FHitResult)null, false);
		val.SetActorHiddenInGame(false);
		return runtimeData;
	}

	private void StartActorMove(IPathDrivenActorRuntimeData runtimeData, SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam moveParam, int splineEntityId)
	{
		if (!runtimeData.MoveComponent.StartMoveWithSplineAtConstantTime(moveParam.Spline, moveParam.IsRepeat, moveParam.IsCycle, moveParam.IsKeepLookAt, moveParam.TimeSec, moveParam.TimeDisCurve, moveParam.StartTimeOffset, moveParam.StartDis, moveParam.EndDis, false, 0f))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", OwnerPbDataId);
			buffer[1] = ("SplineEntityId", splineEntityId);
			instance.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorSpawnerComponent] 原生样条移动启动失败", (ReadOnlySpan<(string, object)>)buffer);
			CleanupActiveRuntimeData(runtimeData, "[PathDrivenActorSpawnerComponent] StartMoveFailed");
		}
		else
		{
			runtimeData.HasStartedMove = true;
		}
	}

	private void MarkPendingTrackSwitch(IPathDrivenActorRuntimeData runtimeData)
	{
		if (runtimeData.PendingTrackSwitch != true && !runtimeData.Finished)
		{
			runtimeData.PendingTrackSwitch = true;
			PendingTrackSwitchList.Add(runtimeData);
		}
	}

	private void ProcessPendingTrackSwitches()
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (PendingTrackSwitchList.Count <= 0 || !IsRunning)
		{
			return;
		}
		int count = PendingTrackSwitchList.Count;
		for (int i = 0; i < count; i++)
		{
			IPathDrivenActorRuntimeData pathDrivenActorRuntimeData = PendingTrackSwitchList[i];
			if (pathDrivenActorRuntimeData.PendingTrackSwitch == true)
			{
				pathDrivenActorRuntimeData.PendingTrackSwitch = false;
				UniTaskExtensions.Forget(SwitchToNextTrack(pathDrivenActorRuntimeData));
			}
		}
		PendingTrackSwitchList.Clear();
	}

	private bool BeginTrackSwitchWait(IPathDrivenActorRuntimeData runtimeData)
	{
		if (!TrackSwitchWaitingRuntimeDataSet.Add(runtimeData))
		{
			return false;
		}
		ApplyRunStateTransition();
		return true;
	}

	private void EndTrackSwitchWait(IPathDrivenActorRuntimeData runtimeData)
	{
		if (TrackSwitchWaitingRuntimeDataSet.Remove(runtimeData))
		{
			ApplyRunStateTransition();
		}
	}

	[AsyncStateMachine(typeof(_003CSwitchToNextTrack_003Ed__47))]
	private UniTask SwitchToNextTrack(IPathDrivenActorRuntimeData runtimeData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CSwitchToNextTrack_003Ed__47 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj.runtimeData = runtimeData;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CSwitchToNextTrack_003Ed__47>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void SpawnBatch()
	{
		if (BatchSpawned)
		{
			return;
		}
		BatchSpawned = true;
		IPathDrivenActorInitialSpawnConfig initialSpawnConfig = SpawnRule.InitialSpawnConfig;
		if (initialSpawnConfig != null && initialSpawnConfig.EnableInitialSpawn)
		{
			SuppressActorListNotify = true;
			SpawnInitialBatch(initialSpawnConfig.InitialSpawnHandles ?? new List<IPathDrivenActorInitialSpawnHandle>());
			IPathDrivenActorRuntimeData[] array = ActiveRuntimeDataList.ToArray();
			foreach (IPathDrivenActorRuntimeData runtimeData in array)
			{
				RestoreBehaviorCollisionAfterSpawn(runtimeData);
			}
			SuppressActorListNotify = false;
			NotifyActorListChanged();
			if (GetActiveRuntimeCount() > 0)
			{
				NextSpawnDelaySec = GetNextSpawnDelaySec();
			}
		}
		else if (IsLoopMode)
		{
			Log.Instance.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorRuntimeController] 闭环模式未启用初始铺设，不会生成任何Actor", new ReadOnlySpan<(string, object)>(("PbDataId", (object)OwnerPbDataId)));
		}
		SyncStagnationFromContext();
		NotifyBatchSpawnedChanged(isBatchSpawned: true);
	}

	private void SpawnInitialBatch(IReadOnlyList<IPathDrivenActorInitialSpawnHandle> handles)
	{
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_036e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Unknown result type (might be due to invalid IL or missing references)
		if (!IsChainMode && TrackList.Count > 1)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", OwnerPbDataId);
			buffer[1] = ("TrackCount", TrackList.Count);
			instance.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorRuntimeController] 未启用链式轨道时初始铺设仅使用第一条样条", (ReadOnlySpan<(string, object)>)buffer);
		}
		int num = ((!IsChainMode) ? 1 : TrackList.Count);
		List<float> list = new List<float>();
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			IPathDrivenSplineRuntimeData obj = ((i < TrackList.Count) ? TrackList[i] : null);
			float num3 = obj?.MoveParamTemplate.TimeSec ?? 0f;
			if (obj != null)
			{
				USplineComponent splineComponent = obj.SplineComponent;
				if (((splineComponent != null) ? new bool?(((UnrealObject)splineComponent).IsValid()) : ((bool?)null)) != true || num3 <= 0f)
				{
					return;
				}
				list.Add(num3);
				num2 += num3;
				continue;
			}
			return;
		}
		if (num2 <= 0f)
		{
			return;
		}
		float num4 = Math.Max(SpawnRule.SpawnInterval, 0.01f);
		int valueOrDefault = SpawnRule.MaxActiveCount.GetValueOrDefault();
		int num5 = 0;
		while (true)
		{
			float num6 = (float)num5 * num4;
			if (num6 >= num2)
			{
				break;
			}
			int activeRuntimeCount = GetActiveRuntimeCount();
			if (activeRuntimeCount >= 50)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("PbDataId", OwnerPbDataId);
				buffer2[1] = ("MaxActiveActorCount", 50);
				buffer2[2] = ("CoveredTimeSec", num6);
				buffer2[3] = ("TotalTimeSec", num2);
				instance2.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorRuntimeController] 初始铺设数量达到硬上限，停止铺设", (ReadOnlySpan<(string, object)>)buffer2);
				break;
			}
			if (valueOrDefault > 0 && activeRuntimeCount >= valueOrDefault)
			{
				if (IsChainMode)
				{
					Log instance3 = Log.Instance;
					_003C_003Ey__InlineArray4<(string, object)> buffer3 = default;
					buffer3[0] = ("PbDataId", OwnerPbDataId);
					buffer3[1] = ("MaxActiveCount", valueOrDefault);
					buffer3[2] = ("CoveredTimeSec", num6);
					buffer3[3] = ("TotalTimeSec", num2);
					instance3.Warn((ELogModule)345, (ELogAuthor)101, "[PathDrivenActorRuntimeController] 链式初始铺设受MaxActiveCount限制提前结束，链尾部分未铺满", (ReadOnlySpan<(string, object)>)buffer3);
				}
				break;
			}
			int j = 0;
			float num7;
			for (num7 = num6; j + 1 < num && num7 >= list[j]; j++)
			{
				num7 -= list[j];
			}
			IPathDrivenSplineRuntimeData pathDrivenSplineRuntimeData = TrackList[j];
			SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam moveParamTemplate = pathDrivenSplineRuntimeData.MoveParamTemplate;
			float num8 = CalcDistanceByTimeOffset(moveParamTemplate, num7, moveParamTemplate.TimeSec, pathDrivenSplineRuntimeData.SplineComponent.GetSplineLength());
			FTransformDouble transform = pathDrivenSplineRuntimeData.SplineComponent.D_GetTransformAtDistanceAlongSpline(num8, (ESplineCoordinateSpace)1, false);
			ApplySpawnRotationByFollowDir(ref transform);
			IPathDrivenActorRuntimeData pathDrivenActorRuntimeData = CreateAndRegisterActor(transform, j);
			if (pathDrivenActorRuntimeData != null)
			{
				SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam sceneItemSplineMoveAtConstantTimeParam = CloneMoveParam(moveParamTemplate);
				sceneItemSplineMoveAtConstantTimeParam.StartTimeOffset = num7;
				ApplyLoopMoveParam(sceneItemSplineMoveAtConstantTimeParam);
				pathDrivenActorRuntimeData.LaunchMoveParam = sceneItemSplineMoveAtConstantTimeParam;
				if (HasStagnationHandle(handles, num5 + 1))
				{
					RuntimeContext.MarkStagnated(pathDrivenActorRuntimeData.Actor, EStagnationSource.InitialConfig);
				}
			}
			num5++;
		}
	}

	public bool MarkActorStagnated(AActor actor, EStagnationSource source)
	{
		IPathDrivenActorRuntimeData pathDrivenActorRuntimeData = FindRuntimeDataByActor(actor);
		if (pathDrivenActorRuntimeData == null)
		{
			return false;
		}
		RuntimeContext.MarkStagnated(pathDrivenActorRuntimeData.Actor, source);
		SyncStagnationFromContext();
		return true;
	}

	public bool UnmarkActorStagnated(AActor actor, int sources)
	{
		IPathDrivenActorRuntimeData pathDrivenActorRuntimeData = FindRuntimeDataByActor(actor);
		if (pathDrivenActorRuntimeData == null)
		{
			return false;
		}
		RuntimeContext.UnmarkStagnated(pathDrivenActorRuntimeData.Actor, sources);
		SyncStagnationFromContext();
		return true;
	}

	private void SyncStagnationFromContext()
	{
		if (LastSyncedContextVersion != RuntimeContext.Version)
		{
			LastSyncedContextVersion = RuntimeContext.Version;
			foreach (IPathDrivenActorRuntimeData activeRuntimeData in ActiveRuntimeDataList)
			{
				bool flag = RuntimeContext.IsStagnated(activeRuntimeData.Actor);
				if (AppliedStagnatedActors.Contains(activeRuntimeData.Actor) != flag)
				{
					if (flag)
					{
						AppliedStagnatedActors.Add(activeRuntimeData.Actor);
					}
					else
					{
						AppliedStagnatedActors.Remove(activeRuntimeData.Actor);
					}
					activeRuntimeData.Behavior?.OnStagnationChanged(activeRuntimeData, flag);
				}
			}
		}
		bool flag2 = RuntimeContext.StagnationCount > 0;
		if (flag2 != AppliedSpawnerStagnated)
		{
			AppliedSpawnerStagnated = flag2;
			foreach (IPathDrivenActorRuntimeData activeRuntimeData2 in ActiveRuntimeDataList)
			{
				activeRuntimeData2.Behavior?.OnSpawnerStagnationChanged(activeRuntimeData2, flag2);
			}
		}
		ApplyRunStateTransition();
	}

	private void ApplyRunStateTransition()
	{
		bool isRunning = IsRunning;
		if (isRunning != AppliedRunning)
		{
			AppliedRunning = isRunning;
			if (isRunning)
			{
				Audio?.UpdatePositions(ActiveRuntimeDataList);
			}
			Audio?.SetRunning(isRunning);
			if (isRunning)
			{
				RunAll();
			}
			else
			{
				FreezeAll();
			}
			Entity ownerEntity = OwnerEntity;
			if (ownerEntity != null && ((ObjectBase)ownerEntity).Valid)
			{
				EventSystem.Instance.EmitWithTarget(OwnerEntity, EEventName.OnPathDrivenActorRunStateChanged, isRunning);
			}
		}
	}

	private void NotifyBatchSpawnedChanged(bool isBatchSpawned)
	{
		Entity ownerEntity = OwnerEntity;
		if (ownerEntity != null && ((ObjectBase)ownerEntity).Valid)
		{
			EventSystem.Instance.EmitWithTarget(OwnerEntity, EEventName.OnPathDrivenActorBatchSpawnedChanged, isBatchSpawned);
		}
	}

	private void RunAll()
	{
		for (int num = ActiveRuntimeDataList.Count - 1; num >= 0; num--)
		{
			RunActor(ActiveRuntimeDataList[num]);
		}
	}

	private void FreezeAll()
	{
		foreach (IPathDrivenActorRuntimeData activeRuntimeData in ActiveRuntimeDataList)
		{
			UKuroSceneItemMoveComponent moveComponent = activeRuntimeData.MoveComponent;
			if (moveComponent != null && ((UnrealObject)moveComponent).IsValid() && activeRuntimeData.HasStartedMove == true)
			{
				activeRuntimeData.MoveComponent.SetTickingMoveEnable(false);
			}
		}
	}

	private void RunActor(IPathDrivenActorRuntimeData runtimeData)
	{
		if (RuntimeContext.IsStagnated(runtimeData.Actor))
		{
			return;
		}
		AActor actor = runtimeData.Actor;
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return;
		}
		if (runtimeData.HasStartedMove != true)
		{
			SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam launchMoveParam = runtimeData.LaunchMoveParam;
			runtimeData.LaunchMoveParam = null;
			if (launchMoveParam != null)
			{
				int splineEntityId = ((runtimeData.CurrentTrackIndex < TrackList.Count) ? TrackList[runtimeData.CurrentTrackIndex].SplineEntityId : 0);
				StartActorMove(runtimeData, launchMoveParam, splineEntityId);
			}
		}
		else
		{
			UKuroSceneItemMoveComponent moveComponent = runtimeData.MoveComponent;
			if (moveComponent != null && ((UnrealObject)moveComponent).IsValid())
			{
				runtimeData.MoveComponent.SetTickingMoveEnable(true);
			}
		}
	}

	private IPathDrivenActorRuntimeData? FindRuntimeDataByActor(AActor? actor)
	{
		if (actor == null || !((UnrealObject)actor).IsValid())
		{
			return null;
		}
		foreach (IPathDrivenActorRuntimeData activeRuntimeData in ActiveRuntimeDataList)
		{
			if (activeRuntimeData.Actor == actor)
			{
				return activeRuntimeData;
			}
		}
		return null;
	}

	private bool HasStagnationHandle(IReadOnlyList<IPathDrivenActorInitialSpawnHandle> handles, int index)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		foreach (IPathDrivenActorInitialSpawnHandle handle in handles)
		{
			if (handle.Index == index && (int)handle.HandleType == 0)
			{
				return true;
			}
		}
		return false;
	}

	private float CalcDistanceByTimeOffset(SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam template, float timeOffset, float timeSec, float splineLength)
	{
		float num = MathUtils.Instance.Clamp(timeOffset / timeSec, 0f, 1f);
		UCurveFloat? timeDisCurve = template.TimeDisCurve;
		float num2 = ((timeDisCurve != null && ((UnrealObject)timeDisCurve).IsValid()) ? template.TimeDisCurve.GetFloatValue(num) : num);
		return MathUtils.Instance.Clamp(num2, 0f, 1f) * splineLength;
	}

	private void ApplyLoopMoveParam(SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam moveParam)
	{
		if (IsLoopMode)
		{
			moveParam.IsRepeat = true;
			moveParam.IsCycle = true;
		}
	}

	private int GetActiveRuntimeCount()
	{
		int num = 0;
		for (int i = 0; i < ActiveRuntimeDataList.Count; i++)
		{
			if (!ActiveRuntimeDataList[i].Finished)
			{
				num++;
			}
		}
		return num;
	}

	private int SelectTrackIndex()
	{
		if (TrackList.Count <= 0)
		{
			return -1;
		}
		if (IsChainMode)
		{
			return 0;
		}
		IPathDrivenActorSplineMove moveMode = SpawnRule.MoveMode;
		if (moveMode != null && moveMode.IsRandomSpline == true)
		{
			int num = (int)Math.Floor(MathUtils.Instance.GetRandomRange(0.0, (double)TrackList.Count));
			if (num >= TrackList.Count)
			{
				num = TrackList.Count - 1;
			}
			return num;
		}
		int result = NextSplineIndex % TrackList.Count;
		NextSplineIndex++;
		return result;
	}

	private float GetNextSpawnDelaySec()
	{
		float num = Math.Max(SpawnRule.SpawnInterval, 0.01f);
		float? maxSpawnInterval = SpawnRule.MaxSpawnInterval;
		if (maxSpawnInterval.HasValue && maxSpawnInterval > num)
		{
			return (float)Math.Max(MathUtils.Instance.GetRandomRange((double)num, (double)maxSpawnInterval.Value), 0.009999999776482582);
		}
		return num;
	}

	private SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam CloneMoveParam(SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam template)
	{
		return new SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam(template.Spline)
		{
			IsRepeat = template.IsRepeat,
			IsCycle = template.IsCycle,
			IsKeepLookAt = template.IsKeepLookAt,
			TimeSec = template.TimeSec,
			TimeDisCurve = template.TimeDisCurve,
			StartTimeOffset = template.StartTimeOffset,
			StartDis = template.StartDis,
			EndDis = template.EndDis
		};
	}

	private UKuroSceneItemMoveComponent? GetOrAddMoveComponent(AActor actor)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UKuroSceneItemMoveComponent.StaticClass()));
		UKuroSceneItemMoveComponent val = (UKuroSceneItemMoveComponent)(object)((componentByClass is UKuroSceneItemMoveComponent) ? componentByClass : null);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			TSubclassOf<UActorComponent> val2 = TSubclassOf<UActorComponent>.op_Implicit(UKuroSceneItemMoveComponent.StaticClass());
			FTransform val3 = new FTransform();
			UActorComponent val4 = actor.AddComponentByClass(val2, false, ref val3, false, default(FName));
			val = (UKuroSceneItemMoveComponent)(object)((val4 is UKuroSceneItemMoveComponent) ? val4 : null);
		}
		if (val == null || !((UnrealObject)val).IsValid())
		{
			return null;
		}
		return val;
	}

	private void ApplyMoveTickControl(IPathDrivenActorRuntimeData runtimeData)
	{
		UKuroSceneItemMoveComponent moveComponent = runtimeData.MoveComponent;
		if (moveComponent != null && ((UnrealObject)moveComponent).IsValid())
		{
			((UActorComponent)runtimeData.MoveComponent).SetKuroOnlyTickOutside(UsePreMoveTick);
		}
	}

	private void PrepareBehaviorCollisionBeforeSpawn(IPathDrivenActorRuntimeData runtimeData)
	{
		runtimeData.Behavior?.PrepareCollisionBeforeSpawn(runtimeData);
	}

	private void RestoreBehaviorCollisionAfterSpawn(IPathDrivenActorRuntimeData runtimeData)
	{
		if (!runtimeData.Finished)
		{
			AActor actor = runtimeData.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				runtimeData.Behavior?.RestoreCollisionAfterSpawn(runtimeData);
			}
		}
	}

	private void ClearBehaviorCollisionBeforeRecycle(IPathDrivenActorRuntimeData runtimeData)
	{
		runtimeData.Behavior?.ClearCollisionBeforeRecycle(runtimeData);
	}

	private void RegisterActiveRuntimeData(IPathDrivenActorRuntimeData runtimeData)
	{
		runtimeData.MoveComponent.OnMoveStopCallback.Add(runtimeData.OnMoveStoppedHandler);
		ActiveRuntimeDataList.Add(runtimeData);
		if (runtimeData.Behavior is IPathDrivenActorTickBehavior)
		{
			TickableRuntimeDataList.Add(runtimeData);
		}
		NotifyActorListChanged();
	}

	private void CleanupMoveCallback(IPathDrivenActorRuntimeData runtimeData)
	{
		UKuroSceneItemMoveComponent moveComponent = runtimeData.MoveComponent;
		if (moveComponent != null && ((UnrealObject)moveComponent).IsValid())
		{
			runtimeData.MoveComponent.OnMoveStopCallback.Remove(runtimeData.OnMoveStoppedHandler);
		}
	}

	private void RemoveRuntimeData(IPathDrivenActorRuntimeData runtimeData)
	{
		TickableRuntimeDataList.Remove(runtimeData);
		int num = ActiveRuntimeDataList.IndexOf(runtimeData);
		if (num >= 0)
		{
			ActiveRuntimeDataList.RemoveAt(num);
		}
	}

	private bool TryStartFinishing(IPathDrivenActorRuntimeData runtimeData)
	{
		if (runtimeData.Finished)
		{
			return false;
		}
		runtimeData.Finished = true;
		CleanupMoveCallback(runtimeData);
		return true;
	}

	private void RequestFinish(IPathDrivenActorRuntimeData runtimeData, EPathDrivenActorFinishReason reason)
	{
		if (TryStartFinishing(runtimeData))
		{
			ApplyFinishPresentation(runtimeData, reason);
			NotifyBehaviorFinishing(runtimeData, reason);
			MarkPendingRecycle(runtimeData);
		}
	}

	private void ApplyFinishPresentation(IPathDrivenActorRuntimeData runtimeData, EPathDrivenActorFinishReason reason)
	{
		if (reason == EPathDrivenActorFinishReason.Overlap)
		{
			AActor actor = runtimeData.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				runtimeData.Actor.SetActorHiddenInGame(true);
				runtimeData.Actor.SetActorTickEnabled(false);
			}
		}
	}

	private void NotifyBehaviorFinishing(IPathDrivenActorRuntimeData runtimeData, EPathDrivenActorFinishReason reason)
	{
		if (runtimeData.Behavior != null)
		{
			ClearBehaviorCollisionBeforeRecycle(runtimeData);
			runtimeData.Behavior.OnFinishing(runtimeData, reason);
		}
	}

	private void CleanupActiveRuntimeData(IPathDrivenActorRuntimeData runtimeData, string reason)
	{
		UKuroSceneItemMoveComponent moveComponent = runtimeData.MoveComponent;
		runtimeData.Finished = true;
		runtimeData.PendingRecycle = false;
		runtimeData.PendingTrackSwitch = false;
		CleanupMoveCallback(runtimeData);
		RemoveRuntimeData(runtimeData);
		RuntimeContext.RemoveActor(runtimeData.Actor);
		AppliedStagnatedActors.Remove(runtimeData.Actor);
		ClearBehaviorCollisionBeforeRecycle(runtimeData);
		CleanupBehavior(runtimeData);
		if (moveComponent != null && ((UnrealObject)moveComponent).IsValid())
		{
			moveComponent.StopAllMove(false, false);
			((UActorComponent)moveComponent).SetKuroOnlyTickOutside(false);
		}
		AActor actor = runtimeData.Actor;
		if (actor != null && ((UnrealObject)actor).IsValid())
		{
			ActorSystem.Instance.Put(reason, runtimeData.Actor, (TClearFunction)null);
		}
		EndTrackSwitchWait(runtimeData);
		NotifyActorListChanged();
	}

	private void NotifyActorListChanged()
	{
		if (!SuppressActorListNotify && OwnerEntity.GetComponent<SceneItemElementalDetectableComponent>() != null)
		{
			EventSystem.Instance.EmitWithTarget(OwnerEntity, EEventName.OnDynamicDetectableActorsChanged);
		}
	}

	private void CleanupBehavior(IPathDrivenActorRuntimeData runtimeData)
	{
		if (runtimeData.Behavior != null)
		{
			runtimeData.Behavior.Cleanup(runtimeData);
			runtimeData.Behavior = null;
		}
	}

	private void MarkPendingRecycle(IPathDrivenActorRuntimeData runtimeData)
	{
		if (!runtimeData.PendingRecycle)
		{
			runtimeData.PendingRecycle = true;
			PendingRecycleList.Add(runtimeData);
		}
	}

	private void RecyclePendingActors()
	{
		int count = PendingRecycleList.Count;
		for (int i = 0; i < count; i++)
		{
			IPathDrivenActorRuntimeData pathDrivenActorRuntimeData = PendingRecycleList[i];
			if (pathDrivenActorRuntimeData.PendingRecycle)
			{
				CleanupActiveRuntimeData(pathDrivenActorRuntimeData, "[PathDrivenActorSpawnerComponent] FinishRecycle");
			}
		}
		PendingRecycleList.Clear();
	}
}
