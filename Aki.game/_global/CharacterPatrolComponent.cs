using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.NewWorld.Character.Npc.Controller;
using Google.Protobuf;
using UnrealEngine;

public class CharacterPatrolComponent : EntityComponent
{
	private const double DEFAULT_RANDOM_DISTANCE_MIN = 3000.0;

	private const double DEFAULT_RANDOM_DISTANCE_MAX = 7000.0;

	protected BaseActorComponent? ActorComp;

	protected BaseMoveComponent? MoveComp;

	protected CreatureDataComponent? CreatureData;

	protected Dictionary<long, PatrolRecord>? RecordList;

	protected Dictionary<long, SplineInfo>? SplineInfoList;

	protected PatrolRecord? CurrentPatrol;

	protected SplineInfo? CurrentSplineInfo;

	protected readonly Dictionary<long, HashSet<string>> PauseKeyMap = new Dictionary<long, HashSet<string>>();

	protected PatrolSavedData? ExternalData;

	protected Vector? CacheVector;

	protected Vector? CacheVector2;

	protected bool DebugMode;

	private bool NoRequestServer;

	private FVector2D ScreenPositionRef = new FVector2D(0f, 0f);

	public override bool NeedClearInternal => true;

	public override bool NeedStartInternal => true;

	public override bool NeedActivateInternal => true;

	public override bool NeedEndInternal => true;

	protected override bool OnStart()
	{
		CreatureData = ((EntityComponent)this).Entity.GetComponent<CreatureDataComponent>();
		ActorComp = ((EntityComponent)this).Entity.GetComponent<BaseActorComponent>();
		MoveComp = ((EntityComponent)this).Entity.GetComponent<BaseMoveComponent>();
		RecordList = new Dictionary<long, PatrolRecord>();
		SplineInfoList = new Dictionary<long, SplineInfo>();
		CacheVector = Vector.Create();
		CacheVector2 = Vector.Create();
		return true;
	}

	protected override void OnActivate()
	{
	}

	protected override bool OnEnd()
	{
		if (CurrentPatrol != null && CurrentSplineInfo != null)
		{
			StopPatrol(CurrentSplineInfo.SplineId, noSync: true);
		}
		return true;
	}

	protected override bool OnClear()
	{
		return true;
	}

	public void StartPatrol(int splineId, IPatrolParams config)
	{
		PatrolRecord? currentPatrol = CurrentPatrol;
		if (currentPatrol != null && currentPatrol.IsActive)
		{
			return;
		}
		if (SplineInfoList == null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			buffer[1] = ("SplineId", splineId);
			instance.Error((ELogModule)95, (ELogAuthor)51, "[CharPatrolComp] SplineInfoList未初始化，组件OnStart可能尚未执行", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		SplineInfo splineInfo = (SplineInfoList.TryGetValue(splineId, out SplineInfo value) ? value : InitSplineInfo(splineId, config));
		if (splineInfo == null || !PartitionSplineAndCreateMoveConfig(splineInfo, config))
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("PbDataId", ActorComp?.CreatureData?.GetPbDataId());
			buffer2[1] = ("SplineId", splineId);
			instance2.Error((ELogModule)95, (ELogAuthor)51, "初始化样条失败，无法开始巡逻", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			SetStartPatrol(splineInfo, config);
		}
	}

	public void StartSplineCurvePatrol(int splineId, SplineCurve splineCurve, SplineComponent splineData, IPatrolParams config)
	{
		PatrolRecord? currentPatrol = CurrentPatrol;
		if (currentPatrol != null && currentPatrol.IsActive)
		{
			if (splineId == CurrentSplineInfo.SplineId)
			{
				return;
			}
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			buffer[1] = ("NewSplineId", splineId);
			buffer[2] = ("OldSplineId", CurrentSplineInfo.SplineId);
			instance.Warn((ELogModule)95, (ELogAuthor)51, "[CharPatrolComp] 开启新巡逻时存在未完成的巡逻，停止未完成巡逻", (ReadOnlySpan<(string, object)>)buffer);
			StopPatrol(CurrentSplineInfo.SplineId);
		}
		if (SplineInfoList == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			buffer2[1] = ("SplineId", splineId);
			instance2.Error((ELogModule)95, (ELogAuthor)51, "[CharPatrolComp] SplineInfoList未初始化，组件OnStart可能尚未执行", (ReadOnlySpan<(string, object)>)buffer2);
			return;
		}
		SplineInfo splineInfo = (SplineInfoList.TryGetValue(splineId, out SplineInfo value) ? value : InitSplineInfoWithCurve(splineId, splineCurve, splineData, config, sampling: true));
		if (splineInfo == null || !PartitionSplineAndCreateMoveConfig(splineInfo, config))
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("PbDataId", ActorComp?.CreatureData?.GetPbDataId());
			buffer3[1] = ("SplineId", splineId);
			instance3.Error((ELogModule)95, (ELogAuthor)51, "初始化样条失败，无法开始巡逻", (ReadOnlySpan<(string, object)>)buffer3);
		}
		else
		{
			SetStartPatrol(splineInfo, config);
		}
	}

	private void SetStartPatrol(SplineInfo splineInfo, IPatrolParams config)
	{
		int splineId = splineInfo.SplineId;
		PatrolRecord patrolRecord = new PatrolRecord(config);
		patrolRecord.IsActive = true;
		patrolRecord.PatrolState = EPatrolState.PatrolMove;
		CurrentPatrol = patrolRecord;
		CurrentSplineInfo = splineInfo;
		if (RecordList != null)
		{
			RecordList[splineId] = patrolRecord;
		}
		if (SplineInfoList != null)
		{
			SplineInfoList[splineId] = splineInfo;
		}
		NoRequestServer = config.NoRequestServer == true;
		if (ExternalData != null)
		{
			int splineId2 = ExternalData.SplineId;
			int pointId = ExternalData.PointId;
			EPatrolState state = ExternalData.State;
			if (splineId2 == splineId && state == EPatrolState.WaitSyncEvents)
			{
				CurrentPatrol.LastPointIndex = pointId;
			}
			ExternalData = null;
		}
		int num = GetNextPointIndex();
		switch (config.StartMode)
		{
		case EPatrolStartMode.NearestPoint:
			num = GetNearestPatrolPointIndex();
			break;
		case EPatrolStartMode.NearestDistance:
			num = GetNearestDistancePointIndex();
			break;
		case EPatrolStartMode.RandomPoint:
			num = StartPatrolFromRandomPoint(config);
			break;
		}
		CurrentPatrol.LastPointIndex = num - 1;
		(int, int, bool) segmentInfo = GetSegmentInfo(num);
		MoveCharacterConfig moveCharacterConfig = CurrentSplineInfo.SegmentsMoveConfig[segmentInfo.Item1];
		if (moveCharacterConfig != null)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData?.GetPbDataId());
			buffer[1] = ("Actor", ActorComp?.Owner);
			buffer[2] = ("SplineId", splineId);
			buffer[3] = ("LastPoint", CurrentPatrol?.LastPointIndex);
			instance.Info((ELogModule)95, (ELogAuthor)51, "[CharacterPatrolComp.StartPatrol] 开始样条巡逻", (ReadOnlySpan<(string, object)>)buffer);
			moveCharacterConfig.StartIndex = segmentInfo.Item2;
			moveCharacterConfig.NavigateToStartPos = true;
			MoveComp.MoveAlongPath(moveCharacterConfig, "CharacterPatrolComponent.SetStartPatrol");
			PatrolBeginRequest();
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnPatrolStart, splineId);
		}
	}

	public void PausePatrol(int splineId, string key)
	{
		Dictionary<long, PatrolRecord>? recordList = RecordList;
		PatrolRecord patrolRecord = ((recordList != null && recordList.TryGetValue(splineId, out PatrolRecord value)) ? value : null);
		if (patrolRecord == null)
		{
			return;
		}
		HashSet<string> hashSet = (PauseKeyMap.TryGetValue(splineId, out HashSet<string> value2) ? value2 : null);
		if (hashSet == null)
		{
			hashSet = new HashSet<string>();
			PauseKeyMap[splineId] = hashSet;
		}
		if (hashSet.Contains(key))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", CreatureData?.GetPbDataId());
			buffer[1] = ("SplineId", splineId);
			buffer[2] = ("context", ((object)this).GetType().Name);
			buffer[3] = ("Key", key);
			instance.Warn((ELogModule)95, (ELogAuthor)51, "[CharacterPlanComponent] 重复使用暂停巡逻的Key", (ReadOnlySpan<(string, object)>)buffer);
			return;
		}
		hashSet.Add(key);
		if (hashSet.Count == 1)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("PbDataId", ActorComp?.CreatureData?.GetPbDataId());
			buffer2[1] = ("Actor", ActorComp?.Owner);
			buffer2[2] = ("SplineId", CurrentSplineInfo?.SplineId);
			buffer2[3] = ("LastPoint", CurrentPatrol?.LastPointIndex);
			instance2.Info((ELogModule)95, (ELogAuthor)51, "[CharacterPatrolComp.PausePatrol] 暂停样条巡逻", (ReadOnlySpan<(string, object)>)buffer2);
			patrolRecord.IsActive = false;
			SplineInfo? currentSplineInfo = CurrentSplineInfo;
			if (currentSplineInfo != null && currentSplineInfo.SplineId == splineId)
			{
				MoveComp.StopMoveNew("CharacterPatrolComponent.PausePatrol");
				PatrolEndRequest();
			}
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnPatrolPause, splineId);
		}
	}

	public void ResumePatrol(int splineId, string key)
	{
		PatrolRecord? currentPatrol = CurrentPatrol;
		if (currentPatrol != null && currentPatrol.IsActive)
		{
			return;
		}
		PatrolRecord patrolRecord = RecordList?.GetValueOrDefault(splineId);
		if (patrolRecord != null)
		{
			HashSet<string> valueOrDefault = PauseKeyMap.GetValueOrDefault(splineId);
			if (valueOrDefault == null || !valueOrDefault.Remove(key))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer = default;
				buffer[0] = ("PbDataId", CreatureData?.GetPbDataId());
				buffer[1] = ("SplineId", splineId);
				buffer[2] = ("context", ((object)this).GetType().Name);
				buffer[3] = ("Key", key);
				instance.Warn((ELogModule)95, (ELogAuthor)51, "[CharacterPatrolComp] 继续巡逻使用了未定义的Key", (ReadOnlySpan<(string, object)>)buffer);
			}
			else if (valueOrDefault.Count <= 0)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
				buffer2[0] = ("PbDataId", ActorComp?.CreatureData?.GetPbDataId());
				buffer2[1] = ("Actor", ActorComp?.Owner);
				buffer2[2] = ("SplineId", CurrentSplineInfo?.SplineId);
				buffer2[3] = ("LastPoint", CurrentPatrol?.LastPointIndex);
				instance2.Info((ELogModule)95, (ELogAuthor)51, "[CharacterPatrolComp.ResumePatrol] 继续样条巡逻", (ReadOnlySpan<(string, object)>)buffer2);
				patrolRecord.IsActive = true;
				patrolRecord.PatrolState = EPatrolState.PatrolMove;
				RestoreState(splineId);
				MoveAlongPathWithRecord();
				PatrolBeginRequest();
				EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnPatrolResume, splineId);
			}
		}
	}

	public void StopPatrol(int splineId, bool noSync = false)
	{
		SplineInfo? currentSplineInfo = CurrentSplineInfo;
		if (currentSplineInfo != null && currentSplineInfo.SplineId == splineId)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData?.GetPbDataId());
			buffer[1] = ("Actor", ActorComp?.Owner);
			buffer[2] = ("SplineId", CurrentSplineInfo?.SplineId);
			buffer[3] = ("LastPoint", CurrentPatrol?.LastPointIndex);
			instance.Info((ELogModule)95, (ELogAuthor)51, "[CharacterPatrolComp.StopPatrol] 停止样条巡逻", (ReadOnlySpan<(string, object)>)buffer);
			EventSystem.Instance.EmitWithTarget(((EntityComponent)this).Entity, EEventName.OnPatrolStop, splineId);
			MoveComp.StopMoveNew("CharacterPatrolComponent.StopPatrol");
			if (!noSync)
			{
				PatrolEndRequest();
			}
			ResetState(splineId);
		}
	}

	public PatrolSavedData? SavePatrolData()
	{
		if (ExternalData != null)
		{
			return ExternalData.DeepCopy();
		}
		if (CurrentPatrol != null)
		{
			SplineInfo? currentSplineInfo = CurrentSplineInfo;
			if (currentSplineInfo != null)
			{
				_ = currentSplineInfo.SplineId;
				if (0 == 0)
				{
					return new PatrolSavedData
					{
						SplineId = CurrentSplineInfo.SplineId,
						PointId = GetLastPointRawIndex(),
						State = CurrentPatrol.PatrolState,
						Direction = IsPositiveDirection(),
						PatrolState = (BlackboardController.Instance.GetStringValueByEntity(((ObjectBase)((EntityComponent)this).Entity).Id, "PATROL_STATE") ?? ""),
						ActionIndex = BlackboardController.Instance.GetIntValueByEntity(((ObjectBase)((EntityComponent)this).Entity).Id, "PATROL_ACTION_INDEX").GetValueOrDefault(),
						ActionType = BlackboardController.Instance.GetIntValueByEntity(((ObjectBase)((EntityComponent)this).Entity).Id, "PATROL_ACTION_TYPE").GetValueOrDefault()
					};
				}
			}
		}
		return null;
	}

	public void LoadPatrolData(PatrolSavedData? savedData = null)
	{
		if (savedData != null && savedData.PatrolState != null && !(savedData.PatrolState == ""))
		{
			ExternalData = savedData.DeepCopy();
			BlackboardController.Instance.SetStringValueByEntity(((ObjectBase)((EntityComponent)this).Entity).Id, "PATROL_STATE", savedData.PatrolState);
			BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)((EntityComponent)this).Entity).Id, "PATROL_POINT_INDEX", savedData.PointId);
			BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)((EntityComponent)this).Entity).Id, "PATROL_ACTION_INDEX", savedData.ActionIndex);
			BlackboardController.Instance.SetIntValueByEntity(((ObjectBase)((EntityComponent)this).Entity).Id, "PATROL_ACTION_TYPE", savedData.ActionType);
		}
	}

	public int GetLastPointRawIndex()
	{
		if (CurrentPatrol == null)
		{
			return -1;
		}
		return GetRawIndexInSpline(CurrentPatrol.LastPointIndex);
	}

	public Vector? GetLastPointLocation()
	{
		if (CurrentPatrol == null || CurrentSplineInfo == null)
		{
			return null;
		}
		return CurrentSplineInfo.VirtualSplinePoints[CurrentPatrol.LastPointIndex].Point;
	}

	public int GetCurrentPatrolSplineId()
	{
		if (CurrentPatrol == null || CurrentSplineInfo == null)
		{
			return 0;
		}
		return CurrentSplineInfo.SplineId;
	}

	public bool HasPatrolRecord(long? splineId = null)
	{
		if (!splineId.HasValue)
		{
			return CurrentPatrol != null;
		}
		return RecordList?.ContainsKey(splineId.Value) ?? false;
	}

	public bool GetIsPauseState(long splineId)
	{
		if (PauseKeyMap.TryGetValue(splineId, out HashSet<string> value))
		{
			return value.Count > 0;
		}
		return false;
	}

	public Vector? GetLastPatrolLocation(long splineId)
	{
		PatrolRecord value = null;
		RecordList?.TryGetValue(splineId, out value);
		if (value == null || value.LastPointIndex < 0)
		{
			return null;
		}
		SplineInfo value2 = null;
		SplineInfoList?.TryGetValue(splineId, out value2);
		return value2?.VirtualSplinePoints[value.LastPointIndex].Point;
	}

	public bool IsInPatrol()
	{
		return CurrentPatrol?.IsActive ?? false;
	}

	public bool IsPositiveDirection()
	{
		if (CurrentSplineInfo == null || CurrentPatrol == null)
		{
			return true;
		}
		if (CurrentSplineInfo.IsLoop && CurrentSplineInfo.IsCircle)
		{
			return CurrentPatrol.LastPointIndex < CurrentSplineInfo.SplineComp.PathPoint.Count - 1;
		}
		return true;
	}

	protected void SplineActionRunner(int splineId, int pointIndex, IList<ActionInfo> actions)
	{
		Action<ELevelEventState> finishCallback = (ELevelEventState result) =>
		{
			ResumePatrol(splineId, "ExecuteSplineAction");
		};
		LevelGeneralController.Instance.ExecuteActionsNew(actions, EntityContext.Create(((ObjectBase)((EntityComponent)ActorComp).Entity).Id), finishCallback);
	}

	protected SplineInfo? InitSplineInfo(int splineId, IPatrolParams config)
	{
		GameSplineComponent gameSplineComponent = new GameSplineComponent(splineId);
		if (!TryInitSplineFromAiPatrol(gameSplineComponent) && !gameSplineComponent.InitializeWithSubPoints(splineId) && !gameSplineComponent.Initialize())
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData?.GetPbDataId());
			buffer[1] = ("SplinePbDataId", splineId);
			instance.Error((ELogModule)96, (ELogAuthor)43, "[CharacterPatrolComp.InitSpline] GameSplineComponent初始化失败", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return InitSplineInfoFromSplineComp(gameSplineComponent, config);
	}

	protected SplineInfo? InitSplineInfoWithCurve(int splineId, SplineCurve spline, SplineComponent splineData, IPatrolParams config, bool sampling)
	{
		GameSplineComponent gameSplineComponent = new GameSplineComponent(splineId);
		gameSplineComponent.InitializeWithSplineCurve(spline, splineData, sampling);
		return InitSplineInfoFromSplineComp(gameSplineComponent, config);
	}

	protected SplineInfo? InitSplineInfoFromSplineComp(GameSplineComponent splineComp, IPatrolParams config)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Invalid comparison between Unknown and I4
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Invalid comparison between Unknown and I4
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Invalid comparison between Unknown and I4
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		if ((int)splineComp.Option.Type != 5 && (int)splineComp.Option.Type != 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData?.GetPbDataId());
			buffer[1] = ("SplinePbDataId", splineComp.SplineId);
			instance.Error((ELogModule)96, (ELogAuthor)51, "[CharacterPatrolComp.InitSpline] 非巡逻样条或关卡Ai样条，无法初始化", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		int splineId = splineComp.SplineId;
		SplineInfo splineInfo = new SplineInfo();
		splineInfo.SplineId = splineId;
		ESplineType type = splineComp.Option.Type;
		if ((int)type != 4)
		{
			if ((int)type == 5)
			{
				splineInfo.IsLoop = false;
				splineInfo.IsCircle = false;
				ISplineType option = splineComp.Option;
				ILevelAISpline val = (ILevelAISpline)(object)((option is ILevelAISpline) ? option : null);
				if (val.CycleOption != null && (int)((ILevelAiCycleModeType)val.CycleOption).Type == 0)
				{
					splineInfo.IsLoop = true;
					splineInfo.IsCircle = val.CycleOption.IsCircle;
				}
			}
		}
		else
		{
			splineInfo.IsLoop = false;
			splineInfo.IsCircle = false;
			ISplineType option2 = splineComp.Option;
			IPatrolSpline val2 = (IPatrolSpline)(object)((option2 is IPatrolSpline) ? option2 : null);
			if (val2.CycleOption != null && (int)val2.CycleOption.Type == 0)
			{
				splineInfo.IsLoop = true;
				ICycleModeType cycleOption = val2.CycleOption;
				splineInfo.IsCircle = ((IPatrolCycleLooply)((cycleOption is IPatrolCycleLooply) ? cycleOption : null)).IsCircle;
			}
		}
		if (config.StartPointIndex.HasValue || config.EndPointIndex.HasValue)
		{
			int count = splineComp.PathPoint.Count;
			int num = (config.StartPointIndex.HasValue ? MathUtils.Instance.Clamp(config.StartPointIndex.Value, 0, count - 1) : 0);
			int count2 = (config.EndPointIndex.HasValue ? MathUtils.Instance.Clamp(config.EndPointIndex.Value, 0, count - 1) : (count - 1)) - num + 1;
			splineComp.PathPoint = splineComp.PathPoint.GetRange(num, count2);
		}
		splineInfo.SplineComp = splineComp;
		splineInfo.VirtualSplinePoints = new List<PatrolPoint>(splineComp.PathPoint);
		if (splineInfo.IsCircle && splineInfo.VirtualSplinePoints.Count > 2)
		{
			for (int num2 = splineComp.PathPoint.Count - 2; num2 > 0; num2--)
			{
				splineInfo.VirtualSplinePoints.Add(splineComp.PathPoint[num2]);
			}
		}
		float num3 = float.MaxValue;
		int count3 = splineInfo.VirtualSplinePoints.Count;
		for (int i = 0; i < count3; i++)
		{
			PatrolPoint patrolPoint = splineInfo.VirtualSplinePoints[i];
			double num4 = ((i < count3 - 1) ? Vector.Dist(patrolPoint.Point, splineInfo.VirtualSplinePoints[i + 1].Point) : 3.4028234663852886E+38);
			num3 = (float)Math.Min(num3, Math.Min(num4, patrolPoint.OffsetRadius));
			if (MathUtils.Instance.IsNearlyZero((double)num3, (double?)null))
			{
				num3 = (float)num4;
				continue;
			}
			float randomFloatNumber = MathUtils.Instance.GetRandomFloatNumber(0f, num3);
			Vector val3 = splineInfo.VirtualSplinePoints[i].OffsetNormal ?? Vector.UpVectorProxy;
			if (val3.IsNearlyZero(9.999999747378752E-05))
			{
				num3 = (float)num4;
				continue;
			}
			GetRandomVectorWithNormal(val3, MathUtils.Instance.CommonTempVector);
			MathUtils.Instance.CommonTempVector.Normalize(9.99999993922529E-09);
			MathUtils.Instance.CommonTempVector.MultiplyEqual((double)randomFloatNumber);
			patrolPoint.Point.AdditionEqual(MathUtils.Instance.CommonTempVector);
			num3 = (float)num4;
		}
		return splineInfo;
	}

	protected bool PartitionSplineAndCreateMoveConfig(SplineInfo info, IPatrolParams config)
	{
		if (info.VirtualSplinePoints.Count == 0)
		{
			return false;
		}
		if (info.SegmentsMoveConfig != null)
		{
			return true;
		}
		info.SegmentsMoveConfig = new List<MoveCharacterConfig>();
		int count = info.VirtualSplinePoints.Count;
		List<PatrolPoint> list = new List<PatrolPoint>(count);
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			PatrolPoint patrolPoint = info.VirtualSplinePoints[i];
			list.Add(patrolPoint);
			if (i == count - 1 || (patrolPoint.Actions != null && patrolPoint.Actions.Count != 0))
			{
				CreateMoveConfig(info, list, num, config);
				num += list.Count;
				list.Clear();
			}
		}
		return true;
	}

	protected void CreateMoveConfig(SplineInfo info, List<PatrolPoint> path, int offset, IPatrolParams config)
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Invalid comparison between Unknown and I4
		if (info.SplineComp == null || path.Count == 0)
		{
			return;
		}
		MoveCharacterPoint[] array = new MoveCharacterPoint[path.Count];
		for (int i = 0; i < path.Count; i++)
		{
			int pathIndex = i;
			PatrolPoint point = path[pathIndex];
			MoveCharacterPoint moveCharacterPoint = new MoveCharacterPoint
			{
				Index = pathIndex,
				Position = point.Point,
				Actions = new List<ActionInfo>(),
				MoveState = ((point.MoveState != 0) ? new Nullable((EPatrolMoveState)point.MoveState) : ((Nullable)null)),
				MoveSpeed = point.MoveSpeed,
				PosState = (point.CharPositionState.HasValue ? new ECharPositionState?(GetPosStateType((ECharPositionStateType)(byte)point.CharPositionState.Value)) : ((ECharPositionState?)null)),
				Callback = OnArrivePatrolPoint
			};
			BaseActorComponent? actorComp = ActorComp;
			if ((actorComp == null || actorComp.CreatureData?.IsRole() != true) && (int)moveCharacterPoint.MoveState.GetValueOrDefault() == 3)
			{
				moveCharacterPoint.MoveState = (EPatrolMoveState)2;
			}
			array[pathIndex] = moveCharacterPoint;
			void OnArrivePatrolPoint()
			{
				UpdatePatrolRecord(pathIndex + offset);
				if (point.IsMain && CurrentPatrol?.OnArrivePointHandle != null)
				{
					CurrentPatrol.OnArrivePointHandle(GetRawIndexInSpline(pathIndex + offset));
				}
			}
		}
		ISplineType option = info.SplineComp.Option;
		IPatrolSpline val = (IPatrolSpline)(object)((option is IPatrolSpline) ? option : null);
		bool? flag = ((val != null) ? val.IsNavigation : new bool?(false));
		ISplineType option2 = info.SplineComp.Option;
		IPatrolSpline val2 = (IPatrolSpline)(object)((option2 is IPatrolSpline) ? option2 : null);
		bool? flag2 = ((val2 != null) ? val2.IsFloating : new bool?(false));
		MoveCharacterConfig moveCharacterConfig = new MoveCharacterConfig
		{
			Points = new OneOf<MoveCharacterPoint, IList<MoveCharacterPoint>>((IList<MoveCharacterPoint>)array),
			Navigation = (flag == true),
			IsFly = (config.IsFollowStrictly ?? (flag2 == true)),
			DebugMode = (config.DebugMode == true),
			Loop = false,
			CircleMove = false,
			UsePreviousIndex = false,
			UseNearestPoint = false,
			ReturnFalseWhenNavigationFailed = false,
			NoAsyncPoint = config.NoSyncPoint
		};
		float? turnSpeed = config.TurnSpeed;
		float? turnSpeed2;
		if (!turnSpeed.HasValue)
		{
			ISplineType option3 = info.SplineComp.Option;
			ISplineType obj = ((option3 is IPatrolSpline) ? option3 : null);
			turnSpeed2 = ((obj != null) ? ((IPatrolSpline)obj).TurnSpeed : ((float?)null));
		}
		else
		{
			turnSpeed2 = turnSpeed;
		}
		moveCharacterConfig.TurnSpeed = turnSpeed2;
		moveCharacterConfig.OnResetLocationCallback = config.OnResetLocationCallback;
		MoveCharacterConfig moveCharacterConfig2 = moveCharacterConfig;
		moveCharacterConfig2.Callback = OnSegmentPatrolFinished;
		if (info.SegmentsMoveConfig == null)
		{
			int num = 1;
			List<MoveCharacterConfig> list = new List<MoveCharacterConfig>(num);
			CollectionsMarshal.SetCount(list, num);
			Span<MoveCharacterConfig> span = CollectionsMarshal.AsSpan(list);
			int index = 0;
			span[index] = moveCharacterConfig2;
			info.SegmentsMoveConfig = list;
		}
		else
		{
			info.SegmentsMoveConfig.Add(moveCharacterConfig2);
		}
	}

	protected void UpdatePatrolRecord(int pointIndex)
	{
		PatrolRecord? currentPatrol = CurrentPatrol;
		if (currentPatrol != null && currentPatrol.IsActive)
		{
			PatrolPointReachedRequest(pointIndex);
			if (CurrentSplineInfo.IsLoop && CurrentSplineInfo.IsCircle)
			{
				DirectionChangeRequest(pointIndex);
			}
			CurrentPatrol.LastPointIndex = pointIndex;
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData?.GetPbDataId());
			buffer[1] = ("Actor", ActorComp?.Owner);
			buffer[2] = ("SplineId", CurrentSplineInfo?.SplineId);
			buffer[3] = ("PointIndex", CurrentPatrol.LastPointIndex);
			instance.Info((ELogModule)95, (ELogAuthor)51, "到达点巡逻点", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	protected void OnSegmentPatrolFinished(ELevelEventState result)
	{
		switch (result)
		{
		case ELevelEventState.Failure:
			OnPatrolFinished(ELevelEventState.Failure);
			break;
		case ELevelEventState.Success:
		{
			IList<ActionInfo> pointActionsInternal = GetPointActionsInternal(CurrentPatrol.LastPointIndex);
			if (pointActionsInternal == null || pointActionsInternal.Count == 0)
			{
				MoveCharacterConfig nextPointMoveConfig = GetNextPointMoveConfig();
				if (nextPointMoveConfig == null)
				{
					OnPatrolFinished(ELevelEventState.Success);
					break;
				}
				nextPointMoveConfig.StartIndex = 0;
				nextPointMoveConfig.NavigateToStartPos = false;
				MoveComp.MoveAlongPath(nextPointMoveConfig, "CharacterPatrolComponent.OnSegmentPatrolFinished");
			}
			else
			{
				OnTriggerSplineActions(pointActionsInternal);
			}
			break;
		}
		}
	}

	protected void OnPatrolFinished(ELevelEventState result)
	{
		Action<ELevelEventState>? onPatrolEndHandle = CurrentPatrol.OnPatrolEndHandle;
		StopPatrol(CurrentSplineInfo.SplineId);
		onPatrolEndHandle?.Invoke(result);
	}

	protected void OnTriggerSplineActions(IList<ActionInfo> actions)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Invalid comparison between Unknown and I4
		int splineId = CurrentSplineInfo.SplineId;
		int rawIndexInSpline = GetRawIndexInSpline(CurrentPatrol.LastPointIndex);
		Action<IList<ActionInfo>> onTriggerActionsHandle = CurrentPatrol.OnTriggerActionsHandle;
		CurrentPatrol.PatrolState = EPatrolState.WaitSyncEvents;
		ESplineType type = CurrentSplineInfo.SplineComp.Option.Type;
		if ((int)type != 4)
		{
			if ((int)type == 5)
			{
				onTriggerActionsHandle?.Invoke(actions);
			}
		}
		else
		{
			PausePatrol(splineId, "ExecuteSplineAction");
			onTriggerActionsHandle?.Invoke(actions);
			SplineActionRunner(splineId, rawIndexInSpline, actions);
		}
	}

	protected void MoveAlongPathWithRecord()
	{
		PatrolRecord? currentPatrol = CurrentPatrol;
		if (currentPatrol == null || !currentPatrol.IsActive || CurrentSplineInfo == null)
		{
			return;
		}
		bool flag = CurrentPatrol.PatrolState == EPatrolState.WaitSyncEvents;
		int num = (flag ? CurrentPatrol.LastPointIndex : GetNextPointIndex());
		(int, int, bool) segmentInfo = GetSegmentInfo(num);
		if (!flag && segmentInfo.Item1 == -1)
		{
			(int, int, bool) segmentInfo2 = GetSegmentInfo(CurrentPatrol.LastPointIndex);
			if (segmentInfo2.Item1 != -1 && segmentInfo2.Item3)
			{
				OnPatrolFinished(ELevelEventState.Success);
			}
			return;
		}
		MoveCharacterConfig moveCharacterConfig = CurrentSplineInfo.SegmentsMoveConfig[segmentInfo.Item1];
		moveCharacterConfig.StartIndex = segmentInfo.Item2;
		moveCharacterConfig.NavigateToStartPos = true;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("PbDataId", ActorComp?.CreatureData?.GetPbDataId());
		buffer[1] = ("Actor", ActorComp?.Owner);
		buffer[2] = ("SplineId", CurrentSplineInfo?.SplineId);
		buffer[3] = ("StartIndex", num);
		instance.Info((ELogModule)95, (ELogAuthor)51, "[CharacterPatrolComp.MoveAlongPathWithRecord] 依据历史选择下个目标点", (ReadOnlySpan<(string, object)>)buffer);
		MoveComp.MoveAlongPath(moveCharacterConfig, "CharacterPatrolComponent.MoveAlongPathWithRecord");
	}

	protected void ResetState(long splineId)
	{
		RecordList?.Remove(splineId);
		PauseKeyMap.Remove(splineId);
		if (splineId == CurrentSplineInfo?.SplineId)
		{
			CurrentPatrol = null;
			CurrentSplineInfo = null;
		}
	}

	protected bool RestoreState(long splineId)
	{
		if (RestorePatrolState(splineId))
		{
			return RestoreSplineState(splineId);
		}
		return false;
	}

	protected bool RestorePatrolState(long splineId)
	{
		Dictionary<long, PatrolRecord>? recordList = RecordList;
		PatrolRecord patrolRecord = ((recordList != null && recordList.TryGetValue(splineId, out PatrolRecord value)) ? value : null);
		if (patrolRecord == null)
		{
			return false;
		}
		CurrentPatrol = patrolRecord;
		return true;
	}

	protected bool RestoreSplineState(long splineId)
	{
		Dictionary<long, SplineInfo>? splineInfoList = SplineInfoList;
		SplineInfo splineInfo = ((splineInfoList != null && splineInfoList.TryGetValue(splineId, out SplineInfo value)) ? value : null);
		if (splineInfo == null)
		{
			return false;
		}
		CurrentSplineInfo = splineInfo;
		return true;
	}

	protected void PatrolBeginRequest()
	{
		if (CreatureData.IsMonster() && !NoRequestServer)
		{
			EntityPatrolStartRequest val = EntityPatrolStartRequest.Create();
			val.EntityId = MathUtils.Instance.NumberToLong(CreatureData.GetCreatureDataId());
			val.Dir = CurrentPatrol.LastPointIndex < CurrentSplineInfo.SplineComp.PathPoint.Count - 1;
			Net.Instance.Call((ERequestMessageId)26715, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
		}
	}

	protected void PatrolEndRequest()
	{
		if (CreatureData.IsMonster() && !NoRequestServer)
		{
			EntityPatrolStopRequest val = EntityPatrolStopRequest.Create();
			val.EntityId = MathUtils.Instance.NumberToLong(CreatureData.GetCreatureDataId());
			Net.Instance.Call((ERequestMessageId)24266, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
		}
	}

	protected void DirectionChangeRequest(int pointIndex)
	{
		if (CreatureData.IsMonster() && !NoRequestServer)
		{
			if (pointIndex == 0)
			{
				Log.Instance.Info((ELogModule)95, (ELogAuthor)51, "往返式巡逻：回到起点", new ReadOnlySpan<(string, object)>(("PbDataID", (object)ActorComp.CreatureData.GetPbDataId())));
				EntityPatrolChangeDirRequest val = EntityPatrolChangeDirRequest.Create();
				val.EntityId = MathUtils.Instance.NumberToLong(CreatureData.GetCreatureDataId());
				val.Dir = true;
				Net.Instance.Call((ERequestMessageId)16389, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
			}
			else if (pointIndex == CurrentSplineInfo.SplineComp.PathPoint.Count - 1)
			{
				Log.Instance.Info((ELogModule)95, (ELogAuthor)51, "往返式巡逻：走到终点", new ReadOnlySpan<(string, object)>(("PbDataID", (object)ActorComp.CreatureData.GetPbDataId())));
				EntityPatrolChangeDirRequest val2 = EntityPatrolChangeDirRequest.Create();
				val2.EntityId = MathUtils.Instance.NumberToLong(ActorComp.CreatureData.GetCreatureDataId());
				val2.Dir = false;
				Net.Instance.Call((ERequestMessageId)16389, (IMessage)(object)val2, (Action<IMessage, CallbackStatus>)null, 0);
			}
		}
	}

	protected void PatrolPointReachedRequest(int pointIndex)
	{
		if (CreatureData.IsMonster() && !NoRequestServer && IsPatrolWithAiConfig() && CurrentSplineInfo?.VirtualSplinePoints != null && CurrentPatrol != null && pointIndex >= 0 && pointIndex < CurrentSplineInfo.VirtualSplinePoints.Count && CurrentSplineInfo.VirtualSplinePoints[pointIndex].IsMain)
		{
			MonsterPatrolPointReachedRequest val = MonsterPatrolPointReachedRequest.Create();
			val.EntityId = MathUtils.Instance.NumberToLong(CreatureData.GetCreatureDataId());
			val.SplineEntityConfigId = CurrentSplineInfo.SplineId;
			val.Index = GetRawIndexInSpline(pointIndex);
			Net.Instance.Call((ERequestMessageId)27779, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)null, 0);
		}
	}

	protected (int SegmentIndex, int IndexInSegment, bool IsEnd) GetSegmentInfo(int pointIndex)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSplineInfo?.SegmentsMoveConfig == null || pointIndex < 0 || pointIndex >= CurrentSplineInfo.VirtualSplinePoints.Count)
		{
			return (SegmentIndex: -1, IndexInSegment: -1, IsEnd: false);
		}
		int num = 0;
		int count = CurrentSplineInfo.SegmentsMoveConfig.Count;
		for (int i = 0; i < count; i++)
		{
			int num2 = ((MoveCharacterPoint[])(IList<MoveCharacterPoint>)CurrentSplineInfo.SegmentsMoveConfig[i].Points).Length;
			if (pointIndex >= num && pointIndex < num + num2)
			{
				return (SegmentIndex: i, IndexInSegment: pointIndex - num, IsEnd: pointIndex - num == num2 - 1);
			}
			num += num2;
		}
		return (SegmentIndex: -1, IndexInSegment: -1, IsEnd: false);
	}

	public IList<ActionInfo>? GetPointActions(int pointIndex)
	{
		if (CurrentSplineInfo?.SplineComp?.MainPointIndexArray == null || pointIndex < 0 || pointIndex >= CurrentSplineInfo.SplineComp.MainPointIndexArray.Count)
		{
			return null;
		}
		int pointIndex2 = CurrentSplineInfo.SplineComp.MainPointIndexArray[pointIndex];
		return GetPointActionsInternal(pointIndex2);
	}

	protected IList<ActionInfo>? GetPointActionsInternal(int pointIndex)
	{
		if (CurrentSplineInfo?.VirtualSplinePoints == null || pointIndex < 0 || pointIndex >= CurrentSplineInfo.VirtualSplinePoints.Count)
		{
			return null;
		}
		return CurrentSplineInfo.VirtualSplinePoints[pointIndex].Actions;
	}

	protected int GetNearestPatrolPointIndex()
	{
		SplineInfo? currentSplineInfo = CurrentSplineInfo;
		if (currentSplineInfo != null && currentSplineInfo.VirtualSplinePoints?.Count == 0)
		{
			Log.Instance.Error((ELogModule)95, (ELogAuthor)51, "获取最近点失败", new ReadOnlySpan<(string, object)>(("PbDataId", (object)ActorComp.CreatureData.GetPbDataId())));
			return 0;
		}
		List<PatrolPoint> virtualSplinePoints = CurrentSplineInfo.VirtualSplinePoints;
		int result = 0;
		double num = double.MaxValue;
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		Vector val = Vector.Create();
		Vector val2 = Vector.Create();
		for (int i = 0; i < virtualSplinePoints.Count - 1; i++)
		{
			val.DeepCopy(virtualSplinePoints[i].Point);
			val2.DeepCopy(virtualSplinePoints[i + 1].Point);
			CacheVector.Set(val2.X, val2.Y, val2.Z);
			CacheVector.Subtraction(val, CacheVector);
			double num2 = CacheVector.Size();
			CacheVector2.Set(actorLocationProxy.X, actorLocationProxy.Y, actorLocationProxy.Z);
			CacheVector2.Subtraction(val2, CacheVector2);
			if (CacheVector.DotProduct(CacheVector2) > 0.0)
			{
				continue;
			}
			CacheVector2.Set(actorLocationProxy.X, actorLocationProxy.Y, actorLocationProxy.Z);
			CacheVector2.Subtraction(val, CacheVector2);
			bool flag = false;
			if (CacheVector.DotProduct(CacheVector2) < 0.0)
			{
				if (i != 0)
				{
					continue;
				}
				flag = true;
			}
			if (!(CacheVector.DotProduct(ActorComp.ActorForwardProxy) < 0.0))
			{
				CacheVector.CrossProduct(CacheVector2, CacheVector);
				double num3 = CacheVector.Size() / num2;
				if (num3 < num)
				{
					num = num3;
					result = (flag ? i : (i + 1));
				}
			}
		}
		if (num == double.MaxValue)
		{
			for (int j = 0; j < virtualSplinePoints.Count; j++)
			{
				double num4 = Vector.DistSquared(actorLocationProxy, virtualSplinePoints[j].Point);
				if (num4 < num)
				{
					result = j;
					num = num4;
				}
			}
		}
		return result;
	}

	protected int GetNearestDistancePointIndex()
	{
		SplineInfo? currentSplineInfo = CurrentSplineInfo;
		if (currentSplineInfo != null && currentSplineInfo.VirtualSplinePoints?.Count == 0)
		{
			Log.Instance.Error((ELogModule)95, (ELogAuthor)51, "获取最近点失败", new ReadOnlySpan<(string, object)>(("PbDataId", (object)ActorComp.CreatureData.GetPbDataId())));
			return 0;
		}
		List<PatrolPoint> virtualSplinePoints = CurrentSplineInfo.VirtualSplinePoints;
		int result = 0;
		double num = double.MaxValue;
		Vector actorLocationProxy = ActorComp.ActorLocationProxy;
		for (int i = 0; i < virtualSplinePoints.Count; i++)
		{
			double num2 = Vector.DistSquared(actorLocationProxy, virtualSplinePoints[i].Point);
			if (num2 < num)
			{
				result = i;
				num = num2;
			}
		}
		return result;
	}

	protected int StartPatrolFromRandomPoint(IPatrolParams config)
	{
		//IL_0319: Unknown result type (might be due to invalid IL or missing references)
		List<PatrolPoint> list = CurrentSplineInfo?.VirtualSplinePoints;
		if (list == null || list.Count == 0)
		{
			Log.Instance.Error((ELogModule)95, (ELogAuthor)51, "随机起始点失败，无样条点", new ReadOnlySpan<(string, object)>(("PbDataId", (object)ActorComp.CreatureData.GetPbDataId())));
			return 0;
		}
		double num = ((config.RandomDistanceRange != null && config.RandomDistanceRange.Count > 0) ? config.RandomDistanceRange[0] : 3000.0);
		double num2 = ((config.RandomDistanceRange != null && config.RandomDistanceRange.Count > 1) ? config.RandomDistanceRange[1] : 7000.0);
		Vector val = Global.BaseCharacter?.CharacterActorComponent?.ActorLocationProxy;
		if (val == null)
		{
			Log.Instance.Warn((ELogModule)95, (ELogAuthor)51, "随机起始点失败，无法获取玩家位置", new ReadOnlySpan<(string, object)>(("PbDataId", (object)ActorComp.CreatureData.GetPbDataId())));
			return 0;
		}
		List<(int, double)> list2 = new List<(int, double)>();
		for (int i = 0; i < list.Count; i++)
		{
			double num3 = Vector.Dist(val, list[i].Point);
			if (!(num3 > num2) && (!(num3 < num) || !IsPointInCameraFrustum(list[i].Point)))
			{
				double num4 = 0.0;
				if (i > 0)
				{
					num4 += Vector.Dist(list[i - 1].Point, list[i].Point);
				}
				if (i < list.Count - 1)
				{
					num4 += Vector.Dist(list[i].Point, list[i + 1].Point);
				}
				if (num4 <= 0.0)
				{
					num4 = 1.0;
				}
				list2.Add((i, num4));
			}
		}
		if (list2.Count == 0)
		{
			Log.Instance.Warn((ELogModule)95, (ELogAuthor)51, "随机起始点：无符合条件的候选点，回退到第0个点", new ReadOnlySpan<(string, object)>(("PbDataId", (object)ActorComp.CreatureData.GetPbDataId())));
			return 0;
		}
		double num5 = 0.0;
		foreach (var item in list2)
		{
			num5 += item.Item2;
		}
		double num6 = (double)MathUtils.Instance.GetRandomFloatNumber(0f, 1f) * num5;
		int num7 = list2[0].Item1;
		foreach (var item2 in list2)
		{
			num6 -= item2.Item2;
			if (num6 <= 0.0)
			{
				(num7, _) = item2;
				break;
			}
		}
		ActorComp.SetActorLocation(list[num7].Point.ToUeVector(false), "CharacterPatrolComponent.StartPatrolFromRandomPoint");
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
		buffer[1] = ("SplineId", CurrentSplineInfo?.SplineId);
		buffer[2] = ("PointIndex", num7);
		buffer[3] = ("CandidateCount", list2.Count);
		instance.Info((ELogModule)95, (ELogAuthor)51, "[CharacterPatrolComp] 随机起始点巡逻", (ReadOnlySpan<(string, object)>)buffer);
		if (CurrentSplineInfo.IsCircle && CurrentSplineInfo.IsLoop && MathUtils.Instance.GetRandomFloatNumber(0f, 1f) < 0.5f)
		{
			return GetSymmetryPointIndex(num7);
		}
		return num7;
	}

	protected bool IsPointInCameraFrustum(Vector point)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			return false;
		}
		FVectorDouble val = point.ToUeVector(false);
		return UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref ScreenPositionRef, false);
	}

	protected int GetRawIndexInSpline(int index)
	{
		if (CurrentSplineInfo == null)
		{
			return -1;
		}
		int count = CurrentSplineInfo.SplineComp.PathPoint.Count;
		int count2 = CurrentSplineInfo.VirtualSplinePoints.Count;
		if (index < 0 || index >= count2 || count == 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("PbDataId", ActorComp?.CreatureData.GetPbDataId());
			buffer[1] = ("SplineId", CurrentSplineInfo?.SplineId);
			instance.Error((ELogModule)96, (ELogAuthor)51, "[CharacterPatrolComp.GetRawIndexInSpline] 索引越界", (ReadOnlySpan<(string, object)>)buffer);
			return -1;
		}
		int value = ((index < count) ? index : (2 * count - 2 - index));
		value = Math.Clamp(value, 0, count - 1);
		return CurrentSplineInfo.SplineComp.GetLastMainPointIndex(value);
	}

	protected int GetNextPointIndex(int? pointIndex = null)
	{
		if (CurrentPatrol == null || CurrentSplineInfo == null)
		{
			return -1;
		}
		int num = pointIndex ?? CurrentPatrol.LastPointIndex;
		if (num == CurrentSplineInfo.VirtualSplinePoints.Count - 1 && !CurrentSplineInfo.IsLoop)
		{
			return -1;
		}
		return (num + 1) % CurrentSplineInfo.VirtualSplinePoints.Count;
	}

	protected MoveCharacterConfig? GetNextPointMoveConfig()
	{
		if (CurrentPatrol == null)
		{
			return null;
		}
		if (CurrentSplineInfo?.SegmentsMoveConfig == null)
		{
			return null;
		}
		int nextPointIndex = GetNextPointIndex();
		(int, int, bool) segmentInfo = GetSegmentInfo(nextPointIndex);
		if (segmentInfo.Item1 == -1)
		{
			return null;
		}
		return CurrentSplineInfo.SegmentsMoveConfig[segmentInfo.Item1];
	}

	protected int GetSymmetryPointIndex(int pointIndex)
	{
		SplineInfo? currentSplineInfo = CurrentSplineInfo;
		if (currentSplineInfo != null && currentSplineInfo.IsLoop)
		{
			SplineInfo? currentSplineInfo2 = CurrentSplineInfo;
			if (currentSplineInfo2 != null && currentSplineInfo2.IsCircle)
			{
				if (pointIndex == 0)
				{
					return pointIndex;
				}
				return CurrentSplineInfo.VirtualSplinePoints.Count - pointIndex;
			}
		}
		return -1;
	}

	protected ECharPositionState GetPosStateType(ECharPositionStateType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I4
		if ((int)type != 0)
		{
			if ((int)type == 2)
			{
				return ECharPositionState.Air;
			}
			return ECharPositionState.Ground;
		}
		return ECharPositionState.Ground;
	}

	protected void GetRandomVectorWithNormal(Vector normal, Vector outVector)
	{
		if (!normal.IsNearlyZero(9.999999747378752E-05))
		{
			double num = Math.Abs(normal.X);
			double num2 = Math.Abs(normal.Y);
			double num3 = Math.Abs(normal.Z);
			if (num <= num2 && num <= num3)
			{
				CacheVector.Set(1.0, 0.0, 0.0);
			}
			else if (num2 <= num3)
			{
				CacheVector.Set(0.0, 1.0, 0.0);
			}
			else
			{
				CacheVector.Set(0.0, 0.0, 1.0);
			}
			CacheVector.CrossProduct(normal, CacheVector);
			CacheVector.Normalize(9.99999993922529E-09);
			CacheVector2.CrossProduct(normal, CacheVector);
			CacheVector2.Normalize(9.99999993922529E-09);
			double num4 = (double)(MathUtils.Instance.GetRandomFloatNumber(0f, 1f) * 2f) * Math.PI;
			double num5 = Math.Cos(num4);
			double num6 = Math.Sin(num4);
			outVector.Set(num5 * CacheVector.X + num6 * CacheVector2.X, num5 * CacheVector.Y + num6 * CacheVector2.Y, num5 * CacheVector.Z + num6 * CacheVector2.Z);
		}
	}

	protected bool TryInitSplineFromAiPatrol(GameSplineComponent splineComp)
	{
		AiPatrolController aiPatrolController = ((EntityComponent)this).Entity.GetComponent<CharacterAiComponent>()?.AiController.AiPatrol;
		if (aiPatrolController?.AllPatrolPoints == null || aiPatrolController.AllPatrolPoints.Count == 0)
		{
			return false;
		}
		if (!splineComp.InitializeWithSubPoints(CreatureData.GetPbDataId()))
		{
			return false;
		}
		splineComp.PathPoint.Clear();
		foreach (PatrolPoint allPatrolPoint in aiPatrolController.AllPatrolPoints)
		{
			splineComp.PathPoint.Add(allPatrolPoint);
		}
		splineComp.MainPointIndexArray = new List<int>();
		for (int i = 0; i < splineComp.PathPoint.Count; i++)
		{
			if (splineComp.PathPoint[i].IsMain)
			{
				splineComp.MainPointIndexArray.Add(i);
			}
		}
		return true;
	}

	protected bool IsPatrolWithAiConfig()
	{
		AiPatrolController aiPatrolController = ((EntityComponent)this).Entity.GetComponent<CharacterAiComponent>()?.AiController.AiPatrol;
		if (aiPatrolController?.AllPatrolPoints == null || aiPatrolController.AllPatrolPoints.Count == 0)
		{
			return false;
		}
		return true;
	}

	public override bool ClearComponent(EntityComponent componentTemplate)
	{
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		if (!((EntityComponent)this).ClearComponent(componentTemplate))
		{
			return false;
		}
		CharacterPatrolComponent characterPatrolComponent = (CharacterPatrolComponent)(object)componentTemplate;
		if (characterPatrolComponent.ActorComp == null)
		{
			ActorComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ActorComp), "ActorComp"))
		{
			return false;
		}
		if (characterPatrolComponent.MoveComp == null)
		{
			MoveComp = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)MoveComp), "MoveComp"))
		{
			return false;
		}
		if (characterPatrolComponent.CreatureData == null)
		{
			CreatureData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CreatureData), "CreatureData"))
		{
			return false;
		}
		if (characterPatrolComponent.RecordList == null)
		{
			RecordList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)RecordList), "RecordList"))
		{
			return false;
		}
		if (characterPatrolComponent.SplineInfoList == null)
		{
			SplineInfoList = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)SplineInfoList), "SplineInfoList"))
		{
			return false;
		}
		if (characterPatrolComponent.CurrentPatrol == null)
		{
			CurrentPatrol = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentPatrol), "CurrentPatrol"))
		{
			return false;
		}
		if (characterPatrolComponent.CurrentSplineInfo == null)
		{
			CurrentSplineInfo = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CurrentSplineInfo), "CurrentSplineInfo"))
		{
			return false;
		}
		if (characterPatrolComponent.PauseKeyMap != null && !((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)PauseKeyMap), "PauseKeyMap"))
		{
			return false;
		}
		if (characterPatrolComponent.ExternalData == null)
		{
			ExternalData = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)ExternalData), "ExternalData"))
		{
			return false;
		}
		if (characterPatrolComponent.CacheVector == null)
		{
			CacheVector = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheVector), "CacheVector"))
		{
			return false;
		}
		if (characterPatrolComponent.CacheVector2 == null)
		{
			CacheVector2 = null;
		}
		else if (!((EntityComponent)this).CheckClearObject(EntityComponentSystem.ClearObject((object)CacheVector2), "CacheVector2"))
		{
			return false;
		}
		DebugMode = characterPatrolComponent.DebugMode;
		NoRequestServer = characterPatrolComponent.NoRequestServer;
		ScreenPositionRef = characterPatrolComponent.ScreenPositionRef;
		return true;
	}

	public CharacterPatrolComponent()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
	}
}
