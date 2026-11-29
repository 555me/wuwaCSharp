using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class DockyardQuicklySellData
{
	public readonly List<List<int>> PosDataDoublyList = new List<List<int>>();

	public DockyardQuicklySellData(int shapeId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		FishingGridItemShape fishingShapeConfig = FishingConfig.Instance.GetFishingShapeConfig(shapeId);
		for (int i = 0; i < fishingShapeConfig.FillStateLength; i++)
		{
			PosDataDoublyList.Add(new List<int>());
			IntArray value = fishingShapeConfig.FillState(i).Value;
			int[] arrayIntArray = value.GetArrayIntArray();
			foreach (int item in arrayIntArray)
			{
				PosDataDoublyList[i].Add(item);
			}
		}
	}
}
