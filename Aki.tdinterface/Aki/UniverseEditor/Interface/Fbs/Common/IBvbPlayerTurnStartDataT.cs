namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbPlayerTurnStartDataT
{
	public EBvbEventName Type { get; set; }

	public IBvbPlayerTurnStartDataT()
	{
		Type = EBvbEventName.AIEvolution;
	}
}
