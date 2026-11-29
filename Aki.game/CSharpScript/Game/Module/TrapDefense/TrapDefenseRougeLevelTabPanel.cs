namespace CSharpScript.Game.Module.TrapDefense;

public class TrapDefenseRougeLevelTabPanel : TrapDefenseLevelTabPanel<TrapDefenseRougeModeData>
{
	public TrapDefenseRougeLevelTabPanel()
	{
		ModeData = TrapDefenseModel.Instance.RougeModeData;
	}

	protected override void OnStart()
	{
		PanelDifficultyChange.SetActive(visibility: false);
	}

	public override void UpdateModeData()
	{
		UpdateLevelDataList(ModeData.LevelDataList.ToArray());
		UpdateBdSumProgress();
	}
}
