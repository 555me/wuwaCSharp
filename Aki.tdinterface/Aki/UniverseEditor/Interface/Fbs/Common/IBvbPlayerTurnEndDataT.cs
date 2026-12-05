namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbPlayerTurnEndDataT
{
	public EBvbEventName Type { get; set; }

	public IBvbPlayerTurnEndDataT()
	{
		Type = EBvbEventName.AIEvolution;
	}
}
