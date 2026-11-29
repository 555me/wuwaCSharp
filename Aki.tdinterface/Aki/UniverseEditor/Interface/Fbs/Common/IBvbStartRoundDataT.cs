namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IBvbStartRoundDataT
{
	public EBvbEventName Type { get; set; }

	public IBvbStartRoundDataT()
	{
		Type = EBvbEventName.AIEvolution;
	}
}
