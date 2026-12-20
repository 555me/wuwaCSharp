using System.Collections.Generic;
using UnrealEngine;

public class BulletHitResult
{
	public int HitCount;

	public List<string> BoneNameArray = new List<string>();

	public List<double> ImpactPointX = new List<double>();

	public List<double> ImpactPointY = new List<double>();

	public List<double> ImpactPointZ = new List<double>();

	public void Clear()
	{
		HitCount = 0;
		BoneNameArray.Clear();
		ImpactPointX.Clear();
		ImpactPointY.Clear();
		ImpactPointZ.Clear();
	}

	public void AppendHitResult(UKuroHitResult hitResult, int index)
	{
		HitCount++;
		BoneNameArray.Add(hitResult.BoneNameArray.Get(index));
		ImpactPointX.Add(hitResult.ImpactPointX_Array.Get(index));
		ImpactPointY.Add(hitResult.ImpactPointY_Array.Get(index));
		ImpactPointZ.Add(hitResult.ImpactPointZ_Array.Get(index));
	}

	public void AppendHitTempResult(BulletHitTempResult hitTempResult, string boneName)
	{
		HitCount++;
		BoneNameArray.Add(boneName);
		ImpactPointX.Add(hitTempResult.ImpactPoint.X);
		ImpactPointY.Add(hitTempResult.ImpactPoint.Y);
		ImpactPointZ.Add(hitTempResult.ImpactPoint.Z);
	}
}
