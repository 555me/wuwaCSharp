namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseRougeLevelViewModel
{
	public TrapDefenseModel Model;

	public TrapDefenseLevelData? JumpLevelData;

	public bool IsInstance;

	public static TrapDefenseRougeLevelViewModel Create(TrapDefenseModel model)
	{
		return new TrapDefenseRougeLevelViewModel
		{
			Model = model
		};
	}

	private TrapDefenseRougeLevelViewModel()
	{
	}

	public void OnViewClose()
	{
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
