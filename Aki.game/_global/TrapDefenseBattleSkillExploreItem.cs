using CSharpScript.Game.Module.BattleUi.Views;

public class TrapDefenseBattleSkillExploreItem : BattleSkillExploreItem
{
	protected override void OpenRouletteMainView(int touchId)
	{
		TrapDefenseRouletteMainViewProxy trapDefenseRouletteMainViewProxy = new TrapDefenseRouletteMainViewProxy();
		trapDefenseRouletteMainViewProxy.TouchId = touchId;
		RouletteController.Instance.OpenRouletteMainView(trapDefenseRouletteMainViewProxy);
	}
}
