using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract.SearchStrategy;
using CSharpScript.Game;
using UnrealEngine;

namespace Aki.Game.LevelGamePlay.SceneInteract.Point;

public class SplineLandingSelector : IStaticVariableResetter
{
	private class LandingCandidate
	{
		public readonly Vector Location = Vector.Create();

		public double DistToPlayer;

		public bool IsPlaneHit;

		public double? ScreenCenterDistSq;
	}

	private const int MIN_SAMPLE_STEP = 50;

	private const int MAX_SAMPLE_COUNT = 128;

	private const int PLANE_HIT_EPSILON = 1;

	private const int PLAYER_DIST_TOLERANCE = 100;

	private const int MAX_CANDIDATE_COUNT = 258;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpCamToRole;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpPlaneNormal;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpSample;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpLocalSample;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpPrevSample;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpToSample;

	[StaticVariableRuleIgnore]
	private static readonly Vector TmpDelta;

	[StaticVariableRuleIgnore]
	private static FVector2D RefScreenPos;

	private static List<LandingCandidate> Candidates;

	private static int CandidateCount;

	static SplineLandingSelector()
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		TmpCamToRole = Vector.Create();
		TmpPlaneNormal = Vector.Create();
		TmpSample = Vector.Create();
		TmpLocalSample = Vector.Create();
		TmpPrevSample = Vector.Create();
		TmpToSample = Vector.Create();
		TmpDelta = Vector.Create();
		RefScreenPos = new FVector2D(0f, 0f);
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		CandidateCount = 0;
		Candidates = new List<LandingCandidate>();
	}

	public static void ResetStaticDefaultValue()
	{
		CandidateCount = 0;
		Candidates = null;
	}

	public static bool SelectLandingLocation(USplineComponent spline, Vector jumpPointLocation, ISceneInteractSearchParams @params, Vector outLocation, Vector? refLocation = null, Quat? refRotation = null)
	{
		if (spline == null || !((UnrealObject)spline).IsValid())
		{
			return false;
		}
		float splineLength = spline.GetSplineLength();
		if (splineLength <= 0f)
		{
			return false;
		}
		Vector playerGravityDir = GetPlayerGravityDir(@params);
		TmpCamToRole.DeepCopy(@params.CurrentRoleLocation);
		TmpCamToRole.SubtractionEqual(@params.CameraLocation);
		bool flag = TmpCamToRole.Normalize(9.99999993922529E-09);
		if (flag)
		{
			Vector.CrossProduct(TmpCamToRole, playerGravityDir, TmpPlaneNormal);
			flag = TmpPlaneNormal.Normalize(9.99999993922529E-09);
		}
		CandidateCount = 0;
		CollectCandidates(spline, splineLength, flag, @params, refLocation, refRotation);
		return PickBest(jumpPointLocation, outLocation);
	}

	private static void CollectCandidates(USplineComponent spline, double length, bool hasPlane, ISceneInteractSearchParams @params, Vector? refLocation = null, Quat? refRotation = null)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		bool flag = refLocation != null && refRotation != null;
		double num = Math.Max(50.0, length / 128.0);
		double num2 = 0.0;
		bool flag2 = false;
		double num3 = 0.0;
		while (true)
		{
			double num4 = Math.Min(num3, length);
			if (flag)
			{
				FVectorDouble val = spline.D_GetLocationAtDistanceAlongSpline((float)num4, (ESplineCoordinateSpace)0);
				TmpLocalSample.FromUeVector(ref val);
				refRotation.RotateVector(TmpLocalSample, TmpSample);
				TmpSample.AdditionEqual(refLocation);
			}
			else
			{
				FVectorDouble val2 = spline.D_GetLocationAtDistanceAlongSpline((float)num4, (ESplineCoordinateSpace)1);
				TmpSample.FromUeVector(ref val2);
			}
			LandingCandidate landingCandidate = AcquireCandidate();
			if (landingCandidate == null)
			{
				break;
			}
			landingCandidate.Location.DeepCopy(TmpSample);
			landingCandidate.DistToPlayer = Vector.Dist(landingCandidate.Location, @params.CurrentRoleLocation);
			if (hasPlane)
			{
				TmpToSample.DeepCopy(TmpSample);
				TmpToSample.SubtractionEqual(@params.CameraLocation);
				double num5 = Vector.DotProduct(TmpToSample, TmpPlaneNormal);
				if (Math.Abs(num5) <= 1.0)
				{
					landingCandidate.IsPlaneHit = true;
				}
				else if (flag2 && num2 * num5 < 0.0)
				{
					AddPlaneHitCandidate(num2, num5, @params);
				}
				num2 = num5;
				TmpPrevSample.DeepCopy(TmpSample);
				flag2 = true;
			}
			if (!(num4 >= length))
			{
				num3 += num;
				continue;
			}
			break;
		}
	}

	private static void AddPlaneHitCandidate(double prevSigned, double signed, ISceneInteractSearchParams @params)
	{
		LandingCandidate landingCandidate = AcquireCandidate();
		if (landingCandidate != null)
		{
			double num = prevSigned / (prevSigned - signed);
			TmpSample.Subtraction(TmpPrevSample, TmpDelta);
			TmpDelta.Multiply(num, TmpDelta);
			TmpPrevSample.Addition(TmpDelta, landingCandidate.Location);
			landingCandidate.IsPlaneHit = true;
			landingCandidate.DistToPlayer = Vector.Dist(landingCandidate.Location, @params.CurrentRoleLocation);
		}
	}

	private static bool PickBest(Vector jumpPointLocation, Vector outLocation)
	{
		bool enabled = SceneInteractDebugDraw.Enabled;
		int num = 0;
		for (int i = 0; i < CandidateCount; i++)
		{
			if (Candidates[i].IsPlaneHit)
			{
				num++;
			}
		}
		bool flag = num > 0;
		LandingCandidate landingCandidate = null;
		for (int j = 0; j < CandidateCount; j++)
		{
			LandingCandidate landingCandidate2 = Candidates[j];
			if (enabled)
			{
				SceneInteractDebugDraw.DrawSplineLandingCandidate(landingCandidate2.Location, landingCandidate2.IsPlaneHit);
			}
			if ((!flag || landingCandidate2.IsPlaneHit) && (landingCandidate == null || IsBetter(landingCandidate2, landingCandidate)))
			{
				landingCandidate = landingCandidate2;
			}
		}
		if (landingCandidate == null)
		{
			return false;
		}
		outLocation.DeepCopy(landingCandidate.Location);
		if (enabled)
		{
			SceneInteractDebugDraw.DrawSplineLandingResult(jumpPointLocation, landingCandidate.Location, landingCandidate.IsPlaneHit, landingCandidate.DistToPlayer, CandidateCount, num);
		}
		return true;
	}

	private static bool IsBetter(LandingCandidate a, LandingCandidate b)
	{
		if (a.DistToPlayer < b.DistToPlayer - 100.0)
		{
			return true;
		}
		if (b.DistToPlayer < a.DistToPlayer - 100.0)
		{
			return false;
		}
		return GetScreenCenterDistSq(a) < GetScreenCenterDistSq(b);
	}

	private static double GetScreenCenterDistSq(LandingCandidate candidate)
	{
		if (!candidate.ScreenCenterDistSq.HasValue)
		{
			candidate.ScreenCenterDistSq = CalcScreenCenterDistSq(candidate.Location);
		}
		return candidate.ScreenCenterDistSq.Value;
	}

	private static double CalcScreenCenterDistSq(Vector location)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		TsCharacterController characterController = Global.CharacterController;
		if (characterController == null)
		{
			return double.MaxValue;
		}
		FVectorDouble val = location.ToUeVector(false);
		if (!UGameplayStatics.D_ProjectWorldToScreen((APlayerController)(object)characterController, ref val, ref RefScreenPos, false))
		{
			return double.MaxValue;
		}
		FVector2D viewportSize = UWidgetLayoutLibrary.GetViewportSize((UObject)(object)GlobalData.World);
		FVector2D refScreenPos = RefScreenPos;
		double num = (double)refScreenPos.X - (double)viewportSize.X * 0.5;
		double num2 = (double)refScreenPos.Y - (double)viewportSize.Y * 0.5;
		return num * num + num2 * num2;
	}

	private static LandingCandidate? AcquireCandidate()
	{
		if (CandidateCount >= 258)
		{
			return null;
		}
		LandingCandidate landingCandidate = ((CandidateCount < Candidates.Count) ? Candidates[CandidateCount] : null);
		if (landingCandidate == null)
		{
			landingCandidate = new LandingCandidate();
			Candidates.Add(landingCandidate);
		}
		CandidateCount++;
		landingCandidate.IsPlaneHit = false;
		landingCandidate.DistToPlayer = 0.0;
		landingCandidate.ScreenCenterDistSq = null;
		return landingCandidate;
	}

	private static Vector GetPlayerGravityDir(ISceneInteractSearchParams @params)
	{
		EntityHandle? currentRoleEntityHandle = @params.CurrentRoleEntityHandle;
		object obj;
		if (currentRoleEntityHandle == null)
		{
			obj = null;
		}
		else
		{
			WorldEntity? entity = currentRoleEntityHandle.Entity;
			obj = ((entity != null) ? ((Entity)entity).GetComponent<BaseActorComponent>() : null);
		}
		BaseActorComponent actorComp = (BaseActorComponent)obj;
		return GravityUtils.Instance.GetGravityDirectForActor(actorComp);
	}
}
