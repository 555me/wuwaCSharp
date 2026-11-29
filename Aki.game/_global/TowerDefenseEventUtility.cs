using System;
using Aki.Protocol;
using CSharpScript.Game.Module.TowerDefenseEvent.Model;

public static class TowerDefenseEventUtility
{
	public static GridPbDirection ConvertDegree2Direction(float degree)
	{
		if (degree > 45f && degree < 135f)
		{
			return (GridPbDirection)3;
		}
		if (!(degree > 135f) && !(degree < -135f))
		{
			if (degree > -135f && degree < -45f)
			{
				return (GridPbDirection)2;
			}
			return (GridPbDirection)0;
		}
		return (GridPbDirection)1;
	}

	public static int ConvertDirection2Degree(Nullable direction)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Expected I4, but got Unknown
		return direction switch
		{
			(GridPbDirection)2L => 90, 
			(GridPbDirection)0L => 180, 
			(GridPbDirection)1L => -90, 
			_ => 0, 
		};
	}

	public static bool ValidatePlacementWithGridNormal(ETowerDefenseEventTrapPlacementType placementType, Vector gridNormal, float threshold = 0.7f)
	{
		return placementType switch
		{
			ETowerDefenseEventTrapPlacementType.Ground => gridNormal.DotProduct(Vector.UpVectorProxy) > (double)threshold, 
			ETowerDefenseEventTrapPlacementType.Wall => Math.Abs(gridNormal.DotProduct(Vector.UpVectorProxy)) < (double)(1f - threshold), 
			ETowerDefenseEventTrapPlacementType.Roof => gridNormal.DotProduct(Vector.DownVectorProxy) > (double)threshold, 
			_ => false, 
		};
	}
}
