namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbAiDiscardForEnergyAndActDataT
{
	public EBvbEventName Type { get; set; }

	public TGoalActDataUnion GoalAct { get; set; }

	public EDiscardForEnergyAndActStrategy Strategy { get; set; }

	public IBvbAiDiscardForEnergyAndActDataT()
	{
		Type = EBvbEventName.AIEvolution;
		GoalAct = null;
		Strategy = EDiscardForEnergyAndActStrategy.Default;
	}
}
