namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbAiBattleWinDataT
{
	public EBvbEventName Type { get; set; }

	public IBvbAiBattleWinDataT()
	{
		Type = EBvbEventName.AIEvolution;
	}
}
