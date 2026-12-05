using System.Collections.Generic;

namespace CSharpScript.Game.Module.MingSu;

public class DarkCoastDeliveryLevelUpViewData
{
	public readonly int PreLevel;

	public readonly int CurLevel;

	public DarkCoastDeliveryLevelUpViewData(int preLevel, int curLevel)
	{
		PreLevel = preLevel;
		CurLevel = curLevel;
	}

	public string GetLevelTexture(int level)
	{
		if (!(MingSuModel.Instance.GetDragonPoolInstanceById(3) is DarkCoastDeliveryData darkCoastDeliveryData))
		{
			return string.Empty;
		}
		return darkCoastDeliveryData.GetLevelTexturePath(level);
	}

	public List<DarkCoastDeliveryLevelData> GetLevelDataList()
	{
		if (!(MingSuModel.Instance.GetDragonPoolInstanceById(3) is DarkCoastDeliveryData darkCoastDeliveryData))
		{
			return new List<DarkCoastDeliveryLevelData>();
		}
		List<DarkCoastDeliveryLevelData> list = new List<DarkCoastDeliveryLevelData>();
		for (int i = PreLevel + 1; i <= CurLevel; i++)
		{
			DarkCoastDeliveryLevelData levelData = darkCoastDeliveryData.GetLevelData(i);
			if (levelData != null)
			{
				list.Add(levelData);
			}
		}
		return list;
	}
}
