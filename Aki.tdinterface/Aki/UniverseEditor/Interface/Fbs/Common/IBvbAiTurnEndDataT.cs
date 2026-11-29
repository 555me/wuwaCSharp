namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbAiTurnEndDataT
{
	public EBvbEventName Type { get; set; }

	public IBvbAiTurnEndDataT()
	{
		Type = EBvbEventName.AIEvolution;
	}
}
