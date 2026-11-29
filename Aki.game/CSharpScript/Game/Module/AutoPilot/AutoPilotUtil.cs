using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Teleport;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.AutoPilot;

public class AutoPilotUtil
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CTeleportToTarget_003Ed__19 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public Nullable targetRotator;

		public string reason;

		public FVectorDouble targetPos;

		private Rotator _003CtargetRotation_003E5__2;

		private Awaiter _003C_003Eu__1;

		private Awaiter<bool> _003C_003Eu__2;

		private void MoveNext()
		{
			//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
			//IL_00db: Unknown result type (might be due to invalid IL or missing references)
			//IL_0109: Unknown result type (might be due to invalid IL or missing references)
			//IL_012b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0130: Unknown result type (might be due to invalid IL or missing references)
			//IL_0134: Unknown result type (might be due to invalid IL or missing references)
			//IL_0139: Unknown result type (might be due to invalid IL or missing references)
			//IL_0166: Unknown result type (might be due to invalid IL or missing references)
			//IL_016b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0173: Unknown result type (might be due to invalid IL or missing references)
			//IL_014e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0150: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0098: Unknown result type (might be due to invalid IL or missing references)
			//IL_009c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val;
				Awaiter val5;
				if (num != 0)
				{
					if (num == 1)
					{
						val = _003C_003Eu__2;
						_003C_003Eu__2 = default;
						num = (_003C_003E1__state = -1);
						goto IL_0182;
					}
					_003CtargetRotation_003E5__2 = Rotator.Create();
					Rotator actorRotationProxy = AutoPilotModel.Instance.VehicleEntity.GetComponent<VehicleActorComponent>().ActorRotationProxy;
					if (targetRotator.HasValue)
					{
						Rotator val2 = _003CtargetRotation_003E5__2;
						Nullable val3 = targetRotator;
						val2.DeepCopy(val3.HasValue ? Rotator.op_Implicit(val3.GetValueOrDefault()) : null);
					}
					else
					{
						_003CtargetRotation_003E5__2.DeepCopy(actorRotationProxy);
					}
					UniTask val4 = BlackScreenController.Instance.AddBlackScreenAsync("Start", reason);
					val5 = val4.GetAwaiter();
					if (!val5.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val5;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003CTeleportToTarget_003Ed__19>(ref val5, ref this);
						return;
					}
				}
				else
				{
					val5 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val5.GetResult();
				val = TeleportController.Instance.TeleportPlayerInVehicle(new ITeleportContextParam
				{
					ClientReason = reason,
					TargetPosition = targetPos,
					TargetRotation = (IRotator?)(object)_003CtargetRotation_003E5__2,
					TeleportMode = ETeleportMode.NoLoading
				}).GetAwaiter();
				if (!val.IsCompleted)
				{
					num = (_003C_003E1__state = 1);
					_003C_003Eu__2 = val;
					_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CTeleportToTarget_003Ed__19>(ref val, ref this);
					return;
				}
				goto IL_0182;
				IL_0182:
				val.GetResult();
				BlackScreenController.Instance.RemoveBlackScreen("Close", reason);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CtargetRotation_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CtargetRotation_003E5__2 = null;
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

	[StaticVariableRuleIgnore]
	private static readonly Vector2D TmpVector2D = Vector2D.Create();

	[StaticVariableRuleIgnore]
	private static readonly Vector2D SplinePoint2D = Vector2D.Create();

	[StaticVariableRuleIgnore]
	private static readonly List<int> TmpArray = new List<int>();

	[StaticVariableRuleIgnore]
	private static readonly Vector SplineLocation = Vector.Create();

	[StaticVariableRuleIgnore]
	private static readonly Stat StatsObject0 = Stat.Create("GenerateSplinePoints", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatsObject1 = Stat.Create("IsNearRoadWay", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatsObject2 = Stat.Create("ProcessRoadwaySpline", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatsObject3 = Stat.Create("CheckReachEnd", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatsObject4 = Stat.Create("ProcessSplinePointsForAutoPilotRoute", "", "");

	[StaticVariableRuleIgnore]
	private static readonly Stat StatsObject5 = Stat.Create("GetDistanceAlongSplineAtWorldLocation", "", "");

	public static double GenerateAllSplinePoints(UKuroRoadway[] roadways, TArray<FVector2D> splinePoints, Vector? startPoint = null, Vector? endPoint = null, Dictionary<int, List<double>>? roadWaySplinePointsMap = null)
	{
		splinePoints.Empty(true);
		double num = 0.0;
		int num2 = roadways.Length;
		for (int i = 0; i < num2; i++)
		{
			UKuroRoadway val = roadways[i];
			USplineComponent roadSpline = val.RoadSpline;
			if (roadSpline != null)
			{
				num += ProcessRoadwaySpline(roadSpline, i, num2, splinePoints, startPoint, endPoint, roadWaySplinePointsMap?.GetValueOrDefault(val.Id));
			}
		}
		return num;
	}

	public static void GenerateSingleSplinePoints(USplineComponent splineComp, TArray<FVector2D> splinePoints)
	{
		splinePoints.Empty(true);
		GenerateSplinePoints(splineComp, 0.0, splineComp.GetSplineLength(), splinePoints, isAddStartPoint: true, isAddEndPoint: true);
	}

	private static double ProcessRoadwaySpline(USplineComponent splineComp, int index, int totalRoadways, TArray<FVector2D> splinePoints, Vector? startPoint = null, Vector? endPoint = null, List<double>? splinePointsDistanceArr = null)
	{
		float splineLength = splineComp.GetSplineLength();
		double num = 0.0;
		double num2 = splineLength;
		bool isAddStartPoint = false;
		bool isAddEndPoint = false;
		double result;
		if (totalRoadways == 1 && startPoint != null && endPoint != null)
		{
			num = GetDistanceAlongSplineAtWorldLocation(splineComp, startPoint);
			num2 = GetDistanceAlongSplineAtWorldLocation(splineComp, endPoint);
			result = num2 - num;
			isAddStartPoint = true;
			isAddEndPoint = true;
		}
		else if (index == 0 && startPoint != null)
		{
			num = GetDistanceAlongSplineAtWorldLocation(splineComp, startPoint);
			result = (double)splineLength - num;
			isAddStartPoint = true;
		}
		else if (index == totalRoadways - 1 && endPoint != null)
		{
			num2 = GetDistanceAlongSplineAtWorldLocation(splineComp, endPoint);
			result = num2;
			isAddEndPoint = true;
		}
		else
		{
			result = splineLength;
		}
		GenerateSplinePoints(splineComp, num, num2, splinePoints, isAddStartPoint, isAddEndPoint, splinePointsDistanceArr);
		return result;
	}

	public static double GetDistanceAlongSplineAtWorldLocation(USplineComponent splineComp, Vector location)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = location.ToUeVector(false);
		float num = splineComp.D_FindInputKeyClosestToWorldLocation(ref val);
		return splineComp.GetDistanceAlongSplineAtSplineInputKey(num);
	}

	public static void GenerateSplinePoints(USplineComponent splineComp, double startDistance, double endDistance, TArray<FVector2D> splinePoints, bool isAddStartPoint, bool isAddEndPoint, List<double>? splinePointsDistanceArr = null)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		double num = endDistance - startDistance;
		double highLightSampleDist = AutoPilotModel.Instance.HighLightSampleDist;
		if (!(num < highLightSampleDist))
		{
			if (isAddStartPoint)
			{
				splinePoints.Add(GetPoint(startDistance, splineComp));
				splinePointsDistanceArr?.Add(startDistance);
			}
			int num2 = (int)Math.Floor(num / highLightSampleDist);
			for (int i = 1; i <= num2; i++)
			{
				double num3 = startDistance + (double)i * highLightSampleDist;
				splinePoints.Add(GetPoint(num3, splineComp));
				splinePointsDistanceArr?.Add(num3);
			}
			if (isAddEndPoint)
			{
				splinePoints.Add(GetPoint(endDistance, splineComp));
				splinePointsDistanceArr?.Add(endDistance);
			}
		}
	}

	private static FVector2D GetPoint(double distance, USplineComponent splineComp)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		FVectorDouble val = splineComp.D_GetLocationAtDistanceAlongSpline((float)distance, (ESplineCoordinateSpace)1);
		TmpVector2D.Set(val.X, val.Y);
		MapUtil.WorldPosition2UiPosition2D(TmpVector2D, SplinePoint2D);
		return SplinePoint2D.ToUeVector2D(false);
	}

	public static void ProcessSplinePointsForAutoPilotRoute(UKuroRoadway roadway, TArray<FVector2D> splinePoints, Vector startPoint, Dictionary<int, List<double>> roadWaySplinePointsMap)
	{
		if (!roadWaySplinePointsMap.ContainsKey(roadway.Id))
		{
			return;
		}
		double distanceAlongSplineAtWorldLocation = GetDistanceAlongSplineAtWorldLocation(roadway.RoadSpline, startPoint);
		int num = 0;
		TmpArray.Clear();
		foreach (var (num3, list2) in roadWaySplinePointsMap)
		{
			if (num3 != roadway.Id)
			{
				num += list2.Count;
				TmpArray.Add(num3);
				continue;
			}
			int num4 = 0;
			for (int i = 0; i < list2.Count; i++)
			{
				if (distanceAlongSplineAtWorldLocation - list2[i] >= AutoPilotModel.Instance.HighLightSampleDist)
				{
					num4 = i + 1;
					break;
				}
			}
			if (num4 > 0)
			{
				list2.RemoveRange(0, num4);
				num += num4;
			}
			break;
		}
		for (int j = 0; j < num; j++)
		{
			if (splinePoints.Num() > 0)
			{
				splinePoints.RemoveAt(0);
			}
		}
		foreach (int item in TmpArray)
		{
			roadWaySplinePointsMap.Remove(item);
		}
	}

	public static bool CheckReachEnd(USplineComponent splineComp, Vector startPoint, Vector endPoint, int reachEndThreshold = 1000)
	{
		double distanceAlongSplineAtWorldLocation = GetDistanceAlongSplineAtWorldLocation(splineComp, startPoint);
		return GetDistanceAlongSplineAtWorldLocation(splineComp, endPoint) - distanceAlongSplineAtWorldLocation < (double)reachEndThreshold;
	}

	public static bool IsNearRoadWay(UKuroRoadway roadWay, Vector location)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (roadWay.RoadSpline == null)
		{
			return false;
		}
		USplineComponent roadSpline = roadWay.RoadSpline;
		FVectorDouble val = location.ToUeVector(false);
		float num = roadSpline.D_FindInputKeyClosestToWorldLocation(ref val);
		FVectorDouble val2 = roadWay.RoadSpline.D_GetLocationAtSplineInputKey(num, (ESplineCoordinateSpace)1);
		if (AutoPilotModel.Instance.IsDebugMode)
		{
			int num2 = 30;
			int num3 = 30;
			FLinearColor value = new FLinearColor(1f, 0f, 0f, 0f);
			UKismetSystemLibrary.D_DrawDebugSphere((UObject)(object)GlobalData.World, val2, (float)num2, 30, (Nullable)value, (float)num3, 0f);
		}
		SplineLocation.FromUeVector(ref val2);
		double num4 = Vector.DistSquared(location, SplineLocation);
		double num5 = AutoPilotModel.Instance.AutoPilotRoadWayWidthOffset;
		double num6 = (double)roadWay.Width / 2.0 + num5;
		double num7 = num6 * num6;
		return num4 <= num7;
	}

	[AsyncStateMachine(typeof(_003CTeleportToTarget_003Ed__19))]
	public static UniTask TeleportToTarget(string reason, FVectorDouble targetPos, Nullable targetRotator = null)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		_003CTeleportToTarget_003Ed__19 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj.reason = reason;
		obj.targetPos = targetPos;
		obj.targetRotator = targetRotator;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CTeleportToTarget_003Ed__19>(ref obj);
		return obj._003C_003Et__builder.Task;
	}
}
