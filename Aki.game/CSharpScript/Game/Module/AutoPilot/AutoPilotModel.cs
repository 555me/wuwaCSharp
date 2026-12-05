using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Infrastructure;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.Transport;
using CSharpScript.Game.NewWorld.Vehicle.Motorcycle;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoPilot;

[Model(0)]
public class AutoPilotModel : ModelBase
{
	private bool IsInAutoPilotInner;

	private bool IsInMovieModeInner;

	private MarkItem? TrackingMarkItem;

	private AutoPilotFindPathResult? FindPathResult;

	private AutoPilotCirclePathResult? CirclePathResult;

	private double PlayerToTargetDistanceThreshold;

	private double SplineDistanceThreshold;

	private int SkillHighLightTime = -1;

	private int EnterMovieModeTimeThreshold;

	private double EnterMovieModeDistanceThreshold;

	private int CanSkipTimeThreshold;

	private double CanSkipDistanceThreshold;

	private double AutoPilotTime;

	private AutoPilotDefine.IAutoPilotTrackingData? TrackingData;

	private bool IsCanShowSkipBtn;

	public bool IsDebugMode;

	public bool IsSkipConfirmBoxShow = true;

	public readonly Dictionary<int, AutoPilotDefine.IAutoPilotCircles> MapIdToCirclePathMap = new Dictionary<int, AutoPilotDefine.IAutoPilotCircles>();

	public int EnterCircleRoadId;

	private readonly AutoPilotDefine.IEnableAutoPilot EnableAutoPilot = new EnableAutoPilot
	{
		Value = AutoPilotDefine.EEnableAutoPilot.Disable
	};

	public float RideShareBtnProgress;

	public bool HideQuickTransferConfirmBox;

	public bool IsAllowExitByMove;

	public List<int> DebugRoadWayIds = new List<int>();

	public int DebugCircleId;

	public Vector LastActorLocation = Vector.Create();

	public MotorcycleSplineMoveComponent? SplineMoveComp;

	public bool IsSummonWaitingEnterVehicle;

	private AutoPilotDefine.EAutoPilotState AutoPilotState;

	public Entity? VehicleEntity;

	public CustomPromise<bool>? ExitMovieModeWithRideShareQuitPromise;

	public CustomPromise<bool>? EnterRideSharePromise;

	public double HighLightSampleDist;

	public double AutoPilotRoadWayWidthOffset;

	public double AutoPilotExitHorizontalDistThreshold;

	public double AutoPilotExitVerticalDistThreshold;

	public List<string> MovieModeCameraRowNameArray = new List<string>();

	public double AutoPilotStuckSpeedThreshold;

	public double AutoPilotStuckTimeThreshold;

	public double AutoPilotStuckStepDistance;

	private int AutoPilotAreaIdInner;

	private static AutoPilotModel? _Instance;

	public CharacterActorComponent? ActorComp
	{
		get
		{
			SceneTeamModel instance = SceneTeamModel.Instance;
			if (instance == null)
			{
				return null;
			}
			EntityHandle? getCurrentEntity = instance.GetCurrentEntity;
			if (getCurrentEntity == null)
			{
				return null;
			}
			WorldEntity? entity = getCurrentEntity.Entity;
			if (entity == null)
			{
				return null;
			}
			return ((Entity)entity).GetComponent<CharacterActorComponent>();
		}
	}

	public int AutoPilotAreaId
	{
		get
		{
			return AutoPilotAreaIdInner;
		}
		set
		{
			if (AutoPilotAreaIdInner != value)
			{
				if (TrackingData != null)
				{
					SetTrackingMarkItem(null);
				}
				AutoPilotAreaIdInner = value;
			}
		}
	}

	public static AutoPilotModel Instance => _Instance;

	protected override bool OnInit()
	{
		InitParameters();
		AddEvents();
		return true;
	}

	private void AddEvents()
	{
		EventSystem.Instance.Add<ITrackData>(EEventName.UnTrackMark, OnUnTrackMark);
		EventSystem.Instance.Add<bool, bool>(EEventName.OnMovieMotorRideSharingModeChangeResponse, OnMovieMotorRideSharingModeChangeResponse);
	}

	private void InitParameters()
	{
		PlayerToTargetDistanceThreshold = Math.Pow(ConfigCommonParamById.GetIntConfig("AutoPilotPlayerToTargetDistanceThreshold").GetValueOrDefault(), 2.0);
		SplineDistanceThreshold = ConfigCommonParamById.GetIntConfig("AutoPilotSplineDistanceThreshold").GetValueOrDefault();
		SkillHighLightTime = ConfigCommonParamById.GetIntConfig("AutoPilotSkillHighLightTime") ?? (-1);
		EnterMovieModeTimeThreshold = ConfigCommonParamById.GetIntConfig("AutoPilotEnterMovieModeTimeThreshold").GetValueOrDefault();
		EnterMovieModeDistanceThreshold = Math.Pow(ConfigCommonParamById.GetIntConfig("AutoPilotEnterMovieModeDistanceThreshold").GetValueOrDefault(), 2.0);
		CanSkipTimeThreshold = ConfigCommonParamById.GetIntConfig("AutoPilotCanSkipTimeThreshold").GetValueOrDefault();
		CanSkipDistanceThreshold = Math.Pow(ConfigCommonParamById.GetIntConfig("AutoPilotCanSkipDistanceThreshold").GetValueOrDefault(), 2.0);
		IsAllowExitByMove = ConfigCommonParamById.GetBoolConfig("AutoPilotExitByMove") == true;
		AutoPilotRoadWayWidthOffset = ConfigCommonParamById.GetIntConfig("AutoPilotRoadWayWidthOffset").GetValueOrDefault();
		AutoPilotExitHorizontalDistThreshold = Math.Pow(ConfigCommonParamById.GetIntConfig("AutoPilotExitHorizontalDistanceThreshold") ?? 1800, 2.0);
		AutoPilotExitVerticalDistThreshold = ConfigCommonParamById.GetIntConfig("AutoPilotExitVerticalDistanceThreshold") ?? 1200;
		HighLightSampleDist = AutoPilotDefine.HIGHLIGHTLINEDISTANCEINTERVAL;
		IReadOnlyList<string> stringArrayConfig = ConfigCommonParamById.GetStringArrayConfig("AutoPilotMovieCameraRowName");
		if (stringArrayConfig != null)
		{
			foreach (string item in stringArrayConfig)
			{
				MovieModeCameraRowNameArray.Add(item);
			}
		}
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("AutoPilotStuckSpeedThreshold").GetValueOrDefault();
		AutoPilotStuckSpeedThreshold = (double)valueOrDefault * (double)valueOrDefault;
		AutoPilotStuckTimeThreshold = ConfigCommonParamById.GetIntConfig("AutoPilotStuckTimeThreshold").GetValueOrDefault();
		AutoPilotStuckStepDistance = ConfigCommonParamById.GetIntConfig("AutoPilotStuckStepDistance").GetValueOrDefault();
		UpdateCirclePathData();
	}

	public void UpdateCirclePathData()
	{
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		MapIdToCirclePathMap.Clear();
		Dictionary<int, AutoPilotDefine.IAutoPilotCircles> mapIdToCirclePathMap = MapIdToCirclePathMap;
		AutoPilotCircles autoPilotCircles = new AutoPilotCircles();
		int num = 1;
		List<int> list = new List<int>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<int> span = CollectionsMarshal.AsSpan(list);
		int index = 0;
		span[index] = 0;
		autoPilotCircles.RoadBuildIdArray = list;
		index = 1;
		List<int> list2 = new List<int>(index);
		CollectionsMarshal.SetCount(list2, index);
		span = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span[num] = 0;
		autoPilotCircles.CircleIds = list2;
		mapIdToCirclePathMap[105] = autoPilotCircles;
		IReadOnlyList<InfrAutoPilotCircle> readOnlyList = InfrastructureConfig.Instance?.GetAutoPilotCircle();
		if (readOnlyList == null || readOnlyList.Count <= 0)
		{
			return;
		}
		foreach (InfrAutoPilotCircle item in readOnlyList)
		{
			InfrAutoPilotCircle current = item;
			if (!IsRoadConfigValid(current.RoadBuildIdArray()))
			{
				continue;
			}
			int mapId = current.MapId;
			int autoPilotCirclePathId = current.AutoPilotCirclePathId;
			if (!MapIdToCirclePathMap.ContainsKey(mapId))
			{
				Dictionary<int, AutoPilotDefine.IAutoPilotCircles> mapIdToCirclePathMap2 = MapIdToCirclePathMap;
				AutoPilotCircles autoPilotCircles2 = new AutoPilotCircles
				{
					RoadBuildIdArray = current.RoadBuildIdArrayIter().ToList()
				};
				num = 1;
				List<int> list3 = new List<int>(num);
				CollectionsMarshal.SetCount(list3, num);
				span = CollectionsMarshal.AsSpan(list3);
				index = 0;
				span[index] = autoPilotCirclePathId;
				autoPilotCircles2.CircleIds = list3;
				mapIdToCirclePathMap2[mapId] = autoPilotCircles2;
			}
			else
			{
				AutoPilotDefine.IAutoPilotCircles autoPilotCircles3 = MapIdToCirclePathMap[mapId];
				if (current.RoadBuildIdArrayLength > autoPilotCircles3.RoadBuildIdArray.Count)
				{
					autoPilotCircles3.RoadBuildIdArray = new List<int>(current.RoadBuildIdArrayIter());
					autoPilotCircles3.CircleIds.Clear();
					autoPilotCircles3.CircleIds.Add(autoPilotCirclePathId);
				}
				else if (current.RoadBuildIdArrayLength == autoPilotCircles3.RoadBuildIdArray.Count)
				{
					autoPilotCircles3.CircleIds.Add(autoPilotCirclePathId);
				}
			}
		}
	}

	private bool IsRoadConfigValid(int[] roadBuildIdArray)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		foreach (int roadId in roadBuildIdArray)
		{
			InfrastructureDefine.IInfrRoadData infrRoadData = InfrastructureModel.Instance?.GetRoadDataByRoadId(roadId);
			if (infrRoadData == null || (int)infrRoadData.Status != 2)
			{
				return false;
			}
		}
		return true;
	}

	public bool GetIsTracking(int markId)
	{
		MarkItem? trackingMarkItem = TrackingMarkItem;
		if (trackingMarkItem == null)
		{
			return false;
		}
		return trackingMarkItem.MarkId == markId;
	}

	public void SetTrackingMarkItem(MarkItem? markItem)
	{
		if (TrackingMarkItem == null || markItem == null || TrackingMarkItem.MarkId != markItem.MarkId)
		{
			ClearTrackingData();
			MarkItem trackingMarkItem = TrackingMarkItem;
			TrackingMarkItem = markItem;
			if (TrackingMarkItem != null)
			{
				SetTrackingData(new AutoPilotTrackingData
				{
					TargetPos = TrackingMarkItem.WorldPosition,
					MapId = TrackingMarkItem.MapId
				});
				EventSystem.Instance.Emit(EEventName.OnMarkItemAutoPilotTrackStateChange, TrackingMarkItem.MarkType, TrackingMarkItem.MarkId);
			}
			if (trackingMarkItem != null)
			{
				EventSystem.Instance.Emit(EEventName.OnMarkItemAutoPilotTrackStateChange, trackingMarkItem.MarkType, trackingMarkItem.MarkId);
			}
		}
	}

	public void ClearData()
	{
		ClearTrackingData();
		ClearCirclePathResult();
	}

	public void ClearFindPathResult()
	{
		FindPathResult?.Clear();
		FindPathResult = null;
	}

	public void ClearCirclePathResult()
	{
		CirclePathResult = null;
	}

	public void SetTrackingData(AutoPilotDefine.IAutoPilotTrackingData trackingData)
	{
		TrackingData = trackingData;
		RefreshFindPath();
		EventSystem.Instance.Emit(EEventName.OnUpdateAutoPilotLine);
		AutoPilotController.Instance.AddTick(RefreshFindPath);
	}

	public void ClearTrackingData()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		AutoPilotController.Instance.ExitAutoPilot("ClearTrackingData");
		TrackingData = null;
		ClearFindPathResult();
		EventSystem.Instance.Emit(EEventName.OnUpdateAutoPilotLine);
		AutoPilotController.Instance.RemoveTick(RefreshFindPath);
	}

	public double GetSplineDistanceThreshold()
	{
		return SplineDistanceThreshold;
	}

	public AutoPilotFindPathResult? GetFindPathResult()
	{
		return FindPathResult;
	}

	public AutoPilotCirclePathResult? GetCirclePathResult()
	{
		return CirclePathResult;
	}

	public void RefreshFindPath(float? _ = null)
	{
		if (ActorComp == null)
		{
			return;
		}
		bool flag = false;
		if (FindPathResult == null)
		{
			FindPathResult = new AutoPilotFindPathResult();
			flag = true;
		}
		if (IsInAutoPilotInner)
		{
			FindPathResult.RefreshDataInAutoPilot();
		}
		else
		{
			if (!flag && !FindPathResult.IsNeedRefreshByFindPath(ActorComp.ActorLocationProxy))
			{
				return;
			}
			if (!CheckPlayerToTargetDistanceValid(TrackingData.TargetPos))
			{
				SetTrackingMarkItem(null);
				ScrollingTipsController.Instance.ShowTipsByTextId(AutoPilotDefine.EAutoPilotTextId.TextCancelAutoPilotTooNearTips);
				return;
			}
			Vector targetPos = TrackingData.TargetPos;
			ITransportFindPathResult transportFindPathResult = TransportNetworkController.Instance.FindPath(ActorComp.ActorLocationProxy, targetPos, isFindPathForAutopilotRoute: true, isEmitEvent: false, IsDebugMode);
			if (transportFindPathResult == null)
			{
				Log.Instance.Error((ELogModule)305, (ELogAuthor)88, "TransportNetworkController.FindPath return null", default(ReadOnlySpan<(string, object)>));
			}
			else
			{
				FindPathResult.RefreshData(TrackingData.MapId, ActorComp.ActorLocationProxy, targetPos, transportFindPathResult);
			}
		}
	}

	public bool CheckPlayerToTargetDistanceValid(Vector targetPos)
	{
		if (ActorComp == null)
		{
			return false;
		}
		return Vector.DistSquared2D(ActorComp.ActorLocationProxy, targetPos) > PlayerToTargetDistanceThreshold;
	}

	public void RefreshCirclePath(int circleId, bool isInCircle)
	{
		if (CirclePathResult == null)
		{
			CirclePathResult = new AutoPilotCirclePathResult(circleId, isInCircle);
		}
		CirclePathResult.RefreshPathToCircleData();
	}

	public bool GetIsInAutoPilot()
	{
		return IsInAutoPilotInner;
	}

	public AutoPilotDefine.EAutoPilotState GetAutoPilotState()
	{
		return AutoPilotState;
	}

	public void SetAutoPilotState(AutoPilotDefine.EAutoPilotState state)
	{
		AutoPilotState = state;
		bool flag = state != AutoPilotDefine.EAutoPilotState.None;
		if (IsInAutoPilotInner == flag)
		{
			return;
		}
		IsInAutoPilotInner = flag;
		CharacterActorComponent? actorComp = ActorComp;
		Entity obj = ((actorComp != null) ? ((EntityComponent)actorComp).Entity : null);
		CharacterDriveVehicleComponent obj2 = ((obj != null) ? obj.GetComponent<CharacterDriveVehicleComponent>() : null);
		object obj3;
		if (obj2 == null)
		{
			obj3 = null;
		}
		else
		{
			Entity? vehicleEntity = obj2.VehicleEntity;
			obj3 = ((vehicleEntity != null) ? vehicleEntity.GetComponent<BaseTagComponent>() : null);
		}
		BaseTagComponent baseTagComponent = (BaseTagComponent)obj3;
		if (flag)
		{
			if (baseTagComponent != null && !baseTagComponent.HasTag(AutoPilotDefine.autoPilotTag))
			{
				baseTagComponent.AddTag(AutoPilotDefine.autoPilotTag);
			}
		}
		else if (baseTagComponent != null && baseTagComponent.HasTag(AutoPilotDefine.autoPilotTag))
		{
			baseTagComponent.RemoveTag(AutoPilotDefine.autoPilotTag);
		}
		AudioSystem.Instance.PostEvent(flag ? "play_ui_moto_autopilot_tips_enter" : "play_ui_moto_autopilot_tips_exit");
		InputDistributeController.Instance.RefreshInputTag();
		EventSystem.Instance.Emit(EEventName.OnAutoPilotStateChange, flag);
	}

	public bool GetIsInMovieMode()
	{
		return IsInMovieModeInner;
	}

	public void SetIsInMovieMode(bool value)
	{
		IsInMovieModeInner = value;
		InputDistributeController.Instance.RefreshInputTag();
		EventSystem.Instance.Emit(EEventName.MotorInMovieModeChange, value);
	}

	public double GetPlayerToTargetDistanceThreshold()
	{
		return PlayerToTargetDistanceThreshold;
	}

	public int GetEnterMovieModeTimeThreshold()
	{
		return EnterMovieModeTimeThreshold;
	}

	public double GetEnterMovieModeDistanceThreshold()
	{
		return EnterMovieModeDistanceThreshold;
	}

	public int GetCanSkipTimeThreshold()
	{
		return CanSkipTimeThreshold;
	}

	public double GetCanSkipDistanceThreshold()
	{
		return CanSkipDistanceThreshold;
	}

	public int GetSkillHighLightTime()
	{
		return SkillHighLightTime;
	}

	public double GetAutoPilotTime()
	{
		return AutoPilotTime;
	}

	public void AddAutoPilotTime(double deltaTime)
	{
		AutoPilotTime += deltaTime;
	}

	public void ResetAutoPilotTime()
	{
		AutoPilotTime = 0.0;
	}

	public bool GetIsCanShowSkipBtn()
	{
		return IsCanShowSkipBtn;
	}

	public void SetIsCanShowSkipBtn(bool value)
	{
		IsCanShowSkipBtn = value;
	}

	public AutoPilotDefine.IEnableAutoPilot GetEnableAutoPilot()
	{
		return EnableAutoPilot;
	}

	private void OnUnTrackMark(ITrackData markItem)
	{
		if (TrackingMarkItem != null && !TrackModel.Instance.IsTracking(TrackingMarkItem.TrackSource, TrackingMarkItem.MarkId))
		{
			SetTrackingMarkItem(null);
		}
	}

	public void SetEnableAutoPilot(AutoPilotDefine.EEnableAutoPilot value, AutoPilotDefine.EDisableAutoPilotReason? reason = null)
	{
		if (EnableAutoPilot.Value == value && EnableAutoPilot.DisableReason == reason)
		{
			return;
		}
		EnableAutoPilot.Value = value;
		EnableAutoPilot.DisableReason = reason;
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("value", value);
		buffer[1] = ("reason", reason);
		instance.Info((ELogModule)305, (ELogAuthor)88, "设置可巡航的状态", (ReadOnlySpan<(string, object)>)buffer);
		AutoPilotController.Instance.RefreshHighLightExploreSkill();
		if (value == AutoPilotDefine.EEnableAutoPilot.Dest)
		{
			FunctionModel instance2 = FunctionModel.Instance;
			if (instance2 != null && instance2.IsOpen(EFunctionType.MotorDevelop))
			{
				ScrollingTipsController.Instance.ShowTipsByTextId(AutoPilotDefine.EAutoPilotTextId.TextCanAutoPilot);
			}
		}
	}

	public bool CheckCommonConditions()
	{
		if (IsInAutoPilotInner)
		{
			SetEnableAutoPilot(AutoPilotDefine.EEnableAutoPilot.Disable, AutoPilotDefine.EDisableAutoPilotReason.InAutoPilot);
			return false;
		}
		int? num = ActorComp?.CreatureData.GetRoleId();
		if ((!num.HasValue || num.GetValueOrDefault() == 0) ? true : false)
		{
			SetEnableAutoPilot(AutoPilotDefine.EEnableAutoPilot.Disable, AutoPilotDefine.EDisableAutoPilotReason.NotValidRole);
			return false;
		}
		if (RoleModel.Instance.GetRoleDataById(num.Value)?.IsTrialRole() == true)
		{
			SetEnableAutoPilot(AutoPilotDefine.EEnableAutoPilot.Disable, AutoPilotDefine.EDisableAutoPilotReason.NotValidRole);
			return false;
		}
		return true;
	}

	public void CheckCircleAutoPilotConditions()
	{
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		if (!CheckCommonConditions())
		{
			return;
		}
		MapIdToCirclePathMap.TryGetValue(MapModel.Instance.CurrentWorldMapConfigId, out AutoPilotDefine.IAutoPilotCircles value);
		if (value == null)
		{
			Log.Instance.Info((ELogModule)305, (ELogAuthor)88, "当前没有环路数据", default(ReadOnlySpan<(string, object)>));
			SetEnableAutoPilot(AutoPilotDefine.EEnableAutoPilot.Disable, AutoPilotDefine.EDisableAutoPilotReason.NoCirclePath);
			return;
		}
		Entity? vehicleEntity = VehicleEntity;
		MotorcycleRoadwayComponent motorcycleRoadwayComponent = ((vehicleEntity != null) ? vehicleEntity.GetComponent<MotorcycleRoadwayComponent>() : null);
		if (motorcycleRoadwayComponent?.GetIsOnNearestRoadway() != true)
		{
			SetEnableAutoPilot(AutoPilotDefine.EEnableAutoPilot.Disable, AutoPilotDefine.EDisableAutoPilotReason.NotNearRoad);
			return;
		}
		UKuroRoadway roadway = (motorcycleRoadwayComponent?.GetNearestRoadway())?.Roadway;
		if (roadway == null)
		{
			SetEnableAutoPilot(AutoPilotDefine.EEnableAutoPilot.Disable, AutoPilotDefine.EDisableAutoPilotReason.NoCirclePath);
			return;
		}
		foreach (int circleId in value.CircleIds)
		{
			Nullable config = ConfigAutoPilotCirclesById.GetConfig(circleId, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				AutoPilotCircles valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.WaySplines();
			}
			int[] array = (int[])obj;
			if (array != null && Array.Exists(array, (int id) => id == roadway.Id))
			{
				RefreshCirclePath(circleId, isInCircle: true);
				SetEnableAutoPilot(AutoPilotDefine.EEnableAutoPilot.Loop);
				return;
			}
		}
		if (CheckCircleInIntersection(roadway.Id, value.CircleIds))
		{
			SetEnableAutoPilot(AutoPilotDefine.EEnableAutoPilot.Loop);
		}
		else if (CheckCanReachCircle(value.CircleIds))
		{
			SetEnableAutoPilot(AutoPilotDefine.EEnableAutoPilot.Loop);
		}
		else
		{
			SetEnableAutoPilot(AutoPilotDefine.EEnableAutoPilot.Disable, AutoPilotDefine.EDisableAutoPilotReason.NoCirclePath);
		}
	}

	private bool CheckCircleInIntersection(int roadWayId, List<int> circleIds)
	{
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		UKuroTransportNetworkSubsystem transportSystem = TransportNetworkController.Instance.GetTransportSystem();
		int intersectionId = transportSystem.GetIntersectionId(roadWayId);
		if (intersectionId == 0)
		{
			return false;
		}
		TArray<int> val = new TArray<int>();
		transportSystem.GetRoadwaysAtSameIntersection(intersectionId, ref val);
		int num = val.Num();
		for (int i = 0; i < num; i++)
		{
			UKuroRoadway roadWay = transportSystem.GetRoadWay(val.Get(i));
			if (roadWay == null)
			{
				continue;
			}
			foreach (int circleId in circleIds)
			{
				Nullable config = ConfigAutoPilotCirclesById.GetConfig(circleId, true);
				object obj;
				if (!config.HasValue)
				{
					obj = null;
				}
				else
				{
					AutoPilotCircles valueOrDefault = config.GetValueOrDefault();
					obj = valueOrDefault.WaySplines();
				}
				int[] array = (int[])obj;
				if (array != null)
				{
					CharacterActorComponent actorComp = ActorComp;
					if (Array.Exists(array, (int id) => id == roadWay.Id) && actorComp != null && AutoPilotUtil.IsNearRoadWay(roadWay, actorComp.ActorLocationProxy))
					{
						RefreshCirclePath(circleId, isInCircle: true);
						return true;
					}
				}
			}
		}
		return false;
	}

	private bool CheckCanReachCircle(List<int> circleIds)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		foreach (int circleId in circleIds)
		{
			Nullable config = ConfigAutoPilotCirclesById.GetConfig(circleId, true);
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				AutoPilotCircles valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.WaySplines();
			}
			int[] array = (int[])obj;
			if (array != null)
			{
				CharacterActorComponent actorComp = ActorComp;
				if (actorComp != null && CanReachCirclePath(actorComp.ActorLocationProxy, array))
				{
					RefreshCirclePath(circleId, isInCircle: false);
					return true;
				}
			}
		}
		return false;
	}

	private bool CanReachCirclePath(Vector actorLocation, int[] circlePath)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		UKuroRoadway roadWay = TransportNetworkController.Instance.GetTransportSystem().GetRoadWay(circlePath[0]);
		if (roadWay == null)
		{
			return false;
		}
		USplineComponent roadSpline = roadWay.RoadSpline;
		Nullable val = ((roadSpline != null) ? new Nullable(roadSpline.D_GetLocationAtSplinePoint(1, (ESplineCoordinateSpace)1)) : ((Nullable)null));
		if (!val.HasValue)
		{
			return false;
		}
		Vector commonTempVector = MathUtils.Instance.CommonTempVector;
		Nullable val2 = val;
		commonTempVector.DeepCopy(val2.HasValue ? Vector.op_Implicit(val2.GetValueOrDefault()) : null);
		ITransportFindPathResult transportFindPathResult = TransportNetworkController.Instance.FindPath(actorLocation, MathUtils.Instance.CommonTempVector, isFindPathForAutopilotRoute: true, isEmitEvent: false, IsDebugMode);
		if (transportFindPathResult == null)
		{
			return false;
		}
		int num = transportFindPathResult.Roadways.Num();
		for (int i = 0; i < num; i++)
		{
			UKuroRoadway roadway = transportFindPathResult.Roadways.Get(i);
			_ = IsDebugMode;
			if (Array.Exists(circlePath, (int id) => id == roadway.Id))
			{
				EnterCircleRoadId = roadway.Id;
				return true;
			}
		}
		return false;
	}

	private void OnMovieMotorRideSharingModeChangeResponse(bool enable, bool success)
	{
		if (!enable)
		{
			ExitMovieModeWithRideShareQuitPromise?.SetResult(success);
		}
		else
		{
			EnterRideSharePromise?.SetResult(success);
		}
	}

	private void RemoveEvents()
	{
		EventSystem.Instance.Remove<ITrackData>(EEventName.UnTrackMark, OnUnTrackMark);
		EventSystem.Instance.Remove<bool, bool>(EEventName.OnMovieMotorRideSharingModeChangeResponse, OnMovieMotorRideSharingModeChangeResponse);
	}

	protected override bool OnClear()
	{
		ClearData();
		MapIdToCirclePathMap.Clear();
		RemoveEvents();
		EnterRideSharePromise = null;
		ExitMovieModeWithRideShareQuitPromise = null;
		MovieModeCameraRowNameArray.Clear();
		return true;
	}

	public static AutoPilotModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new AutoPilotModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AutoPilotModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
