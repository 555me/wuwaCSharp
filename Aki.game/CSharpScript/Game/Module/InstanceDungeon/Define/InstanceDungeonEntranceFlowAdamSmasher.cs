using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonEntranceFlowAdamSmasher : InstanceDungeonEntranceFlowBase
{
	protected override void OnCreate()
	{
		AddStep(() =>
		{
			UiManager.Instance.OpenView(EUiViewName.AdamSmasherSelectView);
		});
	}
}
