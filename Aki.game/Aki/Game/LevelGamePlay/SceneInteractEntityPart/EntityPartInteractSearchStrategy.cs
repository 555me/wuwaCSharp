using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using CSharpScript.Game.Camera;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteractEntityPart;

public class EntityPartInteractSearchStrategy : SceneInteractSearchStrategy
{
	private readonly record struct Candidate(EntityPartSceneInteractPoint Point, double Score);

	private sealed class PostCameraSearchParams : ISceneInteractSearchParams
	{
		public Vector CameraLocation { get; set; } = Vector.Create();

		public Vector CameraForward { get; set; } = Vector.Create();

		public Vector CurrentRoleLocation { get; set; } = Vector.Create();

		public EntityHandle? CurrentRoleEntityHandle { get; set; }

		public Func<ISceneInteractPoint, bool> IsInteractingPoint { get; set; } = (ISceneInteractPoint _) => false;
	}

	private const string PROFILE_KEY = "EntityPartInteractSearchStrategy_SelectBest";

	private const float BLOCK_END_TOLERANCE = 10f;

	private readonly int SearchPriority;

	private readonly SphereTraceBlockChecker BlockChecker = new SphereTraceBlockChecker("EntityPartInteractSearchStrategy_SelectBest");

	private readonly Vector CameraToPoint = Vector.Create();

	private readonly List<Candidate> Candidates = new List<Candidate>();

	private readonly PostCameraSearchParams PostCameraParams = new PostCameraSearchParams();

	private readonly Func<bool, UTraceBaseElement, bool> RealBlockFilter;

	private EntityPartSceneInteractPoint? TracingPoint;

	private float TracingSegmentLength;

	public override int Priority => SearchPriority;

	public EntityPartInteractSearchStrategy(int priority)
	{
		SearchPriority = priority;
		RealBlockFilter = (bool hasHit, UTraceBaseElement trace) => TracingPoint != null && HasRealBlock(hasHit, trace, TracingPoint, TracingSegmentLength);
	}

	public override ISceneInteractPoint? SelectBest(IReadOnlyList<ISceneInteractPoint> points, ISceneInteractSearchParams searchParams)
	{
		Candidates.Clear();
		foreach (ISceneInteractPoint point in points)
		{
			if (point is EntityPartSceneInteractPoint && searchParams.IsInteractingPoint(point))
			{
				return null;
			}
		}
		foreach (ISceneInteractPoint point2 in points)
		{
			if (point2 is EntityPartSceneInteractPoint entityPartSceneInteractPoint && !searchParams.IsInteractingPoint(point2) && entityPartSceneInteractPoint.TryGetVisibility(out var visibility) && visibility.IsInTriggerAngle && visibility.IsInScreen && !visibility.IsBlocked)
			{
				Vector availableLocation = entityPartSceneInteractPoint.GetAvailableLocation();
				if (availableLocation != null)
				{
					double num = Vector.Dist(availableLocation, searchParams.CurrentRoleLocation);
					double score = visibility.CameraDot * 1000000.0 - num;
					Candidates.Add(new Candidate(entityPartSceneInteractPoint, score));
				}
			}
		}
		Candidates.Sort((Candidate left, Candidate right) =>
		{
			int num2 = right.Score.CompareTo(left.Score);
			if (num2 != 0)
			{
				return num2;
			}
			int num3 = left.Point.GetEntityHandle().Id.CompareTo(right.Point.GetEntityHandle().Id);
			return (num3 == 0) ? left.Point.GetOptionIndex().CompareTo(right.Point.GetOptionIndex()) : num3;
		});
		if (Candidates.Count <= 0)
		{
			return null;
		}
		return Candidates[0].Point;
	}

	public override bool CheckInteractStateBlocked(ISceneInteractPoint point, ISceneInteractSearchParams searchParams)
	{
		if (point is EntityPartSceneInteractPoint entityPartSceneInteractPoint && entityPartSceneInteractPoint.TryGetVisibility(out var visibility))
		{
			return visibility.IsBlocked;
		}
		return true;
	}

	public void RefreshVisibilityAfterCamera()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyDictionary<int, IEntityPartInteractPoint> entityPartPoints = SceneInteractPointManager.Instance.GetEntityPartPoints();
		if (entityPartPoints.Count == 0)
		{
			return;
		}
		AActor? obj = CameraModel.Instance?.MainModel.CurrentCameraActor;
		ACameraActor val = (ACameraActor)(object)((obj is ACameraActor) ? obj : null);
		bool flag = val != null && ((UnrealObject)val).IsValid();
		if (flag)
		{
			Vector cameraLocation = PostCameraParams.CameraLocation;
			FVectorDouble val2 = ((AActor)val).D_K2_GetActorLocation();
			cameraLocation.FromUeVector(ref val2);
			Vector cameraForward = PostCameraParams.CameraForward;
			FVector actorForwardVector = ((AActor)val).GetActorForwardVector();
			cameraForward.FromUeVector(ref actorForwardVector);
		}
		PostCameraParams.CurrentRoleEntityHandle = SceneTeamModel.Instance?.GetCurrentEntity;
		foreach (IEntityPartInteractPoint value in entityPartPoints.Values)
		{
			if (value is EntityPartSceneInteractPoint entityPartSceneInteractPoint)
			{
				Vector val3 = (flag ? entityPartSceneInteractPoint.GetAvailableLocation() : null);
				if (val3 == null)
				{
					entityPartSceneInteractPoint.ClearVisibility();
				}
				else
				{
					entityPartSceneInteractPoint.SetVisibility(EvaluateVisibility(entityPartSceneInteractPoint, val3));
				}
			}
		}
	}

	private EntityPartPointVisibility EvaluateVisibility(EntityPartSceneInteractPoint point, Vector location)
	{
		double cameraDot = CalcCameraDot(location, PostCameraParams);
		bool flag = IsWithinAngle(cameraDot, point.GetShowAngle());
		bool flag2 = IsWithinAngle(cameraDot, point.GetTriggerAngle());
		bool flag3 = SceneInteractScreenCheckUtils.IsLocationInScreen(location);
		bool isBlocked = true;
		if (flag3 && (flag | flag2))
		{
			TracingPoint = point;
			TracingSegmentLength = (float)Vector.Dist(PostCameraParams.CameraLocation, location);
			isBlocked = BlockChecker.IsBlocked(location, PostCameraParams, useAscendSegment: false, RealBlockFilter, IsDebugDrawEnabled(), point.GetOwnerActor(), PostCameraParams.CameraLocation, GetDebugTargetLabel(point));
			TracingPoint = null;
		}
		return new EntityPartPointVisibility(flag, flag2, flag3, isBlocked, cameraDot);
	}

	private static bool IsDebugDrawEnabled()
	{
		return SceneInteractDebugDraw.InteractDrawEnabled;
	}

	private static string? GetDebugTargetLabel(EntityPartSceneInteractPoint point)
	{
		if (!IsDebugDrawEnabled())
		{
			return null;
		}
		return point.BuildDebugLabel();
	}

	public override void Dispose()
	{
		BlockChecker.Dispose();
	}

	private static bool IsWithinAngle(double cameraDot, float angle)
	{
		if (!(angle >= 180f))
		{
			return cameraDot >= Math.Cos(angle * ((float)Math.PI / 180f));
		}
		return true;
	}

	private double CalcCameraDot(Vector location, ISceneInteractSearchParams searchParams)
	{
		CameraToPoint.DeepCopy(location);
		CameraToPoint.SubtractionEqual(searchParams.CameraLocation);
		CameraToPoint.Normalize(9.99999993922529E-09);
		return Vector.DotProduct(CameraToPoint, searchParams.CameraForward);
	}

	private static bool HasRealBlock(bool hasHit, UTraceBaseElement trace, EntityPartSceneInteractPoint point, float segmentLength)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		if (hasHit)
		{
			UKuroHitResult hitResult = trace.HitResult;
			if (((hitResult != null) ? hitResult.Actors : null) != null)
			{
				UKuroHitResult hitResult2 = trace.HitResult;
				WorldEntity? entity = point.GetEntityHandle().Entity;
				AActor val = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner);
				AActor ownerActor = point.GetOwnerActor();
				TArray<TWeakObjectPtr<AActor>> actors = hitResult2.Actors;
				TArray<float> distanceArray = hitResult2.DistanceArray;
				for (int i = 0; i < actors.Num(); i++)
				{
					AActor val2 = actors.Get(i).Get();
					if (val2 != null && val2 != val && val2 != ownerActor && !IsNearSegmentEnd((distanceArray != null && i < distanceArray.Num()) ? distanceArray.Get(i) : (-1f), segmentLength))
					{
						return true;
					}
				}
				return false;
			}
		}
		return false;
	}

	private static bool IsNearSegmentEnd(float hitDistance, float segmentLength)
	{
		if (hitDistance >= 0f)
		{
			return hitDistance >= segmentLength - 10f;
		}
		return false;
	}
}
