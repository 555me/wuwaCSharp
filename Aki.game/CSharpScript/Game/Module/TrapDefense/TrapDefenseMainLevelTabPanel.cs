using System.Collections.Generic;

namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseMainLevelTabPanel : TrapDefenseLevelTabPanel<TrapDefenseLevelModeData>
{
	public ETrapDefenseDifficultyLevel CurSelectDifficulty = ETrapDefenseDifficultyLevel.Normal;

	public ITrapDefenseDifficultyLevelInfo[] DifficultyTypeList;

	public TrapDefenseMainLevelTabPanel()
	{
		ModeData = TrapDefenseModel.Instance.LevelModeData;
	}

	protected override void OnStart()
	{
		PanelDifficultyChange.SetActive(visibility: true);
		PanelDifficultyChange.OnSelectDifficultyCallback = OnSelectDifficulty;
		PanelDifficultyChange.OnRedDotLeftVisibleCallback = OnRedDotLeftVisible;
		PanelDifficultyChange.OnRedDotRightVisibleCallback = OnRedDotRightVisible;
	}

	public void InitSelectDifficulty(ETrapDefenseDifficultyLevel difficulty)
	{
		CurSelectDifficulty = difficulty;
	}

	public override void UpdateModeData()
	{
		List<ITrapDefenseDifficultyLevelInfo> difficultyTypeList = ModeData.GetDifficultyTypeList();
		int selectIndex = difficultyTypeList.FindIndex((ITrapDefenseDifficultyLevelInfo info) => info.DifficultyLevel == CurSelectDifficulty);
		DifficultyTypeList = difficultyTypeList.ToArray();
		PanelDifficultyChange.UpdateDataList(difficultyTypeList.ToArray(), selectIndex);
	}

	public void OnSelectDifficulty(ITrapDefenseDifficultyLevelInfo info)
	{
		CurSelectDifficulty = info.DifficultyLevel;
		List<TrapDefenseLevelData> levelDataListByDifficulty = ModeData.GetLevelDataListByDifficulty(info.DifficultyLevel);
		UpdateLevelDataList(levelDataListByDifficulty.ToArray());
	}

	public bool OnRedDotLeftVisible(int index)
	{
		ETrapDefenseDifficultyLevel difficultyLevel = DifficultyTypeList[index].DifficultyLevel;
		foreach (TrapDefenseLevelData item in ModeData.GetLevelDataListByDifficulty(difficultyLevel))
		{
			if (ModeData.GetLevelReachOpenTimeRedDotState(item))
			{
				return true;
			}
		}
		return false;
	}

	public bool OnRedDotRightVisible(int index)
	{
		ETrapDefenseDifficultyLevel difficultyLevel = DifficultyTypeList[index].DifficultyLevel;
		foreach (TrapDefenseLevelData item in ModeData.GetLevelDataListByDifficulty(difficultyLevel))
		{
			if (ModeData.GetLevelReachOpenTimeRedDotState(item))
			{
				return true;
			}
		}
		return false;
	}
}
