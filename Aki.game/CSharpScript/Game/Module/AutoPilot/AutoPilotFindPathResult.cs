using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Transport;
using Cysharp.Threading.Tasks;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoPilot;

public class AutoPilotFindPathResult
{
	public int MapId;

	public Vector TargetPoint = Vector.Create();

	public Vector StartPoint = Vector.Create();

	public Vector EndPoint = Vector.Create();

	private readonly Vector LastFindPathPoint = Vector.Create();

	public UKuroRoadway[] Roadways = Array.Empty<UKuroRoadway>();

	public readonly TArray<FVector2D> SplinePoints = new TArray<FVector2D>();

	private double SplineDistance;

	private bool IsShowPlayerToTargetLine;

	private readonly Dictionary<int, List<double>> RoadWaySplinePointsMap = new Dictionary<int, List<double>>();

	private readonly Stack<List<double>> RoadWaySplinePointsPool = new Stack<List<double>>();

	private bool IsNeedForceRefresh = true;

	private bool HasArriveStartPoint;

	private double DistSquaredPlayerToEndPointInner;

	public readonly Action<float?> CheckFindPathAutoPilotConditions;

	public Vector PlayerPoint => AutoPilotModel.Instance?.ActorComp?.ActorLocationProxy ?? Vector.ZeroVectorProxy;

	public AutoPilotFindPathResult()
	{
		CheckFindPathAutoPilotConditions = (float? _) =>
		{
			if (AutoPilotModel.Instance?.CheckCommonConditions() == true)
			{
				if (GetIsShowPlayerToTargetLine())
				{
					AutoPilotModel.Instance?.SetEnableAutoPilot(AutoPilotDefine.EEnableAutoPilot.Disable, AutoPilotDefine.EDisableAutoPilotReason.NoHighLightLine);
				}
				else
				{
					RefreshHasArriveStartPoint();
					if (GetHasArriveStartPoint())
					{
						AutoPilotModel.Instance?.SetEnableAutoPilot(AutoPilotDefine.EEnableAutoPilot.Dest);
					}
					else
					{
						AutoPilotModel.Instance?.SetEnableAutoPilot(AutoPilotDefine.EEnableAutoPilot.Disable, AutoPilotDefine.EDisableAutoPilotReason.NotNearRoad);
					}
				}
			}
		};
		AutoPilotController.Instance.AddTick(CheckFindPathAutoPilotConditions);
	}

	public bool GetIsShowStartPoint()
	{
		AutoPilotModel instance = AutoPilotModel.Instance;
		if ((instance != null && instance.GetIsInAutoPilot()) || HasArriveStartPoint || GetIsShowPlayerToTargetLine())
		{
			return false;
		}
		return true;
	}

	public bool GetIsShowEndPoint()
	{
		if (GetIsShowPlayerToTargetLine())
		{
			return false;
		}
		return true;
	}

	public bool GetIsShowHighLightLine()
	{
		if (GetIsShowPlayerToTargetLine())
		{
			return false;
		}
		return true;
	}

	public bool GetIsShowPlayerToStartLine()
	{
		if (GetIsShowStartPoint())
		{
			return !GetIsShowPlayerToTargetLine();
		}
		return false;
	}

	public bool GetIsShowEndToTargetLine()
	{
		if (GetIsShowEndPoint())
		{
			return !GetIsShowPlayerToTargetLine();
		}
		return false;
	}

	public bool GetIsShowPlayerToTargetLine()
	{
		return IsShowPlayerToTargetLine;
	}

	public Vector? GetTrackingPoint()
	{
		if (GetIsShowStartPoint())
		{
			return StartPoint;
		}
		if (GetIsShowEndPoint())
		{
			return EndPoint;
		}
		return null;
	}

	public void RefreshSplinePoints()
	{
		ClearRoadWaySplinePointsMap();
		if (Roadways.Length != 0)
		{
			RefreshRoadWaySplinePointsMap();
			SplineDistance = AutoPilotUtil.GenerateAllSplinePoints(Roadways, SplinePoints, StartPoint, EndPoint, RoadWaySplinePointsMap);
		}
	}

	private void ClearRoadWaySplinePointsMap()
	{
		foreach (List<double> value in RoadWaySplinePointsMap.Values)
		{
			value.Clear();
			RoadWaySplinePointsPool.Push(value);
		}
		RoadWaySplinePointsMap.Clear();
	}

	private void RefreshRoadWaySplinePointsMap()
	{
		UKuroRoadway[] roadways = Roadways;
		foreach (UKuroRoadway val in roadways)
		{
			RoadWaySplinePointsMap[val.Id] = RoadWaySplinePointsPool.Pop() ?? new List<double>();
		}
	}

	public double GetDistSquaredPlayerToEndPoint()
	{
		return DistSquaredPlayerToEndPointInner;
	}

	public void RefreshHasArriveStartPoint()
	{
		if (Roadways.Length == 0)
		{
			HasArriveStartPoint = false;
			return;
		}
		UKuroRoadway val = Roadways[0];
		if (AutoPilotUtil.IsNearRoadWay(val, PlayerPoint))
		{
			HasArriveStartPoint = true;
			return;
		}
		UKuroRoadway roadWay = TransportNetworkController.Instance.GetTransportSystem().GetRoadWay(val.OpposingId);
		if (roadWay != null && AutoPilotUtil.IsNearRoadWay(roadWay, PlayerPoint))
		{
			HasArriveStartPoint = true;
		}
		else
		{
			HasArriveStartPoint = false;
		}
	}

	public bool GetHasArriveStartPoint()
	{
		return HasArriveStartPoint;
	}

	public void SetIsShowPlayerToTargetLine(bool value, string? reason = null)
	{
		if (IsShowPlayerToTargetLine != value)
		{
			if (value)
			{
				Log.Instance.Info((ELogModule)308, (ELogAuthor)88, "直接连接玩家和目标点", new ReadOnlySpan<(string, object)>(("reason", (object)reason)));
			}
			IsShowPlayerToTargetLine = value;
		}
	}

	public void RefreshData(int mapId, Vector source, Vector desc, ITransportFindPathResult findPathResult)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		MapId = mapId;
		LastFindPathPoint.FromUeVector(source);
		TargetPoint.FromUeVector(desc);
		Vector startPoint = StartPoint;
		FVectorDouble roadStartPoint = findPathResult.RoadStartPoint;
		startPoint.FromUeVector(ref roadStartPoint);
		Roadways = new UKuroRoadway[findPathResult.Roadways.Num()];
		for (int i = 0; i < findPathResult.Roadways.Num(); i++)
		{
			Roadways[i] = findPathResult.Roadways.Get(i);
		}
		Vector endPoint = EndPoint;
		roadStartPoint = findPathResult.RoadEndPoint;
		endPoint.FromUeVector(ref roadStartPoint);
		RefreshSplinePoints();
		if (SplineDistance < AutoPilotModel.Instance.GetSplineDistanceThreshold())
		{
			SetIsShowPlayerToTargetLine(value: true, "样条线距离过短");
			return;
		}
		double num = Vector.DistSquared2D(StartPoint, PlayerPoint);
		double num2 = Vector.DistSquared2D(EndPoint, TargetPoint);
		if (Vector.DistSquared2D(PlayerPoint, TargetPoint) < num + num2)
		{
			SetIsShowPlayerToTargetLine(value: true, "玩家到目标点距离<起点到切入点+切出点到目标点");
			return;
		}
		SetIsShowPlayerToTargetLine(value: false);
		DistSquaredPlayerToEndPointInner = Vector.DistSquared(PlayerPoint, EndPoint);
	}

	public void RefreshDataInAutoPilot()
	{
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		IsNeedForceRefresh = true;
		StartPoint.FromUeVector(PlayerPoint);
		DistSquaredPlayerToEndPointInner = Vector.DistSquared(PlayerPoint, EndPoint);
		int? num = AutoPilotModel.Instance?.SplineMoveComp?.CurrentSplineMoveParams?.CurrentRouteIndex;
		if (!num.HasValue || num.Value >= Roadways.Length)
		{
			return;
		}
		UKuroRoadway val = Roadways[num.Value];
		if (!((UnrealObject)val).IsValid())
		{
			return;
		}
		USplineComponent roadSpline = val.RoadSpline;
		if (roadSpline != null && ((UnrealObject)roadSpline).IsValid())
		{
			if (num == Roadways.Length - 1 && AutoPilotUtil.CheckReachEnd(val.RoadSpline, StartPoint, EndPoint))
			{
				UniTaskExtensions.Forget(AutoPilotController.Instance.ExitAutoPilot("OnReachEndPoint", clearTracking: true));
			}
			else
			{
				AutoPilotUtil.ProcessSplinePointsForAutoPilotRoute(val, SplinePoints, StartPoint, RoadWaySplinePointsMap);
			}
		}
	}

	public UKuroRoadway? GetLastRoadWay()
	{
		if (Roadways.Length == 0)
		{
			return null;
		}
		return Roadways[Roadways.Length - 1];
	}

	public UAutopilotRoute? GenerateAutopilotRoute()
	{
		if (Roadways == null)
		{
			return null;
		}
		List<int> list = new List<int>();
		UKuroRoadway[] roadways = Roadways;
		foreach (UKuroRoadway val in roadways)
		{
			list.Add(val.Id);
		}
		return TransportNetworkController.Instance.GetAssembleAutopilotRoute(list, isLoop: false, AutoPilotModel.Instance?.IsDebugMode ?? false);
	}

	public bool IsNeedRefreshByFindPath(Vector location)
	{
		if (IsNeedForceRefresh)
		{
			IsNeedForceRefresh = false;
			return true;
		}
		if (Roadways.Length == 0)
		{
			return false;
		}
		double num = Vector.DistSquared(location, LastFindPathPoint);
		double num2 = AutoPilotModel.Instance.AutoPilotRoadWayWidthOffset;
		double num3 = (double)Roadways[0].Width / 2.0 + num2;
		double num4 = num3 * num3;
		return num > num4;
	}

	public Nullable GetStartRotator()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (Roadways.Length == 0)
		{
			return null;
		}
		double distanceAlongSplineAtWorldLocation = AutoPilotUtil.GetDistanceAlongSplineAtWorldLocation(Roadways[0].RoadSpline, StartPoint);
		USplineComponent roadSpline = Roadways[0].RoadSpline;
		if (roadSpline == null)
		{
			return null;
		}
		return roadSpline.GetRotationAtDistanceAlongSpline((float)distanceAlongSplineAtWorldLocation, (ESplineCoordinateSpace)1);
	}

	public void Clear()
	{
		AutoPilotController.Instance.RemoveTick(CheckFindPathAutoPilotConditions);
	}
}
