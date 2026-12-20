using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Transport;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoPilot;

public class AutoPilotCirclePathResult
{
	public int MapId;

	public int CircleId;

	public int[]? CircleRoadWaysIds;

	public readonly TArray<FVector2D> PathToCircleSplinePoints = new TArray<FVector2D>();

	private readonly List<UKuroRoadway> PathToCircleRoadWays = new List<UKuroRoadway>();

	private bool IsInCircle;

	public readonly Vector EnterCirclePoint = Vector.Create();

	private readonly Dictionary<int, List<double>> RoadWaySplinePointsMap = new Dictionary<int, List<double>>();

	public AutoPilotCirclePathResult(int circleId, bool isInCircle)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		CircleId = circleId;
		IsInCircle = isInCircle;
		Nullable config = ConfigAutoPilotCirclesById.GetConfig(circleId, true);
		int mapId;
		AutoPilotCircles valueOrDefault;
		if (!config.HasValue)
		{
			mapId = 0;
		}
		else
		{
			valueOrDefault = config.GetValueOrDefault();
			mapId = valueOrDefault.MapId;
		}
		MapId = mapId;
		object circleRoadWaysIds;
		if (!config.HasValue)
		{
			circleRoadWaysIds = null;
		}
		else
		{
			valueOrDefault = config.GetValueOrDefault();
			circleRoadWaysIds = valueOrDefault.GetWaySplinesArray();
		}
		CircleRoadWaysIds = (int[]?)circleRoadWaysIds;
	}

	public void RefreshPathToCircleDataInAutoPilot(float? _ = null)
	{
		CharacterActorComponent actorComp = AutoPilotModel.Instance.ActorComp;
		if (actorComp == null)
		{
			return;
		}
		int? num = AutoPilotModel.Instance.SplineMoveComp?.CurrentSplineMoveParams?.CurrentRouteIndex;
		if (!num.HasValue || num.Value >= PathToCircleRoadWays.Count)
		{
			return;
		}
		UKuroRoadway val = PathToCircleRoadWays[num.Value];
		if (!((UnrealObject)val).IsValid())
		{
			return;
		}
		USplineComponent roadSpline = val.RoadSpline;
		if (roadSpline != null && ((UnrealObject)roadSpline).IsValid())
		{
			if (num == PathToCircleRoadWays.Count - 1 && AutoPilotUtil.CheckReachEnd(val.RoadSpline, actorComp.ActorLocationProxy, EnterCirclePoint))
			{
				RefreshIsInCircle(isInCircle: true);
			}
			else
			{
				AutoPilotUtil.ProcessSplinePointsForAutoPilotRoute(val, PathToCircleSplinePoints, actorComp.ActorLocationProxy, RoadWaySplinePointsMap);
			}
		}
	}

	public void RefreshPathToCircleData()
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (IsInCircle)
		{
			return;
		}
		int enterCircleRoadId = AutoPilotModel.Instance.EnterCircleRoadId;
		if (enterCircleRoadId == 0)
		{
			return;
		}
		UKuroRoadway roadWay = TransportNetworkController.Instance.GetTransportSystem().GetRoadWay(enterCircleRoadId);
		Nullable val;
		if (roadWay == null)
		{
			val = null;
		}
		else
		{
			USplineComponent roadSpline = roadWay.RoadSpline;
			val = ((roadSpline != null) ? new Nullable(roadSpline.D_GetLocationAtSplinePoint(1, (ESplineCoordinateSpace)1)) : ((Nullable)null));
		}
		Nullable val2 = val;
		if (!val2.HasValue)
		{
			return;
		}
		Vector enterCirclePoint = EnterCirclePoint;
		FVectorDouble value = val2.Value;
		enterCirclePoint.FromUeVector(ref value);
		CharacterActorComponent actorComp = AutoPilotModel.Instance.ActorComp;
		if (actorComp == null)
		{
			return;
		}
		ITransportFindPathResult transportFindPathResult = TransportNetworkController.Instance.FindPath(actorComp.ActorLocationProxy, EnterCirclePoint, isFindPathForAutopilotRoute: true, isEmitEvent: false, AutoPilotModel.Instance.IsDebugMode);
		if (transportFindPathResult != null)
		{
			PathToCircleRoadWays.Clear();
			int num = transportFindPathResult.Roadways.Num();
			for (int i = 0; i < num; i++)
			{
				UKuroRoadway val3 = transportFindPathResult.Roadways.Get(i);
				PathToCircleRoadWays.Add(val3);
				RoadWaySplinePointsMap[val3.Id] = new List<double>();
			}
			AutoPilotUtil.GenerateAllSplinePoints(PathToCircleRoadWays.ToArray(), PathToCircleSplinePoints, actorComp.ActorLocationProxy, EnterCirclePoint, RoadWaySplinePointsMap);
		}
	}

	public UAutopilotRoute? GenerateAutopilotRoute()
	{
		if (IsInCircle)
		{
			if (CircleRoadWaysIds == null)
			{
				return null;
			}
			return TransportNetworkController.Instance.GetAssembleAutopilotRoute(CircleRoadWaysIds, isLoop: true, AutoPilotModel.Instance.IsDebugMode);
		}
		List<int> list = new List<int>();
		foreach (UKuroRoadway pathToCircleRoadWay in PathToCircleRoadWays)
		{
			list.Add(pathToCircleRoadWay.Id);
		}
		return TransportNetworkController.Instance.GetAssembleAutopilotRoute(list, isLoop: false, AutoPilotModel.Instance.IsDebugMode);
	}

	public void RefreshIsInCircle(bool isInCircle)
	{
		if (IsInCircle != isInCircle)
		{
			IsInCircle = isInCircle;
			if (isInCircle)
			{
				AutoPilotController.Instance.RemoveTick(RefreshPathToCircleDataInAutoPilot);
			}
			EventSystem.Instance.Emit(EEventName.OnCircleStateChange, isInCircle);
		}
	}

	public bool GetIsInCircle()
	{
		return IsInCircle;
	}

	public void Clear()
	{
		AutoPilotController.Instance.RemoveTick(RefreshPathToCircleDataInAutoPilot);
	}
}
