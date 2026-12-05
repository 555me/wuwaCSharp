using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Component;
using AkiClient.Game.Aki.Data.Entity.Struct;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.LevelGamePlay.SplineMoveTask;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.NewWorld.Common.Component;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using UnrealEngine;

namespace CSharpScript.Game.NewWorld.SceneItem;

public class SceneItemTrackGuideComponent : EntityComponent
{
	private enum EUpdateState
	{
		UpdateToSplineStart,
		UpdateToSplineEnd,
		UpdateToFoundation,
		UpdateToStopAtEnd
	}

	private class ButterflyTriggerData : PlayerCommonLogData
	{
		public int i_inst_id;

		public string i_config_id = "";

		public string f_player_pos_x = "";

		public string f_player_pos_y = "";

		public string f_player_pos_z = "";

		public string i_area_id = "";

		public string s_tag = "";
	}

	private const int DISTANCE_SPLINE_FOUNDATION_THRESHOLD = 10000;

	private const int SPLINE_FOUNDATION_SPEED = 150;

	private const int DISTANCE_SQUARE_THRESHOLD = 2500;

	private const int MOVEMENT_SPEED = 600;

	private const int CONFIG_DEFAULT_MOVEMENT_SPEED = 50;

	private const int MAX_MOVEMENT_SPEED = 800;

	private const int NORMAL_RADIUS = 50;

	private const int COMPRESS_RADIUS = 0;

	private SceneItemActorComponent? ActorComp;

	private PerformanceComponent? PerformanceComp;

	private SceneItemMoveComponent? MoveComp;

	private SceneItemPropertyComponent? PropertyComp;

	private Nullable ReachedEndOfSplineType;

	private SceneItemMovementSyncComponent? SyncComp;

	private int? FoundationId;

	private Vector? FoundationOffset;

	private EntityHandle? FoundationEntity;

	private Vector? FoundationLocation;

	private USplineComponent? PathLine;

	private Vector? SplineStartLocation;

	private Vector? SplineEndLocation;

	private float DistanceAlongSpline;

	private int TargetPointIndex;

	private int NumSplinePoints;

	private float SplineLength;

	private float DistanceBetweenLastTwoPointsInverse;

	private List<bool>? WaitConfig;

	private List<float>? SpeedConfig;

	private SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam? SplineMoveParam;

	private bool NeedCheckWait = true;

	private bool IsInRange;

	private EUpdateState UpdateState;

	private bool HasFinished;

	private Vector? DirectionCache;

	private PawnSensoryInfoComponent? PawnSensoryInfo;

	private bool UseCommonEffect;

	private bool CommonEffectInit;

	private bool HasMoveStart;

	private bool ShouldBeMoving;

	private float LastSpeed;

	private Nullable OnlineInteractType;

	private int? DisableHandle;

	private bool HasTriggered;

	private bool HasReportTriggered;

	private int SplineEntityId;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	public override bool NeedTickInternal => true;

	protected override bool OnInitData(IEntityArgs? args = null)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Expected I4, but got Unknown
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Expected Obj, but got Unknown
		object? param = args.GetP1<CreateEntityData>().GetParam<SceneItemTrackGuideComponent>();
		FollowTrackComponent val = (FollowTrackComponent)((param is FollowTrackComponent) ? param : null);
		if (val.SplineEntityId != 0)
		{
			SplineEntityId = val.SplineEntityId;
		}
		IsInRange = false;
		UpdateState = EUpdateState.UpdateToSplineStart;
		HasFinished = false;
		SModelConfig modelConfig = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>().GetModelConfig();
		FGameplayTag value = GameplayTagUtils.GetGameplayTagById(GameplayTagDefine.EGameplayTagId["物体.表现.常驻特效"]).Value;
		UseCommonEffect = (UnrealScriptStructProxy)(object)modelConfig?.常驻特效列表.GetValueOrDefault(value) != (UnrealScriptStructProxy)null;
		EFollowTrackEndType type = val.EndType.Type;
		switch ((int)type)
		{
		case 0:
			FoundationId = null;
			ReachedEndOfSplineType = (EFollowTrackEndType)0;
			break;
		case 1:
		{
			IFollowTrackToFoundation val2 = (IFollowTrackToFoundation)val.EndType;
			FoundationId = val2.FoundationId;
			ReachedEndOfSplineType = (EFollowTrackEndType)1;
			if (val2.FinalOffset != null)
			{
				FoundationOffset = Vector.Create((double)val2.FinalOffset.X.Value, (double)val2.FinalOffset.Y.Value, (double)val2.FinalOffset.Z.Value);
			}
			else
			{
				FoundationOffset = Vector.Create();
			}
			break;
		}
		case 2:
			ReachedEndOfSplineType = (EFollowTrackEndType)2;
			break;
		}
		DistanceAlongSpline = 0f;
		TargetPointIndex = 0;
		NeedCheckWait = true;
		FoundationLocation = Vector.Create();
		SplineStartLocation = Vector.Create();
		SplineEndLocation = Vector.Create();
		DirectionCache = Vector.Create();
		DistanceBetweenLastTwoPointsInverse = 0f;
		PawnSensoryInfo = ((EntityComponent)this).Entity.GetComponent<PawnSensoryInfoComponent>();
		PawnSensoryInfo.SetLogicRange(val.Range);
		AddEvents();
		return true;
	}

	private void AddEvents()
	{
		if (UseCommonEffect)
		{
			EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.OnAddCommonEffect, OnAddCommonEffect);
		}
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.EnterLogicRange, OnEnterLogicRange);
		EventSystem.Instance.AddWithTarget(((EntityComponent)this).Entity, EEventName.LeaveLogicRange, OnLeaveLogicRange);
		EventSystem.Instance.Add(EEventName.ChangeModeFinish, (Action)OnChangeModeFinish);
	}

	private void RemoveEvents()
	{
		if (UseCommonEffect)
		{
			EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.OnAddCommonEffect, OnAddCommonEffect);
		}
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.EnterLogicRange, OnEnterLogicRange);
		EventSystem.Instance.RemoveWithTarget(((EntityComponent)this).Entity, EEventName.LeaveLogicRange, OnLeaveLogicRange);
		EventSystem.Instance.Remove(EEventName.ChangeModeFinish, (Action)OnChangeModeFinish);
	}

	protected override bool OnStart()
	{
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Invalid comparison between Unknown and I4
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		ActorComp = ((EntityComponent)this).Entity.GetComponent<SceneItemActorComponent>();
		if (ActorComp == null)
		{
			Log.Instance.Error((ELogModule)101, (ELogAuthor)30, "[SceneItemTrackGuideComponent] SceneItemPatrolComponent初始化失败 Actor Component Undefined", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		CreatureDataComponent creatureData = ActorComp.CreatureData;
		BaseInfoComponent baseInfo = creatureData.GetBaseInfo();
		if (baseInfo == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("CreatureGenID:", creatureData.GetOwnerId());
			buffer[1] = ("PbDataId:", creatureData.GetPbDataId());
			instance.Error((ELogModule)101, (ELogAuthor)30, "[PawnAdsorbComponent.OnStart] SceneItemPatrolComponent初始化失败 Config Invalid", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		OnlineInteractType = baseInfo.OnlineInteractType;
		if ((int)OnlineInteractType.GetValueOrDefault() == 1)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("CreatureGenID:", creatureData.GetOwnerId());
			buffer2[1] = ("PbDataId:", creatureData.GetPbDataId());
			instance2.Warn((ELogModule)101, (ELogAuthor)30, "[PawnAdsorbComponent.OnStart] 不支持的联机类型配置", (ReadOnlySpan<(string, object)>)buffer2);
			OnlineInteractType = (EOnlineInteractType)0;
		}
		PerformanceComp = ((EntityComponent)this).Entity.GetComponent<PerformanceComponent>();
		PropertyComp = ((EntityComponent)this).Entity.GetComponent<SceneItemPropertyComponent>();
		SyncComp = ((EntityComponent)this).Entity.GetComponent<SceneItemMovementSyncComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<SceneItemMoveComponent>();
		if (GameModeModel.Instance.IsMulti && !LevelGamePlayController.Instance.MultiplayerLimitTypeCheck(OnlineInteractType.Value, bShowTips: false))
		{
			DisableHandle = ((EntityComponent)this).Disable("[SceneItemTrackGuideComponent.OnStart] 联机停止交互");
			return true;
		}
		InitSpline();
		return true;
	}

	protected override void OnActivate()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (GameModeModel.Instance.IsMulti && !LevelGamePlayController.Instance.MultiplayerLimitTypeCheck(OnlineInteractType.Value, bShowTips: false))
		{
			SyncComp?.SetEnableMovementSync(enable: true, "SceneItemTrackGuideComponent OnActivate");
		}
	}

	private void InitSpline()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		USplineComponent val = GameSplineModel.Instance.LoadAndGetSplineComponent(SplineEntityId, ActorComp.CreatureData.GetPbDataId());
		if (val == null)
		{
			return;
		}
		PathLine = val;
		TsGameSplineActor? splineActorBySplineId = GameSplineModel.Instance.GetSplineActorBySplineId(SplineEntityId);
		Vector? splineStartLocation = SplineStartLocation;
		FVectorDouble val2 = val.D_GetLocationAtDistanceAlongSpline(0f, (ESplineCoordinateSpace)1);
		splineStartLocation.FromUeVector(ref val2);
		NumSplinePoints = val.GetNumberOfSplinePoints();
		ISplineType splineData = splineActorBySplineId.SplineData;
		WaitConfig = new List<bool>(NumSplinePoints);
		SpeedConfig = new List<float>(NumSplinePoints);
		List<float> list = new List<float>(NumSplinePoints);
		for (int i = 0; i < NumSplinePoints; i++)
		{
			WaitConfig.Add(!IsSplinePointIgnored(splineData, i));
			list.Add(0f);
		}
		for (int j = 0; j < NumSplinePoints; j++)
		{
			LastSpeed = MathUtils.Instance.Clamp(GetSplinePointMoveSpeed(splineData, j), 50f, 800f);
			SpeedConfig.Add(LastSpeed);
		}
		SplineMoveParam = new SceneItemMoveComponent.SceneItemSplineMoveAtConstantTimeParam(val);
		SceneItemSplineMoveTaskUtils.ParseOldConfigToSplineMoveParam(val, SpeedConfig, list, isRepeat: false, isCycle: false, isKeepLookAt: true, 0f, SplineMoveParam);
		SplineLength = val.GetSplineLength();
		Vector? splineEndLocation = SplineEndLocation;
		val2 = val.D_GetLocationAtSplinePoint(NumSplinePoints - 1, (ESplineCoordinateSpace)1);
		splineEndLocation.FromUeVector(ref val2);
		if (FoundationLocation != null)
		{
			SplineEndLocation.Subtraction(FoundationLocation, DirectionCache);
			if (DirectionCache.SizeSquared() < 10000.0)
			{
				WaitConfig[NumSplinePoints - 1] = false;
				SpeedConfig[NumSplinePoints - 1] = 150f;
				LastSpeed = 150f;
			}
		}
		if (NumSplinePoints >= 2)
		{
			DistanceBetweenLastTwoPointsInverse = SplineLength - val.GetDistanceAlongSplineAtSplinePoint(NumSplinePoints - 2);
			if ((double)DistanceBetweenLastTwoPointsInverse <= 1.0)
			{
				DistanceBetweenLastTwoPointsInverse = 0f;
			}
			else
			{
				DistanceBetweenLastTwoPointsInverse = 1f / DistanceBetweenLastTwoPointsInverse;
			}
		}
	}

	private static bool IsSplinePointIgnored(ISplineType? splineData, int index)
	{
		IButterflySpline val = (IButterflySpline)(object)((splineData is IButterflySpline) ? splineData : null);
		if (val == null)
		{
			IPatrolSpline val2 = (IPatrolSpline)(object)((splineData is IPatrolSpline) ? splineData : null);
			if (val2 != null)
			{
				return val2.Points[index].IgnorePoint == true;
			}
			return false;
		}
		return val.Points[index].IgnorePoint;
	}

	private static float GetSplinePointMoveSpeed(ISplineType? splineData, int index)
	{
		IButterflySpline val = (IButterflySpline)(object)((splineData is IButterflySpline) ? splineData : null);
		int num;
		if (val == null)
		{
			IPatrolSpline val2 = (IPatrolSpline)(object)((splineData is IPatrolSpline) ? splineData : null);
			num = ((val2 == null) ? 800 : val2.Points[index].MoveSpeed);
		}
		else
		{
			num = val.Points[index].MoveSpeed;
		}
		return num;
	}

	protected override void OnTick(float delta)
	{
		if (!HasFinished && (!UseCommonEffect || CommonEffectInit))
		{
			if (UpdateState != EUpdateState.UpdateToSplineEnd)
			{
				UpdateNoSplineMovement(delta);
			}
			else
			{
				UpdateSplineMovement(delta);
			}
		}
	}

	private void UpdateSplineMovement(float delta)
	{
		//IL_0176: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Invalid comparison between Unknown and I4
		USplineComponent? pathLine = PathLine;
		if (pathLine == null || !((UnrealObject)pathLine).IsValid() || SplineMoveParam == null)
		{
			return;
		}
		SceneItemActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.CreatureData.GetRemoveState())
		{
			return;
		}
		if (NeedCheckWait && CheckAndUpdateIfNeedWaiting())
		{
			if (ShouldBeMoving)
			{
				ShouldBeMoving = false;
				SyncComp?.SetEnableMovementSync(enable: false, "SceneItemTrackGuideComponent UpdateSplineMovement MoveStop");
				PerformanceComp.ApplyNiagaraParameters("IsMoving", 0f);
				MoveComp?.StopMove();
			}
			return;
		}
		USplineComponent? pathLine2 = PathLine;
		int targetPointIndex = TargetPointIndex;
		float distanceAlongSplineAtSplinePoint = pathLine2.GetDistanceAlongSplineAtSplinePoint(targetPointIndex);
		SceneItemMoveComponent? moveComp = MoveComp;
		if (moveComp != null && moveComp.IsMoving)
		{
			DistanceAlongSpline = MoveComp.GetDistanceAloneSpline();
		}
		if (!ShouldBeMoving)
		{
			ShouldBeMoving = true;
			PerformanceComp.ApplyNiagaraParameters("IsMoving", 1f);
			if (!HasTriggered)
			{
				HasTriggered = true;
				ReportTrigger();
			}
		}
		((EntityComponent)this).Entity.ChangeTickInterval(0);
		SceneItemMoveComponent? moveComp2 = MoveComp;
		if (moveComp2 == null || !moveComp2.IsMoving)
		{
			SplineMoveParam.StartDis = DistanceAlongSpline;
			SplineMoveParam.EndDis = distanceAlongSplineAtSplinePoint;
			MoveComp?.StartSplineMoveAtConstantTimeImplement(SplineMoveParam, SplineMoveStopCallback);
		}
		if ((int)ReachedEndOfSplineType.GetValueOrDefault() == 1 && PerformanceComp != null && TargetPointIndex == NumSplinePoints - 1)
		{
			float num = (SplineLength - DistanceAlongSpline) * DistanceBetweenLastTwoPointsInverse;
			float value = MathUtils.Instance.Lerp(0f, 50f, num);
			PerformanceComp.ApplyNiagaraParameters("Radius", value);
			PerformanceComp.ApplyNiagaraParameters("IsMoving", 1f);
		}
	}

	private void SplineMoveStopCallback()
	{
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Invalid comparison between Unknown and I4
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Expected I4, but got Unknown
		ShouldBeMoving = false;
		NeedCheckWait = true;
		SyncComp?.CollectSampleAndSend();
		SyncComp?.SetEnableMovementSync(enable: false, "SceneItemTrackGuideComponent SplineMoveStopCallback");
		USplineComponent? pathLine = PathLine;
		if (pathLine == null || !((UnrealObject)pathLine).IsValid())
		{
			return;
		}
		SceneItemActorComponent? actorComp = ActorComp;
		if (actorComp != null && actorComp.CreatureData.GetRemoveState())
		{
			return;
		}
		USplineComponent pathLine2 = PathLine;
		DistanceAlongSpline = pathLine2.GetDistanceAlongSplineAtSplinePoint(TargetPointIndex);
		TargetPointIndex++;
		if (TargetPointIndex > NumSplinePoints - 1)
		{
			TargetPointIndex = NumSplinePoints - 1;
			DistanceAlongSpline = SplineLength;
			switch (ReachedEndOfSplineType)
			{
			case (EFollowTrackEndType)0L:
				UpdateState = EUpdateState.UpdateToSplineStart;
				break;
			case (EFollowTrackEndType)1L:
				UpdateState = EUpdateState.UpdateToFoundation;
				break;
			case (EFollowTrackEndType)2L:
				UpdateState = EUpdateState.UpdateToStopAtEnd;
				break;
			}
		}
		if ((int)ReachedEndOfSplineType.GetValueOrDefault() == 1 && PerformanceComp != null && TargetPointIndex == NumSplinePoints - 1)
		{
			float num = (SplineLength - DistanceAlongSpline) * DistanceBetweenLastTwoPointsInverse;
			float value = MathUtils.Instance.Lerp(0f, 50f, num);
			PerformanceComp.ApplyNiagaraParameters("Radius", value);
			PerformanceComp.ApplyNiagaraParameters("IsMoving", 1f);
		}
	}

	private void UpdateNoSplineMovement(float delta)
	{
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		if (NeedCheckWait && CheckAndUpdateIfNeedWaiting())
		{
			if (ShouldBeMoving)
			{
				ShouldBeMoving = false;
				SyncComp?.CollectSampleAndSend();
				SyncComp?.SetEnableMovementSync(enable: false, "SceneItemTrackGuideComponent UpdateNoSplineMovement MoveStop");
				PerformanceComp.ApplyNiagaraParameters("IsMoving", 0f);
			}
			return;
		}
		if (!ShouldBeMoving)
		{
			ShouldBeMoving = true;
			PerformanceComp.ApplyNiagaraParameters("IsMoving", 1f);
			if (!HasTriggered)
			{
				HasTriggered = true;
				ReportTrigger();
			}
		}
		((EntityComponent)this).Entity.ChangeTickInterval(0);
		switch (UpdateState)
		{
		case EUpdateState.UpdateToSplineStart:
			UpdateToSplineStart(delta);
			if (CheckIfReach(SplineStartLocation))
			{
				OnTrackGuideReset();
			}
			break;
		case EUpdateState.UpdateToFoundation:
			UpdateToFoundation(delta);
			if (CheckIfReach(FoundationLocation))
			{
				ActorComp.SetActorLocation(FoundationLocation.ToUeVector(false));
				OnTrackGuideFinish();
			}
			break;
		case EUpdateState.UpdateToStopAtEnd:
			UpdateToStopAtEnd(delta);
			if (CheckIfReach(SplineEndLocation))
			{
				OnTrackGuideFinish();
			}
			break;
		case EUpdateState.UpdateToSplineEnd:
			break;
		}
	}

	private void UpdateToSplineStart(float delta)
	{
		USplineComponent? pathLine = PathLine;
		if (pathLine != null && ((UnrealObject)pathLine).IsValid())
		{
			SceneItemMoveComponent? moveComp = MoveComp;
			if (moveComp == null || !moveComp.IsMoving)
			{
				double num = Vector.Dist(ActorComp.ActorLocationProxy, SplineStartLocation) / 600.0;
				SyncComp?.SetEnableMovementSync(enable: true, "UpdateNoSplineMovement UpdateToSplineStart");
				MoveComp?.AddMoveTarget(new SceneItemMoveComponent.MoveTarget((IVector)(object)Vector.Create((IVector)(object)SplineStartLocation), (float)num));
				HasMoveStart = true;
			}
		}
	}

	private void UpdateToFoundation(float delta)
	{
		int? foundationId = FoundationId;
		if ((!foundationId.HasValue || foundationId.GetValueOrDefault() == 0) ? true : false)
		{
			return;
		}
		SceneItemMoveComponent? moveComp = MoveComp;
		if (moveComp != null && moveComp.IsMoving)
		{
			return;
		}
		if (FoundationEntity == null)
		{
			EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(FoundationId.Value);
			if (entityByPbDataId == null)
			{
				return;
			}
			BaseActorComponent component = ((Entity)entityByPbDataId.Entity).GetComponent<BaseActorComponent>();
			if (component == null || component.Owner == null)
			{
				return;
			}
			FoundationEntity = entityByPbDataId;
			FoundationLocation.DeepCopy(component.ActorLocationProxy);
			FoundationLocation.AdditionEqual(FoundationOffset);
		}
		double num = Vector.Dist(ActorComp.ActorLocationProxy, FoundationLocation) / (double)LastSpeed;
		SyncComp?.SetEnableMovementSync(enable: true, "UpdateNoSplineMovement UpdateToFoundation");
		MoveComp?.AddMoveTarget(new SceneItemMoveComponent.MoveTarget((IVector)(object)Vector.Create((IVector)(object)FoundationLocation), (float)num));
	}

	private void UpdateToStopAtEnd(float delta)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ActorComp.SetActorLocation(SplineEndLocation.ToUeVector(false));
		SyncComp?.SetEnableMovementSync(enable: true, "UpdateNoSplineMovement UpdateToStopAtEnd");
	}

	private void OnTrackGuideFinish()
	{
		MoveComp?.StopMove();
		SyncComp?.CollectSampleAndSend();
		SyncComp?.SetEnableMovementSync(enable: false, "UpdateNoSplineMovement OnTrackGuideFinish");
		PerformanceComp.ApplyNiagaraParameters("IsMoving", 0f);
		PerformanceComp.ApplyNiagaraParameters("IsDying", 1f);
		HasFinished = true;
		LevelGamePlayController.Instance.EntityFollowTrackRequest(ActorComp.CreatureData.GetCreatureDataId(), (FollowTrackResponse? response, CallbackStatus? _) =>
		{
		});
	}

	private void OnTrackGuideReset()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ActorComp.SetActorLocation(SplineStartLocation.ToUeVector(false));
		UpdateState = EUpdateState.UpdateToSplineEnd;
		DistanceAlongSpline = 0f;
		TargetPointIndex = 0;
		NeedCheckWait = true;
		ShouldBeMoving = false;
		MoveComp?.StopMove();
		SyncComp?.CollectSampleAndSend();
		SyncComp?.SetEnableMovementSync(enable: false, "UpdateNoSplineMovement OnTrackGuideReset");
		HasMoveStart = true;
		PerformanceComp.ApplyNiagaraParameters("IsMoving", 0f);
	}

	private bool CheckAndUpdateIfNeedWaiting()
	{
		USplineComponent? pathLine = PathLine;
		if (pathLine == null || !((UnrealObject)pathLine).IsValid())
		{
			NeedCheckWait = true;
			return true;
		}
		SceneItemPropertyComponent? propertyComp = PropertyComp;
		if (propertyComp != null && propertyComp.IsLocked)
		{
			NeedCheckWait = true;
			return true;
		}
		if (IsInRange && !SceneTeamModel.Instance.IsPhantomTeam)
		{
			NeedCheckWait = false;
			return false;
		}
		if (!HasMoveStart)
		{
			NeedCheckWait = true;
			return true;
		}
		int index = ((TargetPointIndex != 0) ? (TargetPointIndex - 1) : 0);
		NeedCheckWait = WaitConfig[index];
		return NeedCheckWait;
	}

	private bool CheckIfReach(Vector location)
	{
		if (ActorComp == null)
		{
			return false;
		}
		return Vector.DistSquared(ActorComp.ActorLocationProxy, location) <= 2500.0;
	}

	private void OnAddCommonEffect()
	{
		CommonEffectInit = true;
	}

	private void OnEnterLogicRange()
	{
		IsInRange = true;
	}

	private void OnLeaveLogicRange()
	{
		IsInRange = false;
	}

	private void OnChangeModeFinish()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		if (!GameModeModel.Instance.IsMulti)
		{
			int? disableHandle = DisableHandle;
			if (disableHandle.HasValue && disableHandle.GetValueOrDefault() != 0)
			{
				((EntityComponent)this).Enable((int?)DisableHandle.Value, "[SceneItemTrackGuideComponent.OnChangeModeFinish] 单机启用交互");
				DisableHandle = null;
			}
		}
		else if (!LevelGamePlayController.Instance.MultiplayerLimitTypeCheck(OnlineInteractType.Value, bShowTips: false))
		{
			DisableHandle = ((EntityComponent)this).Disable("[SceneItemTrackGuideComponent.OnChangeModeFinish] 联机停止交互");
			Reset();
		}
		else
		{
			int? disableHandle = DisableHandle;
			if (disableHandle.HasValue && disableHandle.GetValueOrDefault() != 0)
			{
				((EntityComponent)this).Enable((int?)DisableHandle.Value, "[SceneItemTrackGuideComponent.OnChangeModeFinish] 联机启用交互");
				DisableHandle = null;
			}
		}
	}

	private void Reset()
	{
		if (!HasFinished)
		{
			OnTrackGuideReset();
		}
	}

	protected override bool OnEnd()
	{
		RemoveEvents();
		if (PathLine != null)
		{
			GameSplineModel.Instance.ReleaseSpline(SplineEntityId, ActorComp.CreatureData.GetPbDataId());
		}
		return true;
	}

	private void ReportTrigger()
	{
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		if (!HasReportTriggered)
		{
			ButterflyTriggerData butterflyTriggerData = new ButterflyTriggerData();
			butterflyTriggerData.event_id = "10";
			butterflyTriggerData.i_inst_id = CreatureModel.Instance.GetInstanceId();
			butterflyTriggerData.i_config_id = ActorComp.CreatureData.GetPbDataId().ToString();
			butterflyTriggerData.f_player_pos_x = ActorComp.ActorLocationProxy.X.ToString();
			butterflyTriggerData.f_player_pos_y = ActorComp.ActorLocationProxy.Y.ToString();
			butterflyTriggerData.f_player_pos_z = ActorComp.ActorLocationProxy.Z.ToString();
			Area value = AreaModel.Instance.AreaInfo.Value;
			butterflyTriggerData.i_area_id = value.AreaId.ToString();
			butterflyTriggerData.s_tag = ActorComp.CreatureData.GetPlayerId() + "|" + ActorComp.CreatureData.GetCreatureDataId();
			LogReportController.Instance.LogReport(butterflyTriggerData);
			HasReportTriggered = true;
		}
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		SceneItemTrackGuideComponent sceneItemTrackGuideComponent = (SceneItemTrackGuideComponent)(object)componentTemplate;
		if (sceneItemTrackGuideComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (sceneItemTrackGuideComponent.PerformanceComp == null)
		{
			PerformanceComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PerformanceComp), "PerformanceComp"))
		{
			return false;
		}
		if (sceneItemTrackGuideComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (sceneItemTrackGuideComponent.PropertyComp == null)
		{
			PropertyComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PropertyComp), "PropertyComp"))
		{
			return false;
		}
		ReachedEndOfSplineType = sceneItemTrackGuideComponent.ReachedEndOfSplineType;
		if (sceneItemTrackGuideComponent.SyncComp == null)
		{
			SyncComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SyncComp), "SyncComp"))
		{
			return false;
		}
		FoundationId = sceneItemTrackGuideComponent.FoundationId;
		if (sceneItemTrackGuideComponent.FoundationOffset == null)
		{
			FoundationOffset = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FoundationOffset), "FoundationOffset"))
		{
			return false;
		}
		if (sceneItemTrackGuideComponent.FoundationEntity == null)
		{
			FoundationEntity = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FoundationEntity), "FoundationEntity"))
		{
			return false;
		}
		if (sceneItemTrackGuideComponent.FoundationLocation == null)
		{
			FoundationLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)FoundationLocation), "FoundationLocation"))
		{
			return false;
		}
		if (sceneItemTrackGuideComponent.PathLine == null)
		{
			PathLine = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PathLine), "PathLine"))
		{
			return false;
		}
		if (sceneItemTrackGuideComponent.SplineStartLocation == null)
		{
			SplineStartLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SplineStartLocation), "SplineStartLocation"))
		{
			return false;
		}
		if (sceneItemTrackGuideComponent.SplineEndLocation == null)
		{
			SplineEndLocation = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SplineEndLocation), "SplineEndLocation"))
		{
			return false;
		}
		DistanceAlongSpline = sceneItemTrackGuideComponent.DistanceAlongSpline;
		TargetPointIndex = sceneItemTrackGuideComponent.TargetPointIndex;
		NumSplinePoints = sceneItemTrackGuideComponent.NumSplinePoints;
		SplineLength = sceneItemTrackGuideComponent.SplineLength;
		DistanceBetweenLastTwoPointsInverse = sceneItemTrackGuideComponent.DistanceBetweenLastTwoPointsInverse;
		if (sceneItemTrackGuideComponent.WaitConfig == null)
		{
			WaitConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)WaitConfig), "WaitConfig"))
		{
			return false;
		}
		if (sceneItemTrackGuideComponent.SpeedConfig == null)
		{
			SpeedConfig = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SpeedConfig), "SpeedConfig"))
		{
			return false;
		}
		if (sceneItemTrackGuideComponent.SplineMoveParam == null)
		{
			SplineMoveParam = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SplineMoveParam), "SplineMoveParam"))
		{
			return false;
		}
		NeedCheckWait = sceneItemTrackGuideComponent.NeedCheckWait;
		IsInRange = sceneItemTrackGuideComponent.IsInRange;
		UpdateState = sceneItemTrackGuideComponent.UpdateState;
		HasFinished = sceneItemTrackGuideComponent.HasFinished;
		if (sceneItemTrackGuideComponent.DirectionCache == null)
		{
			DirectionCache = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)DirectionCache), "DirectionCache"))
		{
			return false;
		}
		if (sceneItemTrackGuideComponent.PawnSensoryInfo == null)
		{
			PawnSensoryInfo = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PawnSensoryInfo), "PawnSensoryInfo"))
		{
			return false;
		}
		UseCommonEffect = sceneItemTrackGuideComponent.UseCommonEffect;
		CommonEffectInit = sceneItemTrackGuideComponent.CommonEffectInit;
		HasMoveStart = sceneItemTrackGuideComponent.HasMoveStart;
		ShouldBeMoving = sceneItemTrackGuideComponent.ShouldBeMoving;
		LastSpeed = sceneItemTrackGuideComponent.LastSpeed;
		OnlineInteractType = sceneItemTrackGuideComponent.OnlineInteractType;
		DisableHandle = sceneItemTrackGuideComponent.DisableHandle;
		HasTriggered = sceneItemTrackGuideComponent.HasTriggered;
		HasReportTriggered = sceneItemTrackGuideComponent.HasReportTriggered;
		SplineEntityId = sceneItemTrackGuideComponent.SplineEntityId;
		return true;
	}
}
