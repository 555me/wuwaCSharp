using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.BattleUi.Views;

public class BattleSkillVehicleIntegrationCircleItem : UiPanelBase
{
	private bool TargetActive;

	protected override void OnStart()
	{
		SetComponentActive(TargetActive);
	}

	public void SetComponentActive(bool visibility)
	{
		TargetActive = visibility;
		if (!InAsyncLoading() && RootItem != null)
		{
			SetActive(visibility);
		}
	}
}
