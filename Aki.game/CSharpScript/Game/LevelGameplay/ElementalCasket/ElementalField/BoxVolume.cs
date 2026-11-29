using System;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public class BoxVolume : IElementalFieldVolume
{
	[StaticVariableRuleIgnore]
	private static readonly Stat boxIntersectsSegmentStat = Stat.Create("ElementalFieldVolume.Box.IntersectsSegment", "", "");

	private readonly Vector Center = Vector.Create();

	private readonly Vector HalfSize = Vector.Create();

	private readonly double FeatureSize;

	[StaticVariableRuleIgnore]
	private static readonly Vector TempSamplePoint = Vector.Create();

	public BoxVolume(double centerX, double centerY, double centerZ, double halfX, double halfY, double halfZ)
	{
		Center.Set(centerX, centerY, centerZ);
		HalfSize.Set(halfX, halfY, halfZ);
		FeatureSize = Math.Min(Math.Min(halfX, halfY), halfZ) * 2.0;
	}

	public bool ContainsPoint(Vector point)
	{
		if (Math.Abs(point.X - Center.X) <= HalfSize.X && Math.Abs(point.Y - Center.Y) <= HalfSize.Y)
		{
			return Math.Abs(point.Z - Center.Z) <= HalfSize.Z;
		}
		return false;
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
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		UKismetSystemLibrary.D_DrawDebugBox((UObject)(object)GlobalData.World, Center.ToUeVector(false), HalfSize.ToUeVector(false), ElementalCasketDefine.activeVolumeDebugDrawColor, default(FRotator), 0.2f, 1f);
	}
}
