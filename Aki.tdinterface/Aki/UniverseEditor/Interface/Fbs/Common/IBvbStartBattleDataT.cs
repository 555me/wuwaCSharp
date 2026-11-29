namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbStartBattleDataT
{
	public EBvbEventName Type { get; set; }

	public IBvbStartBattleDataT()
	{
		Type = EBvbEventName.AIEvolution;
	}
}
