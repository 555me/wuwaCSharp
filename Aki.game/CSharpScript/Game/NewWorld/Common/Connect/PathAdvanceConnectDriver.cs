using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Audio;
using AkiClient.Game.Aki.Render.RuntimeBP.PCG.RoadSpline;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.Common.Connect;

public class PathAdvanceConnectDriver
{
	private const float SCAN_BACK_MARGIN = 10f;

	private const float REACH_EPSILON = 1f;

	private const float INVALID_GROWTH_TIME = -1f;

	private const string PROFILE_KEY = "PathAdvanceConnectDriver.ScanObstacle";

	private const string GROWTH_AUDIO_EVENT = "play_sfx_gp_flower_road";

	private readonly EObjectTypeQuery[] ObstacleObjectTypes = new EObjectTypeQuery[4]
	{
		(EObjectTypeQuery)(int)KuroObjectTypeQuery.Destructible,
		(EObjectTypeQuery)(int)KuroObjectTypeQuery.HitItem,
		(EObjectTypeQuery)(int)KuroObjectTypeQuery.WorldStatic,
		(EObjectTypeQuery)(int)KuroObjectTypeQuery.WorldDynamic
	};

	private readonly Entity Entity;

	private readonly IConnectorPointToPointPathAdvance Config;

	private readonly Action<int> OnReachEnd;

	private readonly Action<int> OnWithdraw;

	private IConnectorPathAdvanceInitiator? Initiator;

	private SceneItemStateComponent? StateComp;

	private int ActiveStateTagId;

	private int PbDataId;

	private int PathIndex;

	private float CurrentDistance;

	private float SplineLength;

	private USplineComponent? Spline;

	private readonly List<float> PointDistances = new List<float>();

	private readonly List<int> LoadedSplineIds = new List<int>();

	private readonly List<ScatterSegment> ScatterSegments = new List<ScatterSegment>();

	private readonly ActorIgnoreCache SelfActorIgnoreCache = new ActorIgnoreCache();

	private readonly ActorIgnoreCache TargetActorIgnoreCache = new ActorIgnoreCache();

	private bool Started;

	private bool Reached;

	private bool Withdrawing;

	private bool ScatterClassRequested;

	private bool ScatterClassReady;

	private bool RestorePending;

	private bool TargetReady;

	private WaitEntityTask? TargetWaitTask;

	private bool Blocked;

	private bool SplineInvalidLogged;

	private bool ConstantTickEnabled;

	private BP_EffectAudio_C? GrowthAudioActor;

	private int GrowthAudioHandle;

	private bool GrowthAudioPaused;

	private readonly TArray<FVector> EmptyGrowthAudioLocationOffsets = new TArray<FVector>();

	public PathAdvanceConnectDriver(Entity entity, IConnectorPointToPointPathAdvance config, Action<int> onReachEnd, Action<int> onWithdraw)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Expected I4, but got Unknown
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected I4, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected I4, but got Unknown
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected I4, but got Unknown
		Entity = entity;
		Config = config;
		OnReachEnd = onReachEnd;
		OnWithdraw = onWithdraw;
	}

	public bool Start()
	{
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Invalid comparison between Unknown and I4
		Initiator = Config.Initiator;
		if (Initiator == null)
		{
			return true;
		}
		PbDataId = Entity.GetComponent<CreatureDataComponent>()?.GetPbDataId() ?? 0;
		if (Initiator.Paths == null || Initiator.Paths.Count <= 0)
		{
			Log.Instance.Warn((ELogModule)33, (ELogAuthor)101, "[PathAdvanceConnectDriver.Start] 发起方配置缺少推进路径", new ReadOnlySpan<(string, object)>(("PbDataId", (object)PbDataId)));
			Initiator = null;
			return false;
		}
		StateComp = Entity.GetComponent<SceneItemStateComponent>();
		ActiveStateTagId = GameplayTagUtils.GetTagIdByName(Initiator.ActiveState);
		WaitTargetEntity();
		IConnectorPathAdvanceVasePlantVisual visualConfig = Initiator.VisualConfig;
		if (visualConfig != null && (int)((IConnectorPathAdvanceVisual)visualConfig).Type == 0)
		{
			RequestScatterClass();
			PreloadPathTextures();
		}
		return true;
	}

	public void Tick(float delta)
	{
		if (Initiator == null || !IsDriveReady())
		{
			PauseGrowthAudio();
			return;
		}
		if (RestorePending)
		{
			RestorePending = false;
			if (!Reached)
			{
				RestoreGrown();
			}
		}
		float deltaSeconds = delta * 0.001f;
		if (Withdrawing)
		{
			Recede(deltaSeconds);
			if (!Started)
			{
				Withdrawing = false;
			}
		}
		else if (IsActive())
		{
			Advance(deltaSeconds);
		}
		else
		{
			NotifyWithdrawOnce();
			Recede(deltaSeconds);
		}
	}

	public void Withdraw()
	{
		if (Initiator != null && Started)
		{
			RestorePending = false;
			PauseGrowthAudio();
			NotifyWithdrawOnce();
			Withdrawing = true;
		}
	}

	public void SetRestorePending(bool restorePending)
	{
		RestorePending = restorePending;
	}

	public void End()
	{
		TargetWaitTask?.Cancel();
		TargetWaitTask = null;
		StopGrowthAudio();
		foreach (ScatterSegment scatterSegment in ScatterSegments)
		{
			if (scatterSegment.Actor != null)
			{
				ActorSystem.Instance.Put("PathAdvanceConnectDriver.End", (AActor)(object)scatterSegment.Actor, (TClearFunction)null);
				scatterSegment.Actor = null;
			}
		}
		ScatterSegments.Clear();
		foreach (int loadedSplineId in LoadedSplineIds)
		{
			GameSplineModel.Instance?.ReleaseSpline(loadedSplineId, PbDataId);
		}
		LoadedSplineIds.Clear();
		Spline = null;
		ResetActorIgnoreCache(SelfActorIgnoreCache);
		ResetActorIgnoreCache(TargetActorIgnoreCache);
		SetConstantTick(enabled: false);
		Initiator = null;
	}

	private void SetConstantTick(bool enabled)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Invalid comparison between Unknown and I4
		if (enabled)
		{
			IConnectorPathAdvanceVasePlantVisual visualConfig = Initiator.VisualConfig;
			if (visualConfig == null || (int)((IConnectorPathAdvanceVisual)visualConfig).Type > 0)
			{
				return;
			}
		}
		if (ConstantTickEnabled == enabled)
		{
			return;
		}
		TsGameBudgetGroupConfig gameBudgetConfig = Entity.GameBudgetConfig;
		uint gameBudgetManagedToken = Entity.GameBudgetManagedToken;
		if (gameBudgetConfig == null || gameBudgetManagedToken == 0)
		{
			if (!enabled)
			{
				ConstantTickEnabled = false;
			}
		}
		else
		{
			UKuroGameBudgetAllocatorCSharpInterface.SetConstantTick(ref gameBudgetConfig.GroupName, gameBudgetManagedToken, enabled, false);
			ConstantTickEnabled = enabled;
		}
	}

	private bool IsActive()
	{
		if (StateComp == null || ActiveStateTagId == 0)
		{
			return false;
		}
		return StateComp.StateTagId == ActiveStateTagId;
	}

	private void WaitTargetEntity()
	{
		if (GetTargetEntity() != null)
		{
			TargetReady = true;
			return;
		}
		TargetWaitTask = WaitEntityTask.CreateWithPbDataId("PathAdvanceConnectDriver.WaitTargetEntity", Initiator.TargetEntity, (bool? result) =>
		{
			TargetWaitTask = null;
			TargetReady = result == true;
		}, -1, checkExist: false);
	}

	private Entity? GetTargetEntity()
	{
		return (Entity?)(object)CreatureModel.Instance?.GetEntityByPbDataId(Initiator.TargetEntity)?.Entity;
	}

	private bool IsDriveReady()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		if (!TargetReady)
		{
			return false;
		}
		IConnectorPathAdvanceVasePlantVisual visualConfig = Initiator.VisualConfig;
		if (visualConfig != null && (int)((IConnectorPathAdvanceVisual)visualConfig).Type <= 0)
		{
			return ScatterClassReady;
		}
		return true;
	}

	private void RestoreGrown()
	{
		StopGrowthAudio();
		int num = Initiator.Paths.Count - 1;
		for (int i = 0; i < num; i++)
		{
			USplineComponent val = AcquireSpline(Initiator.Paths[i]);
			if (val != null && ((UnrealObject)val).IsValid())
			{
				EnsureScatterActor(i, 1f, val);
			}
		}
		Started = true;
		Reached = true;
		EnterPath(num, forward: false);
	}

	private void Advance(float deltaSeconds)
	{
		if (Reached)
		{
			return;
		}
		if (!Started)
		{
			Started = true;
			EnterPath(0, forward: true);
		}
		USplineComponent? spline = Spline;
		if (spline == null || !((UnrealObject)spline).IsValid())
		{
			PauseGrowthAudio();
			if (!SplineInvalidLogged)
			{
				SplineInvalidLogged = true;
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", PbDataId);
				buffer[1] = ("PathIndex", PathIndex);
				instance.Warn((ELogModule)33, (ELogAuthor)101, "[PathAdvanceConnectDriver.Advance] 样条失效，推进暂停", (ReadOnlySpan<(string, object)>)buffer);
			}
			return;
		}
		SplineInvalidLogged = false;
		if (!Reached)
		{
			SetConstantTick(enabled: true);
		}
		(float, string) tuple = ScanObstacle(deltaSeconds);
		float currentDistance = CurrentDistance;
		float num = CurrentDistance + Initiator.AdvanceSpeed * deltaSeconds;
		float num2 = Math.Min(num, tuple.Item1);
		CurrentDistance = Math.Clamp(num2, 0f, SplineLength);
		bool flag = num2 < num;
		if (flag != Blocked)
		{
			Blocked = flag;
		}
		float progress = ((SplineLength > 0f) ? (CurrentDistance / SplineLength) : 1f);
		if (CurrentDistance != currentDistance)
		{
			LogProgress(progress);
		}
		ApplyProgress(PathIndex, progress);
		if (!flag && CurrentDistance > currentDistance)
		{
			PlayOrResumeGrowthAudio();
		}
		else
		{
			PauseGrowthAudio();
		}
		if (!(SplineLength - CurrentDistance > 1f))
		{
			if (PathIndex < Initiator.Paths.Count - 1)
			{
				ApplyProgress(PathIndex, 1f);
				EnterPath(PathIndex + 1, forward: true);
			}
			else if (!Reached)
			{
				Reached = true;
				StopGrowthAudio();
				SetConstantTick(enabled: false);
				OnReachEnd(Initiator.TargetEntity);
			}
		}
	}

	private void LogProgress(float progress)
	{
	}

	private void NotifyWithdrawOnce()
	{
		if (Reached)
		{
			Reached = false;
			OnWithdraw(Initiator.TargetEntity);
		}
	}

	private void Recede(float deltaSeconds)
	{
		PauseGrowthAudio();
		if (!Started)
		{
			return;
		}
		if (PathIndex <= 0 && CurrentDistance <= 0f)
		{
			Started = false;
			StopGrowthAudio();
			SetConstantTick(enabled: false);
			return;
		}
		USplineComponent? spline = Spline;
		if (spline == null || !((UnrealObject)spline).IsValid())
		{
			return;
		}
		SetConstantTick(enabled: true);
		CurrentDistance -= Initiator.AdvanceSpeed * deltaSeconds;
		if (CurrentDistance > 0f)
		{
			float progress = CurrentDistance / SplineLength;
			LogProgress(progress);
			ApplyProgress(PathIndex, progress);
			return;
		}
		CurrentDistance = 0f;
		ApplyProgress(PathIndex, 0f);
		if (PathIndex > 0)
		{
			EnterPath(PathIndex - 1, forward: false);
		}
	}

	private void EnterPath(int index, bool forward)
	{
		int num = Initiator.Paths[index];
		USplineComponent val = AcquireSpline(num);
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", PbDataId);
			buffer[1] = ("SplineEntityId", num);
			instance.Warn((ELogModule)33, (ELogAuthor)101, "[PathAdvanceConnectDriver.EnterPath] 加载样条失败", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		PathIndex = index;
		Spline = val;
		SplineLength = val.GetSplineLength();
		CurrentDistance = (forward ? 0f : SplineLength);
		Blocked = false;
		PointDistances.Clear();
		int numberOfSplinePoints = val.GetNumberOfSplinePoints();
		for (int i = 0; i < numberOfSplinePoints; i++)
		{
			PointDistances.Add(val.GetDistanceAlongSplineAtSplinePoint(i));
		}
		EnsureScatterActor(index, (!forward) ? 1 : 0, val);
		UpdateGrowthAudioPosition();
	}

	private void PlayOrResumeGrowthAudio()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (EnsureGrowthAudioActor())
		{
			UpdateGrowthAudioPosition();
			if (GrowthAudioHandle == 0)
			{
				GrowthAudioHandle = AudioSystem.Instance.PostEvent("play_sfx_gp_flower_road", GrowthAudioActor.AkComponent, (Nullable)new PostEventArgs
				{
					StopWhenOwnerDestroyed = true
				});
				GrowthAudioPaused = false;
			}
			else if (GrowthAudioPaused)
			{
				AudioSystem.Instance.ExecuteAction(GrowthAudioHandle, (EAudioActionType)2, (Nullable)null);
				GrowthAudioPaused = false;
			}
		}
	}

	private void PauseGrowthAudio()
	{
		if (GrowthAudioHandle != 0 && !GrowthAudioPaused)
		{
			AudioSystem.Instance.ExecuteAction(GrowthAudioHandle, (EAudioActionType)1, (Nullable)null);
			GrowthAudioPaused = true;
		}
	}

	private void StopGrowthAudio()
	{
		if (GrowthAudioHandle != 0)
		{
			AudioSystem.Instance.ExecuteAction(GrowthAudioHandle, (EAudioActionType)0, (Nullable)null);
			GrowthAudioHandle = 0;
		}
		GrowthAudioPaused = false;
		BP_EffectAudio_C? growthAudioActor = GrowthAudioActor;
		if (growthAudioActor != null && ((UnrealObject)growthAudioActor).IsValid())
		{
			ActorSystem.Instance.Put("PathAdvanceConnectDriver.StopGrowthAudio", (AActor)(object)GrowthAudioActor, (TClearFunction)null);
		}
		GrowthAudioActor = null;
	}

	private bool EnsureGrowthAudioActor()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		BP_EffectAudio_C? growthAudioActor = GrowthAudioActor;
		if (growthAudioActor != null && ((UnrealObject)growthAudioActor).IsValid())
		{
			return true;
		}
		if (GrowthAudioActor != null)
		{
			StopGrowthAudio();
		}
		BP_EffectAudio_C bP_EffectAudio_C = ActorSystem.Instance.Get(BP_EffectAudio_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, (AActor)null, true) as BP_EffectAudio_C;
		UAkComponent val = bP_EffectAudio_C?.AkComponent;
		if (val == null || !((UnrealObject)val).IsValid())
		{
			Log.Instance.Warn((ELogModule)33, (ELogAuthor)101, "[PathAdvanceConnectDriver.EnsureGrowthAudioActor] 获取独立音频Actor或AkComponent失败", new ReadOnlySpan<(string, object)>(("PbDataId", (object)PbDataId)));
			if (bP_EffectAudio_C != null)
			{
				ActorSystem.Instance.Put("PathAdvanceConnectDriver.EnsureGrowthAudioActor", (AActor)(object)bP_EffectAudio_C, (TClearFunction)null);
			}
			return false;
		}
		EmptyGrowthAudioLocationOffsets.Empty(true);
		val.SetLocationOffsets(ref EmptyGrowthAudioLocationOffsets);
		((UActorComponent)val).SetComponentTickEnabled(true);
		GrowthAudioActor = bP_EffectAudio_C;
		return true;
	}

	private void UpdateGrowthAudioPosition()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		BP_EffectAudio_C? growthAudioActor = GrowthAudioActor;
		if (growthAudioActor != null && ((UnrealObject)growthAudioActor).IsValid())
		{
			USplineComponent? spline = Spline;
			if (spline != null && ((UnrealObject)spline).IsValid())
			{
				FVectorDouble val = Spline.D_GetLocationAtDistanceAlongSpline(CurrentDistance, (ESplineCoordinateSpace)1);
				((AActor)GrowthAudioActor).D_K2_SetActorLocation(val, false, ref WorldGlobal.SweepHitResult, true);
			}
		}
	}

	private USplineComponent? AcquireSpline(int splineId)
	{
		USplineComponent obj = GameSplineModel.Instance?.LoadAndGetSplineComponent(splineId, PbDataId);
		if (obj != null && !LoadedSplineIds.Contains(splineId))
		{
			LoadedSplineIds.Add(splineId);
		}
		return obj;
	}

	private void RequestScatterClass()
	{
		if (!ScatterClassRequested)
		{
			ScatterClassRequested = true;
			ResourceSystem.Instance.LoadTypeAsync(EBpTypeNameExtensions.ToEnumString((EBpTypeName)34), (Action)(() =>
			{
				ScatterClassReady = true;
			}), "js_undefined");
		}
	}

	private void PreloadPathTextures()
	{
		IConnectorPathAdvanceVasePlantVisual visualConfig = Initiator.VisualConfig;
		List<string> list = ((visualConfig != null) ? visualConfig.PathRtList : null);
		if (list == null)
		{
			return;
		}
		for (int i = 0; i < list.Count; i++)
		{
			string texturePath = list[i];
			if (string.IsNullOrEmpty(texturePath))
			{
				continue;
			}
			int capturedIndex = i;
			ResourceSystem.Instance.LoadAsync<UTexture2D>(texturePath, (Action<UTexture2D, string>)((UTexture2D? asset, string _) =>
			{
				if (asset == null)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("PbDataId", PbDataId);
					buffer[1] = ("PathIndex", capturedIndex);
					buffer[2] = ("TexturePath", texturePath);
					instance.Warn((ELogModule)33, (ELogAuthor)101, "[PathAdvanceConnectDriver.PreloadPathTextures] 加载路径贴图失败，流淌表现将失效", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					GetSegment(capturedIndex).Texture = asset;
					ApplyPathTexture(capturedIndex);
				}
			}), 100, "js_undefined");
		}
	}

	private void ApplyPathTexture(int index)
	{
		ScatterSegment scatterSegment = ((index < ScatterSegments.Count) ? ScatterSegments[index] : null);
		if (scatterSegment?.Texture != null)
		{
			BP_SplineScatter_C? actor = scatterSegment.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid() && scatterSegment.MaterialReady != true)
			{
				scatterSegment.Actor.路径Texture = scatterSegment.Texture;
				scatterSegment.Actor.生成动态材质();
				scatterSegment.Actor.LastGrowthTime = -1f;
				scatterSegment.MaterialReady = true;
			}
		}
	}

	private void ResetGrowthTime(BP_SplineScatter_C actor, float progress)
	{
		actor.LastGrowthTime = -1f;
		actor.CustomTime = progress;
	}

	private ScatterSegment GetSegment(int index)
	{
		while (ScatterSegments.Count <= index)
		{
			ScatterSegments.Add(new ScatterSegment());
		}
		return ScatterSegments[index];
	}

	private void EnsureScatterActor(int index, float initProgress, USplineComponent? spline)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		IConnectorPathAdvanceVasePlantVisual visualConfig = Initiator.VisualConfig;
		if (visualConfig == null || (int)((IConnectorPathAdvanceVisual)visualConfig).Type > 0)
		{
			return;
		}
		BP_SplineScatter_C bP_SplineScatter_C = ((index >= ScatterSegments.Count) ? null : ScatterSegments[index]?.Actor);
		if (bP_SplineScatter_C != null && ((UnrealObject)bP_SplineScatter_C).IsValid())
		{
			ResetGrowthTime(bP_SplineScatter_C, initProgress);
			return;
		}
		if (!ScatterClassReady)
		{
			RequestScatterClass();
			return;
		}
		UObject loadedType = ResourceSystem.Instance.GetLoadedType(EBpTypeNameExtensions.ToEnumString((EBpTypeName)34));
		if (loadedType == null || !((UnrealUObject)loadedType).IsA(UClass.StaticClass()))
		{
			return;
		}
		AActor val = Entity.GetComponent<BaseActorComponent>()?.Owner;
		if (!(ActorSystem.Instance.Spawn(BP_SplineScatter_C.StaticClass(), MathUtils.Instance.DefaultTransformDouble, val) is BP_SplineScatter_C bP_SplineScatter_C2))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", PbDataId);
			buffer[1] = ("PathIndex", index);
			instance.Warn((ELogModule)33, (ELogAuthor)101, "[PathAdvanceConnectDriver.EnsureScatterActor] 生成撒点表现Actor失败", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		((AActor)bP_SplineScatter_C2).SetActorTickEnabled(true);
		((AActor)bP_SplineScatter_C2).SetActorHiddenInGame(false);
		bP_SplineScatter_C2.Spline = spline;
		bP_SplineScatter_C2.运行时生成 = true;
		ResetGrowthTime(bP_SplineScatter_C2, initProgress);
		IConnectorPathAdvanceVasePlantVisual visualConfig2 = Initiator.VisualConfig;
		if (visualConfig2 != null && visualConfig2.ScatterWidth.HasValue)
		{
			bP_SplineScatter_C2.生成宽度 = visualConfig2.ScatterWidth.Value;
		}
		if (visualConfig2 != null && visualConfig2.ScatterDensity.HasValue)
		{
			bP_SplineScatter_C2.生成密度 = visualConfig2.ScatterDensity.Value;
		}
		if (visualConfig2 != null && visualConfig2.SnapToSurface.HasValue)
		{
			bP_SplineScatter_C2.向下吸附表面 = visualConfig2.SnapToSurface.Value;
		}
		if (visualConfig2 != null && visualConfig2.Scale.HasValue)
		{
			bP_SplineScatter_C2.缩放 = visualConfig2.Scale.Value;
		}
		bP_SplineScatter_C2.生成撒点();
		ScatterSegment segment = GetSegment(index);
		segment.Actor = bP_SplineScatter_C2;
		segment.MaterialReady = false;
		ApplyPathTexture(index);
	}

	private void ApplyProgress(int index, float progress)
	{
		BP_SplineScatter_C bP_SplineScatter_C = ((index >= ScatterSegments.Count) ? null : ScatterSegments[index]?.Actor);
		if (bP_SplineScatter_C != null && ((UnrealObject)bP_SplineScatter_C).IsValid())
		{
			bP_SplineScatter_C.CustomTime = progress;
		}
		else if (index == PathIndex)
		{
			EnsureScatterActor(index, progress, Spline);
		}
	}

	private void ResetActorIgnoreCache(ActorIgnoreCache cache)
	{
		cache.Entity = null;
		cache.Actors.Clear();
		cache.Ready = false;
	}

	private void AddEntityActorsToIgnore(UTraceLineElement element, Entity? entity, ActorIgnoreCache cache)
	{
		if (cache.Entity != entity)
		{
			cache.Entity = entity;
			cache.Actors.Clear();
			cache.Ready = false;
		}
		if (entity == null)
		{
			return;
		}
		if (!cache.Ready)
		{
			cache.Actors.Clear();
			SceneItemActorComponent component = entity.GetComponent<SceneItemActorComponent>();
			AActor val = component?.Owner;
			if (val != null)
			{
				cache.Actors.Add(val);
			}
			TArray<AActor> val2 = component?.GetAllActorsInSceneInteractionLevel();
			if (val2 != null)
			{
				for (int i = 0; i < val2.Num(); i++)
				{
					AActor val3 = val2.Get(i);
					if (val3 != null)
					{
						cache.Actors.Add(val3);
					}
				}
				cache.Ready = true;
			}
		}
		bool flag = false;
		foreach (AActor actor in cache.Actors)
		{
			if (((UnrealObject)actor).IsValid())
			{
				((UTraceBaseElement)element).ActorsToIgnore.Add(actor);
			}
			else
			{
				flag = true;
			}
		}
		if (flag)
		{
			cache.Ready = false;
		}
	}

	private (float Dist, string HitActorName) ScanObstacle(float deltaSeconds)
	{
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0222: Unknown result type (might be due to invalid IL or missing references)
		//IL_0227: Unknown result type (might be due to invalid IL or missing references)
		float num = Math.Max(0f, CurrentDistance - 10f);
		float num2 = Math.Min(SplineLength, CurrentDistance + Initiator.AdvanceSpeed * deltaSeconds);
		if (num2 <= num)
		{
			return (Dist: float.PositiveInfinity, HitActorName: "");
		}
		List<float> list = new List<float> { num };
		foreach (float pointDistance in PointDistances)
		{
			if (pointDistance > num && pointDistance < num2)
			{
				list.Add(pointDistance);
			}
		}
		list.Add(num2);
		UTraceLineElement objectTypeElement = TraceElementModel.Instance.GetObjectTypeElement<UTraceLineElement>(ObstacleObjectTypes, (UObject)(object)GlobalData.World, true, true);
		((UTraceBaseElement)objectTypeElement).ActorsToIgnore.Empty(true);
		AddEntityActorsToIgnore(objectTypeElement, Entity, SelfActorIgnoreCache);
		AddEntityActorsToIgnore(objectTypeElement, GetTargetEntity(), TargetActorIgnoreCache);
		foreach (ScatterSegment scatterSegment in ScatterSegments)
		{
			BP_SplineScatter_C? actor = scatterSegment.Actor;
			if (actor != null && ((UnrealObject)actor).IsValid())
			{
				((UTraceBaseElement)objectTypeElement).ActorsToIgnore.Add((AActor)(object)scatterSegment.Actor);
			}
		}
		BP_EffectAudio_C? growthAudioActor = GrowthAudioActor;
		if (growthAudioActor != null && ((UnrealObject)growthAudioActor).IsValid())
		{
			((UTraceBaseElement)objectTypeElement).ActorsToIgnore.Add((AActor)(object)GrowthAudioActor);
		}
		for (int i = 0; i < list.Count - 1; i++)
		{
			float num3 = list[i];
			float num4 = list[i + 1];
			FVectorDouble val = Spline.D_GetLocationAtDistanceAlongSpline(num3, (ESplineCoordinateSpace)1);
			FVectorDouble val2 = Spline.D_GetLocationAtDistanceAlongSpline(num4, (ESplineCoordinateSpace)1);
			((UTraceBaseElement)objectTypeElement).SetStartLocation(val.X, val.Y, val.Z);
			((UTraceBaseElement)objectTypeElement).SetEndLocation(val2.X, val2.Y, val2.Z);
			if (TraceElementCommon.Instance.LineTrace(objectTypeElement, "PathAdvanceConnectDriver.ScanObstacle"))
			{
				UKuroHitResult hitResult = ((UTraceBaseElement)objectTypeElement).HitResult;
				if (hitResult != null && hitResult.bBlockingHit)
				{
					return (Dist: num3 + hitResult.TimeArray.Get(0) * (num4 - num3), HitActorName: hitResult.Actors.Get(0).GetName());
				}
			}
		}
		return (Dist: float.PositiveInfinity, HitActorName: "");
	}
}
