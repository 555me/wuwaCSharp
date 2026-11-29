using System;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public class ConeVolume : IElementalFieldVolume
{
	[StaticVariableRuleIgnore]
	private static readonly Stat coneIntersectsSegmentStat = Stat.Create("ElementalFieldVolume.Cone.IntersectsSegment", "", "");

	private readonly Vector Apex = Vector.Create();

	private readonly Vector Axis = Vector.Create();

	private readonly double Height;

	private readonly double Radius;

	private readonly double HalfAngle;

	private readonly double FeatureSize;

	[StaticVariableRuleIgnore]
	private static readonly Vector TempSamplePoint = Vector.Create();

	public ConeVolume(ISceneItemElementalFieldConeSnapshot snapshot)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Apex.Set(snapshot.Center.X, snapshot.Center.Y, snapshot.Center.Z);
		Axis.Set((double)snapshot.ConeAxis.X, (double)snapshot.ConeAxis.Y, (double)snapshot.ConeAxis.Z);
		Axis.Normalize(9.99999993922529E-09);
		Height = snapshot.ConeHeight;
		HalfAngle = snapshot.ConeHalfAngle;
		Radius = snapshot.ConeHeight * Math.Tan(snapshot.ConeHalfAngle);
		FeatureSize = Math.Min(Radius, Height);
	}

	public bool ContainsPoint(Vector point)
	{
		return MathUtils.Instance.IsLocationInsideCone(Apex, Axis, Height, Radius, point);
	}

	public bool IntersectsSegment(Vector a, Vector b)
	{
		Vector tempSamplePoint = TempSamplePoint;
		double segmentLength = Vector.Dist(a, b);
		double num = ElementalFieldVolumeController.Instance.ComputeDynamicSampleStep(segmentLength, FeatureSize);
		for (int i = 0; (double)i <= num; i++)
		{
			double num2 = (double)i / num;
			tempSamplePoint.Set(a.X + (b.X - a.X) * num2, a.Y + (b.Y - a.Y) * num2, a.Z + (b.Z - a.Z) * num2);
			if (ContainsPoint(tempSamplePoint))
			{
				return true;
			}
		}
		return false;
	}

	public void DebugDraw()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugCone((UObject)(object)GlobalData.World, Apex.ToUeVector(false), Axis.ToUeVector(false), (float)Height, (float)HalfAngle, (float)HalfAngle, 16, ElementalCasketDefine.activeVolumeDebugDrawColor, 0.2f, 1f);
	}
}
