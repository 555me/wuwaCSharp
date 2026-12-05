namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbPlayerBattleWinDataT
{
	public EBvbEventName Type { get; set; }

	public IBvbPlayerBattleWinDataT()
	{
		Type = EBvbEventName.AIEvolution;
	}
}
