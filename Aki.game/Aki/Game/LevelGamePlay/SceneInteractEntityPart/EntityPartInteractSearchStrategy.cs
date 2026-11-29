using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract.Point;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteractEntityPart;

public class EntityPartInteractSearchStrategy : SceneInteractSearchStrategy
{
	private readonly record struct Candidate(EntityPartSceneInteractPoint Point, double Score);

	private const string PROFILE_KEY = "EntityPartInteractSearchStrategy_SelectBest";

	private readonly int SearchPriority;

	private readonly SphereTraceBlockChecker BlockChecker = new SphereTraceBlockChecker("EntityPartInteractSearchStrategy_SelectBest");

	private readonly Vector CameraToPoint = Vector.Create();

	private readonly List<Candidate> Candidates = new List<Candidate>();

	public override int Priority => SearchPriority;

	public EntityPartInteractSearchStrategy(int priority)
	{
		SearchPriority = priority;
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
			EntityPartSceneInteractPoint entityPartPoint = point2 as EntityPartSceneInteractPoint;
			if (entityPartPoint != null && !searchParams.IsInteractingPoint(point2) && entityPartPoint.IsAvailable())
			{
				Vector location = entityPartPoint.GetLocation();
				if (location != null && IsWithinAngle(location, entityPartPoint.GetTriggerAngle(), searchParams) && SceneInteractScreenCheckUtils.IsLocationInScreen(location) && !BlockChecker.IsBlocked(location, searchParams, useAscendSegment: false, (bool hasHit, UTraceBaseElement trace) => HasRealBlock(hasHit, trace, entityPartPoint), debugDraw: false, entityPartPoint.GetOwnerActor()))
				{
					double num = Vector.Dist(location, searchParams.CurrentRoleLocation);
					double score = CalcCameraDot(location, searchParams) * 1000000.0 - num;
					Candidates.Add(new Candidate(entityPartPoint, score));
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
		EntityPartSceneInteractPoint entityPartPoint = point as EntityPartSceneInteractPoint;
		if (entityPartPoint == null)
		{
			return true;
		}
		Vector location = entityPartPoint.GetLocation();
		if (location != null)
		{
			return BlockChecker.IsBlocked(location, searchParams, useAscendSegment: false, (bool hasHit, UTraceBaseElement trace) => HasRealBlock(hasHit, trace, entityPartPoint), debugDraw: false, entityPartPoint.GetOwnerActor());
		}
		return true;
	}

	public override void Dispose()
	{
		BlockChecker.Dispose();
	}

	private bool IsWithinAngle(Vector location, float angle, ISceneInteractSearchParams searchParams)
	{
		if (!(angle >= 180f))
		{
			return CalcCameraDot(location, searchParams) >= Math.Cos(angle * ((float)Math.PI / 180f));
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

	private static bool HasRealBlock(bool hasHit, UTraceBaseElement trace, EntityPartSceneInteractPoint point)
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (hasHit)
		{
			UKuroHitResult hitResult = trace.HitResult;
			if (((hitResult != null) ? hitResult.Actors : null) != null)
			{
				WorldEntity? entity = point.GetEntityHandle().Entity;
				AActor val = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.Owner);
				AActor ownerActor = point.GetOwnerActor();
				TArray<TWeakObjectPtr<AActor>> actors = trace.HitResult.Actors;
				for (int i = 0; i < actors.Num(); i++)
				{
					AActor val2 = actors.Get(i).Get();
					if (val2 != null && val2 != val && val2 != ownerActor)
					{
						return true;
					}
				}
				return false;
			}
		}
		return false;
	}
}
