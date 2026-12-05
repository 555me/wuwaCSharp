using System.Collections.Generic;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseLevelModeData : TrapDefenseLevelModeDataBase, ITrapDefenseLevelModeData<TrapDefenseLevelModeData>
{
	protected override void Init()
	{
	}

	public List<ITrapDefenseDifficultyLevelInfo> GetDifficultyTypeList()
	{
		return new List<ITrapDefenseDifficultyLevelInfo>
		{
			TrapDefenseDefine.trapDefenseDifficultyLevelRecord[ETrapDefenseDifficultyLevel.Normal],
			TrapDefenseDefine.trapDefenseDifficultyLevelRecord[ETrapDefenseDifficultyLevel.Nightmare],
			TrapDefenseDefine.trapDefenseDifficultyLevelRecord[ETrapDefenseDifficultyLevel.Hell]
		};
	}

	public List<TrapDefenseLevelData> GetLevelDataListByDifficulty(ETrapDefenseDifficultyLevel difficulty)
	{
		List<TrapDefenseLevelData> list = new List<TrapDefenseLevelData>();
		foreach (TrapDefenseLevelData levelData in LevelDataList)
		{
			if (levelData.IsDifficulty(difficulty))
			{
				list.Add(levelData);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			list[i].SetPosition(i + 1);
		}
		return list;
	}
}
