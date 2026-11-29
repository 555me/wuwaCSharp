namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseMainLevelViewModel
{
	public TrapDefenseModel Model;

	public ETrapDefenseDifficultyLevel? JumpDifficulty;

	public TrapDefenseLevelData? JumpLevelData;

	public bool IsInstance;

	public static TrapDefenseMainLevelViewModel Create(TrapDefenseModel model)
	{
		return new TrapDefenseMainLevelViewModel
		{
			Model = model
		};
	}

	private TrapDefenseMainLevelViewModel()
	{
	}

	public void OnViewClose()
	{
	}

	public void SetJumpDifficulty(ETrapDefenseDifficultyLevel? difficulty)
	{
		JumpDifficulty = difficulty;
	}

	public void SetJumpLevelData(int? id)
	{
		JumpLevelData = (Model.LevelDataFromIdMap.TryGetValue(id.GetValueOrDefault(), out TrapDefenseLevelData value) ? value : null);
	}

	public void SetIsInstance(bool isInstance)
	{
		IsInstance = isInstance;
	}
}
