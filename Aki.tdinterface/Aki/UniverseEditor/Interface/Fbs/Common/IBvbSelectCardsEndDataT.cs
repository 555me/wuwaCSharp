namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbSelectCardsEndDataT
{
	public EBvbEventName Type { get; set; }

	public IBvbSelectCardsEndDataT()
	{
		Type = EBvbEventName.AIEvolution;
	}
}
